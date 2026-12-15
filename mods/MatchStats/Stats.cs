// MatchStats: kills, deaths and damage per player, and a few numbers that say more about how a match went.
// Written anew from Dorsth's own Kill Tracker (jachthafen.straftat.killtracker). Dorsth was here.
//
// What is counted (every player, on every client, from what the game already sends everyone):
//  * a hit: a player's health goes down (PlayerHealth.health, its network setter). The damage is on the HUD's 0-100 scale
//    (the game counts health in its own units: fullHealth). It is credited to the player in PlayerHealth.killer, which
//    every weapon sets just before it takes the health off. Falling into the void, a suicide and damage with no attacker
//    are credited to nobody. When the health arrives before the killer in the same frame, it waits for it until the
//    next frame (as Kill Tracker did).
//  * a kill: a hit that takes the health from above 0 to 0 or less.
//  * per take (one fight; a round is one map of takes): the first kill (opening kill and opening
//    death), a trade (killing the enemy who killed your teammate in the 3 seconds before), two or more kills in one take,
//    a clutch (your team wins the take after you were the last one alive on it while two enemies were alive), and who
//    was still alive at the end.
// What is shown: a small board on the round-end screen (kills, deaths, damage in that round, that map, only), a line
// over each name on the Tab screen (kills, deaths and damage this match, counted live), and a full board on the
// victory screen. The teams of the match go to the BepInEx log.
// Cost: one dictionary write per health change; nothing per frame while you play; the boards draw only while shown.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

namespace MatchStats
{
    internal static class Stats
    {
        internal static ConfigEntry<bool> RoundBoard, TabLine, EndBoard;
        // counted while any of them is shown
        private static bool Counting { get { return RoundBoard.Value || TabLine.Value || EndBoard.Value; } }

        internal sealed class P
        {
            public string Name = ""; public ulong Steam;
            public int Kills, Deaths, Survived, OpenK, OpenD, Trades, Multi, Clutch;
            public float Dmg;
            public int RoundKills; public bool Alive = true, LastAlive;
            public int RK, RD; public float RDmg;   // this round (this map) only: the round-end board
        }

        internal static readonly Dictionary<int, P> All = new Dictionary<int, P>();
        private static readonly Dictionary<int, float> Known = new Dictionary<int, float>();            // health by PlayerHealth instance
        private static readonly Dictionary<int, int> KillerOf = new Dictionary<int, int>();             // victim instance -> attacker id
        private static readonly Dictionary<int, int> IdOfKiller = new Dictionary<int, int>();           // killer transform -> player id
        private struct Hit { public int Victim, Frame; public float Dmg; public bool Lethal; public PlayerHealth Ph; }
        private static readonly Dictionary<int, Hit> Waiting = new Dictionary<int, Hit>();
        private static readonly List<int> Done = new List<int>();   // reused: nothing new per hit
        private static readonly Dictionary<int, int> IdOf = new Dictionary<int, int>();                 // instance -> player id
        private struct Death { public int Victim, Killer; public float At; }
        private static readonly List<Death> RoundDeaths = new List<Death>();
        private static bool _firstDone, _takeOn, _matchOver;

        internal static void Bind(ConfigFile c, Harmony h)
        {
            // Enabled, up to 1.0.10, was all three in one switch
            var left = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries")?.GetValue(c, null) as Dictionary<ConfigDefinition, string>;
            var enabled = new ConfigDefinition("Match Stats", "Enabled");
            string was = null;
            bool hadOld = left != null && left.TryGetValue(enabled, out was);
            RoundBoard = c.Bind("Match Stats", "Round End Stats", true, "A small board after each round.");
            TabLine = c.Bind("Match Stats", "Tab Stats", true, "Kills, deaths and damage over each name on the Tab screen.");
            EndBoard = c.Bind("Match Stats", "Match End Stats", true, "The full board after the match.");
            if (hadOld)
            {
                RoundBoard.Value = TabLine.Value = EndBoard.Value = !string.Equals(was?.Trim(), "false", StringComparison.OrdinalIgnoreCase);
                left.Remove(enabled);
                c.Save();
            }
            Type ph = typeof(PlayerHealth);
            h.Patch(AccessTools.Method(ph, "sync___set_value_health"), postfix: new HarmonyMethod(typeof(Stats), nameof(HealthPost)));
            h.Patch(AccessTools.Method(ph, "sync___set_value_killer"), postfix: new HarmonyMethod(typeof(Stats), nameof(KillerPost)));
            h.Patch(AccessTools.Method(typeof(RoundManager), "NextRoundCall"), prefix: new HarmonyMethod(typeof(Stats), nameof(RoundEnd)), postfix: new HarmonyMethod(typeof(Stats), nameof(RoundNames)));
            // the Tab screen: a kills, deaths and damage label over each player's name
            MethodInfo shown = AccessTools.Method(typeof(PlayerListItem), "SetPlayerValues");
            if (shown != null) h.Patch(shown, postfix: new HarmonyMethod(typeof(Stats), nameof(TabTag)));
            // a new take: the game tells every player to spawn again (an observers RPC: it runs on every client)
            MethodInfo spawn = AccessTools.GetDeclaredMethods(typeof(GameManager)).Find(m => m.Name.StartsWith("RpcLogic___ObserversRoundSpawn", StringComparison.Ordinal));
            if (spawn != null) h.Patch(spawn, prefix: new HarmonyMethod(typeof(Stats), nameof(TakeStart)));
            h.Patch(AccessTools.Method(typeof(ScoreManager), "ResetScores"), postfix: new HarmonyMethod(typeof(Stats), nameof(MatchReset)));
            SceneManager.sceneLoaded += (s, m) => Scene(s.name);
            var go = new GameObject("MONOLITH.Stats"); UnityEngine.Object.DontDestroyOnLoad(go); go.hideFlags = HideFlags.HideAndDontSave;
            Board.Me = go.AddComponent<Board>(); Board.Me.enabled = false;
        }

        // ------------------------------------------------------------------ counting

        private static void HealthPost(PlayerHealth __instance, float value)
        {
            try
            {
                if (!Counting || __instance == null) return;
                int key = __instance.GetInstanceID();
                float full = __instance.fullHealth > 0f ? __instance.fullHealth : 100f;
                float before;
                // a player spawns at full health without the game sending it: the first value seen is compared with full
                // health (a one-shot kill can be the first value there is)
                if (!Known.TryGetValue(key, out before)) before = full;
                Known[key] = value;
                if (before <= 0f && value <= 0f) return;                                   // already dead
                float drop = Mathf.Min(before, full) - value;
                if (drop <= 0.01f) return;
                int victim = Id(__instance); if (victim < 0) return;
                var hit = new Hit { Victim = victim, Dmg = Mathf.Min(drop, Mathf.Min(before, full)) * 100f / full, Lethal = value <= 0f, Frame = Time.frameCount, Ph = __instance };
                if (__instance.fellVoid || __instance.suicide) { Credit(hit, -1); return; }
                // Who hit them is decided a frame later, not now: the game can send the new health just before the new
                // attacker, and the attacker on record would still be whoever hit this player before.
                Hit earlier;
                if (Waiting.TryGetValue(key, out earlier)) Credit(earlier, Attacker(key, earlier));
                Waiting[key] = hit;
                Board.Me.Wait();
            }
            catch (Exception e) { Quiet(e); }
        }

        private static void KillerPost(PlayerHealth __instance, Transform value)
        {
            try
            {
                if (!Counting || __instance == null || value == null) return;
                int key = __instance.GetInstanceID();
                int atk = IdOfTransform(value);
                KillerOf[key] = atk;
                Hit w;
                if (Waiting.TryGetValue(key, out w) && w.Frame >= Time.frameCount - 1) { Waiting.Remove(key); Credit(w, atk); }
            }
            catch (Exception e) { Quiet(e); }
        }

        // the attacker of a hit; for a kill with none on record, the killer the victim holds now. That happens when you
        // join mid match: the game sends the killer while the map loads, and the map load clears the record.
        private static int Attacker(int key, Hit h)
        {
            int a;
            if (KillerOf.TryGetValue(key, out a) && a >= 0) return a;
            Transform k = h.Lethal && h.Ph != null ? h.Ph.sync___get_value_killer() : null;
            return k != null ? IdOfTransform(k) : -1;
        }

        // hits from an earlier frame: to the attacker on record now (set by then, if the game sent one)
        // all: also this frame's hits (a take or round that ends on the frame of its last kill counts that kill first)
        internal static void Flush(bool all = false)
        {
            if (Waiting.Count == 0) return;
            foreach (var kv in Waiting) if (all || kv.Value.Frame < Time.frameCount) { Credit(kv.Value, Attacker(kv.Key, kv.Value)); Done.Add(kv.Key); }
            foreach (int k in Done) Waiting.Remove(k);
            Done.Clear();
        }

        private static void Credit(Hit h, int atk)
        {
            P v = Get(h.Victim);
            if (atk == h.Victim) atk = -1;
            P a = atk >= 0 ? Get(atk) : null;
            bool foe = a != null && Team(atk) != Team(h.Victim);
            if (foe) { a.Dmg += h.Dmg; a.RDmg += h.Dmg; }
            if (!h.Lethal) return;
            v.Deaths++; v.RD++; v.Alive = false;
            float now = Time.time;
            if (foe)
            {
                a.Kills++; a.RK++; a.RoundKills++;
                if (a.RoundKills == 2) a.Multi++;
                // a trade: the victim killed a teammate of the attacker in the last 3 seconds
                for (int i = RoundDeaths.Count - 1; i >= 0; i--)
                {
                    Death d = RoundDeaths[i];
                    if (now - d.At > 3f) break;
                    if (d.Killer == h.Victim && d.Victim != atk && Team(d.Victim) == Team(atk)) { a.Trades++; break; }
                }
                if (!_firstDone) { _firstDone = true; a.OpenK++; v.OpenD++; }
            }
            else if (!_firstDone) { _firstDone = true; v.OpenD++; }
            RoundDeaths.Add(new Death { Victim = h.Victim, Killer = a != null ? atk : -1, At = now });
            // the last one alive on a team against two or more: a clutch if that team still wins
            int vt = Team(h.Victim), mates = 0, foes = 0; P last = null;
            foreach (var kv in All)
            {
                if (!kv.Value.Alive || !Playing(kv.Key)) continue;
                if (Team(kv.Key) == vt) { mates++; last = kv.Value; } else foes++;
            }
            if (mates == 1 && foes >= 2 && last != null) last.LastAlive = true;
        }

        // STRAFTAT's words: a take is one fight (everyone spawns, one team is left), a round is one map (first to N takes).
        // Per take: who survived, the opening kill, 2k, clutches. A take ends when the next one starts, at the round-end
        // screen and on the victory screen. The team still alive at the end won the take.
        private static void TakeStart() { try { if (Counting) { FinishTake(); _takeOn = true; } } catch (Exception e) { Quiet(e); } }

        private static void FinishTake()
        {
            Flush(true);
            if (_takeOn && RoundDeaths.Count > 0)   // a take ends with at least one death; a spawn right after a map load is not a take of its own
            {
                foreach (var kv in ClientInstance.playerInstances) if (kv.Value != null) Get(kv.Key);
                foreach (var kv in All)
                {
                    P p = kv.Value;
                    if (!ClientInstance.playerInstances.ContainsKey(kv.Key) || !Playing(kv.Key)) continue;
                    if (p.Alive) p.Survived++;
                    if (p.LastAlive && TeamAlive(Team(kv.Key))) p.Clutch++;
                }
            }
            foreach (var kv in All) { P p = kv.Value; p.Alive = true; p.LastAlive = false; p.RoundKills = 0; }
            _firstDone = false; RoundDeaths.Clear(); _takeOn = false;
        }

        private static bool TeamAlive(int team)
        {
            foreach (var kv in All) if (kv.Value.Alive && Team(kv.Key) == team && ClientInstance.playerInstances.ContainsKey(kv.Key) && Playing(kv.Key)) return true;
            return false;
        }

        // the round-end screen: the last take of the map is over; the small board
        private static void RoundEnd()
        {
            try
            {
                if (!Counting) return;
                FinishTake();
                Names();
                if (RoundBoard.Value && All.Count > 0) Board.Me.Show(false);
            }
            catch (Exception e) { Quiet(e); }
        }

        // ---- "kills 7   deaths 3   damage 412" over each name on the Tab screen (the match so far)
        // The game's name texts are not changed (they wrap, and other mods find rows by them): each gets a small label of
        // its own, a child of the name, that sits just over where the name's letters are and moves with it.

        private static readonly HashSet<PlayerListItem> Tagged = new HashSet<PlayerListItem>();

        private static void TabTag(PlayerListItem __instance)
        {
            try
            {
                // only rows of the Tab screen, and only with Tab stats shown: names in the lobby are left to the game
                if (__instance == null || !TabLine.Value || !Tagged.Add(__instance) || __instance.GetComponentInParent<TabScreen>(true) == null) return;
                Fit(__instance.PlayerNameText);
                KillTag.Put(__instance.PlayerNameText, __instance.PlayerIdNumber);
            }
            catch (Exception e) { Quiet(e); }
        }

        // With Match Stats on, long names on the game's own screens (end of round, Tab): its name boxes wrap, so a name with spaces became a
        // tower of big words over the score, or ran into the next name. They stay on one line and shrink to fit their box.
        // Only the size and wrapping change, never the text: other mods find rows by it.
        private static readonly AccessTools.FieldRef<RoundManager, TextMeshProUGUI> RoundSelf = AccessTools.FieldRefAccess<RoundManager, TextMeshProUGUI>("playerName");
        private static readonly AccessTools.FieldRef<RoundManager, TextMeshProUGUI[]> RoundOthers = AccessTools.FieldRefAccess<RoundManager, TextMeshProUGUI[]>("enemyName");

        private static void Fit(TMP_Text t)
        {
            if (t == null || t.enableAutoSizing) return;
            float max = t.fontSize;
            t.enableWordWrapping = false;
            t.enableAutoSizing = true; t.fontSizeMax = max; t.fontSizeMin = Mathf.Max(8f, max * 0.3f);
            t.overflowMode = TextOverflowModes.Overflow;
        }

        private static void RoundNames(RoundManager __instance)
        {
            try
            {
                if (Counting)
                {
                    Fit(RoundSelf(__instance));
                    TextMeshProUGUI[] others = RoundOthers(__instance);
                    if (others != null) foreach (var t in others) Fit(t);
                }
                Names();
            }
            catch (Exception e) { Quiet(e); }
        }

        internal sealed class KillTag : MonoBehaviour
        {
            private static readonly AccessTools.FieldRef<TabScreen, TextMeshProUGUI> MapText = AccessTools.FieldRefAccess<TabScreen, TextMeshProUGUI>("mapText");
            private static Color _mint = new Color32(0xA8, 0xE6, 0xB4, 0xFF);   // until the Tab screen's map line is found
            private TMP_Text _name; private TextMeshProUGUI _t; private int _id = -1, _k = -1, _d = -1, _dmg = -1;

            internal static void Put(TMP_Text name, int id)
            {
                if (name == null) return;
                // the color of the Tab screen's "current map" line
                TabScreen ts = name.GetComponentInParent<TabScreen>(true);
                if (ts != null && MapText(ts) != null) _mint = MapText(ts).color;
                KillTag tag = name.GetComponentInChildren<KillTag>(true);
                if (tag == null)
                {
                    var go = new GameObject("MONOLITH kills"); go.transform.SetParent(name.transform, false);
                    tag = go.AddComponent<KillTag>(); tag._name = name;
                    var t = tag._t = go.AddComponent<TextMeshProUGUI>();
                    t.raycastTarget = false; t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Overflow; t.richText = false;
                    t.font = name.font; t.fontSharedMaterial = name.fontSharedMaterial; t.alignment = TextAlignmentOptions.BottomLeft;
                    RectTransform rt = t.rectTransform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = Vector2.zero; rt.sizeDelta = new Vector2(400f, 40f);
                }
                tag._id = id; tag._k = tag._d = tag._dmg = -1;
            }

            private void LateUpdate()
            {
                if (_t == null) return;
                // a new label's text is null until set, and the player list is missing outside a match: both threw every frame
                var players = ClientInstance.playerInstances;
                bool show = _id >= 0 && _name != null && TabLine.Value && players != null && players.ContainsKey(_id);
                if (!show) { if (!string.IsNullOrEmpty(_t.text)) _t.text = ""; _k = _d = _dmg = -1; return; }
                P p; All.TryGetValue(_id, out p);
                int k = p != null ? p.Kills : 0, d = p != null ? p.Deaths : 0, dmg = p != null ? Mathf.RoundToInt(p.Dmg) : 0;
                if (k != _k || d != _d || dmg != _dmg)
                {
                    _k = k; _d = d; _dmg = dmg;
                    _t.text = "kills " + k.ToString(CultureInfo.InvariantCulture) + "   deaths " + d.ToString(CultureInfo.InvariantCulture) + "   damage " + dmg.ToString(CultureInfo.InvariantCulture);
                }
                _t.fontSize = Mathf.Max(16f, _name.fontSize * 0.5f);
                _t.color = _mint;
                // on the name's left edge as drawn, one fixed gap above its letters. Your own name can be empty on the Tab
                // screen: then the label takes the name's place, lined up the way the name would be.
                Bounds b = _name.textBounds;
                Vector3 at;
                if (!string.IsNullOrEmpty(_name.text) && b.size.x > 0f) at = new Vector3(b.min.x, b.max.y + _t.fontSize * 0.2f, 0f);
                else
                {
                    Rect r = _name.rectTransform.rect; float tw = _t.preferredWidth;
                    HorizontalAlignmentOptions h = _name.horizontalAlignment;
                    float x = h == HorizontalAlignmentOptions.Right ? r.xMax - tw : h == HorizontalAlignmentOptions.Center ? r.center.x - tw * 0.5f : r.xMin;
                    at = new Vector3(x, r.center.y - _t.fontSize * 0.35f, 0f);
                }
                Transform tr = _t.transform;
                if ((tr.localPosition - at).sqrMagnitude > 0.01f) tr.localPosition = at;   // moved only when the name moved: a move makes the canvas build again
            }
        }

        // what is known about the objects of the scene: none of it outlives a scene
        private static void ForgetObjects() { Known.Clear(); KillerOf.Clear(); IdOfKiller.Clear(); Waiting.Clear(); IdOf.Clear(); Tagged.Clear(); }

        private static void MatchReset()
        {
            ForgetObjects();
            Board._teamsSaid = false; All.Clear(); RoundDeaths.Clear();
            _firstDone = false; _takeOn = false;
        }

        private static void Scene(string name)
        {
            ForgetObjects();
            if (name == "VictoryScene") { FinishTake(); Names(); _matchOver = true; if (EndBoard.Value && All.Count > 0) Board.Me.Show(true); return; }
            Board.Me.Hide();
            // only the host's game resets its scores (ScoreManager.ResetScores), and a rematch skips the main menu: on every
            // other player's game the next match went on counting from the last one. The first map after a victory screen
            // starts a new match.
            if (name == "MainMenu" || _matchOver) { MatchReset(); _matchOver = false; }
            if (name == "MainMenu" || !Counting) return;
            // a map: its first take, and a new round
            FinishTake(); _takeOn = true;
            foreach (var kv in All) { kv.Value.RK = 0; kv.Value.RD = 0; kv.Value.RDmg = 0f; }
            if (RoundManager.Instance != null && Board.Me != null) Board.Me.Prepare();
        }

        // a new entry takes the player's name right away, so someone who leaves before a round ends keeps it too
        private static P Get(int id)
        {
            P p;
            if (!All.TryGetValue(id, out p))
            {
                p = new P(); All[id] = p;
                ClientInstance ci;
                if (ClientInstance.playerInstances.TryGetValue(id, out ci) && ci != null) { p.Name = Untag(ci.PlayerName); p.Steam = ci.PlayerSteamID; }
            }
            return p;
        }

        // called each round end and at the end of the match: a player who left keeps the last name seen
        private static void Names()
        {
            foreach (var kv in All)
            {
                ClientInstance ci;
                string n = ClientInstance.playerInstances.TryGetValue(kv.Key, out ci) && ci != null ? Untag(ci.PlayerName) : "";
                if (n.Length > 0) kv.Value.Name = n;
                else if (kv.Value.Name.Length == 0) kv.Value.Name = "player " + (kv.Key + 1);
            }
        }

        // A name without the game's text tags (<#FFF>, <b>, <color=red>, <gradient=...>), the same rule as strafth.com's
        // leaderboards; also a tag cut off at the end of a name by Steam's length limit ("<#52A").
        private static readonly System.Text.RegularExpressions.Regex Tag = new System.Text.RegularExpressions.Regex(
            @"</?(?:#[0-9a-f]{3,8}|color(?:=[^<>]{1,20})?|b|i|u|s|size[^<>]{0,12}|alpha[^<>]{0,12}|mark[^<>]{0,20}|font[^<>]{0,30}|sup|sub|noparse|br|cspace[^<>]{0,12}|mspace[^<>]{0,12}|voffset[^<>]{0,12}|rotate[^<>]{0,12}|uppercase|lowercase|smallcaps|gradient[^<>]{0,40}|sprite[^<>]{0,40}|style[^<>]{0,20}|nobr|indent[^<>]{0,12}|pos[^<>]{0,12}|line-height[^<>]{0,12}|width[^<>]{0,12}|margin[^<>]{0,12})>",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase), CutTag = new System.Text.RegularExpressions.Regex(@"</?(?:#[0-9a-f]{0,8}|color[^<>]{0,20})$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        internal static string Untag(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            return CutTag.Replace(Tag.Replace(name, ""), "").Trim();
        }

        internal static int Team(int id)
        {
            int t;
            ScoreManager sm = ScoreManager.Instance;
            if (sm != null && sm.PlayerIdToTeamId.TryGetValue(id, out t)) return t;
            return id;
        }

        private static int Id(PlayerHealth h)
        {
            int key = h.GetInstanceID(), id;
            if (IdOf.TryGetValue(key, out id)) return id;
            id = -1;
            if (h.playerValues != null && h.playerValues.playerClient != null) id = h.playerValues.playerClient.PlayerId;
            if (id >= 0) IdOf[key] = id;
            return id;
        }

        private static int IdOfTransform(Transform t)
        {
            int key = t.GetInstanceID(), id;
            if (IdOfKiller.TryGetValue(key, out id)) return id;
            PlayerHealth h = t.GetComponent<PlayerHealth>() ?? t.GetComponentInChildren<PlayerHealth>() ?? t.GetComponentInParent<PlayerHealth>();
            id = h != null ? Id(h) : -1;
            if (id >= 0) IdOfKiller[key] = id;
            return id;
        }

        private static bool _said;
        private static void Quiet(Exception e) { if (_said) return; _said = true; if (MatchStatsPlugin.Log != null) MatchStatsPlugin.Log.LogWarning("Match stats: " + e.Message); }

        // ------------------------------------------------------------------ the boards

        internal static string Num(float f) { return Mathf.RoundToInt(f).ToString(CultureInfo.InvariantCulture); }

        // A spectator of Straftat Tournaments is not on the boards and not counted in takes. They are told by Steam ID, not
        // by player id: the ids go by when someone joined, so with a spectator in early a player can have id 4 or 5.
        private static bool Playing(int id)
        {
            if (id < 0) return false;
            ClientInstance ci; P p;
            if (ClientInstance.playerInstances.TryGetValue(id, out ci) && ci != null) return !Watching(ci.PlayerSteamID);
            return All.TryGetValue(id, out p) && !Watching(p.Steam);   // someone who left: as they were
        }

        // the spectators, as Straftat Tournaments keeps them in the lobby (Steam IDs, comma separated); read once a frame
        private static readonly HashSet<ulong> Spectators = new HashSet<ulong>();
        private static int _specFrame = -1;
        private static string _specRaw = "";
        private static bool Watching(ulong steam)
        {
            if (steam == 0) return false;
            if (_specFrame != Time.frameCount)
            {
                _specFrame = Time.frameCount;
                string raw = "";
                try
                {
                    ulong lobby = SteamLobby.Instance != null ? SteamLobby.Instance.CurrentLobbyID : 0;
                    if (lobby != 0) raw = Steamworks.SteamMatchmaking.GetLobbyData(new Steamworks.CSteamID(lobby), "dorsth_t_spec") ?? "";
                }
                catch (Exception e) { Quiet(e); }
                if (raw != _specRaw)
                {
                    _specRaw = raw; Spectators.Clear();
                    foreach (string part in raw.Split(',')) { ulong v; if (ulong.TryParse(part, out v)) Spectators.Add(v); }
                }
            }
            return Spectators.Contains(steam);
        }

        internal static List<KeyValuePair<int, P>> Sorted()
        {
            var l = new List<KeyValuePair<int, P>>();
            foreach (var kv in All) if (Playing(kv.Key)) l.Add(kv);
            // teams together; with no teams (1v1, free-for-all) only by kills, else everyone came out in the order they joined
            bool solo = Solo(l);
            l.Sort((a, b) => !solo && Team(a.Key) != Team(b.Key) ? Team(a.Key).CompareTo(Team(b.Key)) : b.Value.Kills != a.Value.Kills ? b.Value.Kills.CompareTo(a.Value.Kills) : b.Value.Dmg.CompareTo(a.Value.Dmg));
            return l;
        }

        // every player on a team of their own: 1v1 or free-for-all
        internal static bool Solo(List<KeyValuePair<int, P>> l)
        {
            var seen = new HashSet<int>();
            foreach (var kv in l) if (!seen.Add(Team(kv.Key))) return false;
            return true;
        }

        // The boards in the game's own look: the font of its round-end screen, text with a light shadow on one dark
        // see-through panel (one panel, not a strip per row: strips look like a second kill feed), the names in the feed's colors (your team as
        // the game colors you, the others as it colors enemies), the headings in its mint, the numbers white. Every cell is
        // its own text in a fixed column, names left and numbers centered under their heading, so the columns line up.
        // The round board sits in the top left corner, above the dark band with the game's "First to" line; it stays 3 seconds after the
        // round-end screen closes. Made when a board is shown (cells are reused); the canvas is only active while it is.
        internal sealed class Board : MonoBehaviour
        {
            internal static Board Me;
            private bool _full, _waitOnly; internal static bool _teamsSaid; private float _hideAt = -1f;
            private GameObject _canvas; private RectTransform _root, _back;
            private const float Pad = 14f, Edge = 24f;   // panel padding around the text; the round board's distance from the screen's left and top
            private TMP_FontAsset _font; private Material _mat;
            private readonly List<TextMeshProUGUI> _cells = new List<TextMeshProUGUI>();

            private static readonly string[] RoundHead = { "player", "kills", "deaths", "damage" };
            private const float Gap = 28f;   // the same gap between all columns
            private static readonly Color Mint = new Color32(0xB4, 0xF2, 0xB4, 0xFF), White = new Color32(0xF8, 0xF8, 0xF8, 0xFF);

            internal void Show(bool full)
            {
                _full = full; _waitOnly = false; _hideAt = -1f;
                if (_canvas == null) Make();
                if (_root == null) return;
                Flat(); _worldUntil = full ? Time.unscaledTime + 10f : -1f; _whyFlat = null;
                var lobby = LobbyController.Instance;
                int me = lobby != null && lobby.LocalPlayerController != null ? lobby.LocalPlayerController.PlayerId : -1;
                Color self = new Color32(0xAC, 0xBC, 0xFC, 0xFF), enemy = new Color32(0xE8, 0x80, 0x68, 0xFF), c;
                PauseManager pm = PauseManager.Instance;
                if (pm != null && ColorUtility.TryParseHtmlString("#" + (pm.selfNameLogColor ?? "").TrimStart('#'), out c)) self = c;
                if (pm != null && ColorUtility.TryParseHtmlString("#" + (pm.enemyNameLogColor ?? "").TrimStart('#'), out c)) enemy = c;
                var rows = Sorted();
                bool solo = Solo(rows), duel = solo && rows.Count == 2;
                // a column that can only be 0 in this kind of match is left out: trades and clutches need a teammate, a 2k a
                // second enemy, and in a 1v1 the first kill of a take is its only one. Without teams, surviving a take is winning it
                string[] head = !full ? RoundHead
                    : duel ? new[] { "player", "kills", "deaths", "damage", "takes won" }
                    : solo ? new[] { "player", "kills", "deaths", "damage", "first k-d", "2k", "takes won" }
                    : new[] { "player", "kills", "deaths", "damage", "first k-d", "trade", "2k", "clutch", "survived" };
                if (full && !_teamsSaid && MatchStatsPlugin.Log != null)
                {
                    _teamsSaid = true;
                    var sb = new StringBuilder("Match stats: teams");
                    foreach (var kv in rows) sb.Append(", ").Append(Drawable(kv.Value.Name)).Append(" ").Append(Team(kv.Key));
                    MatchStatsPlugin.Log.LogInfo(sb.ToString() + (solo ? " (no teams)" : ""));
                }
                float size = full ? 22f : 20f, rowH = full ? 32f : 22f;
                if (!full) rows.Sort((a, b) => !solo && Team(a.Key) != Team(b.Key) ? Team(a.Key).CompareTo(Team(b.Key)) : b.Value.RK != a.Value.RK ? b.Value.RK.CompareTo(a.Value.RK) : b.Value.RDmg.CompareTo(a.Value.RDmg));
                var lines = new List<string[]> { head }; var names = new List<Color> { Mint };
                foreach (var kv in rows)
                {
                    P p = kv.Value;
                    string kills = p.Kills.ToString(), deaths = p.Deaths.ToString(), dmg = Num(p.Dmg), won = p.Survived.ToString(), first = p.OpenK + "-" + p.OpenD;
                    lines.Add(!full ? new[] { Drawable(p.Name), p.RK.ToString(), p.RD.ToString(), Num(p.RDmg) }
                        : duel ? new[] { Drawable(p.Name), kills, deaths, dmg, won }
                        : solo ? new[] { Drawable(p.Name), kills, deaths, dmg, first, p.Multi.ToString(), won }
                        : new[] { Drawable(p.Name), kills, deaths, dmg, first, p.Trades.ToString(), p.Multi.ToString(), p.Clutch.ToString(), won });
                    names.Add(me >= 0 && Team(kv.Key) == Team(me) ? self : enemy);
                }
                // every column is as wide as its longest entry in the board's font, with the same gap before each number
                // column. Nothing comes after the last one, so the panel's padding is the same on both sides.
                int cols = head.Length, cell = 0;
                float[] w = new float[cols];
                _canvas.SetActive(true);   // a text sets up its font when it first becomes active: measured after this
                // every digit as wide as this font's 0, so a 1 takes the room of a 4 and right edges line up exactly
                float zero = Measure("0", size);
                _digit = zero > 0f ? "<mspace=" + (zero / size).ToString("0.###", CultureInfo.InvariantCulture) + "em>" : null;
                for (int i = 0; i < cols; i++)
                {
                    float widest = 0f; int chars = 0;
                    for (int r = 0; r < lines.Count; r++) { string[] l = lines[r]; if (i < l.Length && l[i] != null) { chars = Math.Max(chars, l[i].Length); widest = Math.Max(widest, i == 0 ? Ink(l[i], size) : Measure(Shown(r, i, l[i]), size)); } }
                    if (widest < chars * size * 0.3f) widest = chars * size * 0.6f;   // no font to measure with: the average letter width
                    // names: as wide as the longest one, up to a cap; a longer one shrinks, then ends in "…"
                    if (i == 0) widest = Mathf.Min(widest, full ? 260f : 220f);
                    w[i] = widest + (i > 0 ? Gap : 0f);
                }
                for (int r = 0; r < lines.Count; r++) Row(ref cell, r, lines[r], w, size, rowH, names[r], r == 0 ? Mint : White);
                for (int i = cell; i < _cells.Count; i++) _cells[i].gameObject.SetActive(false);
                float right = 0f; foreach (float f in w) right += f;
                float height = (rows.Count + 1) * (rowH + 4f) - 4f;
                _back.anchoredPosition = new Vector2(-Pad, Pad); _back.sizeDelta = new Vector2(right + 2f * Pad, height + 2f * Pad);
                _root.sizeDelta = new Vector2(right, height);
                _root.localScale = Vector3.one;
                if (full)
                {
                    _root.anchorMin = _root.anchorMax = _root.pivot = new Vector2(0.5f, 0.5f);
                    // never more than the lower part of the screen: someone's board filled theirs. On a screen that isn't
                    // 16:9, or with a lot of players, it gets smaller instead.
                    Rect screen = ((RectTransform)_canvas.transform).rect;
                    float fit = Mathf.Min(1f, screen.width * 0.8f / (right + 2f * Pad), screen.height * 0.36f / (height + 2f * Pad));
                    _root.localScale = new Vector3(fit, fit, 1f);
                    _to = new Vector2(0f, -screen.height * 0.5f + screen.height * 0.225f);   // its middle in the middle of the free floor, below the rematch signs
                    _flyAt = Time.unscaledTime + 0.5f;   // flies up into place once the victory screen is there
                    _root.anchoredPosition = _to + new Vector2(0f, -screen.height * 0.6f);
                }
                else { _root.anchorMin = _root.anchorMax = _root.pivot = new Vector2(0f, 1f); _root.anchoredPosition = new Vector2(Edge + Pad, -(Edge + Pad)); _flyAt = -1f; }   // the panel ends above the dark band of the round-end screen
                Counters(false);
                enabled = true;
            }

            private Vector2 _to; private float _flyAt = -1f;
            private const float Fly = 0.55f;

            // The victory board stands in the victory room as a second wall, tied to the rematch sign: past the left side of
            // the blue wall and turned to face into the room, about as big as the blue wall. Until that sign is there (it comes over the network) the board shows flat on the screen;
            // after 10 seconds without it, it stays flat and the log says why.
            private Canvas _cv; private CanvasScaler _sc; private Image _backImage; private bool _world; private float _worldUntil = -1f, _lookAt;
            private string _whyFlat;
            private const float Turn = 85f;      // degrees toward the middle of the room
            private const float Wide = 6.5f;      // the board is this many times as wide as the word REMATCH
            private const float Clear = 4.6f, Out = 0.25f;
            private void Flat()
            {
                _world = false;
                if (_cv != null) _cv.renderMode = RenderMode.ScreenSpaceOverlay;
                if (_sc != null) _sc.enabled = true;
                if (_backImage != null) _backImage.color = new Color(0f, 0f, 0f, 0.45f);
            }
            private bool InRoom()
            {
                VictoryMenu rematch = null;
                foreach (VictoryMenu m in FindObjectsOfType<VictoryMenu>())
                    if (Traverse.Create(m).Field("restartGame").GetValue<bool>()) { rematch = m; break; }
                if (rematch == null) { _whyFlat = "no rematch sign"; return false; }
                var sign = Traverse.Create(rematch).Field("textObject").GetValue<GameObject>();
                TMP_Text text = sign != null ? sign.GetComponentInChildren<TMP_Text>() : null;
                if (text == null) text = rematch.GetComponentInChildren<TMP_Text>();
                if (text == null || text.bounds.size.x <= 0f) { _whyFlat = "rematch sign has no text"; return false; }
                Transform at = text.transform; Bounds b = text.bounds;
                float wSign = b.size.x * Mathf.Abs(at.lossyScale.x), hSign = b.size.y * Mathf.Abs(at.lossyScale.y);
                Vector3 leftTop = at.TransformPoint(new Vector3(b.min.x, b.max.y, b.center.z));

                _cv.renderMode = RenderMode.WorldSpace; _sc.enabled = false;
                if (_backImage != null) _backImage.color = new Color(0.05f, 0.06f, 0.07f, 0.6f);   // enough to read against the sky, light enough to see it through
                var ct = (RectTransform)_canvas.transform;
                ct.sizeDelta = _back.sizeDelta;
                float sc = Wide * wSign / Mathf.Max(1f, _back.sizeDelta.x);
                float bw = _back.sizeDelta.x * sc, bh = _back.sizeDelta.y * sc;
                ct.localScale = new Vector3(sc, sc, sc);
                // its right edge left of REMATCH by Clear words (past the left side of the blue wall behind the signs) and Out
                // words toward you (clear of that wall), its bottom a sign's height above it, turned on its right edge
                Quaternion turned = at.rotation * Quaternion.Euler(0f, -Turn, 0f);
                Vector3 rightBottom = leftTop + at.up * hSign - at.right * (Clear * wSign) - at.forward * (Out * wSign);
                ct.rotation = turned;
                ct.position = rightBottom - (turned * Vector3.right) * (bw * 0.5f) + at.up * (bh * 0.5f);
                _root.localScale = Vector3.one; _to = Vector2.zero;
                _world = true; _flyAt = Time.unscaledTime;   // rises into place from just below
                if (MatchStatsPlugin.Log != null) MatchStatsPlugin.Log.LogInfo("Match stats: the victory board stands in the room.");
                return true;
            }

            private string _digit;
            // digits only: a "-" or "/" as wide as a digit made "4-0" read as "4 - 0"
            private string Shown(int r, int i, string v)
            {
                if (r == 0 || i == 0 || _digit == null) return v;
                int cut = v.IndexOfAny(Separators);
                if (cut < 0) return _digit + v + "</mspace>";
                return _digit + v.Substring(0, cut) + "</mspace>" + v[cut] + _digit + v.Substring(cut + 1) + "</mspace>";
            }
            private static readonly char[] Separators = { '-', '/' };

            private void Row(ref int cell, int r, string[] v, float[] w, float size, float rowH, Color name, Color num)
            {
                float y = -r * (rowH + 4f);
                float x = 0f;
                for (int i = 0; i < v.Length && i < w.Length; i++)
                {
                    TextMeshProUGUI t = cell < _cells.Count ? _cells[cell] : NewCell(); cell++;
                    string text = v[i] ?? "";
                    t.richText = r > 0 && i > 0; t.text = Shown(r, i, text); t.color = i == 0 ? name : num;
                    // a long name gets smaller first (down to 75%), then ends in "…"
                    t.enableAutoSizing = i == 0; t.fontSizeMax = size; t.fontSizeMin = size * 0.75f; t.fontSize = size;
                    t.overflowMode = i == 0 ? TextOverflowModes.Ellipsis : TextOverflowModes.Overflow;
                    // names left aligned, numbers right aligned so their last digits line up (4 under 18), each header on the
                    // same edge as its column; every cell on one baseline (centered on its own letters, "player" sat higher than "k"),
                    // the row moved down by half a capital so its letters stay in the middle of the row
                    t.alignment = i == 0 ? TextAlignmentOptions.BaselineLeft : TextAlignmentOptions.BaselineRight;
                    Place(t.rectTransform, x, y - size * 0.35f, i == 0 ? w[i] + Gap : w[i], rowH); t.gameObject.SetActive(true);
                    x += w[i];
                }
            }

            // a name without the letters the board's font (and its fallbacks) can't draw: they would show as boxes
            private readonly StringBuilder _sb = new StringBuilder();
            private string Drawable(string name)
            {
                if (_font == null || string.IsNullOrEmpty(name)) return name;
                _sb.Length = 0;
                foreach (char c in name) if (char.IsWhiteSpace(c) || _font.HasCharacter(c, true)) _sb.Append(c);
                return _sb.ToString().Trim();
            }

            // the width the text takes in the board's font, from one hidden cell kept for measuring (0 without a font)
            private TextMeshProUGUI _ruler;
            private float Measure(string text, float size)
            {
                if (_font == null || string.IsNullOrEmpty(text)) return 0f;
                if (_ruler == null) { _ruler = NewCell(); _cells.Remove(_ruler); _ruler.text = ""; _ruler.richText = true; }   // stays on, empty: draws nothing
                _ruler.fontSize = size;
                return _ruler.GetPreferredValues(text).x;
            }

            // the width of the letters as drawn, for the names only: the width above has room for the slant after the last
            // letter, which on a left-aligned name showed as a wider gap before "kills". Building the letters costs time, so
            // the right-aligned numbers (where that room falls in the gap anyway) are not measured this way.
            private float Ink(string text, float size)
            {
                if (Measure(text, size) <= 0f) return 0f;
                _ruler.text = text; _ruler.ForceMeshUpdate();
                float w = _ruler.textBounds.size.x;
                _ruler.text = "";
                return w;
            }

            /// <summary>The board made while a map loads, so the first round end does not pay for it.</summary>
            internal void Prepare() { if (_canvas == null) Make(); }

            private static void Place(RectTransform rt, float x, float y, float w, float h)
            {
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(w, h);
            }

            private TextMeshProUGUI NewCell()
            {
                var go = new GameObject("cell"); go.transform.SetParent(_root, false);
                var t = go.AddComponent<TextMeshProUGUI>();
                t.raycastTarget = false; t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Overflow; t.richText = false;
                if (_font != null) { t.font = _font; if (_mat != null) t.fontSharedMaterial = _mat; }
                _cells.Add(t); return t;
            }

            private void Make()
            {
                _canvas = new GameObject("MONOLITH.StatsBoard");
                DontDestroyOnLoad(_canvas); _canvas.hideFlags = HideFlags.HideAndDontSave;
                var cv = _cv = _canvas.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 400;
                var sc = _sc = _canvas.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920f, 1080f); sc.matchWidthOrHeight = 0.5f;
                var go = new GameObject("board"); go.transform.SetParent(_canvas.transform, false);
                _root = go.AddComponent<RectTransform>();
                // one dark see-through panel behind the whole board, like the game's own boxes (kill feed, Tab screen)
                var back = new GameObject("backdrop"); back.transform.SetParent(_root, false);
                var bi = _backImage = back.AddComponent<Image>(); bi.color = new Color(0f, 0f, 0f, 0.45f); bi.raycastTarget = false;
                _back = bi.rectTransform; _back.anchorMin = _back.anchorMax = _back.pivot = new Vector2(0f, 1f);
                // the font and material of the round-end screen's names, so it reads like the game
                try
                {
                    TMP_Text src = null;
                    if (RoundManager.Instance != null) src = Traverse.Create(RoundManager.Instance).Field("playerName").GetValue() as TMP_Text;
                    if (src == null) src = FindObjectOfType<TextMeshProUGUI>();
                    if (src != null && src.font != null)
                    {
                        _font = src.font;
                        // one copy of its material with a soft shadow under the letters (made once, kept): readable on a bright map
                        _mat = new Material(src.fontSharedMaterial) { name = "MONOLITH stats shadow" };
                        _mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
                        _mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0f, 0f, 0f, 0.45f));
                        _mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.25f); _mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.25f);
                        _mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.2f);
                    }
                }
                catch (Exception e) { Quiet(e); }
                _canvas.SetActive(false);
            }

            internal void Hide() { if (_canvas != null) _canvas.SetActive(false); Counters(true); if (!_waitOnly) enabled = false; }

            // the game's small FPS and ping texts sit in the same corner: off while a board is up, back as they were after
            // (one you hid yourself stays hidden)
            private readonly List<Behaviour> _counters = new List<Behaviour>();
            private void Counters(bool back)
            {
                try
                {
                    if (back) { foreach (Behaviour b in _counters) if (b != null) b.enabled = true; _counters.Clear(); return; }
                    PauseManager pm = PauseManager.Instance;
                    if (pm == null) return;
                    foreach (Behaviour b in new Behaviour[] { pm.minimalFpsText, pm.minimalPingText })
                        if (b != null && b.enabled && !_counters.Contains(b)) { b.enabled = false; _counters.Add(b); }
                }
                catch (Exception e) { Quiet(e); }
            }
            internal void Wait() { if (!enabled) { _waitOnly = true; enabled = true; } }

            private void Update()
            {
                if (Waiting.Count > 0) Flush();
                if (_waitOnly) { if (Waiting.Count == 0) { _waitOnly = false; enabled = false; } return; }
                // the rematch sign is looked for 4 times a second: each look goes through the whole scene
                if (_full && !_world && Time.unscaledTime < _worldUntil && _root != null)
                {
                    if (Time.unscaledTime >= _lookAt)
                    {
                        _lookAt = Time.unscaledTime + 0.25f;
                        try { if (InRoom()) _worldUntil = -1f; } catch (Exception e) { _worldUntil = -1f; Flat(); Quiet(e); }
                    }
                }
                else if (_full && !_world && _worldUntil > 0f)
                {
                    if (MatchStatsPlugin.Log != null) MatchStatsPlugin.Log.LogInfo("Match stats: the victory board stays on the screen: " + (_whyFlat ?? "?"));
                    _worldUntil = -1f;
                }
                if (_full && _flyAt >= 0f && _root != null)
                {
                    float t = Mathf.Clamp01((Time.unscaledTime - _flyAt) / Fly);
                    float e = 1f - Mathf.Pow(1f - t, 3f);   // fast, then settling
                    Vector2 from = _to + new Vector2(0f, -((RectTransform)_canvas.transform).rect.height * 0.6f);
                    _root.anchoredPosition = Vector2.LerpUnclamped(from, _to, e);
                    if (t >= 1f) _flyAt = -1f;
                }
                if (!_full)
                {
                    PauseManager pm = PauseManager.Instance;
                    if (pm != null && pm.onEndRoundScreen) _hideAt = -1f;
                    else if (_hideAt < 0f) _hideAt = Time.unscaledTime + 3f;      // 3 seconds more after the round-end screen
                    else if (Time.unscaledTime >= _hideAt) Hide();
                }
            }
        }
    }
}

// MONOLITH - profiles: a setup saved under a name, loaded again, or passed to someone else. Dorsth was here.
//
// A profile is every setting of every mod in the bundle that is not at its default, the game's own settings and every
// keybind (GameConfig), sensitivity included (the game's and TrueSens), EXCEPT:
//  * what belongs to one PC (resolution, window mode, V-Sync), the menu's own key, a mod's internal notes, the join message, score bans.
// Loading one puts every mod setting it does not name back to its default, so a loaded profile is the whole setup.
// Sensitivity is only set from a config that holds it: one saved before it was included leaves yours as it is.
// Sensitivity and keybinds (the controls) are only loaded when "Include controls" is on; undoing a load always brings yours back.
//
// To pass one on it becomes one line of text on the clipboard: MONOLITH:<name>:<code>. The code is letters and digits
// only, so a chat program cannot mangle it. Importing reads the clipboard, keeps what you had as "previous config",
// and loads the new one.
//
// Saved profiles are lines of the same kind in BepInEx/config/dorsth.straftat.monolith.profiles.txt.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace Monolith
{
    internal static class Profiles
    {
        internal sealed class Profile { public string Name; public readonly Dictionary<uint, string> Values = new Dictionary<uint, string>(); }

        internal static readonly List<Profile> All = new List<Profile>();
        private const string Tag = "MONOLITH:", Sens = "dorsth.straftat.truesens", Before = "previous config";
        private static string FilePath { get { return Path.Combine(Paths.ConfigPath, "dorsth.straftat.monolith.profiles.txt"); } }

        // Game: a setting a profile sets only when it holds a value for it (the two outline colors the game also has, the
        // Lobby page and TrueSens): Defaults, and a profile from before these were in it, leave yours as it is.
        private struct Item { public uint Id; public ConfigEntryBase Entry; public bool Game, Key, Control, Named; }

        // Camera settings whose default changed in 2.7.1: the recoil that kicks your aim was on, and the FOV did not
        // widen when you sprint (0) with the slide following it. A config names them ever since, whatever they are, so
        // one that does not is from before and gets what it meant then (AsBefore).
        // It was BetterRecoil until 2.9.5.
        private static readonly uint Recoil = IdOf("dorsth.straftat.cameratweaks", "Camera", "NoRecoilRecovery"), OldRecoil = IdOf("dorsth.straftat.cameratweaks", "Camera", "BetterRecoil"), SprintFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SprintFovIncrease"),
            SlideFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SlideFovIncrease"), SprintSlideFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SprintSlideFovIncrease");
        // Hiding bodies and blood and the match stats are off by default since 2.11.0. Before, each of these groups was one
        // switch, on by default and with its parts under it. A config names all the parts ever since.
        private static readonly uint HideBodies = IdOf("dorsth.straftat.nogore", "Bodies", "Hide Bodies"), NoBlood = IdOf("dorsth.straftat.nogore", "Blood", "No Blood"), MatchStats = IdOf("dorsth.straftat.matchstats", "Match Stats", "Enabled");
        private static readonly uint[] BodyParts = { IdOf("dorsth.straftat.nogore", "Bodies", "Hide Ragdolls"), IdOf("dorsth.straftat.nogore", "Bodies", "Hide Dropped Hats") },
            BloodParts = { IdOf("dorsth.straftat.nogore", "Blood", "No Hit Blood"), IdOf("dorsth.straftat.nogore", "Blood", "No Death Blood"), IdOf("dorsth.straftat.nogore", "Blood", "No Blood Stains") },
            StatParts = { IdOf("dorsth.straftat.matchstats", "Match Stats", "Round End Stats"), IdOf("dorsth.straftat.matchstats", "Match Stats", "Tab Stats"), IdOf("dorsth.straftat.matchstats", "Match Stats", "Match End Stats") };

        // So are these three
        private static readonly uint[] Steady = { IdOf("dorsth.straftat.cameratweaks", "Camera", "NoTilt"), IdOf("dorsth.straftat.cameratweaks", "Camera", "NoFallShake"), IdOf("dorsth.straftat.cameratweaks", "Camera", "NoJumpShake") };

        private static void PartsBefore(Profile p, uint group, uint[] parts)
        {
            string all; bool on = !p.Values.TryGetValue(group, out all) || all == "true";
            p.Values.Remove(group);
            if (Array.TrueForAll(parts, p.Values.ContainsKey)) return;
            foreach (uint part in parts) if (on || !p.Values.ContainsKey(part)) p.Values[part] = on ? "true" : "false";
        }

        private static readonly uint SameHeadPop = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Same Headshot Animation");
        // Hitmarkers that stay still were a switch of their own before 2.7.1. Since then that is Animation at 0.
        private static readonly uint StillHitmarkers = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Static Hitmarkers"), HitmarkerPop = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation"),
            HitmarkerEnds = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Shape"), HitmarkerWidth = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width");

        // The crosshair size was Scale until 2.9.5, where 1 was what Size 100 is now.
        private static readonly uint CrossScale = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Scale"), CrossSize = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Size");
        // The crosshair was "dot" by default until 2.11.0, and off with a switch of its own. A config names it ever since.
        private static readonly uint CrossPick = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair"), CrossOn = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Enabled");
        // what a config names even at its default
        private static readonly HashSet<uint> AlwaysNamed = new HashSet<uint>(new[] { Recoil, SprintFov, SlideFov, SprintSlideFov, CrossPick }.Concat(BodyParts).Concat(BloodParts).Concat(StatParts).Concat(Steady));
        // The head hit sound could be Same as Hit, and the melee kill sound Same as Kill, until 2.9.5. Since then that is
        // the hit or kill sound itself.
        private static readonly uint HitSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Hit Sound"), HeadHitSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound"),
            KillSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Kill Sound"), MeleeKillSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Melee Kill Sound");

        private static void AsBefore(Profile p)
        {
            PartsBefore(p, HideBodies, BodyParts); PartsBefore(p, NoBlood, BloodParts); PartsBefore(p, MatchStats, StatParts);
            foreach (uint id in Steady) if (!p.Values.ContainsKey(id)) p.Values[id] = "true";
            string cross;
            if (p.Values.TryGetValue(CrossOn, out cross)) { p.Values.Remove(CrossOn); if (cross == "false") p.Values[CrossPick] = EzCrosshair.Custom.Game; }
            if (!p.Values.ContainsKey(CrossPick)) p.Values[CrossPick] = EzCrosshair.EzCrosshairPlugin.Names[0];
            // sounds and crosshairs that have another name since 3.0.0
            string was, now;
            foreach (uint id in new[] { HitSound, HeadHitSound, KillSound, MeleeKillSound })
                if (p.Values.TryGetValue(id, out was) && CombatSounds.CombatSoundsPlugin.Renamed.TryGetValue(was, out now)) p.Values[id] = now;
            if (EzCrosshair.EzCrosshairPlugin.Renamed.TryGetValue(p.Values[CrossPick], out now)) p.Values[CrossPick] = now;
            string still, scale, head, hit, melee, kill; float f;
            if (p.Values.TryGetValue(HeadHitSound, out head) && head == "Same as Hit")
                p.Values[HeadHitSound] = p.Values.TryGetValue(HitSound, out hit) ? hit : "Default";
            if (p.Values.TryGetValue(MeleeKillSound, out melee) && melee == "Same as Kill")
                p.Values[MeleeKillSound] = p.Values.TryGetValue(KillSound, out kill) ? kill : "Default";
            if (p.Values.TryGetValue(CrossScale, out scale))
            {
                p.Values.Remove(CrossScale);
                if (float.TryParse(scale, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out f)) p.Values[CrossSize] = Mathf.Clamp(Mathf.RoundToInt(f * 100f), EzCrosshair.EzCrosshairPlugin.MinSize, EzCrosshair.EzCrosshairPlugin.MaxSize).ToString();
            }
            p.Values.Remove(SameHeadPop);   // Same Headshot Animation, gone in 2.11.0
            if (p.Values.TryGetValue(StillHitmarkers, out still)) { p.Values.Remove(StillHitmarkers); if (still == "true") p.Values[HitmarkerPop] = "0"; }
            string ends, wide;
            p.Values.TryGetValue(HitmarkerEnds, out ends);
            if (ends == "Rounded")
            {
                System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
                // a config names only what is not at its default, and Thickness is 1 there
                if (!p.Values.TryGetValue(HitmarkerWidth, out wide) || !float.TryParse(wide, System.Globalization.NumberStyles.Float, inv, out f)) f = 1f;
                p.Values[HitmarkerEnds] = "SolidDefault"; p.Values[HitmarkerWidth] = DorsthTweaks.DorsthTweaksPlugin.RoundedWidth(f).ToString(inv);
            }
            string recoil;
            if (p.Values.TryGetValue(OldRecoil, out recoil)) { p.Values.Remove(OldRecoil); p.Values[Recoil] = recoil; }
            if (!p.Values.ContainsKey(Recoil)) p.Values[Recoil] = "true";
            if (p.Values.ContainsKey(SlideFov)) return;
            // the slide widened by the same share of the game's own as the sprint: 12 and 15 to the sprint's 15
            string s; int n;
            if (!p.Values.TryGetValue(SprintFov, out s) || !int.TryParse(s, out n)) n = 0;
            p.Values[SprintFov] = n.ToString(); p.Values[SlideFov] = Mathf.RoundToInt(n * 0.8f).ToString(); p.Values[SprintSlideFov] = n.ToString();
        }

        // FNV-1a over mod, section and name: a setting keeps its number as long as it keeps its name
        internal static uint IdOf(string mod, string section, string key)
        {
            uint h = 2166136261;
            foreach (string part in new[] { mod, section, key })
            {
                foreach (char c in part) { h ^= c; h *= 16777619; }
                h ^= '|'; h *= 16777619;
            }
            return h;
        }

        private static List<Item> Items()
        {
            var list = new List<Item>(); var seen = new HashSet<uint>();
            foreach (string mod in new List<string>(MenuLayout.Mods) { BundlePlugin.Guid })
            {
                ConfigFile f = MenuLayout.File(mod); if (f == null) continue;
                foreach (ConfigDefinition d in f.Keys)
                {
                    ConfigEntryBase e = f[d];
                    if (e == null || d.Section == "Internal" || d.Section == "Configs" || (mod == BundlePlugin.Guid && d.Section == "Menu") || BundleMenu.Hidden.Contains(e) || e == BundleMenu.Key || MenuLayout.IsPersonal(mod, e)) continue;
                    uint id = IdOf(mod, d.Section, d.Key);
                    if (!seen.Add(id)) continue;
                    bool key = d.Section == "Keys" || e.SettingType == typeof(KeyCode) || e.SettingType == typeof(KeyboardShortcut);
                    list.Add(new Item { Id = id, Entry = e, Key = key, Control = mod == Sens, Game = mod == Sens || ReferenceEquals(e, Players.EnemyOutline) || ReferenceEquals(e, Players.TeamOutline) || MenuLayout.IsLobby(mod, e), Named = AlwaysNamed.Contains(id) });
                }
            }
            return list;
        }

        // mod settings this config sets away from their default (keybinds and the game's settings are not counted)
        private static int Differs(Profile p)
        {
            int n = 0;
            string v;
            foreach (Item it in Items()) if (!it.Key && !it.Game && p.Values.TryGetValue(it.Id, out v) && (!it.Named || v != DefaultText(it.Entry))) n++;
            return n;
        }

        private static string DefaultText(ConfigEntryBase e) { return TomlTypeConverter.ConvertToString(e.DefaultValue, e.SettingType); }

        internal static string Clean(string name)
        {
            var sb = new StringBuilder();
            foreach (char c in (name ?? "").Trim()) if (c >= ' ' && c != ':' && c != 127 && sb.Length < 24) sb.Append(c);
            return sb.ToString().Trim();
        }

        internal static Profile Find(string name)
        {
            return All.Find(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>The setup as it is now.</summary>
        internal static Profile Capture(string name)
        {
            var p = new Profile { Name = name };
            foreach (Item it in Items())
            {
                string v = it.Entry.GetSerializedValue();
                if (it.Game || it.Key || it.Named || v != DefaultText(it.Entry)) p.Values[it.Id] = v;
            }
            GameConfig.Capture(p.Values);
            return p;
        }

        /// <summary>Makes the setup what the profile says. Returns how many settings changed.</summary>
        internal static int Apply(Profile p) { return Apply(p, GameConfig.TakeKeys.Value); }

        internal static int Apply(Profile p, bool keys)
        {
            int changed = 0;
            var files = new List<ConfigFile>(); var saved = new List<bool>();
            List<Item> items = Items();
            // one write per settings file at the end, not one per setting
            foreach (Item it in items)
                if (!files.Contains(it.Entry.ConfigFile)) { files.Add(it.Entry.ConfigFile); saved.Add(it.Entry.ConfigFile.SaveOnConfigSet); it.Entry.ConfigFile.SaveOnConfigSet = false; }
            // many settings change at once: the sound mod does not play each newly picked sound
            CombatSounds.CombatSoundsPlugin.Quiet = true;
            try
            {
                foreach (Item it in items)
                {
                    string want;
                    if ((it.Key || it.Control) && !keys) continue;
                    // keys and the game's settings are only set from a config that holds them
                    if (!p.Values.TryGetValue(it.Id, out want)) { if (it.Game || it.Key) continue; want = DefaultText(it.Entry); }
                    if (it.Entry.GetSerializedValue() == want) continue;
                    try { it.Entry.SetSerializedValue(want); changed++; } catch (Exception e) { BundleMenu.Warn("loading a config value", e); }
                }
            }
            finally
            {
                CombatSounds.CombatSoundsPlugin.Quiet = false;
                for (int i = 0; i < files.Count; i++) { files[i].SaveOnConfigSet = saved[i]; try { files[i].Save(); } catch (Exception e) { BundleMenu.Warn("saving settings", e); } }
            }
            return changed + GameConfig.Apply(p.Values, keys);
        }

        // ---- as text

        internal static string Encode(Profile p)
        {
            using (var ms = new MemoryStream())
            using (var w = new BinaryWriter(ms, Encoding.UTF8))
            {
                w.Write((byte)1);
                w.Write(p.Name);
                w.Write((ushort)p.Values.Count);
                foreach (var kv in p.Values) { w.Write(kv.Key); w.Write(kv.Value); }
                w.Flush();
                return Tag + p.Name + ":" + Convert.ToBase64String(ms.ToArray());
            }
        }

        internal static Profile Decode(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            int at = text.IndexOf(Tag, StringComparison.Ordinal);
            if (at < 0) return null;
            text = text.Substring(at + Tag.Length);
            int colon = text.IndexOf(':');   // a name has no colon in it
            if (colon < 0) return null;
            // the code ends where the letters and digits of it end (whatever was pasted after it is not part of it)
            string code = Regex.Match(text.Substring(colon + 1), @"^[\p{L}\p{Nd}+/= \r\n\t]*").Value;
            try
            {
                using (var r = new BinaryReader(new MemoryStream(Convert.FromBase64String(code)), Encoding.UTF8))
                {
                    if (r.ReadByte() != 1) return null;
                    var p = new Profile { Name = Clean(r.ReadString()) };
                    if (p.Name.Length == 0) p.Name = "imported";
                    int n = r.ReadUInt16();
                    for (int i = 0; i < n; i++) { uint id = r.ReadUInt32(); p.Values[id] = r.ReadString(); }
                    AsBefore(p);
                    return p;
                }
            }
            catch { return null; }
        }

        // ---- kept on disk

        internal static void Read()
        {
            try
            {
                if (!File.Exists(FilePath)) return;
                foreach (string line in File.ReadAllLines(FilePath))
                {
                    Profile p = Decode(line);
                    if (p != null && Find(p.Name) == null) All.Add(p);
                }
            }
            catch (Exception e) { BundlePlugin.Log.LogWarning("Configs could not be read: " + e.Message); }
        }

        private static void Write()
        {
            try
            {
                File.WriteAllLines(FilePath, All.ConvertAll(Encode).ToArray());
            }
            catch (Exception e) { BundlePlugin.Log.LogWarning("Configs could not be saved: " + e.Message); }
        }

        private static void Put(Profile p)
        {
            Profile old = Find(p.Name);
            if (old != null) All[All.IndexOf(old)] = p; else All.Add(p);
        }

        // ---- what the menu's rows do; each returns the line the menu shows

        internal static string SaveAs(string name)
        {
            name = Clean(name);
            if (name.Length == 0) return Lang.T("No name given, nothing saved.");
            bool was = Find(name) != null;
            Put(Capture(name)); Write();
            return Lang.T(was ? "Overwrote " : "Saved ") + name + ".";
        }

        internal static string Load(Profile p)
        {
            // what you had is kept under one name, so the last load can always be taken back
            Put(Capture(Before)); Write(); _undone = false;
            int n = Apply(p);
            return Lang.T("Loaded ") + p.Name + (Lang.Ru ? ". " : ": ") + Lang.Count(n, " setting changed", " settings changed", "Settings changed: ") + "." + Lang.T(" Undo load brings back what you had.");
        }

        // back to what you had before the last load, keybinds included; doing it again takes it back once more
        private static bool _undone;   // the last Undo load is not yet taken back: the row offers Redo load
        internal static string Undo()
        {
            Profile was = Find(Before);
            if (was == null) return Lang.T("Nothing to undo.");
            Put(Capture(Before)); Write();
            Apply(was, true);
            _undone = !_undone;
            return Lang.T(_undone ? "Goes back to what you had before the last load." : "The load is back.");
        }

        // ---- the setups that come with it

        private static readonly string[] PresetNames = { "balu", "Dorsth", "vayknn", "SillyCitter69", "skipper", "moil" };

        // What each of them plays with, in the order of PresetNames. null: not named, so a mod's setting goes to its default
        // and the game's own stays as it is. Sensitivity, keybinds, the hold or toggle switches, the game's volumes and music are not in it.
        private static readonly string[,] Presets =
        {
            { "dorsth.straftat.cameratweaks", "Camera", "NoRecoilRecovery", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintFovIncrease", "0", "0", "0", "10", "0", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "SlideFovIncrease", "0", "0", "0", "8", "0", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintSlideFovIncrease", "0", "0", "0", "10", "0", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoTilt", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoFallShake", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoJumpShake", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoVaultShake", "true", null, "true", "true", "true", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "One Camera", "false", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "90", "80", "103", "80", "103", "100" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-2.489", "-1.250001", "-1.15", "-0.73", "-1.92", "-0.6" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "5", "1.6", "0.4478317", "0.857951", "1.340197", "0.5" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Sway Scale", "0", "0", "0", "0", null, "0.1" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Bob Scale", "0", "0.35", "0", "0", null, "0.1" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel X Offset", null, null, "0.3222221", null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Invisible Arms", "true", null, "true", null, null, null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hide Near Miss Vignette", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation", "0", "0", null, "0", "0.28", "0" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Length", "0.64", null, "0.7", null, "0.25", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width", "1.04", null, "0.5", null, "0.6", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Gap", "1.28", null, "0.7", null, "0.9", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hide Hitmarkers", null, null, null, "true", null, "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Shape", "SolidDefault", null, null, null, "SolidDefault", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Opacity", "0.58", null, null, null, "0.87", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Bodyshot Color", null, null, null, null, "DDDDDDFF", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Headshot Color", "FF000FFF", null, null, null, "DD0000FF", null },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Minimal HUD Color", null, null, null, null, "E8E8E8FF", null },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Bullet Casings", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Viewmodel Climb", "true", "true", "true", "true", null, "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Reduce VFX+", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "No Post-Processing", null, "true", "true", null, "true", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Lower Textures", "3", null, null, "3", null, "1" },
            { "dorsth.straftat.dorsthtweaks", "World", "Anisotropic Filtering", null, null, null, null, "false", null },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "DC14FFFF", "FFFF00FF", "FF0000FF", "FFFFFFFF", "FFFF00FF", "00FF00FF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "3264FFFF", "000000FF", "94C8FFFF", "000000FF", "0000A0FF", "000000FF" },
            { "dorsth.straftat.monolith", "Players", "Enemy Hat", "No Hat", null, "No Hat", "No Hat", "No Hat", "No Hat" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outfit", "NeonSuits", null, null, null, null, null },
            { GameConfig.Mod, GameConfig.Settings, "fovValue", "110", "100", "103", "103", "103", "100" },
            { GameConfig.Mod, GameConfig.Settings, "qualitySetting", "0", "0", "0", "0", "0", "0" },
            { GameConfig.Mod, GameConfig.Settings, "reduceVFX", "1", "1", "1", "1", "1", "1" },
            { GameConfig.Mod, GameConfig.Settings, "motionBlur", "0", "0", "0", "0", "0", "0" },
            { GameConfig.Mod, GameConfig.Settings, "minimalistUi", "1", "1", "1", "1", "1", "1" },
            { GameConfig.Mod, GameConfig.Settings, "enableFixedCrosshair", "0", "1", "1", "1", "1", "1" },
            { GameConfig.Mod, GameConfig.Settings, "disableCrosshair", "1", "0", "1", "0", "0", "0" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairFilteringDisabled", "1", "1", "1", "1", "1", "1" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1.599905", "1.19838715", "1", "1.80187559", "1", "1.59358156" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0.1996518", "0", "0", "0.204921", "0.08346466", "0.204921" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "1", "0", "0", "1", "1", "1" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairSize", null, "0.6", "0.6", "0.5", "0.38", "0.5" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairTintColor", null, "FF0000FF", "FF0000FF", "FFFFFFFF", "FFFFFFFF", "FFFFFFFF" },
            { GameConfig.Mod, GameConfig.Settings, "OutlineWidthMultiplier", null, null, "1", "1", "1", "1" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair", "plus", "plus", "dot", "dark diamond", "cross", "freak" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Color", "00FF00FF", "FF00FFFF", "FF0000FF", null, "00FFFFFF", "FFFF00FF" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Show While Scoped", null, "true", "true", "true", null, "true" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Hit Color", null, null, null, "true", null, "true" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Hit Color Value", null, null, null, null, null, "FF0000FF" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Size", "60", null, null, null, null, "60" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Weapon", null, "Katana", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Invisible Arms", null, "true", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel FOV", null, "90", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel Y Offset", null, "-1", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel Z Offset", null, "5", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Weapon", null, "Flamberge", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Invisible Arms", null, "true", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel FOV", null, "90", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel Y Offset", null, "-1", null, null, null, null },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel Z Offset", null, "5", null, null, null, null },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide My Trails", "true", "true", null, "true", null, "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide Other Players Trails", "true", null, "true", "true", null, "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Trail Opacity", "0.44", null, "0.2", null, "0.47", null },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Hide Key Prompt", null, "true", "true", null, null, null },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Scale", null, "0.8", "0.8", null, null, null },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Color", "FF000FFF", null, "E7EEFEFF", null, null, null },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Weapon Highlight Color", "FF000FFF", null, "90B1F9FF", "000000FF", null, "000000FF" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Reduce UI Animations", "true", "true", "true", "true", null, "true" },
            { "dorsth.straftat.combatsounds", "Sounds", "Hit Sound", null, "keyboard hit", null, null, null, null },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound", null, "keyboard hs", "dink", null, null, null },
            { "dorsth.straftat.combatsounds", "Sounds", "Melee Kill Sound", null, "Default", null, null, "bf6 kill", null },
            { "dorsth.straftat.combatsounds", "Sounds", "Hit Sound Volume", "4", null, "81", null, null, null },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound Volume", "5", null, "80", null, null, null },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound Volume", "7", null, "85", null, "18", null },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound", "qc kill", null, null, null, "bf6 kill", null },
            { "dorsth.straftat.combatsounds", "Guns", "Gun Sound Volume", "50", "25", null, null, null, null },
            { "KillfeedIcons", "General", "Enabled", "true", null, null, null, "true", null },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "200", "390", "500", "500", "166", "320" },
            { "dorsth.straftat.monolith", "Frame Cap", "Enabled", "true", "true", "true", "true", null, "true" },
            { "dorsth.straftat.dorsthtweaks", "Mute", "Voice Chat", "true", null, null, null, null, null },
            { "dorsth.straftat.nogore", "Bodies", "Hide Ragdolls", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.nogore", "Bodies", "Hide Dropped Hats", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.nogore", "Blood", "No Hit Blood", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.nogore", "Blood", "No Death Blood", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.nogore", "Blood", "No Blood Stains", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.matchstats", "Match Stats", "Round End Stats", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.matchstats", "Match Stats", "Tab Stats", "true", "true", "true", "true", "true", "true" },
            { "dorsth.straftat.matchstats", "Match Stats", "Match End Stats", "true", "true", "true", "true", "true", "true" }
        };

        // Defaults is no preset: it names nothing
        private static Profile Made(string name)
        {
            var p = new Profile { Name = name };
            int col = Array.IndexOf(PresetNames, name) + 3;
            for (int i = 0; col > 2 && i < Presets.GetLength(0); i++)
                if (Presets[i, col] != null) p.Values[IdOf(Presets[i, 0], Presets[i, 1], Presets[i, 2])] = Presets[i, col];
            return p;
        }

        /// <summary>Your setup as it is now, under your Steam name, as text on the clipboard.</summary>
        internal static string ExportNow()
        {
            string name = "";
            try { name = Clean(Steamworks.SteamFriends.GetPersonaName() ?? ""); } catch (Exception e) { BundleMenu.Warn("reading your Steam name", e); }
            return Export(Capture(name.Length > 0 ? name : "shared"));
        }

        internal static string Export(Profile p)
        {
            try { GUIUtility.systemCopyBuffer = Encode(p); return Lang.T("Copied. Paste it to a friend. They copy the line and use Import from clipboard."); }
            catch (Exception e) { return Lang.T("Could not reach the clipboard: ") + e.Message; }
        }

        internal static string Delete(Profile p)
        {
            All.Remove(p); Write();
            return Lang.T("Deleted ") + p.Name + ".";
        }

        internal static string Import()
        {
            string text;
            try { text = GUIUtility.systemCopyBuffer; } catch (Exception e) { return Lang.T("Could not reach the clipboard: ") + e.Message; }
            Profile p = Decode(text);
            if (p == null) return Lang.T("No config on the clipboard. Copy the whole line, from MONOLITH: to the end.");
            if (string.Equals(p.Name, Before, StringComparison.OrdinalIgnoreCase)) p.Name = "imported";
            string name = p.Name;
            for (int i = 2; Find(p.Name) != null && i < 100; i++) p.Name = Clean(name.Length > 21 ? name.Substring(0, 21) : name) + " " + i;
            Put(p);
            return Load(p);
        }

        // ---- the page

        private static MenuPage _page;

        /// <summary>The page built again (the language changed: a few of its lines hold a number).</summary>
        internal static void Refill() { if (_page != null) Fill(); }

        internal static MenuPage Page()
        {
            Read();
            _page = new MenuPage(null, "Configs", "Save, load and share your settings.");
            Fill();
            return _page;
        }

        // a row's action, then the page built again: the action may have added or taken away a config
        private static Func<string, string> ThenFill(Func<string, string> act) { return s => { string r = act(s); Fill(); return r; }; }

        private static void Fill()
        {
            MenuPage pg = _page;
            pg.Rows.Clear(); pg.Cur = null;
            pg.Head("Current");
            if (Find(Before) != null) pg.Rows.Add(_undone
                ? new MenuRow { Kind = RowKind.Action, Label = "Redo load", Info = "Goes back to the config you loaded last.", Take = ThenFill(s => Undo()) }
                : new MenuRow { Kind = RowKind.Action, Label = "Undo load", Info = "Goes back to what you had before the last load.", Take = ThenFill(s => Undo()) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Save as new", Ask = "name", Info = "Saves your current config.", Take = ThenFill(SaveAs) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Export to clipboard", Info = "Copies your config as text, to share.", Take = s => ExportNow() });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Import from clipboard", Info = "Loads the config text you copied.", Take = ThenFill(s => Import()) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Entry, Label = "Include controls", Entry = GameConfig.TakeKeys, Tip = "Also loads sensitivity and keybinds from configs." });
            bool saved = false;
            foreach (Profile each in All)
            {
                Profile p = each;
                if (string.Equals(p.Name, Before, StringComparison.OrdinalIgnoreCase)) continue;   // the Undo row stands for it
                if (!saved) { pg.Head("Saved"); saved = true; }
                var sub = new MenuPage(pg, p.Name, Lang.Count(Differs(p), " setting differs from the defaults.", " settings differ from the defaults.", "Differences from the defaults: ") + (Lang.Ru ? "." : ""));
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Load", Info = "", Take = ThenFill(s => Load(p)) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Export to clipboard", Info = "Copies this config as text, to share.", Take = s => Export(p) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Overwrite", Confirm = true, Info = "Replaces it with your current config.", Take = ThenFill(s => SaveAs(p.Name)) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Delete", Confirm = true, Info = "", Take = ThenFill(s => Delete(p)) });
                pg.Go(sub);
            }
            pg.Head("Presets");
            foreach (string n in PresetNames)
                pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = n, Confirm = true, Info = string.Format("Loads the config {0} plays with.", n), Take = ThenFill(s => Load(Made(n))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Defaults", Confirm = true, Info = "Resets all mod settings, except keybinds and outline colors.", Take = ThenFill(s => Load(Made("Defaults"))) });
        }
    }
}

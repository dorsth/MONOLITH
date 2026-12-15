// MONOLITH - profiles: a setup saved under a name, loaded again, or passed to someone else. Dorsth was here.
//
// A profile is every setting of every mod in the bundle that is not at its default, the game's own settings and every
// keybind (GameConfig), sensitivity included (the game's and TrueSens), EXCEPT:
//  * what belongs to one PC (resolution, window mode, V-Sync), the menu's own key, a mod's internal notes, the join message.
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
using System.Text;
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
        private static bool _read;
        private static string FilePath { get { return Path.Combine(Paths.ConfigPath, "dorsth.straftat.monolith.profiles.txt"); } }

        // Game: a setting a profile sets only when it holds a value for it (the two outline colors the game also has, and
        // TrueSens): Defaults, and a profile from before these were in it, leave yours as it is.
        private struct Item { public uint Id; public ConfigEntryBase Entry; public bool Game, Key, Control, Named; }

        // Camera settings whose default changed in 2.7.1: the recoil that kicks your aim was on, and the FOV did not
        // widen when you sprint (0) with the slide following it. A config names them ever since, whatever they are, so
        // one that does not is from before and gets what it meant then (AsBefore).
        // It was BetterRecoil until 2.9.5.
        private static readonly uint Recoil = IdOf("dorsth.straftat.cameratweaks", "Camera", "NoRecoilRecovery"), OldRecoil = IdOf("dorsth.straftat.cameratweaks", "Camera", "BetterRecoil"), SprintFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SprintFovIncrease"),
            SlideFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SlideFovIncrease"), SprintSlideFov = IdOf("dorsth.straftat.cameratweaks", "Camera", "SprintSlideFovIncrease");
        private static readonly uint[] AlwaysNamed = { Recoil, SprintFov, SlideFov, SprintSlideFov };
        // Hitmarkers that stay still were a switch of their own before 2.7.1. Since then that is Animation at 0.
        private static readonly uint SameHeadPop = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Same Headshot Animation");
        private static readonly uint StillHitmarkers = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Static Hitmarkers"), HitmarkerPop = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation"),
            HitmarkerEnds = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Shape"), HitmarkerWidth = IdOf("dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width");

        // The crosshair size was Scale until 2.9.5, where 1 was what Size 100 is now.
        private static readonly uint CrossScale = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Scale"), CrossSize = IdOf("dorsth.straftat.ezcrosshair", "Crosshair", "Size");
        // The head hit sound could be Same as Hit, and the melee kill sound Same as Kill, until 2.9.5. Since then that is
        // the hit or kill sound itself.
        private static readonly uint HitSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Hit Sound"), HeadHitSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound"),
            KillSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Kill Sound"), MeleeKillSound = IdOf("dorsth.straftat.combatsounds", "Sounds", "Melee Kill Sound");

        private static void AsBefore(Profile p)
        {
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
            if (ends == "SpikedInward") p.Values[HitmarkerEnds] = "Spiked";
            if (ends == "Needle") p.Values[HitmarkerEnds] = "Default";
            if (ends == "Rounded" || ends == "Solid")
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
        internal static uint IdOf(string mod, string section, string key) { return Id(mod, new ConfigDefinition(section, key)); }

        private static uint Id(string mod, ConfigDefinition d)
        {
            uint h = 2166136261;
            foreach (string part in new[] { mod, d.Section, d.Key })
            {
                foreach (char c in part) { h ^= c; h *= 16777619; }
                h ^= '|'; h *= 16777619;
            }
            return h;
        }

        private static List<Item> Items()
        {
            var list = new List<Item>(); var seen = new HashSet<uint>();
            var files = new List<KeyValuePair<string, ConfigFile>>();
            foreach (string mod in MenuLayout.Mods) files.Add(new KeyValuePair<string, ConfigFile>(mod, MenuLayout.File(mod)));
            files.Add(new KeyValuePair<string, ConfigFile>(BundlePlugin.Guid, MenuLayout.File(BundlePlugin.Guid)));
            foreach (var kv in files)
            {
                ConfigFile f = kv.Value; if (f == null) continue;
                foreach (ConfigDefinition d in f.Keys)
                {
                    ConfigEntryBase e = f[d];
                    if (e == null || d.Section == "Internal" || d.Section == "Configs" || (kv.Key == BundlePlugin.Guid && d.Section == "Menu") || BundleMenu.Hidden.Contains(e) || e == BundleMenu.Key) continue;
                    if (d.Key == "Join Message") continue;
                    string desc = e.Description != null ? e.Description.Description : null;
                    if (desc != null && desc.IndexOf("Not used since", StringComparison.Ordinal) >= 0) continue;
                    uint id = Id(kv.Key, d);
                    if (!seen.Add(id)) continue;
                    bool key = d.Section == "Keys" || e.SettingType == typeof(KeyCode) || e.SettingType == typeof(KeyboardShortcut);
                    list.Add(new Item { Id = id, Entry = e, Key = key, Control = kv.Key == Sens, Game = kv.Key == Sens || ReferenceEquals(e, Players.EnemyOutline) || ReferenceEquals(e, Players.TeamOutline), Named = Array.IndexOf(AlwaysNamed, id) >= 0 });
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
            foreach (Profile p in All) if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) return p;
            return null;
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
            var code = new StringBuilder();
            for (int i = colon + 1; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsLetterOrDigit(c) || c == '+' || c == '/' || c == '=') code.Append(c);
                else if (c == ' ' || c == '\r' || c == '\n' || c == '\t') continue;
                else break;
            }
            try
            {
                using (var r = new BinaryReader(new MemoryStream(Convert.FromBase64String(code.ToString())), Encoding.UTF8))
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
            if (_read) return;
            _read = true;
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
                var lines = new List<string>();
                foreach (Profile p in All) lines.Add(Encode(p));
                File.WriteAllLines(FilePath, lines.ToArray());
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
            return Loaded(p.Name, n) + Lang.T(WhatYouHad);
        }

        // back to what you had before the last load, keybinds included; doing it again takes it back once more
        private static bool _undone;   // the last Undo load is not yet taken back: the row offers Redo load
        internal static string Undo()
        {
            Profile was = Find(Before);
            if (was == null) return Lang.T("Nothing to undo.");
            Put(Capture(Before)); Write();
            Profile now = Find(Before);
            All[All.IndexOf(now)] = was; Apply(was, true);
            All[All.IndexOf(was)] = now; Write();
            _undone = !_undone;
            return Lang.T(_undone ? "Back to what you had before the last load." : "The load is back.");
        }

        // ---- the setups that come with it

        // what all five below share; a row of their own goes over it
        private static readonly string[,] Common =
        {
            { "dorsth.straftat.cameratweaks", "Camera", "NoRecoilRecovery", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintFovIncrease", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "SlideFovIncrease", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintSlideFovIncrease", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "One Camera", "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hide Near Miss Vignette", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Bullet Casings", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Reduce VFX+", "true" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outlines In My Lobbies", "true" },
            { GameConfig.Mod, GameConfig.Settings, "fovValue", "103" },
            { GameConfig.Mod, GameConfig.Settings, "qualitySetting", "0" },
            { GameConfig.Mod, GameConfig.Settings, "reduceVFX", "1" },
            { GameConfig.Mod, GameConfig.Settings, "motionBlur", "0" },
            { GameConfig.Mod, GameConfig.Settings, "minimalistUi", "1" },
            { GameConfig.Mod, GameConfig.Settings, "enableFixedCrosshair", "1" },
            { GameConfig.Mod, GameConfig.Settings, "disableCrosshair", "0" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairFilteringDisabled", "1" }
        };

        // Dorsth's own: what differs from the defaults, and the game's own settings.
        private static readonly string[,] Dorsth =
        {
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair", "plus" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Color", "FF00FFFF" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Show While Scoped", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "80" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-1.250001" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "1.6" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Sway Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Bob Scale", "0.35" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Weapon", "Katana" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Invisible Arms", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel FOV", "90" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel Y Offset", "-1" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 1", "Viewmodel Z Offset", "5" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Weapon", "Flamberge" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Invisible Arms", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel FOV", "90" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel Y Offset", "-1" },
            { "dorsth.straftat.viewmodeltweaks", "Weapon 2", "Viewmodel Z Offset", "5" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide My Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation", "0" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Hide Key Prompt", "true" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Scale", "0.8" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Hide Default Playlists", "true" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Reduce UI Animations", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Viewmodel Climb", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "No Post-Processing", "true" },
            { "dorsth.straftat.nogore", "Bodies", "Hide Ragdolls", "true" },
            { "dorsth.straftat.nogore", "Bodies", "Hide Dropped Hats", "true" },
            { "dorsth.straftat.nogore", "Blood", "No Hit Blood", "true" },
            { "dorsth.straftat.nogore", "Blood", "No Blood Stains", "true" },
            { "dorsth.straftat.combatsounds", "Sounds", "Hit Sound", "keyboard hit" },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound", "keyboard hs" },
            { "dorsth.straftat.combatsounds", "Sounds", "Melee Kill Sound", "Default" },
            { "dorsth.straftat.combatsounds", "Guns", "Gun Sound Volume", "25" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "FFFF00FF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "000000FF" },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "390" },
            // the game's own settings. Not the controls (sensitivity, keybinds, the hold or toggle switches) and not its volumes or music: those stay yours
            { GameConfig.Mod, GameConfig.Settings, "fovValue", "100" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1.19838715" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "0" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairSize", "0.6" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairTintColor", "FF0000FF" }
        };

        // vayknn's, the same way
        private static readonly string[,] Vayknn =
        {
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Color", "FF0000FF" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Show While Scoped", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "103" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel X Offset", "0.3222221" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-1.15" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "0.4478317" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Sway Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Bob Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Invisible Arms", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoVaultShake", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide Other Players Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Trail Opacity", "0.2" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Length", "0.7" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width", "0.5" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Gap", "0.7" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Hide Key Prompt", "true" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Color", "E7EEFEFF" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Scale", "0.8" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Weapon Highlight Color", "90B1F9FF" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Reduce UI Animations", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Viewmodel Climb", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "No Post-Processing", "true" },
            { "dorsth.straftat.combatsounds", "Sounds", "Hit Sound Volume", "81" },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound", "dink" },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound Volume", "80" },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound Volume", "85" },
            { "dorsth.straftat.monolith", "Players", "Enemy Hat", "No Hat" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "FF0000FF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "94C8FFFF" },
            { "dorsth.straftat.monolith", "Players", "Friendly Fire In My Lobbies", "false" },
            { "dorsth.straftat.monolith", "Frame Cap", "Enabled", "true" },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "500" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "0" },
            { GameConfig.Mod, GameConfig.Settings, "disableCrosshair", "1" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairSize", "0.6" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairTintColor", "FF0000FF" },
            { GameConfig.Mod, GameConfig.Settings, "OutlineWidthMultiplier", "1" }
        };

        // SillyCitter69's, the same way
        private static readonly string[,] SillyCitter69 =
        {
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair", "dark diamond" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Hit Color", "true" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Show While Scoped", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "80" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-0.73" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "0.857951" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Sway Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Bob Scale", "0" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoVaultShake", "true" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintFovIncrease", "10" },
            { "dorsth.straftat.cameratweaks", "Camera", "SlideFovIncrease", "8" },
            { "dorsth.straftat.cameratweaks", "Camera", "SprintSlideFovIncrease", "10" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide My Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide Other Players Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hide Hitmarkers", "true" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation", "0" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Weapon Highlight Color", "000000FF" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Hide Default Playlists", "true" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Reduce UI Animations", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Viewmodel Climb", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Lower Textures", "3" },
            { "dorsth.straftat.monolith", "Players", "Enemy Hat", "No Hat" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "FFFFFFFF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "000000FF" },
            { "dorsth.straftat.monolith", "Players", "Friendly Fire In My Lobbies", "false" },
            { "dorsth.straftat.monolith", "Frame Cap", "Enabled", "true" },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "500" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1.80187559" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0.204921" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "1" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairSize", "0.5" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairTintColor", "FFFFFFFF" },
            { GameConfig.Mod, GameConfig.Settings, "OutlineWidthMultiplier", "1" }
        };

        // skipper's, the same way
        private static readonly string[,] Skipper =
        {
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair", "cross" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Color", "00FFFFFF" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "103" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-1.92" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "1.340197" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoVaultShake", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Trail Color", "FFFFFF77" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Shape", "SolidDefault" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Length", "0.25" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width", "0.6" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Gap", "0.9" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation", "0.28" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Bodyshot Color", "DDDDDDDD" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Headshot Color", "DD0000DD" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Minimal HUD Color", "E8E8E8FF" },
            { "dorsth.straftat.dorsthtweaks", "World", "No Post-Processing", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Anisotropic Filtering", "false" },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound", "bf6 kill" },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound Volume", "18" },
            { "dorsth.straftat.combatsounds", "Sounds", "Melee Kill Sound", "bf6 kill" },
            { "dorsth.straftat.monolith", "Players", "Enemy Hat", "No Hat" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "FFFF00FF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "0000A0FF" },
            { "dorsth.straftat.monolith", "Players", "Friendly Fire In My Lobbies", "false" },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "166" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0.08346466" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "1" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairSize", "0.38" },
            { GameConfig.Mod, GameConfig.Settings, "CrosshairTintColor", "FFFFFFFF" },
            { GameConfig.Mod, GameConfig.Settings, "OutlineWidthMultiplier", "1" }
        };

        // balu's, the same way
        private static readonly string[,] Balu =
        {
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Crosshair", "plus" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Color", "00FF00FF" },
            { "dorsth.straftat.ezcrosshair", "Crosshair", "Size", "60" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel FOV", "90" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Y Offset", "-2.489" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Z Offset", "5" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Sway Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Viewmodel Bob Scale", "0" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "Invisible Arms", "true" },
            { "dorsth.straftat.viewmodeltweaks", "Viewmodel", "One Camera", "false" },
            { "dorsth.straftat.cameratweaks", "Camera", "NoVaultShake", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide My Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Hide Other Players Trails", "true" },
            { "dorsth.straftat.dorsthtweaks", "Bullet Trails", "Trail Color", "FFFFFF70" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Shape", "SolidDefault" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Length", "0.64" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Width", "1.04" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Gap", "1.28" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Animation", "0" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Bodyshot Color", "FFFFFF95" },
            { "dorsth.straftat.dorsthtweaks", "HUD", "Hitmarker Headshot Color", "FF000F95" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Prompt Color", "FF000FFF" },
            { "dorsth.straftat.dorsthtweaks", "Interaction", "Weapon Highlight Color", "FF000FFF" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Hide Default Playlists", "true" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Reduce UI Animations", "true" },
            { "dorsth.straftat.dorsthtweaks", "Menus", "Auto GG", "true" },
            { "dorsth.straftat.dorsthtweaks", "Mute", "Voice Chat", "true" },
            { "dorsth.straftat.dorsthtweaks", "Viewmodel", "No Viewmodel Climb", "true" },
            { "dorsth.straftat.dorsthtweaks", "World", "Lower Textures", "3" },
            { "dorsth.straftat.combatsounds", "Sounds", "Hit Sound Volume", "4" },
            { "dorsth.straftat.combatsounds", "Sounds", "Head Hit Sound Volume", "5" },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound", "qc kill" },
            { "dorsth.straftat.combatsounds", "Sounds", "Kill Sound Volume", "7" },
            { "dorsth.straftat.combatsounds", "Guns", "Gun Sound Volume", "50" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outfit", "NeonSuits" },
            { "dorsth.straftat.monolith", "Players", "Enemy Hat", "No Hat" },
            { "dorsth.straftat.monolith", "Players", "Enemy Outline Color", "DC14FFFF" },
            { "dorsth.straftat.monolith", "Players", "Team Outline Color", "3264FFFF" },
            { "dorsth.straftat.monolith", "Frame Cap", "Enabled", "true" },
            { "dorsth.straftat.monolith", "Frame Cap", "FPS", "200" },
            { GameConfig.Mod, GameConfig.Settings, "fovValue", "110" },
            { GameConfig.Mod, GameConfig.Settings, "brightness", "1.599905" },
            { GameConfig.Mod, GameConfig.Settings, "damageIntensity", "0.1996518" },
            { GameConfig.Mod, GameConfig.Settings, "showSpeedometer", "1" },
            { GameConfig.Mod, GameConfig.Settings, "enableFixedCrosshair", "0" },
            { GameConfig.Mod, GameConfig.Settings, "disableCrosshair", "1" }
        };

        private static Profile Made(string name, params string[][,] tables)
        {
            var p = new Profile { Name = name };
            foreach (string[,] rows in tables)
                for (int i = 0; i < rows.GetLength(0); i++) p.Values[Id(rows[i, 0], new ConfigDefinition(rows[i, 1], rows[i, 2]))] = rows[i, 3];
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
            // what you had is kept, so one Load brings it back
            Put(Capture(Before)); _undone = false;
            string name = p.Name;
            for (int i = 2; Find(p.Name) != null && i < 100; i++) p.Name = Clean(name.Length > 21 ? name.Substring(0, 21) : name) + " " + i;
            Put(p);
            int n = Apply(p);
            Write();
            return Loaded(p.Name, n) + Lang.T(WhatYouHad);
        }

        // ---- the page

        private static MenuPage _page;

        // the lines the menu shows after a load
        private const string WhatYouHad = " Undo load brings back what you had.";
        private static string Loaded(string name, int n)
        {
            return Lang.T("Loaded ") + name + (Lang.Ru ? ". " : ": ") + Lang.Count(n, " setting changed", " settings changed", "Settings changed: ") + ".";
        }

        /// <summary>The page built again (the language changed: a few of its lines hold a number).</summary>
        internal static void Refill() { if (_page != null) Fill(); }

        internal static MenuPage Page()
        {
            Read();
            if (_page == null) _page = new MenuPage(null, "Configs", "Save, load and share configs: every setting, the game's and your sensitivity included.");
            Fill();
            return _page;
        }

        // a row's action, then the page built again: the action may have added, renamed or taken away a config
        private static Func<string, string> ThenFill(Func<string, string> act) { return s => { string r = act(s); Fill(); return r; }; }

        private static void Fill()
        {
            MenuPage pg = _page;
            pg.Rows.Clear(); pg.Cur = null;
            pg.Head("Current");
            if (Find(Before) != null) pg.Rows.Add(_undone
                ? new MenuRow { Kind = RowKind.Action, Label = "Redo load", Info = "Back to the config you loaded last.", Take = ThenFill(s => Undo()) }
                : new MenuRow { Kind = RowKind.Action, Label = "Undo load", Info = "Back to what you had before the last load or import, sensitivity and keybinds included.", Take = ThenFill(s => Undo()) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Save as new", Ask = "name", Info = "Saves your current config under a name. A config with the same name is replaced.", Take = ThenFill(SaveAs) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Export to clipboard", Info = "Your config as one line of text. Paste it to a friend.", Take = s => ExportNow() });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Import from clipboard", Info = "Copy a line from a friend (it starts with MONOLITH:), then press E here. It is saved under its name.", Take = ThenFill(s => Import()) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Entry, Label = "Include controls", Entry = GameConfig.TakeKeys, Tip = "Loading a config also sets its sensitivity and keybinds." });
            bool saved = false;
            foreach (Profile each in All)
            {
                Profile p = each;
                if (string.Equals(p.Name, Before, StringComparison.OrdinalIgnoreCase)) continue;   // the Undo row stands for it
                if (!saved) { pg.Head("Saved"); saved = true; }
                var sub = new MenuPage(pg, p.Name, Lang.Count(Differs(p), " setting differs from the defaults.", " settings differ from the defaults.", "Differences from the defaults: ") + (Lang.Ru ? "." : ""));
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Load", Info = "Loads everything. Sensitivity and keybinds only when Include controls is on.", Take = ThenFill(s => Load(p)) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Export to clipboard", Info = "This config as one line of text. Paste it to a friend.", Take = s => Export(p) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Overwrite", Confirm = true, Info = "Saves your current config under this name.", Take = ThenFill(s => SaveAs(p.Name)) });
                sub.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Delete", Confirm = true, Info = "", Take = ThenFill(s => Delete(p)) });
                pg.Go(sub);
            }
            pg.Head("Presets");
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "balu", Confirm = true, Info = "The config balu plays with, except sensitivity and keybinds.", Take = ThenFill(s => Load(Made("balu", Common, Balu))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Dorsth", Confirm = true, Info = "The config Dorsth plays with, except sensitivity and keybinds.", Take = ThenFill(s => Load(Made("Dorsth", Common, Dorsth))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "vayknn", Confirm = true, Info = "The config vayknn plays with, except sensitivity and keybinds.", Take = ThenFill(s => Load(Made("vayknn", Common, Vayknn))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "SillyCitter69", Confirm = true, Info = "The config SillyCitter69 plays with, except sensitivity and keybinds.", Take = ThenFill(s => Load(Made("SillyCitter69", Common, SillyCitter69))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "skipper", Confirm = true, Info = "The config skipper plays with, except sensitivity and keybinds.", Take = ThenFill(s => Load(Made("skipper", Common, Skipper))) });
            pg.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Defaults", Confirm = true, Info = "Every mod setting back to its default, except keybinds and outline colors. The game's own settings stay as they are.", Take = ThenFill(s => Load(Made("Defaults"))) });
        }
    }
}

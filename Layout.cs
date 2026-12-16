// MONOLITH - what is in the menu, and where. Dorsth was here.
//
// The menu is laid out by what a setting does, not by which mod it belongs to: the mods' names are not in it.
// Rules it is written by:
//  * One setting, one row, named for what it does. Rows are merged only where one switch is clearer than several.
//  * A row that has no effect right now is not shown (the hitmarker's style while hitmarkers are hidden).
//  * A page has all its settings on it, under headings, as the settings of Quake Live, KovaaK's and the game have.
//    A page under a page is only for a list of things: your weapons, your saved configs, your other mods.
//  * The line under the page says what the row does, short. A mod's own long description is cut to its first
//    sentence; where that is still not plain, the row has a line of its own here.
// A setting is looked up by the mod's id, its section and its name, so a mod that is missing or has renamed a
// setting costs one row and a line in the log, never an error.
using System;
using System.Reflection;
using HarmonyLib;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;

namespace Monolith
{
    internal enum RowKind { Header, Link, Entry, Group, Action, Up }

    internal sealed class MenuRow
    {
        public RowKind Kind;
        public string Label, Info;
        public string Tip;                  // Entry: what it does, in place of the mod's own description
        public Func<string> Dyn;            // a text on the right, worked out when it is drawn
        public Func<bool> If;               // shown only while this says so
        public string Unit;                 // Entry: after its number, like "%"
        public bool Percent;                // Entry: a share where 1 is the game's, shown and typed as a percent (1 is 100%)
        public Func<string> Needs;          // what is in the way of setting it, or null: with something in the way the row is grey and the cursor passes over it
        public int NeedsAt = -1; public string NeedsNow;   // what Needs said, and the menu's count of changes it said it at
        public bool Covered;                // a switch: what is in its way does all it does, so while it is grey it reads as on
        public Action Show;                 // draws what the row sets on the screen, while it is the row in hand (the hitmarker)
        public ConfigEntryBase Entry;       // Entry: the setting
        public ConfigEntryBase[] Parts;     // Group: the switches it sets together
        public MenuPage To;
        public Func<string, string> Take;   // Action: does it and returns the line the menu shows; gets what was typed when Ask is set
        public string Ask;                  // Action: what to type first
        public bool Confirm;                // Action: E twice
        public Func<string[]> Options;      // Entry (text): what to pick from, asked when the row is used
        public string Empty;                // Entry (text): what an empty value reads as
        public bool Bind;                   // Entry (text): a key, mouse button or wheel direction, set by pressing it
        public bool Fixed;                  // Entry (text): Options are all the choices (no empty one first)
        public Action<UnityEngine.Rect, object> Icon;   // Entry (a list): draws the picture of a choice; the list then shows pictures
        public Func<bool> IconReady;        // Entry (a list): false while the pictures cannot be drawn; the list shows names then
        public Action OpenFolder;           // Entry (a list of the files in a folder): opens the folder; the list ends with a choice that does it
        public Action Hover, Unhover;       // a row a mod made with Mod Menu's API: told when the cursor is on it
        public Func<string> Says;           // what that mod puts in the line under the page while it is
        public Action Remove;               // Link: what R does on it instead of a reset (a weapon out of Per weapon)
        public Func<bool> CanRemove;
    }

    internal sealed class MenuPage
    {
        public string[] Path;
        public MenuPage Parent;
        public string Info;                 // what is in it (shown while it is picked in the list, or its link is)
        public Func<string> Name;           // what it goes by on screen when it has something better than its own name: a weapon slot its weapon
        public readonly List<MenuRow> Rows = new List<MenuRow>();
        public MenuRow Cur; public int Last, Top;

        public MenuPage(MenuPage parent, string name, string info = null)
        {
            Parent = parent; Info = info;
            if (parent == null) Path = new[] { name };
            else { Path = new string[parent.Path.Length + 1]; parent.Path.CopyTo(Path, 0); Path[Path.Length - 1] = name; }
        }

        public MenuPage Head(string label) { Rows.Add(new MenuRow { Kind = RowKind.Header, Label = label }); return this; }

        // a setting's row, left out when the mod does not have the setting
        private MenuPage Add(MenuRow row) { if (row.Entry != null) Rows.Add(row); return this; }

        /// <summary>One setting. Left out when the mod does not have it. Covered: a switch that is a part of a bigger one, so while the bigger one is on it is grey and reads as on.</summary>
        public MenuPage Set(string label, ConfigEntryBase e, Func<string> needs = null, string tip = null, Action<UnityEngine.Rect, object> icon = null, Func<bool> iconReady = null, string unit = null, bool covered = false)
        {
            return Add(new MenuRow { Kind = RowKind.Entry, Label = label, Entry = e, Needs = needs, Tip = tip, Icon = icon, IconReady = iconReady, Unit = unit, Covered = covered });
        }

        /// <summary>A share where 1 is the game's, shown as a percent: 1 reads 100%. What is saved stays 1.</summary>
        public MenuPage Pct(string label, ConfigEntryBase e, Func<string> needs = null, string tip = null)
        {
            return Add(new MenuRow { Kind = RowKind.Entry, Label = label, Entry = e, Needs = needs, Tip = tip, Unit = "%", Percent = true });
        }

        /// <summary>One switch for several: on sets every part on, off every part off.</summary>
        public MenuPage All(string label, string info, Func<string> needs, params ConfigEntryBase[] parts)
        {
            var have = new List<ConfigEntryBase>();
            foreach (ConfigEntryBase p in parts) if (p != null && p.SettingType == typeof(bool)) have.Add(p);
            if (have.Count == 1) return Set(label, have[0], needs, info);
            if (have.Count > 1) Rows.Add(new MenuRow { Kind = RowKind.Group, Label = label, Info = info, Parts = have.ToArray(), Needs = needs });
            return this;
        }

        /// <summary>A text setting picked from a list that is only known in the game. Empty is the first choice.</summary>
        public MenuPage Pick(string label, ConfigEntryBase e, Func<string[]> options, string empty, string tip = null, Action<UnityEngine.Rect, object> icon = null)
        {
            return Add(new MenuRow { Kind = RowKind.Entry, Label = label, Entry = e, Options = options, Empty = empty, Tip = tip, Icon = icon });
        }

        /// <summary>A key you set by pressing it (also a mouse button or the wheel).</summary>
        public MenuPage Key(string label, ConfigEntryBase e, string empty, string tip = null)
        {
            return Add(new MenuRow { Kind = RowKind.Entry, Label = label, Entry = e, Bind = true, Empty = empty, Tip = tip });
        }

        public MenuPage Go(MenuPage to, Func<string> dyn = null, Func<string> needs = null)
        {
            if (to != null && to.Rows.Count > 0) Rows.Add(new MenuRow { Kind = RowKind.Link, Label = to.Path[to.Path.Length - 1], To = to, Dyn = dyn, Info = to.Info, Needs = needs });
            return this;
        }
    }

    internal static class MenuLayout
    {
        private const string Tweaks = "dorsth.straftat.dorsthtweaks", View = "dorsth.straftat.viewmodeltweaks", Cam = "dorsth.straftat.cameratweaks",
            Cross = "dorsth.straftat.ezcrosshair", Sens = "dorsth.straftat.truesens", Sounds = "dorsth.straftat.combatsounds", Gore = "dorsth.straftat.nogore", Match = "dorsth.straftat.matchstats",
            Feed = "KillfeedIcons", Filter = "com.balu.straftat.matchfilter", Ban = "com.balu.straftat.autoscoreban";

        /// <summary>The mods whose settings the menu and its search cover.</summary>
        internal static readonly string[] Mods = { Cross, View, Cam, Tweaks, Gore, Sounds, Sens, Match, Feed, Filter, Ban };

        /// <summary>A setting of the Lobby page but the score bans: what a config only sets when it holds it, and a preset never.</summary>
        internal static bool IsLobby(string mod, ConfigEntryBase e)
        {
            return mod == Filter || e == Players.HostOutlines || e == Players.HostFriendlyFire || mod == Tweaks && Array.IndexOf(new[] { "Hide Default Playlists", "Auto GG", "GG Message" }, e.Definition.Key) >= 0;
        }

        /// <summary>Who you let in and what you say: never part of a config, so nobody gets them from a config of someone else.</summary>
        internal static bool IsPersonal(string mod, ConfigEntryBase e) { return mod == Ban || e.Definition.Key == "Join Message"; }

        private static readonly List<string> Missing = new List<string>();

        private static readonly string[] SlotKeys = { "Weapon", "Viewmodel FOV", "Viewmodel X Offset", "Viewmodel Y Offset", "Viewmodel Z Offset", "Invisible Arms" };

        /// <summary>Takes weapon slot `at` out of Per weapon: the slots after it move up one, so the list has no gap.</summary>
        private static void RemoveWeapon(int count, int at)
        {
            for (int i = at; i < count; i++)
                foreach (string key in SlotKeys)
                {
                    ConfigEntryBase e = Find(View, "Weapon " + (i + 1), key), next = i + 1 < count ? Find(View, "Weapon " + (i + 2), key) : null;
                    if (e == null) continue;
                    if (next != null) e.SetSerializedValue(next.GetSerializedValue());
                    else e.BoxedValue = e.DefaultValue;
                }
        }

        internal static ConfigFile File(string mod)
        {
            PluginInfo pi;
            return Chainloader.PluginInfos.TryGetValue(mod, out pi) && pi.Instance != null ? pi.Instance.Config : null;
        }

        /// <summary>A setting of a mod, or null.</summary>
        internal static ConfigEntryBase Find(string mod, string section, string key)
        {
            try
            {
                ConfigFile f = File(mod);
                if (f != null) { var d = new ConfigDefinition(section, key); if (f.ContainsKey(d)) return f[d]; }
            }
            catch { }
            return null;
        }

        private static ConfigEntryBase E(string mod, string section, string key)
        {
            ConfigEntryBase e = Find(mod, section, key);
            if (e == null) Missing.Add(section + " / " + key);
            return e;
        }

        /// <summary>A setting one choice of the menu stands for (Default in the Style list): kept out of the search and of profiles.</summary>
        internal static ConfigEntryBase Inert { get { return Find(Cross, "Crosshair", "Enabled"); } }

        private static bool On(ConfigEntryBase e) { return e != null && e.BoxedValue is bool && (bool)e.BoxedValue; }
        // for a row's Needs: nothing in the way while ok, else why
        private static Func<string> Unless(Func<bool> ok, string why) { return () => ok() ? null : why; }
        private static bool Is(ConfigEntryBase e, string value) { return e != null && e.GetSerializedValue() == value; }

        /// <summary>The settings of every other mod that is loaded, listed the way Mod Menu lists them, so a mod that is made for
        /// Mod Menu shows the same here:
        ///  * every loaded mod, also one without settings ("no options"), by its name from its Thunderstore manifest when
        ///    it has one (underscores as spaces), else its plugin name; sorted by name;
        ///  * its description: the one it gave Mod Menu (ModMenuCustomisation.SetPluginDescription), else its manifest's;
        ///    manifest.json is looked for the way Mod Menu does: only in the mod's own folder under plugins;
        ///  * settings it hid from Mod Menu (ModMenuCustomisation.HideEntry/HideEntries) are hidden here too;
        ///  * every section as a heading, the settings in the order of the mod's config, each named by its key.
        ///  * what a mod adds with Mod Menu's content builder (RegisterContentBuilder), where it puts it: with MONOLITH's
        ///    stand-in for Mod Menu (ModMenu.dll) installed, see Built. One thing Mod Menu does not have: a text setting whose description lists its choices in quotes is
        /// a list to pick from (Named).
        /// MONOLITH itself and the mods inside it are left out (they are the rest of this menu). Built when the menu is built
        /// (every mod is loaded by then); nothing per frame.</summary>
        private static MenuPage OtherMods()
        {
            var page = new MenuPage(null, "Other mods", "Settings of your other mods.");
            HashSet<ConfigEntryBase> hidden = null; Dictionary<string, string> said = null;
            try
            {
                Type c = ModMenuType("ModMenu.Api.ModMenuCustomisation");
                if (c != null)
                {
                    PropertyInfo h = AccessTools.Property(c, "HiddenConfigEntries"), d = AccessTools.Property(c, "Descriptions");
                    if (h != null) hidden = h.GetValue(null) as HashSet<ConfigEntryBase>;
                    if (d != null) said = d.GetValue(null) as Dictionary<string, string>;
                }
            }
            catch (Exception e) { if (BundlePlugin.Log != null) BundlePlugin.Log.LogWarning("Mods: Mod Menu's hidden settings not read: " + e.Message); }

            var list = new List<KeyValuePair<string, PluginInfo>>();
            var about = new Dictionary<PluginInfo, string>();
            foreach (PluginInfo pi in Chainloader.PluginInfos.Values)
            {
                if (pi == null || pi.Instance == null || pi.Metadata == null) continue;
                string id = pi.Metadata.GUID;
                if (id == BundlePlugin.Guid || Array.IndexOf(Mods, id) >= 0) continue;
                string name = pi.Metadata.Name, desc = null;
                Manifest(pi, ref name, ref desc);
                string api;
                if (said != null && said.TryGetValue(id, out api) && !string.IsNullOrEmpty(api)) desc = api;
                about[pi] = desc;
                list.Add(new KeyValuePair<string, PluginInfo>(name, pi));
            }
            list.Sort((a, b) => string.Compare(a.Key, b.Key, StringComparison.OrdinalIgnoreCase));
            foreach (var kv in list)
            {
                PluginInfo pi = kv.Value;
                // each mod's settings on a page of its own under the list
                var mod = new MenuPage(page, kv.Key, about[pi]);
                string sec = null;
                ConfigFile f = pi.Instance.Config;
                if (f != null)
                    foreach (var ce in f)
                    {
                        ConfigEntryBase e = ce.Value;
                        if (e == null || hidden != null && hidden.Contains(e)) continue;
                        if (e.Definition.Section != sec) { sec = e.Definition.Section; mod.Head(sec); }
                        string[] named;
                        if (e.SettingType == typeof(UnityEngine.KeyCode) || e.SettingType == typeof(KeyboardShortcut)) mod.Key(e.Definition.Key, e, "none");
                        else if ((named = Named(e)) != null) mod.Rows.Add(new MenuRow { Kind = RowKind.Entry, Label = e.Definition.Key, Entry = e, Options = () => named, Fixed = true });
                        else mod.Set(e.Definition.Key, e);
                    }
                // as Mod Menu: a content builder runs for a mod that has settings, on the list of its setting rows
                if (f != null && f.Count > 0) Built(pi.Metadata.GUID, mod);
                string v = mod.Rows.Count == 0 ? Lang.T("no options") : pi.Metadata.Version != null ? "v" + pi.Metadata.Version : "";
                page.Go(mod, () => v);
            }
            return page.Rows.Count > 0 ? page : null;
        }

        // A class of Mod Menu (kestrel's, or MONOLITH's stand-in for it), looked up in Mod Menu's own dll. By name alone
        // (AccessTools.TypeByName) every class of every loaded dll is gone through: 30 ms each time, in the frame the
        // menu first opens.
        private static Type ModMenuType(string name) { return ModMenuPlugin()?.Assembly.GetType(name); }

        private static Type ModMenuPlugin()
        {
            PluginInfo pi;
            return Chainloader.PluginInfos.TryGetValue(BundlePlugin.ModMenuGuid, out pi) && pi.Instance != null ? pi.Instance.GetType() : null;
        }

        // kestrel's Mod Menu is loaded, not MONOLITH's stand-in for it (which has a field Monolith)
        internal static bool RealModMenu() { Type plugin = ModMenuPlugin(); return plugin != null && plugin.GetField("Monolith") == null; }

        // ---- a mod's own rows, made with Mod Menu's API (RegisterContentBuilder)

        private static ConfigFile _mirror;
        private static readonly Dictionary<ConfigEntryBase, Action<object>> Write = new Dictionary<ConfigEntryBase, Action<object>>();
        private static bool _syncing;

        /// <summary>Runs the mod's content builder through MONOLITH's stand-in for Mod Menu and puts its rows among the
        /// mod's setting rows, in the order Mod Menu would show them. Headers, text, buttons and values (a value is
        /// a setting of its own here that reads and writes through the mod's getter and setter). Nothing happens with
        /// kestrel's Mod Menu installed: then its own window shows these.</summary>
        private static void Built(string guid, MenuPage mod)
        {
            try
            {
                Type pages = ModMenuType("ModMenu.Pages");
                if (pages == null) return;
                var rows = AccessTools.Method(pages, "Run").Invoke(null, new object[] { guid, mod.Rows.Count }) as List<Dictionary<string, object>>;
                if (rows == null || rows.Count == 0) return;
                var cfg = new List<MenuRow>(mod.Rows);
                mod.Rows.Clear();
                int n = 0;
                foreach (Dictionary<string, object> r in rows)
                {
                    string kind = r["kind"] as string;
                    if (kind == "config") { mod.Rows.Add(cfg[(int)r["index"]]); continue; }
                    MenuRow row = Row(guid, n++, kind, r);
                    if (row == null) continue;
                    var active = (Func<bool>)r["active"];
                    Func<bool> was = row.If;
                    row.If = was == null ? active : () => active() && was();
                    row.Hover = (Action)r["hover"]; row.Unhover = (Action)r["unhover"]; row.Says = (Func<string>)r["info"];
                    mod.Rows.Add(row);
                }
            }
            catch (Exception e) { if (BundlePlugin.Log != null) BundlePlugin.Log.LogWarning("Mods: the page " + guid + " made with Mod Menu could not be shown: " + (e.InnerException ?? e).Message); }
        }

        private static MenuRow Row(string guid, int n, string kind, Dictionary<string, object> r)
        {
            string label = r["label"] as string ?? "";
            switch (kind)
            {
                case "header": return new MenuRow { Kind = RowKind.Header, Label = label };
                case "text": return new MenuRow { Kind = RowKind.Action, Label = label, Info = label };
                case "button":
                {
                    var click = (Action)r["click"]; var text = (Func<string>)r["button"];
                    return new MenuRow { Kind = RowKind.Action, Label = label, Dyn = text, Take = s => { click(); return null; } };
                }
                case "value": return Value(guid, n, label, r);
            }
            return null;
        }

        private static ConfigEntryBase BindTo<T>(ConfigDefinition at, object def, ConfigDescription about) { return _mirror.Bind(at, (T)def, about); }

        // A value is shown as a setting: a ConfigEntry of its own, in a config file that is never saved, kept equal to
        // the mod's getter while the row is on screen and written to the mod's setter when it is changed.
        private static MenuRow Value(string guid, int n, string label, Dictionary<string, object> r)
        {
            Type t = (Type)r["type"];
            var get = (Func<object>)r["get"]; var set = (Action<object>)r["set"];
            object min, max; bool slider = r.TryGetValue("min", out min) & r.TryGetValue("max", out max);
            // numbers as int or float, the two the menu can slide
            Type shown = !IsNumber(t) ? t : IsInt(t) ? typeof(int) : typeof(float);
            if (!TomlTypeConverter.CanConvert(shown)) return null;

            if (_mirror == null)
            {
                _mirror = new ConfigFile(System.IO.Path.Combine(Paths.CachePath, "MONOLITH.modmenu.cfg"), false) { SaveOnConfigSet = false };
                _mirror.SettingChanged += (s, a) =>
                {
                    Action<object> w;
                    if (_syncing || a == null || !Write.TryGetValue(a.ChangedSetting, out w)) return;
                    try { w(a.ChangedSetting.BoxedValue); } catch (Exception e) { if (BundlePlugin.Log != null) BundlePlugin.Log.LogWarning("Mods: " + e.Message); }
                };
            }
            object now = To(Safe(get), shown) ?? (shown.IsValueType ? Activator.CreateInstance(shown) : shown == typeof(string) ? "" : null);
            object def = To(r["default"], shown) ?? now;
            AcceptableValueBase range = null;
            if (slider && (shown == typeof(int) || shown == typeof(float)))
                range = (AcceptableValueBase)Activator.CreateInstance(typeof(AcceptableValueRange<>).MakeGenericType(shown), To(min, shown), To(max, shown));
            var entry = (ConfigEntryBase)AccessTools.Method(typeof(MenuLayout), nameof(BindTo), null, new[] { shown }).Invoke(null, new object[] { new ConfigDefinition(guid, "row " + n), def, new ConfigDescription("", range) });
            _syncing = true; try { entry.BoxedValue = now; } finally { _syncing = false; }
            Write[entry] = v => set(To(v, t));

            int frame = -1;
            Func<bool> sync = () =>
            {
                // once a frame, while the menu shows the row: the mod may have changed it itself
                if (frame == UnityEngine.Time.frameCount) return true;
                frame = UnityEngine.Time.frameCount;
                object v = To(Safe(get), shown);
                if (v != null && !v.Equals(entry.BoxedValue)) { _syncing = true; try { entry.BoxedValue = v; } catch { } finally { _syncing = false; } }
                return true;
            };
            return new MenuRow { Kind = RowKind.Entry, Label = label, Entry = entry, If = sync, Tip = "",
                Bind = shown == typeof(UnityEngine.KeyCode) || shown == typeof(KeyboardShortcut), Empty = "none" };
        }

        private static object Safe(Func<object> get) { try { return get(); } catch { return null; } }

        private static bool IsInt(Type t) { return t == typeof(int) || t == typeof(long) || t == typeof(short) || t == typeof(byte) || t == typeof(uint) || t == typeof(ulong) || t == typeof(ushort) || t == typeof(sbyte); }
        private static bool IsNumber(Type t) { return IsInt(t) || t == typeof(float) || t == typeof(double) || t == typeof(decimal); }

        private static object To(object v, Type t)
        {
            if (v == null) return null;
            if (t.IsInstanceOfType(v)) return v;
            try { return t.IsEnum ? Enum.ToObject(t, v) : Convert.ChangeType(v, t, System.Globalization.CultureInfo.InvariantCulture); } catch { return null; }
        }

        // As Mod Menu: the mod's own folder directly under plugins (none for a dll lying in plugins itself), searched for
        // manifest.json; its name (underscores as spaces) and description.
        private static void Manifest(PluginInfo pi, ref string name, ref string desc)
        {
            try
            {
                string dir = System.IO.Path.GetFullPath(pi.Location);
                System.IO.DirectoryInfo up = System.IO.Directory.GetParent(dir);
                while (up != null && !string.Equals(up.Name, "plugins", StringComparison.OrdinalIgnoreCase)) { dir = up.FullName; up = up.Parent; }
                if (up == null || dir.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) return;
                string path = null;
                foreach (string m in System.IO.Directory.GetFiles(dir, "manifest.json", System.IO.SearchOption.AllDirectories)) { path = m; break; }
                if (path == null) return;
                string json = System.IO.File.ReadAllText(path);
                string n = JsonText(json, "name"), d = JsonText(json, "description");
                if (!string.IsNullOrEmpty(n)) name = n.Replace('_', ' ');
                if (d != null) desc = d;
            }
            catch { }
        }

        private static string JsonText(string json, string key)
        {
            var m = System.Text.RegularExpressions.Regex.Match(json, "\"" + key + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!m.Success) return null;
            try { return System.Text.RegularExpressions.Regex.Unescape(m.Groups[1].Value); } catch { return m.Groups[1].Value; }
        }

        // A text setting whose mod gives its choices only in the description ("Which spawn set to display: '2v2' or '1v1'"):
        // the quoted words, when there are at least two and the current value is one of them, become a list to pick from.
        private static string[] Named(ConfigEntryBase e)
        {
            if (e.SettingType != typeof(string) || e.Description == null || e.Description.AcceptableValues != null) return null;
            var found = new List<string>();
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(e.Description.Description ?? "", "'([^'\\r\\n]{1,40})'|\"([^\"\\r\\n]{1,40})\""))
            {
                string v = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                if (v.Length > 0 && !found.Contains(v)) found.Add(v);
            }
            return found.Count >= 2 && found.Contains((string)e.BoxedValue) ? found.ToArray() : null;
        }

        // The list of a setting whose choices are the files in a folder ends with a choice that opens the folder, so
        // nobody has to look for it.
        private static void Opens(MenuPage p, ConfigEntryBase pick, string folder)
        {
            MenuRow row = pick != null && folder != null ? p.Rows.Find(r => r.Entry == pick) : null;
            if (row != null) row.OpenFolder = () => { System.IO.Directory.CreateDirectory(folder); UnityEngine.Application.OpenURL(folder); };
        }

        internal static List<MenuPage> Build()
        {
            var cats = new List<MenuPage>();

            // ---------------------------------------------------------------- crosshair
            {
                var p = new MenuPage(null, "Crosshair", "Your crosshair and hitmarkers.");
                ConfigEntryBase pick = E(Cross, "Crosshair", "Crosshair"), hit = E(Cross, "Crosshair", "Hit Color");
                // Default, the first of the list, is the game's own crosshair: nothing of ours to set then
                Func<string> own = Unless(() => pick != null && !Is(pick, EzCrosshair.Custom.Game), "Style is Default.");
                Func<string> hitOn = Unless(() => On(hit), "Change color on hit is off.");
                p.Head("Crosshair")
                 .Set("Style", pick, null, "Default is the game's crosshair. The rest are the PNGs in the crosshairs folder.", (c, v) => BundleMenu.I.CrosshairIcon(c, v))
                 .Set("Color", E(Cross, "Crosshair", "Color"), own, "White keeps the picture's own colors.")
                 .Set("Size", E(Cross, "Crosshair", "Size"), own, "100% is the picture's own size at any resolution.", unit: "%")
                 .Set("Show when scoped", E(Cross, "Crosshair", "Show While Scoped"), own, "")
                 .Set("Change color on hit", hit, own, "The crosshair flashes a color on a hit.")
                 .Set("Hit color", E(Cross, "Crosshair", "Hit Color Value"), () => own() ?? hitOn(), "");
                Opens(p, pick, EzCrosshair.Custom.Folder);

                // the hitmarkers on the same page, under a heading of their own
                ConfigEntryBase noHm = E(Tweaks, "HUD", "Hide Hitmarkers");
                Func<string> shown = Unless(() => !On(noHm), "Hide hitmarkers is on.");
                int marks = p.Rows.Count;
                p.Head("Hitmarkers")
                 .Set("Hide hitmarkers", noHm, null, "")
                 .Set("Hitmarker style", E(Tweaks, "HUD", "Hitmarker Shape"), shown, "", (c, v) => BundleMenu.I.EndsIcon(c, v), () => BundleMenu.I.EndsReady())
                 .Pct("Length", E(Tweaks, "HUD", "Hitmarker Length"), shown, "")
                 .Pct("Thickness", E(Tweaks, "HUD", "Hitmarker Width"), shown, "")
                 .Pct("Gap", E(Tweaks, "HUD", "Hitmarker Gap"), shown, "")
                 .Pct("Hitmarker animation", E(Tweaks, "HUD", "Hitmarker Animation"), shown, "How far they move. At 0 they stay still and fade.")
                 .Set("Bodyshot color", E(Tweaks, "HUD", "Hitmarker Bodyshot Color"), shown, "")
                 .Set("Headshot color", E(Tweaks, "HUD", "Hitmarker Headshot Color"), shown, "");
                // its sliders and colors have no picture: the hitmarker shows on the screen while one of them is in hand
                ConfigEntryBase headColor = E(Tweaks, "HUD", "Hitmarker Headshot Color");
                for (int i = marks; i < p.Rows.Count; i++)
                {
                    MenuRow r = p.Rows[i]; bool head = r.Entry == headColor;
                    if (r.Entry != null && r.Entry != noHm) r.Show = () => BundleMenu.I.MarkerShow(head);
                }
                if (p.Rows.Count > 2) cats.Add(p);
            }

            // ---------------------------------------------------------------- viewmodel
            {
                var p = new MenuPage(null, "Viewmodel", "The FOV, position, sway and bob of your weapon, for each weapon if you want.");
                ConfigEntryBase gone = E(View, "Viewmodel", "Invisible Viewmodel");
                Func<string> seen = Unless(() => !On(gone), "Hide viewmodel is on.");
                p.Head("Position")
                 .Set("FOV", E(View, "Viewmodel", "Viewmodel FOV"), seen, "")
                 .Set("Left / right", E(View, "Viewmodel", "Viewmodel X Offset"), seen, "")
                 .Set("Down / up", E(View, "Viewmodel", "Viewmodel Y Offset"), seen, "")
                 .Set("Back / forward", E(View, "Viewmodel", "Viewmodel Z Offset"), seen, "")
                 .Set("Left-handed", E(View, "Viewmodel", "Mirror Viewmodel"), seen, "");

                // per weapon, with the position, which is what a weapon has of its own: the ones you added, and one
                // empty row to add the next
                var per = new MenuPage(p, "Per weapon", "A weapon listed here uses its own FOV and position.");
                var picks = new List<ConfigEntryBase>();
                ConfigEntryBase one;
                for (int i = 1; (one = Find(View, "Weapon " + i, "Weapon")) != null; i++) picks.Add(one);
                for (int i = 0; i < picks.Count; i++)
                {
                    int me = i; string s = "Weapon " + (i + 1); ConfigEntryBase pick = picks[i];
                    Func<bool> used = () => !Is(pick, "None");
                    Func<string> name = () => ViewmodelTweaks.Weapons.Label((ViewmodelTweaks.Weapon)pick.BoxedValue);
                    Func<string> picked = Unless(used, "No weapon is picked.");
                    var slot = new MenuPage(per, s, "Pick a weapon, then its own FOV and position.");
                    slot.Name = () => used() ? name() : null;
                    slot.Set("Weapon", pick, null, "None leaves this slot empty.")
                        .Set("FOV", E(View, s, "Viewmodel FOV"), picked, "")
                        .Set("Left / right", E(View, s, "Viewmodel X Offset"), picked, "")
                        .Set("Down / up", E(View, s, "Viewmodel Y Offset"), picked, "")
                        .Set("Back / forward", E(View, s, "Viewmodel Z Offset"), picked, "")
                        .Set("Hide arms", E(View, s, "Invisible Arms"), picked, "");
                    per.Go(slot, () => Is(pick, "None") ? "add a weapon" : name());
                    MenuRow link = per.Rows[per.Rows.Count - 1];
                    link.Remove = () => RemoveWeapon(picks.Count, me);
                    link.CanRemove = used;
                    // of the empty slots only the first is there
                    link.If = () =>
                    {
                        if (!Is(pick, "None")) return true;
                        for (int k = 0; k < me; k++) if (Is(picks[k], "None")) return false;
                        return true;
                    };
                }
                p.Go(per, () => { int n = 0; foreach (ConfigEntryBase e in picks) if (!Is(e, "None")) n++; return n == 0 ? "none" : Lang.Count(n, " weapon", " weapons", "weapons: "); }, seen);
                p.Head("Motion")
                 .Pct("Weapon sway", E(View, "Viewmodel", "Viewmodel Sway Scale"), seen, "How far the weapon lags when you turn, jump and land. 0 is none.")
                 .Pct("Weapon bob", E(View, "Viewmodel", "Viewmodel Bob Scale"), seen, "How far the weapon bobs when you walk and stand. 0 is none.")
                 .Set("No viewmodel climb", E(Tweaks, "Viewmodel", "No Viewmodel Climb"), seen, "Your gun stays in place while you spray.")
                 .Head("Hide")
                 .Set("Hide arms", E(View, "Viewmodel", "Invisible Arms"), seen, "", covered: true)
                 .Set("Hide viewmodel", gone, null, "No weapon or arms on screen.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- camera
            {
                var p = new MenuPage(null, "Camera", "Turn off camera tilt and shake, and set your own sprint and slide FOV.");
                p.Head("Camera movement")
                 .Set("No tilt", E(Cam, "Camera", "NoTilt"), null, "The camera stays level when you strafe, slide or turn.")
                 .Set("No landing shake", E(Cam, "Camera", "NoFallShake"), null, "")
                 .Set("No jump shake", E(Cam, "Camera", "NoJumpShake"), null, "No shake on slide jumps, wall jumps and ceiling hits.")
                 .Set("No vault shake", E(Cam, "Camera", "NoVaultShake"), null, "")
                 .Set("No recoil recovery", E(Cam, "Camera", "NoRecoilRecovery"), null, "After a spray the camera stays where it is, instead of swinging down. AR, AK and Warden.")
                 .Head("FOV")
                 .Set("Sprint FOV increase", E(Cam, "Camera", "SprintFovIncrease"), null, "Extra FOV while you sprint.")
                 .Set("Slide FOV increase", E(Cam, "Camera", "SlideFovIncrease"), null, "Extra FOV while you slide.")
                 .Set("Sprint slide FOV increase", E(Cam, "Camera", "SprintSlideFovIncrease"), null, "Extra FOV while you slide out of a sprint.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- hud
            {
                var p = new MenuPage(null, "HUD", "Match stats between rounds, weapon icons in the killfeed, a slide cooldown timer, and hide FPS, ping or prompts.");

                ConfigEntryBase feed = E(Feed, "General", "Enabled"), noPick = E(Tweaks, "Interaction", "Hide Pickup Prompts"), noUse = E(Tweaks, "Interaction", "Hide Interaction Prompts");
                Func<string> some = Unless(() => !(On(noPick) && On(noUse)), "Hide prompts is on.");
                p.Head("Elements")
                 .Set("Round end stats", E(Match, "Match Stats", "Round End Stats"), null, "Kills, deaths and damage of the round, on the round-end screen.")
                 .Set("Tab stats", E(Match, "Match Stats", "Tab Stats"), null, "Kills, deaths and damage of the match so far, over each name on the Tab screen.")
                 .Set("Match end stats", E(Match, "Match Stats", "Match End Stats"), null, "The full board after the match.")
                 .Set("Hide FPS", E(Tweaks, "HUD", "Hide FPS"), null, "")
                 .Set("Hide ping", E(Tweaks, "HUD", "Hide Ping"), null, "")
                 .Set("Slide cooldown timer", E(Tweaks, "HUD", "Slide Cooldown Timer"), null, "The time until you can slide again, under the crosshair, as text or a bar.")
                 .Set("Minimal HUD color", E(Tweaks, "HUD", "Minimal HUD Color"), null, "The color of the game's Minimalist HUD, the speedometer and the slide cooldown timer.")
                 .Head("Killfeed")
                 .Set("Killfeed icons", feed, null, "A kill shows the weapon as an icon, with the killer on the left and the victim on the right.")
                 .Set("Icon color", E(Feed, "General", "IconColor"), Unless(() => On(feed), "Killfeed icons is off."), "Counts from the next kill.")
                 .Head("Prompts")
                 .All("Hide prompts", "On weapons, doors and buttons.", null, noPick, noUse)
                 .Set("Hide the key in a prompt", E(Tweaks, "Interaction", "Hide Key Prompt"), some, "Hides the [F] after a prompt.", covered: true)
                 .Set("Color", E(Tweaks, "Interaction", "Prompt Color"), some, "")
                 .Pct("Size", E(Tweaks, "Interaction", "Prompt Scale"), some, "")
                 .Set("Left / right", E(Tweaks, "Interaction", "Prompt X Offset"), some, "")
                 .Set("Down / up", E(Tweaks, "Interaction", "Prompt Y Offset"), some, "")
                 .Set("Weapon highlight color", E(Tweaks, "Interaction", "Weapon Highlight Color"), null, "The outline of the weapon you look at.");
                if (p.Rows.Count > 2) cats.Add(p);
            }

            // ---------------------------------------------------------------- effects
            {
                var p = new MenuPage(null, "Effects", "Hide or restyle bullet trails, and hide bodies, blood and casings.");
                ConfigEntryBase mine = E(Tweaks, "Bullet Trails", "Hide My Trails"), others = E(Tweaks, "Bullet Trails", "Hide Other Players Trails");
                Func<string> trails = Unless(() => !(On(mine) && On(others)), "All bullet trails are hidden.");
                p.Head("Bullet trails")
                 .Set("Hide my bullet trails", mine, null, "")
                 .Set("Hide other players bullet trails", others, null, "")
                 .Set("Color", E(Tweaks, "Bullet Trails", "Trail Color"), trails, "White keeps each gun's own color.")
                 .Pct("Width", E(Tweaks, "Bullet Trails", "Trail Width"), trails, "")
                 .Pct("Opacity", E(Tweaks, "Bullet Trails", "Trail Opacity"), trails, "Lower is fainter.")
                 .Head("Bodies and blood")
                 .Set("Hide ragdolls", E(Gore, "Bodies", "Hide Ragdolls"), null, "Dead bodies and the pieces of an explosive death.")
                 .Set("Hide dropped hats", E(Gore, "Bodies", "Hide Dropped Hats"), null, "Hats that were shot off.")
                 .Set("No hit blood", E(Gore, "Blood", "No Hit Blood"), null, "Blood particles from hits.")
                 .Set("No death blood", E(Gore, "Blood", "No Death Blood"), null, "Blood particles when a player dies.")
                 .Set("No blood decals", E(Gore, "Blood", "No Blood Stains"), null, "Blood stains on floors and walls.")
                 .Head("Misc")
                 .Set("No bullet casings", E(Tweaks, "Viewmodel", "No Bullet Casings"), null, "No casings or their sounds, from any gun.")
                 .Set("No near miss vignette", E(Tweaks, "HUD", "Hide Near Miss Vignette"), null, "No dark edge when a shot passes close.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- players
            {
                var p = new MenuPage(null, "Players", "Change the outfit, hat and outline color of enemies and teammates, and mute voice chat, text chat or taunts.");
                const string forced = "Only on your screen, from the next round.";
                Action<UnityEngine.Rect, object> suit = (c, v) => BundleMenu.I.OutfitIcon(c, false, v), hat = (c, v) => BundleMenu.I.OutfitIcon(c, true, v);
                p.Head("Enemies")
                 .Pick("Suit", Players.EnemyOutfit, Players.Outfits, "their own", forced, suit)
                 .Pick("Hat", Players.EnemyHat, Players.Hats, "their own", forced, hat)
                 .Set("Outline color", Players.EnemyOutline, null, "Only in lobbies with enemy outlines on.")
                 .Head("Teammates")
                 .Pick("Suit", Players.TeamOutfit, Players.Outfits, "their own", forced, suit)
                 .Pick("Hat", Players.TeamHat, Players.Hats, "their own", forced, hat)
                 .Set("Outline color", Players.TeamOutline, null, "")
                 .Head("Mute")
                 .Set("Voice chat", E(Tweaks, "Mute", "Voice Chat"), null, "You don't hear other players talk.")
                 .Set("Text chat", E(Tweaks, "Mute", "Text Chat"), null, "Other players' chat messages are hidden.")
                 .Set("Taunts", E(Tweaks, "Mute", "Taunts"), null, "You don't hear other players taunt. You still hear your own.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- sound
            {
                var p = new MenuPage(null, "Audio", "Your own hit, headshot and kill sounds, and the gun volume.");
                // named as TF2 and Quake players know them
                var named = new[] { "Hit Sound", "Hitsound", "Head Hit Sound", "Headshot hitsound", "Kill Sound", "Killsound", "Melee Kill Sound", "Melee killsound" };
                for (int i = 0; i < named.Length; i += 2)
                {
                    string s = named[i];
                    // hit and head hit share HitSounds, kill and melee kill KillSounds
                    string folder = s.Contains("Hit") ? "HitSounds" : "KillSounds";
                    ConfigEntryBase pick = E(Sounds, "Sounds", s);
                    if (i % 4 == 0) p.Head(i == 0 ? "Hits" : "Kills");
                    p.Set(named[i + 1], pick, null, "You hear each one as you go through the list. Add your own sound files to the " + folder + " folder.")
                     .Set(named[i + 1] + " volume", E(Sounds, "Sounds", s + " Volume"), Unless(() => !Is(pick, "None"), "No sound is picked."), "", unit: "%");
                    string all = CombatSounds.CombatSoundsPlugin.Folder;
                    Opens(p, pick, all != null ? System.IO.Path.Combine(all, folder) : null);
                }
                p.Head("Guns")
                 .Set("Gun sound volume", E(Sounds, "Guns", "Gun Sound Volume"), null, "Shots, reloads, clicks and casings.", unit: "%");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- controls: sensitivity, and keys the game has no setting for
            {
                var p = new MenuPage(null, "Controls", "Sensitivity in cm/360, extra keybinds, taunts.");
                ConfigEntryBase on = E(Sens, "Sensitivity", "Enabled");
                Func<string> own = Unless(() => On(on), "Sensitivity in cm/360 is off.");
                p.Head("Mouse")
                 .Set("Sensitivity in cm/360", on, null, "Off: the game's own sensitivity.")
                 .Set("Mouse DPI", E(Sens, "Sensitivity", "Mouse DPI"), own, "The DPI of your mouse.")
                 .Set("cm/360", E(Sens, "Sensitivity", "cm/360"), own, "How far you move the mouse for one full turn.")
                 .Set("ADS multiplier", E(Sens, "Sensitivity", "ADS Multiplier"), own, "At 1 it feels the same as hip fire.")
                 .Set("Scoped multiplier", E(Sens, "Sensitivity", "Scoped Multiplier"), own, "At 1 it feels the same as hip fire.");
                const string how = " Press E, then a key, mouse button or scroll.";
                p.Head("Keybinds")
                 .Key("Second jump key", Keys.Jump1, "not set", "Works next to your own jump key." + how)
                 .Key("Third jump key", Keys.Jump2, "not set", "Put scroll up on one and scroll down on the other to jump with the whole wheel." + how)
                 .Key("Swap weapons", Keys.Swap, "scroll wheel", "Same as Swap in the game's settings. Press E, then a key or mouse button, or scroll to use the wheel.");
                if (p.Rows.Count > 0 && p.Rows[p.Rows.Count - 1].Entry == Keys.Swap) p.Rows[p.Rows.Count - 1].If = Keys.SyncSwap;   // shows what the game's settings have now
                p.Head("Taunts");
                for (int i = 0; i < Keys.Taunt.Length; i++) p.Key("Taunt " + (i + 1), Keys.Taunt[i], "key " + ((i + 1) % 10), "Press E, then its new key. Enter sets no key.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- lobby: your own lobbies, and the list of the others
            {
                var p = new MenuPage(null, "Lobby", "Options and score bans for lobbies you host, chat messages, and a better lobby browser with filters.");
                ConfigEntryBase gg = E(Tweaks, "Menus", "Auto GG"), ban = E(Ban, "General", "Enabled"), list = E(Filter, "1. General", "Enabled"),
                    tip = E(Filter, "4. Lobby Tooltip", "FormatTooltipYesNo"), auto = E(Filter, "3. Auto Refresh", "Enabled");
                Func<string> bans = Unless(() => On(ban), "Score bans is off."), browser = Unless(() => On(list), "Lobby browser tweaks is off."),
                    refresh = () => browser() ?? (On(auto) ? null : "Auto refresh is off.");
                p.Head("My lobby")
                 .Set("Enemy outlines when I host", Players.HostOutlines, null, "Remembered between launches. In other lobbies the host decides.")
                 .Set("Friendly fire when I host", Players.HostFriendlyFire, null, "Remembered between launches. In other lobbies the host decides.")
                 .Set("Hide default playlists", E(Tweaks, "Menus", "Hide Default Playlists"), null, "Only your own playlists show when you host.")
                 .Head("Messages")
                 .Set("Auto GG", gg, null, "Says your message in the chat when a match ends.")
                 .Set("GG message", E(Tweaks, "Menus", "GG Message"), Unless(() => On(gg), "Auto GG is off."), "")
                 .Set("Join message", E(Tweaks, "Menus", "Join Message"), null, "The line everyone sees when you join. {name} is your name. Color and style tags work. Empty: the game's line.")
                 .Head("Score bans")
                 .Set("Score bans", ban, null, "Bans players with a score under your minimum when they join a lobby you host. Only from that lobby.")
                 .Set("Minimum score", E(Ban, "Settings", "MinScore"), bans, "The lowest leaderboard score that can stay.")
                 .Set("Ban unranked players", E(Ban, "Settings", "BanUnranked"), bans, "Players who are not on the leaderboard count as a score of 0.")
                 .Set("Never ban friends", E(Ban, "Settings", "IgnoreFriends"), bans, "Your Steam friends can stay with any score.")
                 .Set("Ban message", E(Ban, "Settings", "BanReason"), bans, "What a banned player reads.")
                 .Set("Show bans to the lobby", E(Ban, "Settings", "NotifyInChat"), bans, "Everyone in the lobby sees who was banned and why.")
                 .Head("Lobby browser")
                 .Set("Lobby browser tweaks", list, null, "Off: the game's own list.")
                 .Set("Host rank and score", E(Filter, "5. Host Rank & Score", "ShowHostRankInLobbyName"), browser, "After the name of each lobby.")
                 .Set("Name format", E(Filter, "5. Host Rank & Score", "LobbyNameRankFormat"), browser, "{name} is the lobby, {rank} and {score} are the host's.")
                 .Set("Name format, unranked", E(Filter, "5. Host Rank & Score", "LobbyNameUnrankedFormat"), browser, "For a host who is not on the leaderboard.")
                 .Set("Highest score first", E(Filter, "5. Host Rank & Score", "SortByScore"), browser, "Sorts the list by the host's score.")
                 .Set("Better tooltip", tip, browser, "The box over a lobby says Yes and No, and if the host is your friend.")
                 .Set("Rank in the tooltip", E(Filter, "4. Lobby Tooltip", "ShowRankInTooltip"), () => browser() ?? (On(tip) ? null : "Better tooltip is off."), "")
                 .Set("Auto refresh", auto, browser, "The list refreshes itself while it is open.")
                 .Set("Only when empty", E(Filter, "3. Auto Refresh", "OnlyWhenEmpty"), refresh, "Stops refreshing while a lobby shows, so the list stays still.")
                 .Set("Refresh every", E(Filter, "3. Auto Refresh", "IntervalSeconds"), refresh, "", unit: " s")
                 .Head("Filters")
                 .Set("Always show friends", E(Filter, "2. Lobby Filters", "AlwaysShowFriends"), browser, "Lobbies of your Steam friends show whatever the filters say.");
                const string only = "Yes: only lobbies with it. No: only lobbies without it.";
                foreach (string[] f in new[] { new[] { "Match in progress", "MidMatch" }, new[] { "Weapon swapper", "UsingSwapper" }, new[] { "Weapon randomizer", "UsingRandomizer" }, new[] { "Player outlines", "UsingOutlines" }, new[] { "Friendly fire", "FriendlyFire" } })
                    p.Set(f[0], E(Filter, "2. Lobby Filters", f[1]), browser, only);
                p.Set("Hide full lobbies", E(Filter, "2. Lobby Filters", "HideFullLobbies"), browser, "")
                 .Set("Max host kicks", E(Filter, "2. Lobby Filters", "MaxHostKicks"), browser, "Hides lobbies whose host kicked more players than this. -1: no limit.")
                 .Set("Max host bans", E(Filter, "2. Lobby Filters", "MaxHostBans"), browser, "Hides lobbies whose host banned more players than this. -1: no limit.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // ---------------------------------------------------------------- performance
            {
                var p = new MenuPage(null, "Performance", "Lower effects and textures, engine tweaks for more FPS, and an FPS cap.");
                p.Head("Graphics")
                 .Set("Reduce VFX+", E(Tweaks, "World", "Reduce VFX+"), null, "Fewer effects for more FPS: no shadows, rain or screen effects, fewer lights and particles.")
                 .Set("No post-processing", E(Tweaks, "World", "No Post-Processing"), null, "No color grading or screen effects. Menus lose their blur, and the brightness slider stops working.")
                 .Set("Lower textures", E(Tweaks, "World", "Lower Textures"), null, "0 is full quality, 3 is the lowest.")
                 .Set("Anisotropic filtering", E(Tweaks, "World", "Anisotropic Filtering"), null, "Textures stay sharp at an angle, like a floor further away. The game leaves it off.")
                 .Head("Engine")
                 .Set("Engine tweaks", E(Tweaks, "World", "Ultimate Tweaks"), null, "More FPS and fewer stutters. Nothing you see or hear changes.")
                 .Set("Single camera viewmodel", E(View, "Viewmodel", "One Camera"), null, "Draws your weapon with one camera instead of two, for a little more FPS. Hides its muzzle effects, cases and smoke. Not with a melee weapon.")
                 .Set("FPS cap", FrameCap.On, null, "Every frame the same length, steadier than the game's own cap. Not in the main menu.")
                 .Set("Max FPS", FrameCap.Fps, Unless(() => On(FrameCap.On), "FPS cap is off."), "Set it a bit below what your PC holds on busy maps.");
                if (p.Rows.Count > 3) cats.Add(p);
            }

            try { cats.Add(Profiles.Page()); } catch (Exception e) { if (BundlePlugin.Log != null) BundlePlugin.Log.LogWarning("Profiles: " + e.Message); }

            // ---------------------------------------------------------------- general
            {
                var p = new MenuPage(null, "General", "Language, the menu key, menu animations.");
                p.Head("Menu")
                 .Set("Language / Язык", Lang.Pick, null, "")
                 .Set("Open this menu", BundleMenu.Key, null, "Press E, then the key.")
                 .Set("Fewer UI animations", E(Tweaks, "Menus", "Reduce UI Animations"), null, "No animations in menus and on the HUD.");
                // who MONOLITH builds on: a line each, the name on the right; nothing to press
                p.Head("Credits");
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Menu", Dyn = () => "klammvs", Info = "Menu inspired by the STRAFTAT theme for Far Manager by klammvs." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Menu font", Dyn = () => "Renzhi Li", Info = "The font is a custom build of Iosevka by Renzhi Li." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Slide timer", Dyn = () => "Glizzmn", Info = "Slide cooldown timer based on MovementPro by Glizzmn." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "No blood", Dyn = () => "scream", Info = "No blood was originally made by scream." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Interaction prompts", Dyn = () => "clodcan", Info = "Interaction prompt tweaks were originally made by clodcan." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Weapon outlines", Dyn = () => "clodcan", Info = "Weapon outline tweaks were originally made by clodcan." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Camera movement", Dyn = () => "Kevnator", Info = "No tilt and the shake toggles build on NoCameraRoll by Kevnator." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Weapon camera", Dyn = () => "kestrel", Info = "Weapon camera based on Minimal Viewmodels Reborn by kestrel." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Mod Menu support", Dyn = () => "kestrel", Info = "Works with mods made for Mod Menu by kestrel." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Killfeed icons", Dyn = () => "clodcan", Info = "The killfeed and its icons are KillfeedIcons by clodcan." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Lobby browser", Dyn = () => "balu", Info = "The lobby browser and its filters are MatchFilter by balu." });
                p.Rows.Add(new MenuRow { Kind = RowKind.Action, Label = "Score bans", Dyn = () => "balu", Info = "Score bans are AutoScoreBan by balu." });
                if (p.Rows.Count > 3) cats.Add(p);
            }

            // last in the list: not part of MONOLITH, only a place to set the other mods you have. Not with kestrel's own
            // Mod Menu installed: the other mods are set there, with everything their makers built for it.
            try { MenuPage m = RealModMenu() ? null : OtherMods(); if (m != null) cats.Add(m); } catch (Exception e) { if (BundlePlugin.Log != null) BundlePlugin.Log.LogWarning("Other mods: " + e.Message); }

            if (Missing.Count > 0 && BundlePlugin.Log != null)
                BundlePlugin.Log.LogInfo("Menu: " + Missing.Count + " settings it has a row for were not found (a mod not loaded or renamed): " + string.Join("; ", Missing.ToArray()));
            return cats;
        }
    }
}

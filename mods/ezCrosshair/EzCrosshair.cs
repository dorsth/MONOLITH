// ezCrosshair - a STRAFTAT mod (BepInEx 5). Dorsth was here.
//
// Your own crosshair from a set of small pixel crosshairs, drawn over the game in the color and size you pick. The
// game's crosshair is hidden while it's on. It hides while you look through a scope unless you choose to keep it.
// Everything is set in its own menu (F2 by default). Only changes what you see on your own screen.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[assembly: AssemblyTitle("ezCrosshair")]
[assembly: AssemblyDescription("Custom crosshairs, with 40 to pick from in any color and size.")]
[assembly: AssemblyVersion("1.5.0.0")]
[assembly: AssemblyFileVersion("1.5.0.0")]

// Only changes what you see on your own screen, so matchmaking with unmodded players still works.
[assembly: StraftatMod(isVanillaCompatible: true)]

namespace EzCrosshair
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(ModMenuGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class EzCrosshairPlugin : BaseUnityPlugin
    {
        public const string Guid = "dorsth.straftat.ezcrosshair";
        public const string Name = "ezCrosshair";
        public const string Version = "1.5.0";
        internal const string ModMenuGuid = "kestrel.straftat.modmenu";

        // in the order they're shown (Images.cs has each one's picture)
        internal static readonly string[] Names =
        {
            "dot", "square", "circle", "diamond", "dark diamond", "pinhole", "plus", "outlined plus", "chunky plus", "cross", "star", "brackets",
            "a4", "aech sharp dot", "circle open", "clover ascended", "clover ascended small", "default 1", "default 2", "donk", "fat cross 1", "fat cross 2", "freak", "gap", "hash", "lmb dot", "lmb plus", "lmb smol plus", "op cross", "op dot", "pop dot", "prilika 1", "prilika 2", "prilika inverted 1", "prilika inverted 2", "prilika inverted 3", "ring outlined", "rx cross poopy", "x", "zeeq plus"
        };

        /// <summary>The names some crosshairs had until ezCrosshair 1.4.0, with the ones they have now.</summary>
        internal static readonly Dictionary<string, string> Renamed = new Dictionary<string, string>
        {
            { "aech sharpdotx", "aech sharp dot" }, { "default", "default 1" }, { "fatcross 2", "fat cross 1" }, { "fatcross 3", "fat cross 2" }, { "gap 4px", "gap" }, { "opcross", "op cross" }, { "prilika 1aa", "prilika 1" }, { "prilika 6 2aa", "prilika 2" }, { "prilika 2 2inverted", "prilika inverted 1" }, { "prilika 3inverted", "prilika inverted 2" }, { "prilika 5 2invertedaa", "prilika inverted 3" }, { "rxcrosspoopy", "rx cross poopy" }, { "zeeq plus 2", "zeeq plus" }
        };

        internal static ManualLogSource Log;
        private static readonly HashSet<string> Said = new HashSet<string>();
        internal static void WarnOnce(string s) { if (Said.Count < 32 && Said.Add(s)) Log.LogWarning(s); }
        internal static ConfigEntry<bool> On;
        internal static ConfigEntry<string> Pick;
        internal static ConfigEntry<Color> Tint;
        internal static ConfigEntry<bool> HitOn;
        internal static ConfigEntry<Color> HitTint;
        // in percent, as qlfix_crosshairscale in Quake Live
        internal static ConfigEntry<int> Size, Opacity;
        internal const int MinSize = 10, MaxSize = 1000, MinOpacity = 10;
        /// <summary>The color it is drawn in, as solid as Opacity says.</summary>
        internal static Color Shade(bool hit) { Color c = hit ? HitTint.Value : Tint.Value; c.a = Opacity.Value / 100f; return c; }
        /// <summary>Screen pixels per picture pixel.</summary>
        internal static float Factor { get { return Mathf.Clamp(Size.Value, MinSize, MaxSize) / 100f; } }
        internal static ConfigEntry<bool> ShowScoped;
#if !DORSTH_BUNDLE
        internal static ConfigEntry<KeyCode> MenuKey;
        internal static ConfigEntry<string> MenuSpot;
#endif

        private void Awake()
        {
            Log = Logger;
#if !DORSTH_BUNDLE
            // in MONOLITH only MONOLITH says it loaded, so the line shows once
            Log.LogInfo(Name + " " + Version + " loaded. Dorsth was here.");
#endif
            // BepInEx's manager object (every plugin's home) is a plain object the game destroys on the way into a lobby, unless something hides it (Mod Menu does): hidden here too, so this works without Mod Menu.
            gameObject.hideFlags = HideFlags.HideAndDontSave;

            try
            {
                // before it is bound: a name that is not in the list any more would become the first one
                var left = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries").GetValue(Config, null) as Dictionary<ConfigDefinition, string>;
                var pick = new ConfigDefinition("Crosshair", "Crosshair"); string was, now;
                if (left.TryGetValue(pick, out was) && Renamed.TryGetValue(was, out now)) left[pick] = now;
            }
            catch (Exception e) { Log.LogWarning("A renamed crosshair was not carried over: " + e.Message); }
            On = Config.Bind("Crosshair", "Enabled", true, "Shows your crosshair instead of the game's.");
#if DORSTH_BUNDLE
            Custom.Read();
            Pick = Config.Bind("Crosshair", "Crosshair", Custom.Game, new ConfigDescription("Which crosshair: every PNG in " + Custom.Folder + ". Add your own there.", new AcceptableValueList<string>(Custom.All)));
            // MONOLITH's menu has no on/off switch: the game's crosshair is the first choice of the list. A crosshair
            // that is switched off (in an older settings file, or by a config that is loaded) becomes that choice.
            Action fold = () => { if (!On.Value) { Pick.Value = Custom.Game; On.Value = true; } };
            fold();
            On.SettingChanged += (sender, args) => fold();
#else
            Pick = Config.Bind("Crosshair", "Crosshair", Names[0], new ConfigDescription("Which crosshair.", new AcceptableValueList<string>(Names)));
#endif
            // (bound before the color: a loaded config sets them in this order, and an old color brings its own opacity)
            Opacity = Config.Bind("Crosshair", "Opacity", 100, new ConfigDescription("How solid the crosshair is, in percent. Lower is fainter.", new AcceptableValueRange<int>(MinOpacity, 100)));
            Tint = Config.Bind("Crosshair", "Color", Color.white, "Color of the crosshair. White keeps its own colors; the dark outline stays dark.");
            // before Opacity the last two digits of the color were it
            Action solid = () =>
            {
                Color c = Tint.Value;
                if (c.a >= 1f) return;
                Opacity.Value = Mathf.Min(Opacity.Value, Mathf.RoundToInt(c.a * 100f));
                c.a = 1f; Tint.Value = c;
            };
            solid();
            Tint.SettingChanged += (sender, args) => solid();
            Size = Config.Bind("Crosshair", "Size", 100, new ConfigDescription(
                "Size of the crosshair in percent: 100 is one picture pixel to one screen pixel, at any resolution.",
                new AcceptableValueRange<int>(MinSize, MaxSize)));
            // the Scale of ezCrosshair 1.3.9 and MONOLITH 2.9.5 and before, where 1 was 100 percent
            try
            {
                var left = AccessTools.Property(typeof(ConfigFile), "OrphanedEntries")?.GetValue(Config, null) as Dictionary<ConfigDefinition, string>;
                var old = new ConfigDefinition("Crosshair", "Scale");
                string was; float v;
                if (left != null && left.TryGetValue(old, out was))
                {
                    left.Remove(old);
                    if (float.TryParse(was, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) Size.Value = Mathf.Clamp(Mathf.RoundToInt(v * 100f), MinSize, MaxSize);
                    Config.Save();
                }
            }
            catch (Exception e) { Log.LogWarning("The old crosshair scale was not carried over: " + e.Message); }
            ShowScoped = Config.Bind("Crosshair", "Show While Scoped", false, "Keeps the crosshair on while you look through a scope.");
            HitOn = Config.Bind("Crosshair", "Hit Color", false, "The crosshair turns the hit color for a moment when you hit someone.");
            HitTint = Config.Bind("Crosshair", "Hit Color Value", new Color(1f, 0.25f, 0.25f, 1f), "The color the crosshair turns when you hit someone.");
#if !DORSTH_BUNDLE   // of this mod's own window, which MONOLITH does not have
            MenuKey = Config.Bind("Keys", "Menu", KeyCode.F2, "Opens the crosshair menu.");
            MenuSpot = Config.Bind("Keys", "Menu Window", "0,0", "Where the menu window is, from the middle of the screen. Drag its top bar to move it, double-click the bar to center it.");
#endif

            try
            {
                var harmony = new Harmony(Guid);
                harmony.Patch(AccessTools.Method(typeof(Crosshair), "Update"), null, new HarmonyMethod(typeof(EzCrosshairPlugin), nameof(GameCrosshairPostfix)));
#if !DORSTH_BUNDLE
                harmony.Patch(AccessTools.Method(typeof(PauseManager), "Update"), new HarmonyMethod(typeof(EzCrosshairPlugin), nameof(PauseUpdatePrefix)));
                // escape closes the menu: that press doesn't also open the game's pause menu (in a map) or its menu
                // panel (on the home screen)
                harmony.Patch(AccessTools.Method(typeof(PauseManager), "Menu"), new HarmonyMethod(typeof(EzCrosshairPlugin), nameof(EscapePrefix)));
                harmony.Patch(AccessTools.Method(typeof(WindowPositionTween), "Update"), new HarmonyMethod(typeof(EzCrosshairPlugin), nameof(EscapePrefix)));
#endif
            }
            catch (Exception e) { Log.LogError("Couldn't hide the game's crosshair: " + e); }

            // a changed setting is shown at once (the crosshair is otherwise only gone over when something changed)
            Config.SettingChanged += (sender, e) => { Overlay.Dirty = true; };

            // these run on this plugin's own object (the one BepInEx keeps for its mods)
            _overlay = gameObject.AddComponent<Overlay>();
#if !DORSTH_BUNDLE
            gameObject.AddComponent<Menu>();

            if (Chainloader.PluginInfos.ContainsKey(ModMenuGuid))
            {
                try { ModMenuPage(Config); }
                catch (Exception e) { Log.LogWarning("Mod Menu page failed: " + e.Message); }
            }
#endif
        }

        // STREPLAY's replays and renders show this crosshair. STREPLAY is not referenced: its parts are found by name,
        // once, after every mod has loaded, and only when it is installed. Without it nothing is hooked, and "is a
        // replay playing" is answered no without a call.
        private static Overlay _overlay;
        private static Func<bool> _replay;
        internal static bool Replay { get { return _replay != null && _replay(); } }

        private void Start()
        {
            if (!Chainloader.PluginInfos.ContainsKey("1nf.streplay")) return;
            try
            {
                MethodInfo active = AccessTools.PropertyGetter(AccessTools.TypeByName("Streplay.ReplayPlayer"), "Active");
                MethodInfo bind = AccessTools.Method(AccessTools.TypeByName("Streplay.HudReplay"), "Bind");
                if (active == null || !active.IsStatic || bind == null) throw new Exception("its replay player is not built as expected");
                new Harmony(Guid + ".replays").Patch(bind, prefix: new HarmonyMethod(typeof(EzCrosshairPlugin), nameof(ReplayBound)));
                _replay = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), active);
                Log.LogInfo("STREPLAY replays show this crosshair.");
            }
            catch (Exception e) { Log.LogWarning("STREPLAY replays show the game's crosshair: " + e.Message); }
        }

        // STREPLAY shows in a replay what exists when it binds the HUD: just before that the crosshair is set up.
        private static void ReplayBound()
        {
            try { _overlay.ForReplay(); }
            catch (Exception e) { WarnOnce("Replay crosshair: " + e.Message); }
        }

#if !DORSTH_BUNDLE
        // Everything is set in the crosshair menu, so Mod Menu only shows the key that opens it. Only touched when
        // Mod Menu is installed.
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ModMenuPage(ConfigFile config)
        {
            var hide = new List<ConfigEntryBase>();
            foreach (var kv in config) if (kv.Value != MenuKey) hide.Add(kv.Value);
            ModMenu.Api.ModMenuCustomisation.HideEntries(hide);
        }

        // Menu open: the game stays paused, so your view doesn't turn with the mouse. Its pause script would set that
        // back and lock the cursor every frame, so it waits while the menu is open (like the STRAFTH menu does).
        private static bool PauseUpdatePrefix(PauseManager __instance)
        {
            if (!Menu.IsOpen) return true;
            __instance.pause = true;
            if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
            if (!Cursor.visible) Cursor.visible = true;
            return false;
        }

        private static bool EscapePrefix() { return !Menu.IsOpen && !Menu.SwallowEscape; }
#endif

        // After the game picks its crosshair for the frame: see-through while ours is on (its scope image stays).
        // The image itself stays switched on. The game's pause script switches it back on every frame, so switching it
        // off here meant off and on again each frame, and the whole HUD was laid out and redrawn each frame for it.
        private static bool _hidGame;

        /// <summary>Whether a crosshair of this mod is shown in place of the game's.</summary>
        internal static bool Ours
        {
#if DORSTH_BUNDLE
            get { return Pick.Value != Custom.Game; }
#else
            get { return On.Value; }
#endif
        }

        private static void GameCrosshairPostfix(Crosshair __instance)
        {
            var image = __instance.image;
            if (image == null) return;
            CanvasRenderer r = image.canvasRenderer;
            if (Ours)
            {
                _hidGame = true;
                if (r.GetAlpha() != 0f) r.SetAlpha(0f);
            }
            else if (_hidGame)
            {
                _hidGame = false;
                if (r.GetAlpha() == 0f) r.SetAlpha(1f);
            }
        }
    }

#if DORSTH_BUNDLE
    /// <summary>In MONOLITH the crosshairs are PNG files in a folder, each one a choice named after its file: the ones that
    /// come with it (written there once, from the pictures in the dll) and any you add. One picture pixel is one screen
    /// pixel at size 100, and the color setting tints it (white keeps the picture's own colors).</summary>
    internal static class Custom
    {
        internal const int Largest = 256;
        private const int FirstOnes = 12;   // the crosshairs MONOLITH had until 2.9.5
        internal static readonly Dictionary<string, string> Files = new Dictionary<string, string>();
        internal const string Game = "Default";   // the choice that leaves the game's own crosshair on
        internal static string[] All = WithGame(EzCrosshairPlugin.Names);

        private static string[] WithGame(IEnumerable<string> names) { return new[] { Game }.Concat(names.Where(n => n != Game)).ToArray(); }
        // next to the dll, like the sound folders (a dll loose in plugins: plugins\MONOLITH)
        internal static string Folder { get { return _folder ?? (_folder = Mine()); } }
        private static string _folder;
        // where the crosshairs were until 2.9.5, whatever folder the dll was in: your own there are still read
        private static string Old { get { return System.IO.Path.Combine(Paths.PluginPath, "MONOLITH", "Crosshairs"); } }

        private static string Mine()
        {
            string dll = typeof(Custom).Assembly.Location, dir = System.IO.Path.GetDirectoryName(dll);
            if (string.Equals(System.IO.Path.GetFullPath(dir).TrimEnd('\\', '/'), System.IO.Path.GetFullPath(Paths.PluginPath).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase))
                dir = System.IO.Path.Combine(dir, System.IO.Path.GetFileNameWithoutExtension(dll));
            return System.IO.Path.Combine(dir, "Crosshairs");
        }

        private static string File(string name) { return System.IO.Path.Combine(Folder, name + ".png"); }

        // A picture larger than Largest, made that size when it is loaded: each new pixel is the average of the
        // pixels it stands for, their colors weighed by how solid they are (a see-through pixel has no color to add).
        internal static Texture2D Shrunk(Texture2D big)
        {
            int W = big.width, H = big.height;
            float k = (float)Largest / Mathf.Max(W, H);
            int w = Mathf.Max(1, Mathf.RoundToInt(W * k)), h = Mathf.Max(1, Mathf.RoundToInt(H * k));
            Color32[] from = big.GetPixels32(); var to = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int x0 = x * W / w, x1 = (x + 1) * W / w, y0 = y * H / h, y1 = (y + 1) * H / h;
                    long r = 0, g = 0, b = 0, a = 0;
                    for (int v = y0; v < y1; v++)
                        for (int u = x0; u < x1; u++) { Color32 p = from[v * W + u]; r += p.r * p.a; g += p.g * p.a; b += p.b * p.a; a += p.a; }
                    if (a > 0) to[y * w + x] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / ((x1 - x0) * (y1 - y0))));
                }
            var small = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = big.name };
            small.SetPixels32(to); small.Apply();
            UnityEngine.Object.Destroy(big);
            return small;
        }

        internal static void Read()
        {
            try
            {
                System.IO.Directory.CreateDirectory(Folder);
                // The crosshairs that come with MONOLITH are files like any other: one you delete stays gone. Each is
                // written once, and .built-in lists the ones that were, so one added in a later version still shows up
                // (a folder from before that list had the first 12). With none of them there (the folder was emptied,
                // or made by hand) they are all written again, or the list would hold only your own.
                string mark = System.IO.Path.Combine(Folder, ".built-in");
                var written = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                if (EzCrosshairPlugin.Names.Concat(EzCrosshairPlugin.Renamed.Keys).Any(n => System.IO.File.Exists(File(n))))
                {
                    if (System.IO.File.Exists(mark)) written.UnionWith(System.IO.File.ReadAllLines(mark));
                    else for (int i = 0; i < FirstOnes; i++) written.Add(EzCrosshairPlugin.Names[i]);
                }
                foreach (var r in EzCrosshairPlugin.Renamed)
                    if (written.Remove(r.Key))
                    {
                        written.Add(r.Value);
                        if (System.IO.File.Exists(File(r.Key)) && !System.IO.File.Exists(File(r.Value))) System.IO.File.Move(File(r.Key), File(r.Value));
                    }
                int added = 0;
                foreach (string n in EzCrosshairPlugin.Names)
                    if (written.Add(n) && !System.IO.File.Exists(File(n))) { System.IO.File.WriteAllBytes(File(n), Convert.FromBase64String(Images.Get(n))); added++; }
                System.IO.File.WriteAllLines(mark, written);
                if (added > 0) EzCrosshairPlugin.Log.LogInfo("Wrote " + added + (added == 1 ? " crosshair" : " crosshairs") + " that came with MONOLITH into " + Folder + ".");
                var found = new List<string>(System.IO.Directory.GetFiles(Folder, "*.png"));
                int old = 0;
                if (!string.Equals(System.IO.Path.GetFullPath(Old), System.IO.Path.GetFullPath(Folder), StringComparison.OrdinalIgnoreCase) && System.IO.Directory.Exists(Old))
                {
                    var here = new HashSet<string>(found.Select(System.IO.Path.GetFileNameWithoutExtension), StringComparer.OrdinalIgnoreCase);
                    foreach (string f in System.IO.Directory.GetFiles(Old, "*.png"))
                        if (here.Add(System.IO.Path.GetFileNameWithoutExtension(f))) { found.Add(f); old++; }
                }
                found.Sort((a, b) => StringComparer.OrdinalIgnoreCase.Compare(System.IO.Path.GetFileName(a), System.IO.Path.GetFileName(b)));
                foreach (string f in found)
                {
                    string name = System.IO.Path.GetFileNameWithoutExtension(f);
                    if (name.Length > 0) Files[name] = f;
                }
                // the ones that came with it first, in their own order; then yours by name
                var all = EzCrosshairPlugin.Names.Where(Files.ContainsKey).ToList();
                int own = Files.Count - all.Count;
                all.AddRange(Files.Keys.Except(all).ToList());
                if (all.Count > 0) All = WithGame(all);   // an empty folder: the ones in the dll
                EzCrosshairPlugin.Log.LogInfo(all.Count + " crosshairs in " + Folder + (own > 0 ? " (" + own + " of your own)" : "") + (old > 0 ? ", " + old + " of them from " + Old : "") + ".");
            }
            catch (Exception e) { EzCrosshairPlugin.Log.LogWarning("The crosshair folder was not read, the built-in ones are used: " + e.Message); }
        }
    }
#endif

    /// <summary>The crosshair pictures, loaded once each.</summary>
    internal static class Pictures
    {
        private static readonly Dictionary<string, Texture2D> Loaded = new Dictionary<string, Texture2D>();

        public static Texture2D Get(string name)
        {
            Texture2D tex;
            if (Loaded.TryGetValue(name, out tex)) return tex;
            tex = null;
            try
            {
#if DORSTH_BUNDLE
                string file;
                if (Custom.Files.TryGetValue(name, out file))
                {
                    // exactly as the pictures in the dll are loaded: sharp, and without smaller copies (the game's texture quality
                    // setting would draw it from a half-size one)
                    tex = Load(name, System.IO.File.ReadAllBytes(file));
                    if (tex == null) EzCrosshairPlugin.Log.LogWarning("Crosshair " + name + " not used: not a picture this can read.");
                    else if (tex.width > Custom.Largest || tex.height > Custom.Largest)
                    {
                        // a large picture is a drawing or a photo, not pixels set by hand: it is drawn smooth
                        tex = Custom.Shrunk(tex);
                        tex.filterMode = FilterMode.Bilinear; UnityEngine.Object.DontDestroyOnLoad(tex);
                    }
                    Loaded[name] = tex;
                    return tex;
                }
#endif
                string data = Images.Get(name);
                if (data != null) tex = Load(name, Convert.FromBase64String(data));
                else EzCrosshairPlugin.Log.LogWarning("No crosshair called " + name);
            }
            catch (Exception e) { EzCrosshairPlugin.Log.LogError("Couldn't load crosshair " + name + ": " + e.Message); }
            Loaded[name] = tex;
            return tex;
        }

        // sharp pixels, kept across scenes; null when the bytes are not a picture
        private static Texture2D Load(string name, byte[] png)
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "ezCrosshair " + name };
            if (!ImageConversion.LoadImage(tex, png)) { UnityEngine.Object.Destroy(tex); return null; }
            tex.filterMode = FilterMode.Point; UnityEngine.Object.DontDestroyOnLoad(tex);
            return tex;
        }
    }

    /// <summary>The crosshair itself: a canvas over the game with one image in the middle of the screen.</summary>
    internal sealed class Overlay : MonoBehaviour
    {
        private GameObject _root;
        private Canvas _canvas;
        private RawImage _image;
        private string _shown;
        private float _scale = -1f;
        private int _screenW, _screenH;

        private void Make()
        {
            _root = new GameObject("ezCrosshair");
            DontDestroyOnLoad(_root);
            _canvas = _root.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.pixelPerfect = true;
            _canvas.sortingOrder = 1;
            var node = new GameObject("Crosshair", typeof(RectTransform));
            node.transform.SetParent(_root.transform, false);
            _image = node.AddComponent<RawImage>();
            _image.raycastTarget = false;
            var rt = _image.rectTransform;
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            _image.enabled = false;
            _shown = null;
        }

        // Asking the engine about a dozen things every frame (the game canvas' order, the picture, the color, the scale,
        // the screen size) cost about 3 microseconds a frame, measured in a match. So a frame only works out
        // whether the crosshair shows; the rest is done when something changed (a setting, the hit color going on or off,
        // the crosshair appearing) and looked at again 16 frames later at most (the screen size, the game canvas' order).
        internal static bool Dirty = true;
        private bool _showing, _flash;
        private int _tick;
        // In a STREPLAY replay the crosshair is set up in one frame (it counts as shown, though there is no player),
        // and from then on STREPLAY alone decides when it shows and in which color: the hit color flashes are in the
        // recording. STREPLAY's binding of the HUD asks for that frame (EzCrosshairPlugin.ReplayBound).
        private bool _replay;
        internal void ForReplay() { _replay = false; LateUpdate(); }

        private void LateUpdate()
        {
            bool replay = EzCrosshairPlugin.Replay;
            if (replay) { if (_replay) return; _replay = true; }
            else if (_replay) { _replay = false; _showing = true; Dirty = true; }   // back in the game: looked at again from scratch
            Hits.Watch();
            bool show = replay || ShouldShow();
            if (_image == null)
            {
                if (!show) return;
                Make();
                _showing = false;
            }
            if (show != _showing)
            {
                _showing = show;
                _image.enabled = show;
                if (show) Dirty = true;
            }
            if (!show) return;
            bool flash = Hits.Flashing();
            if (flash != _flash) { _flash = flash; Dirty = true; }
            if ((++_tick & 15) == 0) Dirty = true;
            if (!Dirty) return;
            Dirty = false;

            // drawn just above the game's own crosshair, under any menu the game puts on top of it
            Crosshair c = Crosshair.Instance;   // a replay can have none
            Canvas game = c != null && c.image != null ? c.image.canvas : null;
            int order = game != null ? game.rootCanvas.sortingOrder : 0;
            if (_canvas.sortingOrder != order) _canvas.sortingOrder = order;

            Texture2D tex = Pictures.Get(EzCrosshairPlugin.Pick.Value);
            if (tex == null) { _image.enabled = false; _showing = false; return; }
            if (_image.texture != tex) _image.texture = tex;
            Color tint = EzCrosshairPlugin.Shade(flash);
            if (_image.color != tint) _image.color = tint;

            // the bottom left corner on a whole pixel, drawn without smoothing: the pixel art stays sharp
            float scale = EzCrosshairPlugin.Factor;
            if (_shown != EzCrosshairPlugin.Pick.Value || scale != _scale || Screen.width != _screenW || Screen.height != _screenH)
            {
                _shown = EzCrosshairPlugin.Pick.Value;
                _scale = scale;
                _screenW = Screen.width;
                _screenH = Screen.height;
                Vector2Int size = ScreenSize(tex, scale);
                int w = size.x, h = size.y;
                var rt = _image.rectTransform;
                float factor = _canvas.scaleFactor > 0f ? _canvas.scaleFactor : 1f;
                rt.sizeDelta = new Vector2(w, h) / factor;
                rt.anchoredPosition = new Vector2(Corner(Screen.width, w), Corner(Screen.height, h)) / factor;
            }
        }

        // How Quake Live's qlfix places its crosshair: the size and the corner are whole screen pixels, rounded half up,
        // so a 1 pixel line stays 1 pixel and nothing sits on half a pixel. A picture of an odd size is then half a
        // pixel off the middle of a screen of an even size, as in qlfix, rather than blurred.
        public static Vector2Int ScreenSize(Texture2D tex, float scale)
        {
            return new Vector2Int(Mathf.FloorToInt(tex.width * scale + 0.5f), Mathf.FloorToInt(tex.height * scale + 0.5f));
        }

        private static float Corner(int screen, int size) { return Mathf.Floor(screen * 0.5f - size * 0.5f + 0.5f); }

        private static bool ShouldShow()
        {
            if (!EzCrosshairPlugin.Ours) return false;
            Crosshair c = Crosshair.Instance;
            if (c == null || c.image == null || !c.isActiveAndEnabled || c.player == null) return false;
            // the game's HUD switched off (its canvas or the crosshair's object): ours goes with it
            if (c.image.canvas == null || !c.image.canvas.isActiveAndEnabled) return false;
            if (InMainMenu()) return false;
            // the game's own check: a main camera means you're dead or watching, no crosshair then
            if (Camera.main != null) return false;
            // looking through a scope: the game swaps its crosshair for the scope then
            bool scoped = c.canScopeAim && c.aimCrosshair != null && c.player.isAiming && c.image.sprite == c.invisibleCrosshair;
            return !scoped || EzCrosshairPlugin.ShowScoped.Value;
        }

        // which scene is the active one is read when it changes (the engine says so), not asked every frame
        private static bool _sceneHooked, _mainMenu;

        public static bool InMainMenu()
        {
            if (!_sceneHooked)
            {
                _sceneHooked = true;
                _mainMenu = SceneManager.GetActiveScene().name == "MainMenu";
                SceneManager.activeSceneChanged += (from, to) => { _mainMenu = to.name == "MainMenu"; };
            }
            return _mainMenu;
        }
    }

    /// <summary>
    /// A hit on someone: the game puts its hit marker on the screen (a copy of the gun's hitMarker under the pause
    /// manager) for every weapon, so a new one there is a hit. The crosshair then shows the hit color for a moment.
    /// </summary>
    internal static class Hits
    {
        private static readonly Type[] Holders = { typeof(Weapon), typeof(PredictedProjectile), typeof(ProximityMine), typeof(ShrapnelBallistic) };

        private static void ReadNames()
        {
            foreach (var type in Holders)
            {
                var f = type.GetField("hitMarker", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (f == null) continue;
                foreach (var o in Resources.FindObjectsOfTypeAll(type))
                {
                    var g = o != null ? f.GetValue(o) as GameObject : null;
                    if (g != null) MarkerNames.Add(g.name + "(Clone)");
                }
            }
        }

        private const float Flash = 0.2f;
        private static float _until = -1f;
        private static readonly HashSet<string> MarkerNames = new HashSet<string>();
        private static readonly HashSet<string> NotMarkers = new HashSet<string>();
        private static bool _hooked;
        private static float _namesAt = -100f;
        private static int _lastId;

        public static bool Flashing() { return EzCrosshairPlugin.HitOn.Value && Time.unscaledTime < _until; }

        public static void Watch()
        {
            if (!EzCrosshairPlugin.HitOn.Value) return;
            try
            {
                var pm = PauseManager.Instance;
                if (pm == null) return;
                Transform t = pm.transform;
                int n = t.childCount;
                if (n == 0) return;
                // a new marker goes last
                Transform last = t.GetChild(n - 1);
                int id = last.GetInstanceID();
                if (id == _lastId) return;
                _lastId = id;
                string name = last.name;
                if (!name.EndsWith("(Clone)", StringComparison.Ordinal)) return;
                if (!_hooked) { _hooked = true; SceneManager.sceneLoaded += (sc, m) => NotMarkers.Clear(); }
                // the hit markers' names, from everything loaded that has one (guns, grenades, mines, rockets). Read again
                // when something new shows up that isn't one yet: a gun loaded after the last read.
                // Every new thing under the pause manager that is not a hit marker (a chat line, a kill line) would start that
                // read again, and the read looks through everything loaded, four times: a few milliseconds each time. So a
                // name that turned out not to be a marker is remembered until the next map.
                if (!MarkerNames.Contains(name))
                {
                    if (NotMarkers.Contains(name) || Time.unscaledTime - _namesAt <= 0.5f) return;
                    _namesAt = Time.unscaledTime;
                    ReadNames();
                    if (!MarkerNames.Contains(name)) { NotMarkers.Add(name); return; }
                }
                _until = Time.unscaledTime + Flash;
            }
            catch (Exception e) { EzCrosshairPlugin.WarnOnce("Hit color: " + e.Message); }
        }
    }
}

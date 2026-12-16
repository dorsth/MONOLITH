// KillfeedIcons - a STRAFTAT mod (BepInEx 5) by clodcan, icons included, made part of MONOLITH by Dorsth.
//
// A kill in the feed reads killer, weapon icon, victim, in place of the game's sentence. Only on your own screen.
// No per-frame code: a line is changed once, when the game writes it.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

[assembly: AssemblyTitle("KillfeedIcons")]
[assembly: AssemblyVersion("1.0.6.0")]
[assembly: StraftatMod(isVanillaCompatible: true)]

namespace KillfeedIcons
{
    // clodcan's own id, so the icon color from the separate mod carries over, and BepInEx skips one when both are installed
    [BepInPlugin("KillfeedIcons", "Killfeed Icons", "1.0.6")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private static ManualLogSource Log;
        internal static ConfigEntry<bool> On;
        internal static ConfigEntry<Color> IconColor;

        private void Awake()
        {
            Log = Logger;
            On = Config.Bind("General", "Enabled", false, "Weapon icons in the killfeed, the killer on the left and the victim on the right.");
            IconColor = Config.Bind("General", "IconColor", Color.white, "The color of the icons.");
            try
            {
                var harmony = new Harmony(Info.Metadata.GUID);
                var after = new HarmonyMethod(typeof(Plugin), nameof(Written));
                harmony.Patch(AccessTools.Method(typeof(MatchLogs), "RpcLogic___RpcSendChatLineToAllObservers_3615296227"), postfix: after);
                harmony.Patch(AccessTools.Method(typeof(MatchLogs), "WriteLocalLog"), postfix: after);
                harmony.Patch(AccessTools.Method(typeof(MatchLogsOffline), "WriteLog"), postfix: after);
            }
            catch (Exception e) { Log.LogWarning("The killfeed stays as the game has it: " + e.Message); }
        }

        // loaded at the start or when it is turned on, so the first kill does not wait for it
        private void Start() { if (On.Value) Load(); On.SettingChanged += (s, e) => { if (On.Value) Load(); }; }

        // the line on the screen is changed, not the text the game was given: that one other mods and the log read
        private static void Written(Transform ___parentForChatLines)
        {
            if (!On.Value) return;
            try
            {
                TMP_Text line = ___parentForChatLines.GetChild(___parentForChatLines.childCount - 1).GetComponentInChildren<TMP_Text>();
                string text = Icons(line.text);
                if (text == null) return;
                line.spriteAsset = _icons;
                line.text = text;
            }
            catch (Exception e) { Log.LogWarning("A line of the killfeed stays as it was: " + e.Message); }
        }

        private static readonly Regex Kill = new Regex(@"^(<color=.*</color>) was ([\w ]+?) with (?:an?|the) +(?:<color=white>(.+?)</color>|(Bublee)) by (<color=.*</color>)$");
        private static readonly Regex Suicide = new Regex(@"^(<color=.*</color>) commited suicide$");
        private static readonly Regex ColorTag = new Regex(@"<color=[^>]*>");

        /// <summary>A kill as names and icons, or null for a line that is not one.</summary>
        internal static string Icons(string line)
        {
            line = line.Replace("<b>", "").Replace("</b>", "");
            Match kill = Kill.Match(line), suicide = kill.Success ? null : Suicide.Match(line);
            if (!kill.Success && !suicide.Success) return null;
            Load();
            if (Index.Count == 0) return null;
            // a tag left open in a name does not turn the rest of the line
            const string plain = " <rotate=0><voffset=0><size=100%>";
            if (!kill.Success) return Victim(suicide.Groups[1].Value) + plain + Icon("skull");
            string how = kill.Groups[2].Value, weapon = kill.Groups[3].Value + kill.Groups[4].Value;
            return ColorTag.Replace(kill.Groups[5].Value, "<color=#A8BAFF>") + plain + (Icon(kill.Groups[4].Success ? "bubblee" : weapon) ?? "<color=white>" + weapon.Trim() + "</color>")
                + (how.Contains("noscope") ? " " + Icon("noscope") : "") + (how.Contains("headshot") || how.Contains("beheaded") ? " " + Icon("headshot") : "") + " " + Victim(kill.Groups[1].Value);
        }

        private static string Victim(string name) { return ColorTag.Replace(name, "<color=#FF9376>"); }

        private static string Icon(string name)
        {
            return Index.TryGetValue(Plain(name), out int i) ? "<sprite=" + i + " color=#" + ColorUtility.ToHtmlStringRGBA(IconColor.Value) + ">" : null;
        }

        // the game writes one weapon as HK G11 and HK_G11
        private static string Plain(string name) { return new string(name.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant(); }

        private static readonly Dictionary<string, int> Index = new Dictionary<string, int>();
        private static TMP_SpriteAsset _icons;

        // the PNGs of the KillfeedIcons folder next to the dll, put in one picture. A file has the name of its weapon
        private static void Load()
        {
            if (_icons != null) return;
            Index.Clear();
            _icons = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            _icons.hideFlags = HideFlags.HideAndDontSave;
            // without a version TextMesh Pro takes it for one from before 1.1.0 and converts it, which empties it
            AccessTools.Field(typeof(TMP_SpriteAsset), "m_Version").SetValue(_icons, "1.1.0");
            string folder = Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), "KillfeedIcons");
            string[] files = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.png") : new string[0];
            if (files.Length == 0) { Log.LogWarning("The killfeed stays as the game has it: no icons in " + folder); return; }
            var pictures = new Texture2D[files.Length];
            for (int i = 0; i < files.Length; i++) { pictures[i] = new Texture2D(2, 2, TextureFormat.RGBA32, false); pictures[i].LoadImage(File.ReadAllBytes(files[i])); }
            var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            Rect[] spots = sheet.PackTextures(pictures, 2, 4096, true);
            _icons.spriteSheet = sheet;
            _icons.material = new Material(Shader.Find("TextMeshPro/Sprite")) { mainTexture = sheet, hideFlags = HideFlags.HideAndDontSave };
            for (int i = 0; i < files.Length; i++)
            {
                Destroy(pictures[i]);
                int x = Mathf.RoundToInt(spots[i].x * sheet.width), y = Mathf.RoundToInt(spots[i].y * sheet.height), w = Mathf.RoundToInt(spots[i].width * sheet.width), h = Mathf.RoundToInt(spots[i].height * sheet.height);
                var glyph = new TMP_SpriteGlyph((uint)i, new GlyphMetrics(w, h, 0f, h * 0.75f, w), new GlyphRect(x, y, w, h), 1f, 0);
                string name = Plain(Path.GetFileNameWithoutExtension(files[i]));
                _icons.spriteGlyphTable.Add(glyph);
                _icons.spriteCharacterTable.Add(new TMP_SpriteCharacter(0xE000 + (uint)i, glyph) { name = name });
                Index[name] = i;
            }
            _icons.UpdateLookupTables();
        }
    }
}

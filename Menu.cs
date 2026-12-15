// MONOLITH - its own menu. Dorsth was here.
//
// Look: a text-mode screen in the manner of Far Manager. One fixed-width font, two framed panels, a dark palette, the
// cursor as a bar, a key bar along the bottom. Chosen because it is about the cheapest thing a menu can be: a few
// rectangles and one line of text per row, drawn only while the menu is open (the script that draws is switched off
// when it closes; what stays is one key check a frame).
//
// Structure: the STRAFTH menu's. Categories in a list on the left, a page of rows on the right; a row is a setting
// or a link to a page below it; the page's path is in the frame's title; back goes one page up; a search reads
// every setting. What is on which page is in Layout.cs.
//
// Keys: W/S (or up/down) move, A/D (or left/right) change a value (shift: ten steps), E opens, flips or edits, R (or
// del) puts the default back, Q goes back, tab switches panel, / searches, escape leaves an edit, the search, then the menu.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Monolith
{
    /// <summary>Always on: one key check a frame. Everything else lives in BundleMenu, which is off while the menu is closed.</summary>
    internal sealed class MenuKeyWatch : MonoBehaviour
    {
        private void Update()
        {
            BundleMenu m = BundleMenu.I;
            if ((object)m == null) return;
            if (BundleMenu.EscHeld) BundleMenu.EscTick();
            if (BundleMenu.Opened)
            {
                m.Hold();
                // the menu's own key closes it (not while a key is being picked or something is being typed)
                if (BundleMenu.KeyDown(BundleMenu.Key.Value) && !m.Busy) m.Close();
                return;
            }
            if (!BundleMenu.KeyDown(BundleMenu.Key.Value) || BundleMenu.GameTyping()) return;
            m.Open();
        }
    }

    internal sealed partial class BundleMenu : MonoBehaviour
    {
        internal static BundleMenu I;
        internal static ConfigEntry<KeyCode> Key;
        /// <summary>Open or not, kept here so nothing has to ask the engine.</summary>
        internal static bool Opened;
        internal bool Busy { get { return _capture || _editRow != null || _searching || _bindRow != null || _pop != null; } }

        /// <summary>Settings that have no use in this menu (a mod's own menu key, where its window was).</summary>
        internal static readonly HashSet<ConfigEntryBase> Hidden = new HashSet<ConfigEntryBase>();

        internal static bool KeyDown(KeyCode k)
        {
            if (k == KeyCode.None) return false;
            try { return UnityInput.Current.GetKeyDown(k); } catch { return Input.GetKeyDown(k); }
        }

        // One row failing (often a setting of another mod) must not take the menu down. It is written to the log,
        // once for each different failure: the menu is drawn every frame.
        private static readonly HashSet<string> Warned = new HashSet<string>();
        internal static void Warn(string what, Exception e)
        {
            if (Warned.Add(what + ": " + e.Message)) BundlePlugin.Log.LogWarning("Menu, " + what + ": " + e.Message);
        }

        // A value typed in the menu goes into the setting. Text the setting does not take is dropped, as when typing letters into a number.
        // A percent row's typed number is a percent of the game's: 150 is 1.5.
        private static void SetTyped(MenuRow row, string typed)
        {
            float pc;
            if (!row.Percent) SetTyped(row.Entry, typed);
            else if (float.TryParse(typed.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out pc)) SetTyped(row.Entry, (pc / 100f).ToString("0.###", CultureInfo.InvariantCulture));
        }

        private static void SetTyped(ConfigEntryBase entry, string typed)
        {
            try { entry.SetSerializedValue(entry.SettingType == typeof(Color) ? typed.TrimStart('#') : typed); }
            catch (Exception) { }
        }

        private List<MenuPage> _cats;
        private int _cat;
        private MenuPage _page;
        private bool _inNav = true;
        private readonly List<MenuRow> _vis = new List<MenuRow>();

        // an edit in progress
        private MenuRow _editRow;
        private string _edit;
        // the value a field opened with, not typed over yet: grey, and the first character typed replaces it, as in Far
        private bool _editFresh;
        private bool _capture;
        // a key being set by pressing it (read from the input system: it knows mouse buttons and the wheel too)
        private MenuRow _bindRow;
        private int _bindEnd = -10;
        // a row that wants E twice, and the line a row's action gave back
        private MenuRow _armed;
        private bool _armedByClick, _clicking;
        private string _say;
        private float _sayUntil;
        private void Say(string s) { _say = s; _sayUntil = Time.unscaledTime + 8f; }
        private bool _searching;
        private string _query = "";
        private MenuPage _searchPage;

        private bool _pauseBefore;
        private int _openFrame = -10, _modeFrame = -10;
        private bool _bindEnterUp;
        private GameObject _block;
        private static int _escFrame = -10;
        internal static bool EscHeld;

        /// <summary>The escape that closed the menu is over once the key is up.</summary>
        internal static void EscTick()
        {
            if (Time.frameCount - _escFrame <= 1) return;
            bool down; try { down = UnityInput.Current.GetKey(KeyCode.Escape); } catch { down = Input.GetKey(KeyCode.Escape); }
            if (!down) EscHeld = false;
        }

        private void Awake()
        {
            I = this; enabled = false; useGUILayout = false;
            // a map or the main menu loading while it is open: shut, and the pause it forced is taken back (the game
            // does not work it out again in the main menu)
            SceneManager.activeSceneChanged += (from, to) => { if (Opened) Close(); };
            MakeFont(FontSize);
        }

        // what the help says when it is not about a row
        private string InfoText(int overCat, bool pageOn)
        {
            if (overCat >= 0) return Lang.T(_cats[overCat].Info);
            if (!pageOn) return Lang.T(_cats[_cat].Info);
            return _searching && _query.Length > 0 ? Lang.T("Nothing found.") : "";
        }

        // ---- open and close

        internal void Open()
        {
            if (Opened) return;
            if (_cats == null) MakePages();
            if (_cats.Count == 0) return;
            _cat = Mathf.Clamp(_cat, 0, _cats.Count - 1);
            if (_page == null) _page = _cats[_cat];
            PauseManager pm = PauseManager.Instance;
            _pauseBefore = pm != null && pm.pause;
            // the game ignores your mouse and keys while it thinks it is paused
            if (pm != null) pm.pause = true;
            _editRow = null; _capture = false; _searching = false; _litQuiet = true; _litMouse = false;
            _openFrame = Time.frameCount;
            Block(true);
            Opened = true; enabled = true; MenuHooks.HoldOtherChatPrefixes(); Updates.Covers(true);
        }

        internal void Close()
        {
            if (!Opened) return;
            if (_pop != null) PopClose(_pop.Palette);   // a color picked stays when the menu shuts
            LetGo();
            Opened = false; enabled = false; Updates.Covers(false);
            _editRow = null; _capture = false; _searching = false; _searchPage = null; _bindRow = null;
            Unhover();
            Block(false);
            PauseManager pm = PauseManager.Instance;
            if (pm != null) pm.pause = _pauseBefore;
        }

        // An unseen sheet over the whole screen while the menu is open, so a click in the menu does not also press a
        // button of the game that happens to be under it (the main menu's). Made the first time the menu opens.
        private void Block(bool on)
        {
            try
            {
                if (_block == null)
                {
                    if (!on) return;
                    _block = new GameObject("MonolithMenuBlock", typeof(Canvas), typeof(GraphicRaycaster));
                    _block.hideFlags = HideFlags.HideAndDontSave;
                    DontDestroyOnLoad(_block);
                    Canvas c = _block.GetComponent<Canvas>();
                    c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 32000;
                    var sheet = new GameObject("Sheet", typeof(Image));
                    sheet.transform.SetParent(_block.transform, false);
                    Image img = sheet.GetComponent<Image>();
                    img.color = new Color(0f, 0f, 0f, 0f); img.raycastTarget = true;
                    RectTransform rt = img.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
                }
                if (_block.activeSelf != on) _block.SetActive(on);
            }
            catch (Exception e) { Warn("the click shield", e); }
            Keyboard(on);
        }

        // The sheet stops the mouse, not the keyboard. The game's own windows are steered with the same keys as this menu
        // (Enter and Space press the button or switch that is picked there, the arrows and W A S D move to the next one or
        // move a slider), so every key pressed in here was also pressing things in a game window that happened to be open
        // or was left with something picked. While the menu is open the game's windows get no steering keys and nothing in
        // them is picked (a text box of the game that was being typed in is left). Put back as it was on closing.
        private EventSystem _keysOf; private bool _keysWere;

        private void Keyboard(bool menuOpen)
        {
            try
            {
                if (menuOpen)
                {
                    EventSystem es = EventSystem.current;
                    if (es == null || _keysOf != null) return;
                    _keysOf = es; _keysWere = es.sendNavigationEvents;
                    es.sendNavigationEvents = false;
                    es.SetSelectedGameObject(null);
                }
                else if (_keysOf != null)
                {
                    _keysOf.sendNavigationEvents = _keysWere;
                    _keysOf = null;
                }
            }
            catch { _keysOf = null; }
        }

        /// <summary>Every frame while open: the cursor stays free.</summary>
        internal void Hold()
        {
            if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
            if (!Cursor.visible) Cursor.visible = true;
        }

        internal static bool GameTyping()
        {
            EventSystem es = EventSystem.current;
            GameObject go = es != null ? es.currentSelectedGameObject : null;
            if (go != null)
            {
                TMP_InputField tmp = go.GetComponent<TMP_InputField>();
                if (tmp != null && tmp.isFocused) return true;
                InputField ui = go.GetComponent<InputField>();
                if (ui != null && ui.isFocused) return true;
            }
            PauseManager pm = PauseManager.Instance;
            return pm != null && pm.chatting && SceneManager.GetActiveScene().name != "MainMenu";
        }

        // ---- which rows of a page show right now, and where the cursor is among them

        private static bool Shows(MenuRow r)
        {
            if (r.Entry != null && Hidden.Contains(r.Entry)) return false;
            if (r.If == null) return true;
            try { return r.If(); } catch { return true; }
        }

        // what is in the way of setting a row, or null. A setting whose switch is off stays where it is, grey, as in Far
        private static string Needs(MenuRow r)
        {
            if (r.Needs == null) return null;
            // asked several times a frame, and the answer reads settings: kept until something may have changed
            if (r.NeedsAt == _stamp) return r.NeedsNow;
            r.NeedsAt = _stamp;
            try { return r.NeedsNow = r.Needs(); } catch { return r.NeedsNow = null; }
        }

        // a row the cursor can be on
        private static bool Picks(MenuRow r) { return r.Kind != RowKind.Header && Needs(r) == null; }

        private int Lay(MenuPage p)
        {
            _vis.Clear();
            if (p.Parent != null) _vis.Add(UpRow);
            foreach (MenuRow r in p.Rows) if (Shows(r)) _vis.Add(r);
            // a heading with nothing under it
            for (int i = _vis.Count - 1; i >= 0; i--)
                if (_vis[i].Kind == RowKind.Header && (i == _vis.Count - 1 || _vis[i + 1].Kind == RowKind.Header)) _vis.RemoveAt(i);
            // a blank row above a heading that has rows before it, so each group stands on its own
            for (int i = _vis.Count - 1; i > 0; i--)
                if (_vis[i].Kind == RowKind.Header) _vis.Insert(i, GapRow);
            int ci = p.Cur != null ? _vis.IndexOf(p.Cur) : -1;
            // the row the cursor was on went grey: as one that is gone
            if (ci >= 0 && !Picks(_vis[ci])) { p.Last = ci; ci = -1; }
            if (ci < 0 && _vis.Count > 0)
            {
                // a page opened for the first time: its first setting, never the ".." above it. The row the cursor was
                // on is gone or grey: the nearest row that can be picked
                bool first = p.Cur == null && p.Last == 0;
                int from = Mathf.Clamp(first && p.Parent != null ? 1 : p.Last, 0, _vis.Count - 1);
                for (int d = 0; d < _vis.Count && ci < 0; d++)
                {
                    int up = from - d, down = from + d;
                    bool upOk = up >= 0 && Picks(_vis[up]), downOk = down < _vis.Count && Picks(_vis[down]);
                    if (first ? downOk : !upOk && downOk) ci = down;
                    else if (upOk && !first) ci = up;
                }
                // a page with nothing to pick under its "..": the ".." then
                if (ci < 0 && Picks(_vis[0])) ci = 0;
                p.Cur = ci >= 0 ? _vis[ci] : null;
            }
            if (ci >= 0) p.Last = ci;
            return ci;
        }

        private MenuPage Current() { return _searching ? SearchPage() : _page; }

        private static readonly MenuRow UpRow = new MenuRow { Kind = RowKind.Up, Label = ".." };
        // the blank row above a heading: a heading without a name, so the cursor and the mouse pass over it as over one
        private static readonly MenuRow GapRow = new MenuRow { Kind = RowKind.Header, Label = "" };
        private MenuRow _dragRow; private Vector2 _lastMouse;
        // a long page gives its scroll bar a cell
        private int ColsFor() { return Mathf.RoundToInt((_pageR.width - 2 * _cw) / _cw) - 1 - (Scrolls ? 2 : 0); }

        // ---- drawing

        private bool _byMouse;
        private static Font _font, _fontBold;
        private static GUIStyle _st, _head, _small;   // _head: a title, a heading or the time; _small: a name that is a letter or two too long for its cell
        private static Texture2D _white, _dots;
        private static int _fontFor;
        private static bool _fontSaid, _consolas;
        // Colored text, kept by its color and its words, so the same words drawn again make no new text. Emptied when
        // it has grown large: what is typed in the search shows in a title.
        private static readonly Dictionary<string, Dictionary<string, string>> Colored = new Dictionary<string, Dictionary<string, string>>();
        private static string Rich(string color, string text)
        {
            Dictionary<string, string> of; string rich;
            if (!Colored.TryGetValue(color, out of)) Colored[color] = of = new Dictionary<string, string>();
            if (of.TryGetValue(text, out rich)) return rich;
            if (of.Count >= 128) of.Clear();
            return of[text] = "<color=" + color + ">" + Esc(text) + "</color>";
        }
        // one cell of the text grid in pixels, and the window and its two panels
        private float _cw, _ch, _cwSmall;
        private Rect _win, _navR, _pageR;
        // where the first category and the first row are: set when it is drawn, used by the mouse
        private float _navY0, _rowY0;
        // the categories top to bottom
        private float NavY(int i) { return _navY0 + i * _ch; }
        private int NavAt(Vector2 m)
        {
            if (!_navR.Contains(m)) return -1;
            int line = Mathf.FloorToInt((m.y - _navY0) / _ch);
            return line >= 0 && line < _cats.Count ? line : -1;
        }
        // the rows a page shows: its panel without the two rows of its frame
        private const int VisRows = PanelRows - 2;
        // The menu in cells. Across: 80. Down: a margin, the two panels, a gap, the help in its frame, a gap, the key bar.
        private const int Cols = 80, RowsHigh = 32, NavCols = 19;
        private const int PanelRows = RowsHigh - 4, KeyBarRows = 1;
        private const float TopMargin = 0.75f, SideMargin = 0.5f, BoxGap = 0.5f;
        private const int InfoRows = 3;
        // the help has a frame as wide as both panels, with this much of a row above and under its three lines
        private const float InfoPad = 0.3f;
        private const float WindowRows = TopMargin + PanelRows + BoxGap + InfoRows + 2f * InfoPad + BoxGap + KeyBarRows;
        // on the left, so the crosshair and your weapon stay in view while you change them: this share of the screen is left of it
        private const float ScreenLeft = 0.03f;

        // the STRAFTAT theme for Far (straftat-lobby, STRAFCOLORS), measured off Far with it: panel glass, gunmetal-sage
        // frames (lighter on the dropdowns), the active title on a mint badge, yellow column titles and keys
        private static readonly Color Back = new Color32(0x09, 0x0A, 0x05, 0xFF), Frame = new Color32(0x8F, 0xA5, 0x9B, 0xFF), Bar = new Color32(0x34, 0x45, 0x32, 0xFF),
            FrameDim = new Color32(0x6F, 0x85, 0x7B, 0xFF),
            BarDim = new Color32(0x13, 0x18, 0x10, 0xFF), Hover = new Color32(0x1A, 0x22, 0x17, 0xFF), KeyBar = new Color32(0x17, 0x1C, 0x13, 0xFF),
            Drop = new Color32(0x13, 0x18, 0x0F, 0xFF), Badge = new Color32(0xB4, 0xF6, 0xB7, 0xFF), Shadow = new Color(0f, 0f, 0f, 0.72f);
        private const string Txt = "#ADB3AC", Dim = "#909790", Hot = "#F0FC9D", Mint = "#B4F6B7", Val = "#FCFEF9", Head = "#8FA59B", Ink = "#070803", Unchanged = "#8F8F8E", Grey = "#646A64";

        private static int FontSize { get { return Mathf.Clamp(Mathf.RoundToInt(Screen.height / 60f), 11, 30); } }

        // Consolas first: every Windows PC has it, with a bold of its own, so the menu looks the same on all of them.
        // Cascadia Mono came first before, and where a PC had it its made-up bold came out much heavier. A PC
        // without Consolas (Linux) gets it from MONOLITH.font next to the dll, made by font/make.py; without that file
        // the next font it has, and no bold at all.
        // Made when the game starts: it takes about 40 ms, which was part of the long frame of the menu's first open.
        private static void MakeFont(int size)
        {
            if (_font != null) return;
            _consolas = Array.IndexOf(Font.GetOSInstalledFontNames(), "Consolas") >= 0;
            if (!_consolas && FontFile()) { _consolas = true; return; }
            _font = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Cascadia Mono", "Lucida Console", "Menlo", "Monaco", "Courier New", "DejaVu Sans Mono", "Liberation Mono" }, size);
        }

        private static bool FontFile()
        {
            string file = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(BundleMenu).Assembly.Location), "MONOLITH.font");
            AssetBundle b = System.IO.File.Exists(file) ? AssetBundle.LoadFromFile(file) : null;
            if (b == null) return false;
            Font regular = b.LoadAsset<Font>("regular"), bold = b.LoadAsset<Font>("bold");
            b.Unload(false);
            if (regular == null || bold == null) return false;
            _font = regular; _fontBold = bold;
            return true;
        }

        private void Style()
        {
            int size = FontSize;
            if (_st != null && _fontFor == size && _font != null) return;
            _fontFor = size;
            MakeFont(size);
            if (_white == null) { _white = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; _white.SetPixel(0, 0, Color.white); _white.Apply(); }
            _st = new GUIStyle { font = _font, fontSize = size, richText = true, wordWrap = false, alignment = TextAnchor.MiddleLeft, clipping = TextClipping.Clip };
            _st.normal.textColor = Color.white;
            // Consolas leaves more room above a capital than under it: one pixel up (at 1080p) puts a row's text in the middle of its bar
            _st.contentOffset = new Vector2(0f, -Mathf.Max(1f, Px(size / 18f)));
            _cw = _st.CalcSize(new GUIContent("MMMMMMMMMMMMMMMMMMMM")).x / 20f;
            _small = new GUIStyle(_st) { fontSize = Mathf.RoundToInt(size * 0.75f) };
            _cwSmall = _small.CalcSize(new GUIContent("MMMMMMMMMMMMMMMMMMMM")).x / 20f;
            _ch = Mathf.Ceil(size * 1.32f);
            if (!_consolas) { Middle(_st); Middle(_small); }
            _head = new GUIStyle(_st);
            if (_fontBold != null) _head.font = _fontBold; else if (_consolas) _head.fontStyle = FontStyle.Bold;
            float thin = _st.CalcSize(new GUIContent("iiiiiiiiiiiiiiiiiiii")).x / 20f;
            if (!_fontSaid)
            {
                _fontSaid = true;
                if (Mathf.Abs(thin - _cw) > 0.5f) BundlePlugin.Log.LogWarning("Menu font " + string.Join(", ", _font.fontNames) + " is not fixed-width (no such font was found on this PC): the columns will not line up.");
            }
        }

        // Capitals in the middle of a row, in a font other than Consolas. Unity puts the baseline at half the row and half of CalcSize's
        // height, rounded up, which is lower in some fonts than in others. A letter's box is a pixel larger than the letter.
        private void Middle(GUIStyle st)
        {
            CharacterInfo h;
            _font.RequestCharactersInTexture("H", st.fontSize); _font.GetCharacterInfo('H', out h, st.fontSize);
            float at = Mathf.Ceil((_ch + st.CalcSize(new GUIContent("H")).y) * 0.5f), want = Mathf.Floor((_ch + h.maxY - 1) * 0.5f);
            st.contentOffset = new Vector2(0f, want - at);
        }

        private void Fill(Rect r, Color c) { Color o = GUI.color; GUI.color = c; GUI.DrawTexture(r, _white); GUI.color = o; }

        // how thick a frame line is
        private float Thin { get { return Mathf.Max(1f, Px(_ch / 14f)); } }

        // cells of room on each side of text that sits in a frame line
        private const float FrameRoom = 1.5f;

        // a double frame, as the panels of a text-mode file manager have, drawn as lines (no gaps between rows);
        // a list that drops down inside a panel has one line, in the lighter sage
        private void Box(Rect r, string title, bool active, int lines = 2)
        {
            bool panel = lines == 2;
            Color c = panel ? FrameDim : Frame;
            float t = Thin, g = panel ? t * 2f : 0f;
            for (int k = 0; k < lines; k++) { float o = k * g; Outline(new Rect(r.x + o, r.y + o, r.width - 2 * o, r.height - 2 * o), c); }
            if (string.IsNullOrEmpty(title)) return;
            float w = (title.Length + 2f * FrameRoom) * _cw, x = Px(r.x + (r.width - w) * 0.5f);
            // the title of the panel that has the keys sits on a mint badge, as in the theme
            bool badge = active && panel;
            // a badge is a whole cell; a plain title only hides the frame under it, so the ground above stays
            if (badge) Fill(new Rect(x, r.y - _ch * 0.5f + g, w, _ch), Badge); else Fill(new Rect(x, r.y, w, _ch * 0.5f + g), Back);
            Label(new Rect(x + FrameRoom * _cw, r.y - _ch * 0.5f + g * 0.5f, w, _ch), Rich(badge ? Ink : panel ? Head : Txt, title), _head);
        }

        // text being typed, as Far shows it: bright once typed in, grey while it is still the value the field opened
        // with, and a blinking mint cursor after it. Far's cursor in insert mode is a bar along the bottom of the cell,
        // 15% of its height (CursorSize1 in its config.cpp); ▁, an eighth of the cell, is the nearest character
        private static string Typing(string text, bool fresh)
        {
            string cursor = Time.unscaledTime % 1f < 0.5f ? "<color=" + Mint + ">▁</color>" : " ";
            return "<color=" + (fresh ? Unchanged : Val) + ">" + Esc(text) + "</color>" + cursor;
        }

        // to the nearest whole pixel, a half always up: Mathf.Round takes a half to the even number, so two things half a
        // pixel apart could land a pixel apart or on each other
        private static float Px(float v) { return Mathf.Floor(v + 0.5f); }

        // text on whole pixels: a cell is not a whole number of pixels wide, and a letter drawn between two pixels blurs
        private static void Label(Rect r, string rich, GUIStyle st) { GUI.Label(new Rect(Px(r.x), Px(r.y), r.width, r.height), rich, st); }

        // a line of text, as far right as the menu's window goes
        private void Line(float x, float y, string rich) { Label(new Rect(x, y, _win.xMax - x, _ch), rich, _st); }

        // text in the middle of a double frame's bottom line, as Far puts its totals there: so many cells of it, on
        // what the frame stands on
        private void Footer(Rect r, string rich, int cells, Color ground)
        {
            float g = Thin * 2f, w = (cells + 2f * FrameRoom) * _cw, x = Px(r.x + (r.width - w) * 0.5f);
            Fill(new Rect(x, r.yMax - 2f * g, w, 2f * g), ground);   // over the frame's two lines only: a picture may end right above them
            Label(new Rect(x + FrameRoom * _cw, r.yMax - _ch * 0.5f - g * 0.5f - Thin, w, _ch), rich, _st);
        }

        // A long page has a scroll bar inside its right frame, as Far draws one beside text in a panel: ▲ on the first
        // row, ▼ on the last, a dotted track between them and the part shown as a solid block on it.
        private void ScrollBar(int top, int shown, int count) { ScrollBar(BarX(_pageR.xMax), _rowY0, top, shown, count, Back); }

        // where a scroll bar goes, in a frame whose outer edge is at right: the same gap (Gap) between the frame's inner
        // line and the bar, and between the bar and the rows.
        private const float BarW = 0.8f;
        private float Gap { get { return Px(_ch * 0.5f - Thin * 3f); } }
        private float BarX(float right) { return Px(right - Thin * 3f - Gap - _cw * BarW); }
        private bool Scrolls { get { return _vis.Count > VisRows; } }

        // a page's scroll bar, held with the mouse: the rows scroll to that height of the bar
        private bool _barHeld;
        private Rect PageBar() { return Scrolls ? new Rect(BarX(_pageR.xMax), _rowY0, _cw * BarW, VisRows * _ch) : new Rect(); }
        private void BarTo(MenuPage page, int ci, float y) { ScrollTo(page, ci, Mathf.RoundToInt(BarAt(PageBar(), y) * (_vis.Count - VisRows))); }

        // how far down a scroll bar's track (between its ▲ and ▼) y is, from 0 to 1
        private float BarAt(Rect bar, float y) { return Mathf.Clamp01((y - bar.y - _ch) / Mathf.Max(1f, bar.height - 2f * _ch)); }

        // the rows scroll, by the wheel or the scroll bar; the cursor, hidden while the mouse is in use, is kept on a
        // row in view when one there can hold it
        private void ScrollTo(MenuPage page, int ci, int top)
        {
            int n = _vis.Count; if (n == 0) return;
            page.Top = Mathf.Clamp(top, 0, Mathf.Max(0, n - VisRows));
            int c = Mathf.Clamp(Mathf.Max(ci, 0), page.Top, Mathf.Min(n - 1, page.Top + VisRows - 1)), pick = -1;
            for (int i = c; pick < 0 && i < n && i < page.Top + VisRows; i++) if (Picks(_vis[i])) pick = i;
            for (int i = c - 1; pick < 0 && i >= page.Top; i--) if (Picks(_vis[i])) pick = i;
            if (pick >= 0) { page.Cur = _vis[pick]; page.Last = pick; }
            _armed = null; _say = null;
        }

        // a scroll bar one cell wide at x, over the rows from y0 down (a page's, or a dropdown list's)
        private void ScrollBar(float x, float y0, int top, int shown, int count, Color under)
        {
            float h = shown * _ch, w = Px(_cw * BarW), ax = Px(x + (w - _cw) * 0.5f);
            Fill(new Rect(x, y0, w, h), under);
            Label(new Rect(ax, y0, _cw * 2f, _ch), "<color=" + Head + ">▲</color>", _st);
            Label(new Rect(ax, y0 + h - _ch, _cw * 2f, _ch), "<color=" + Head + ">▼</color>", _st);
            float ty = y0 + _ch, th = h - 2f * _ch;
            if (th <= 0f) return;
            // the track: dots, as Far's light shade character
            if (_dots == null)
            {
                _dots = new Texture2D(3, 3, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
                for (int i = 0; i < 9; i++) _dots.SetPixel(i % 3, i / 3, i == 4 ? Color.white : Color.clear);
                _dots.Apply();
            }
            // the dots centered across the bar (each 3 pixels holds one, on its middle pixel)
            float first = Mathf.Floor((w - (Mathf.Floor((w - 1f) / 3f) * 3f + 1f)) / 2f);
            Color was = GUI.color; GUI.color = FrameDim;
            GUI.DrawTextureWithTexCoords(new Rect(x, ty, w, th), _dots, new Rect((1f - first) / 3f, 0f, w / 3f, th / 3f));
            GUI.color = was;
            float bh = Mathf.Max(_ch * 0.5f, th * shown / count), by = ty + (th - bh) * top / Mathf.Max(1, count - shown);
            Fill(new Rect(x, Px(by), w, Px(bh)), Frame);
        }

        // A section heading: its name on the column the rows start on, in the color of a column title. The blank row
        // above it and its color set it apart; a line after it would be one more thing on the page.
        private void Heading(Rect row, string title, int cols)
        {
            title = Fit(title, cols);
            Label(new Rect(row.x + _cw * 0.5f, row.y, title.Length * _cw + 2f, _ch), Rich(Hot, title), _head);
        }

        // long enough for a join message with color tags in it
        private const int EditMax = 200;

        private static string Esc(string s) { return s == null ? "" : s.Replace('<', '‹').Replace('>', '›'); }
        private static string Fit(string s, int n) { if (n <= 0) return ""; return s.Length <= n ? s : (n == 1 ? "…" : s.Substring(0, n - 1) + "…"); }
        private static string Pad(string s, int n) { s = Fit(s, n); return s.Length >= n ? s : s + new string(' ', n - s.Length); }
        // ends on the last of n cells
        private static string Right(string s, int n) { return Fit(s, n).PadLeft(n); }

        // The first open took a long frame (the pages made, the letters of the font drawn: 25 ms) and a longer one after
        // it (38 ms). That is done while the game starts instead: the pages are made, then the menu is drawn once where
        // nothing of it shows. Every later open takes under a millisecond.
        private bool _warm;
        internal System.Collections.IEnumerator Warm()
        {
            yield return new WaitForSecondsRealtime(2f);
            if (_cats == null) MakePages();
            yield return null;
            if (Opened || _cats.Count == 0) yield break;
            if (_page == null) _page = _cats[_cat];
            _warm = true; enabled = true;
            yield return null; yield return null;
            _warm = false;
            if (!Opened) enabled = false;
        }

        private void MakePages()
        {
            try { _cats = MenuLayout.Build(); }
            catch (Exception e) { BundlePlugin.Log.LogError("Menu: " + e); _cats = new List<MenuPage>(); }
        }

        private void OnGUI()
        {
            if (!_warm || Opened) { Gui(); return; }
            // drawn ahead (Warm): where nothing of it shows, and only once
            if (Event.current.type != EventType.Repaint) return;
            GUI.BeginClip(new Rect(0f, 0f, 0f, 0f));
            try { Gui(); } catch (Exception e) { Warn("drawing ahead", e); }
            GUI.EndClip();
        }

        private void Gui()
        {
            Event ev = Event.current;
            // the mouse only moved: where it is now is read when the menu is drawn
            if (ev.type == EventType.MouseMove) return;
            Style();
            if (ev.type == EventType.Repaint) { if (_dragMoved && Time.unscaledTime >= _dragNext) DragStep(); }
            // whatever is pressed, clicked or scrolled may change what a row reads. Dragging does not: a setting that
            // changes says so itself (Touched)
            else if (ev.type != EventType.MouseDrag) _stamp++;
            MenuPage page = Current(); int ci = Lay(page);
            float w = Cols * _cw;
            float h = Px(WindowRows * _ch);
            float left = Mathf.Min(Screen.width * ScreenLeft, Mathf.Max(0f, Screen.width - w));
            _win = new Rect(Px(left), Px((Screen.height - h) * 0.5f), w, h);
            _navR = new Rect(_win.x + _cw * SideMargin, _win.y + _ch * TopMargin, NavCols * _cw, PanelRows * _ch);
            // a whole cell between the panels: the page is 59 cells wide, every column of it on the same grid as the rest
            float pageX = _navR.xMax + _cw;
            _pageR = new Rect(pageX, _navR.y, _win.xMax - _cw * SideMargin - pageX, _navR.height);
            // the first row of a panel is one cell under its frame
            _navY0 = _navR.y + _ch;
            _rowY0 = _pageR.y + _ch;

            // the mouse in use: the page shows no cursor, only the row under the mouse; a key brings the cursor back
            bool wasMouse = _byMouse;
            if (ev.type == EventType.MouseDown || ev.type == EventType.ScrollWheel) _byMouse = true;
            else if (ev.type == EventType.KeyDown && ev.keyCode != KeyCode.None)
            {
                _byMouse = false;
                // the keys take over what is heard, from where the bar is before this key moves it
                if (_litMouse) { _litMouse = false; _litRow = BarOn(ci); }
            }
            bool polled = _bindRow != null;
            if (polled) PollBind();
            bool binding = _bindRow != null || Time.frameCount - _bindEnd <= 1;
            if (_pop != null)
            {
                // a list or the colors are open: everything goes to them
                if (ev.type == EventType.KeyDown) PopKeys(ev);
                else if (ev.type == EventType.ScrollWheel || ev.type == EventType.MouseDown || ev.type == EventType.MouseDrag || ev.type == EventType.MouseUp)
                {
                    // let go over a dropdown that a key opened: a slider or the scroll bar is no longer held
                    if (ev.type == EventType.MouseUp) { LetGo(); _barHeld = false; }
                    PopMouse(ev); ev.Use();
                }
            }
            else if (ev.type == EventType.KeyDown)
            {
                if (binding) ev.Use();
                else
                {
                    // the first key after the mouse acts on the row under the mouse, the one that was shaded, not on a hidden cursor
                    int at = wasMouse && !_inNav && ev.keyCode != KeyCode.None ? RowAt(_lastMouse, page) : -1;
                    if (at >= 0) { if (page.Cur != _vis[at]) { _armed = null; _say = null; } page.Cur = _vis[at]; page.Last = at; ci = at; _litRow = _vis[at]; }
                    Keys(ev, page, ci);
                }
                if (!Opened) return;
            }
            else if (ev.type == EventType.ScrollWheel) { if (!binding) Wheel(page, ci, ev.delta.y > 0 ? 3 : -3, ev.mousePosition); ev.Use(); }
            else if (ev.type == EventType.MouseDown && ev.button == 0 && !binding && PageBar().Contains(ev.mousePosition)) { _barHeld = true; BarTo(page, ci, ev.mousePosition.y); ev.Use(); }
            else if (ev.type == EventType.MouseDown) { if (!binding) Click(ev.mousePosition, page, ev.button); ev.Use(); if (!Opened) return; }
            else if (ev.type == EventType.MouseDrag) { if (_barHeld) BarTo(page, ci, ev.mousePosition.y); else if (_dragRow != null) { _dragX = ev.mousePosition.x; _dragMoved = true; } ev.Use(); }
            else if (ev.type == EventType.MouseUp) { LetGo(); _barHeld = false; }
            if (ev.type != EventType.Repaint) return;
            // a key that was being set may just have been set: the rows are laid out again
            if (polled) { page = Current(); ci = Lay(page); }
            // As in Far Manager, the mouse moves the cursor only with a click, never by passing over a row.
            // The lists do follow it, as Far's menus do.
            Vector2 mouse = ev.mousePosition; bool mouseMoved = mouse != _lastMouse; _lastMouse = mouse;
            // what the mouse is over is described under the panels, while the bar stays where it is
            bool free = _pop == null && _editRow == null && _dragRow == null;
            // a grey row under the mouse is described too, but it is not lit and takes no click
            int under = free ? RowUnder(mouse, page) : -1, over = under >= 0 && Picks(_vis[under]) ? under : -1, overCat = free ? NavAt(mouse) : -1;
            bool pageOn = !_inNav || _searching;
            // What is lit, for the sound: what the mouse is over from when it moves, clicks or scrolls, what the bar
            // is on from a key. Where the mouse is when it takes over is not heard, only where it goes from there.
            object hover = over >= 0 ? (object)_vis[over] : overCat >= 0 ? _cats[overCat] : null;
            if ((mouseMoved || _byMouse) && !_litMouse) { _litMouse = true; if (hover != null) _litRow = hover; }
            Lit(_litMouse ? hover : BarOn(ci));
            // The cursor's row is kept in view while the keys are in use. The mouse scrolls freely: past a run of grey
            // rows longer than the page there is no row for the cursor, and following it would pull the rows back.
            if (!_byMouse && ci >= 0 && ci < page.Top) page.Top = ci;
            if (!_byMouse && ci >= page.Top + VisRows) page.Top = ci - VisRows + 1;
            page.Top = Mathf.Clamp(page.Top, 0, Mathf.Max(0, _vis.Count - VisRows));
            // a heading just above the first row shown is shown with it
            if (page.Top == 1 && _vis.Count > 0 && _vis[0].Kind == RowKind.Header) page.Top = 0;

            // one ground for the whole menu, the panels included: no darker fill inside their frames
            Fill(_win, Back);
            // the help in its frame: its text from the column the lists start on to the one the values end on
            Rect helpBox = new Rect(_navR.x, Px(_navR.yMax + _ch * BoxGap), _pageR.xMax - _navR.x, Px(_ch * (InfoRows + 2f * InfoPad)));
            Box(helpBox, null, false);
            Rect info = new Rect(helpBox.x + _cw * 1.5f, helpBox.y + _ch * InfoPad, helpBox.width - 3f * _cw, _ch * InfoRows);
            Foot(info, under, overCat, pageOn, ci);
            // the categories
            Box(_navR, "MONOLITH", !pageOn);
            for (int i = 0; i < _cats.Count; i++)
            {
                Rect r = new Rect(_navR.x + _cw, NavY(i), _navR.width - 2 * _cw, _ch);
                if (i == _cat && !_searching) Fill(r, pageOn ? BarDim : Bar); else if (i == overCat) Fill(r, Hover);
                Line(r.x + _cw * 0.5f, r.y, NavText(i));
            }
            Footer(_navR, Rich(Dim, BundlePlugin.Version), BundlePlugin.Version.Length, Back);
            Box(_pageR, Title(page), pageOn);
            Clock();
            int cols = ColsFor();
            // with the mouse in use the cursor shows only while the mouse is on the help, which is then about the
            // cursor's row, and while a list or the colors are open, which belong to that row
            bool showCur = pageOn && (!_byMouse || _pop != null || helpBox.Contains(mouse));
            for (int i = 0; i < VisRows && page.Top + i < _vis.Count; i++)
            {
                int idx = page.Top + i; MenuRow row = _vis[idx];
                Rect r = new Rect(_pageR.x + _cw, _rowY0 + i * _ch, Scrolls ? BarX(_pageR.xMax) - Gap - _pageR.x - _cw : _pageR.width - 2 * _cw, _ch);
                if (row.Kind == RowKind.Header) { if (row != GapRow) Heading(r, Lang.T(row.Label), cols); continue; }
                bool cur = idx == ci && showCur;
                if (cur) Fill(r, Bar); else if (idx == over) Fill(r, Hover);
                Line(r.x + _cw * 0.5f, r.y, Text(i, row, cols, cur));
                Knob(row, r.y, cols, cur);
            }
            if (Scrolls) ScrollBar(page.Top, VisRows, _vis.Count);
            // what the row in hand sets, shown on the screen: the row whose list is open, the row under the mouse, else
            // the cursor's
            MenuRow hand = _pop != null ? _pop.Row : under >= 0 ? _vis[under] : overCat < 0 && pageOn && ci >= 0 && ci < _vis.Count ? _vis[ci] : null;
            if (hand != null && hand.Show != null && Needs(hand) == null) hand.Show();
            // a list or the colors, open: over everything else
            if (_pop != null) PopDraw(mouse, mouseMoved);
        }

        // ---- text that is put together only when something may have changed it

        // Counts up with every key, click and wheel step, and with every change of a setting in a file the menu shows a
        // row of. A text kept under the count it was made at is still right while the count is the same.
        private static int _stamp;
        private static readonly HashSet<ConfigFile> Watched = new HashSet<ConfigFile>();
        private static void Touched(object sender, SettingChangedEventArgs e) { _stamp++; }
        private static void Watch(ConfigEntryBase e) { if (e != null && e.ConfigFile != null && Watched.Add(e.ConfigFile)) e.ConfigFile.SettingChanged += Touched; }
        private static void Watch(MenuRow row)
        {
            Watch(row.Entry);
            if (row.Parts != null) foreach (ConfigEntryBase e in row.Parts) Watch(e);
        }

        // A row's line, kept by where the row is on the page. A row whose text follows the clock (one being typed in)
        // or a mod's own code (Dyn) is put together every time.
        private struct Kept { public MenuRow Row; public bool Cur; public int Cols, Stamp; public string Text; }
        private readonly Kept[] _kept = new Kept[PanelRows];

        private string Text(int slot, MenuRow row, int cols, bool cur)
        {
            if (row.Dyn != null || row == _editRow || row == _bindRow) return RowText(row, cols, cur);
            if (_kept[slot].Row == row && _kept[slot].Cur == cur && _kept[slot].Cols == cols && _kept[slot].Stamp == _stamp) return _kept[slot].Text;
            Watch(row);
            int stamp = _stamp;
            string text = RowText(row, cols, cur);
            _kept[slot] = new Kept { Row = row, Cur = cur, Cols = cols, Stamp = stamp, Text = text };
            return text;
        }

        private string[] _navText; private int _navStamp = -1;
        private string NavText(int i)
        {
            if (_navText == null || _navText.Length != _cats.Count) { _navText = new string[_cats.Count]; _navStamp = -1; }
            if (_navStamp != _stamp)
            {
                _navStamp = _stamp;
                for (int k = 0; k < _cats.Count; k++)
                    _navText[k] = "<color=" + (k == _cat && !_searching ? Val : Txt) + ">" + Pad(Lang.T(_cats[k].Path[0]), NavCols - 3) + "</color>";
            }
            return _navText[i];
        }

        private string _title; private MenuPage _titleFor; private int _titleStamp = -1;
        // the page's path in its frame; the search says what is typed
        private string Title(MenuPage page)
        {
            if (page == _titleFor && _titleStamp == _stamp) return _title;
            _titleFor = page; _titleStamp = _stamp;
            // as wide as leaves the corner on the right to the time (the title is in the middle, so as much on the left)
            int cols = (int)(_pageR.width / _cw) - 22;
            if (!_searching) return _title = Fit(PathText(page, cols), cols);
            // of a long search the end shows: what is typed last
            string say = Lang.T("search: "), find = _query + "_"; int room = cols - say.Length;
            return _title = say + (find.Length <= room ? find : "…" + find.Substring(find.Length - room + 1));
        }

        // The time on the page's top frame, as Far shows it: over the right corner, its last letter on the frame's
        // outer edge. Read once a second, and only while the menu is open.
        private string _clock = ""; private int _clockLen, _clockAt = -1;

        private void Clock()
        {
            int at = (int)Time.unscaledTime;
            if (at != _clockAt)
            {
                _clockAt = at;
                string now = DateTime.Now.ToShortTimeString();
                _clockLen = now.Length; _clock = Rich(Hot, now);
            }
            float w = (_clockLen + 1) * _cw, x = _pageR.xMax - w;
            Fill(new Rect(x, _pageR.y, w, _ch * 0.5f + Thin * 2f), Back);   // over the frame only: above it is the ground
            Label(new Rect(x + _cw, _pageR.y - _ch * 0.5f + Thin, w, _ch), _clock, _head);
        }

        // ---- under the panels

        // the help is 75 cells wide, as lang/make.py checks every text against
        private const int InfoCols = 75;
        private string _infoOf; private bool _infoSaid; private string[] _infoLines = new string[0];
        private string[] InfoLines(string text, bool said)
        {
            if (text == _infoOf && said == _infoSaid) return _infoLines;
            _infoOf = text; _infoSaid = said;
            string[] lines = Wrap(text, InfoCols, InfoRows);
            for (int i = 0; i < lines.Length; i++) lines[i] = "<color=" + (said ? Mint : Txt) + ">" + Esc(lines[i]) + "</color>";
            return _infoLines = lines;
        }

        // "Default: 1" for the row the help is about: a row's default stays what it is
        private MenuRow _defFor; private bool _defRu; private string _defText = "";
        private string DefaultText(MenuRow row)
        {
            if (row == _defFor && Lang.Ru == _defRu) return _defText;
            _defFor = row; _defRu = Lang.Ru;
            ConfigEntryBase e = row.Entry;
            return _defText = Fit(Lang.T("Default: ") + (row.Bind && e.SettingType == typeof(string) ? Lang.T(Monolith.Keys.Name((string)e.DefaultValue, row.Empty)) : (row.Percent ? Mathf.RoundToInt(Convert.ToSingle(e.DefaultValue) * 100f).ToString(CultureInfo.InvariantCulture) : ShowDefault(e)) + row.Unit), 30);
        }

        private MenuRow _descFor; private int _descStamp = -1; private string _desc;

        // What the row in hand does, and as its last sentence what its default is (R goes back to it). The key bar.
        // The text starts on the column the lists start on.
        private void Foot(Rect info, int under, int overCat, bool pageOn, int ci)
        {
            bool said = _say != null && Time.unscaledTime < _sayUntil;
            // the row under the mouse first, else the cursor's
            MenuRow told = said ? null : under >= 0 && under < _vis.Count ? _vis[under] : overCat >= 0 || !pageOn ? null : ci >= 0 && ci < _vis.Count ? _vis[ci] : null;
            // a grey row: what is in the way comes first, and it has no default to go back to while it is
            string needs = told != null ? Needs(told) : null;
            // a row's help is read again only when something may have changed it; a mod that writes its own (Says) every time
            string text;
            if (said) text = _say;
            else if (told == null) { Unhover(); text = InfoText(overCat, pageOn); }
            else if (told.Says == null && told == _descFor && _descStamp == _stamp) text = _desc;
            else
            {
                text = Describe(told);
                if (needs != null) text = Lang.T(needs) + (string.IsNullOrEmpty(text) ? "" : " " + text);
                else if (told.Kind == RowKind.Entry && told.Entry != null) text = (string.IsNullOrEmpty(text) ? "" : text + " ") + DefaultText(told) + ".";
                _descFor = told; _descStamp = _stamp; _desc = text;
            }
            string[] lines = InfoLines(text ?? "", said);
            for (int i = 0; i < lines.Length; i++) Line(info.x, info.y + i * _ch, lines[i]);

            Rect kb = new Rect(_win.x, _win.yMax - _ch, _win.width, _ch);
            Fill(kb, KeyBar);
            MenuRow at = under >= 0 && under < _vis.Count ? _vis[under] : pageOn && ci >= 0 && ci < _vis.Count ? _vis[ci] : null;
            Line(kb.x + _cw * 2f, kb.y, KeyBarText(at != null && Removable(at)));   // on the same column as the text of the panels and of the help
        }

        private string _bar; private int _barFor = -1;
        // The keys. One bar for the list and for a page, so each key stays where it is; another only while a list
        // or the colors are open, a key is being set or something is being typed.
        private string KeyBarText(bool remove)
        {
            int state = (_pop != null ? (_pop.Palette ? 1 : _pop.Finding ? 10 : _pop.Grid ? 9 : 2) : _bindRow != null ? 3 : _capture ? 4 : _editRow != null ? 5 : _searching ? 6 : remove ? 7 : 8) + (Lang.Ru ? 16 : 0);
            if (state == _barFor) return _bar;
            _barFor = state;
            return _bar = _pop != null && _pop.Finding ? K("type", "to search") + K("Enter", "select") + K("Esc", "leave search")
                : _pop != null ? (_pop.Palette || _pop.Grid ? K("WASD", "move") : K("WS", "move")) + K("E", "select") + K("Q", "cancel") + (_pop.Palette ? K("R", "reset") + K("0-9", "hex value") : K("/", "search"))
                : _bindRow != null ? K("Key", "press one") + K("Enter", "none") + K("Esc", "cancel")
                : _capture ? K("Key", "press one") + K("Esc", "cancel")
                : _editRow != null ? K("Enter", "ok") + K("Backspace", "delete") + K("Esc", "cancel")
                : _searching ? K("type", "to search") + K("Enter", "open") + K("Esc", "leave search")
                : K("WS", "move") + K("AD", "set") + K("E", "open") + K("Q", "back") + K("R", remove ? "remove" : "reset") + K("/", "search") + K("Esc", "close");
        }

        // while a key is being set: the first thing pressed is it. Escape leaves it as it was; Enter (or Backspace) sets "none".
        private void PollBind()
        {
            if (Time.frameCount == _modeFrame) return;   // the press that started this is not the key
            string got = Monolith.Keys.Pressed();
            bool none = got == "<Keyboard>/backspace" || got == "<Keyboard>/enter" || got == "<Keyboard>/numpadEnter";
            // an Enter held when this started has to be let go before an Enter can mean "no key"
            if (!_bindEnterUp) { if (Monolith.Keys.EnterHeld()) { if (none) return; } else _bindEnterUp = true; }
            if (got == null) return;
            MenuRow row = _bindRow;
            _bindRow = null; _bindEnd = Time.frameCount; _stamp++;
            if (got == "<Keyboard>/escape") return;
            try { row.Entry.BoxedValue = none ? Monolith.Keys.NoKey(row.Entry) : Monolith.Keys.Taken(row.Entry, got); } catch (Exception e) { Warn("setting a keybind", e); }
        }

        private static string K(string key, string what) { return "<color=" + Hot + ">" + Lang.T(key) + "</color><color=" + Txt + "> " + Lang.T(what) + "</color>  "; }

        // "HUD \ Hitmarkers", each part in the menu's language (a profile's own name stays as it is); a weapon slot
        // goes by its weapon. Wider than cols, it starts at a later part: the page's own name matters most
        private static string PathText(MenuPage page, int cols = int.MaxValue)
        {
            var parts = new string[page.Path.Length];
            for (int i = 0; i < parts.Length; i++) parts[i] = Lang.T(page.Path[i]);
            string own = Own(page);
            if (own != null) parts[parts.Length - 1] = own;
            string path = string.Join(" \\ ", parts);
            for (int i = 1; i < parts.Length && path.Length > cols; i++) path = string.Join(" \\ ", parts, i, parts.Length - i);
            return path;
        }

        private static string Own(MenuPage page)
        {
            if (page.Name == null) return null;
            try { string n = page.Name(); return string.IsNullOrEmpty(n) ? null : n; } catch { return null; }
        }

        private string RowText(MenuRow row, int cols, bool cur)
        {
            string rich = RowRich(row, cols, cur);
            return Needs(row) == null ? rich : Flat(rich);
        }

        // a row's line with its colors taken out, in grey: a row that cannot be set right now
        private static string Flat(string rich)
        {
            var sb = new StringBuilder(rich.Length + 24).Append("<color=").Append(Grey).Append('>');
            for (int i = 0; i < rich.Length; i++)
            {
                // every < is a tag: a text's own are written as another character (Esc)
                if (rich[i] == '<') { int end = rich.IndexOf('>', i); if (end > 0) { i = end; continue; } }
                sb.Append(rich[i]);
            }
            return sb.Append("</color>").ToString();
        }

        private string RowRich(MenuRow row, int cols, bool cur)
        {
            string name = cur ? Val : Txt;
            switch (row.Kind)
            {
                case RowKind.Up:
                {
                    string to = _page != null && _page.Parent != null ? Lang.T(_page.Parent.Path[_page.Parent.Path.Length - 1]) : "";
                    string back = Fit(Lang.T("back to ") + to, cols - 3);
                    return "<color=" + name + ">" + Pad("..", cols - back.Length) + "</color><color=" + Dim + ">" + Esc(back) + "</color>";
                }
                case RowKind.Link:
                {
                    string info = Fit(Side(row), 24);
                    return "<color=" + name + ">" + Esc(Pad(Lang.T(row.Label), cols - info.Length - 2)) + "</color><color=" + Dim + ">" + Esc(info) + "</color><color=" + Hot + "> ►</color>";
                }
                case RowKind.Action:
                {
                    string act = Lang.T(row.Label);
                    if (row == _editRow) return "<color=" + Mint + ">" + Esc(act) + ": </color>" + Typing(Fit(_edit, cols - act.Length - 4), false);
                    if (row == _armed) return "<color=" + Hot + ">" + Esc(Pad(act + Lang.T(_armedByClick ? ": click again" : ": E again"), cols)) + "</color>";
                    if (row.Dyn != null)   // its value on the right, with or without something to press (credits: nothing)
                    {
                        string b = ""; try { b = row.Dyn() ?? ""; } catch (Exception e) { Warn("a row's value", e); }
                        return "<color=" + Mint + ">" + Esc(Pad(act, cols - b.Length)) + "</color><color=" + Dim + ">" + Esc(b) + "</color>";
                    }
                    if (row.Take == null) return "<color=" + Dim + ">" + Esc(Fit(act, cols)) + "</color>";   // a line of text a mod put on its page
                    // done on the spot: no ►, which means a page opens
                    return "<color=" + Mint + ">" + Esc(act) + "</color>";
                }
                case RowKind.Group:
                {
                    int on = 0; foreach (ConfigEntryBase e in row.Parts) if ((bool)e.BoxedValue) on++;
                    string v = on == row.Parts.Length ? "[x]" : on == 0 ? "[ ]" : "[-]";
                    return "<color=" + name + ">" + Esc(Pad(Lang.T(row.Label), cols - ControlCells - 1)) + "</color> <color=" + Val + ">" + Right(v, ControlCells) + "</color>";
                }
                default:
                {
                    int used; string value = ValueText(row, cols, out used);
                    string side = row == _editRow || row == _bindRow ? "" : Fit(Side(row), 16), label = Lang.T(row.Label);
                    if (side.Length > 0 && label.Length > cols - used - side.Length - 2) side = "";   // the name comes first
                    if (side.Length > 0) used += side.Length + 1;
                    return "<color=" + name + ">" + Esc(Pad(label, cols - used - 1)) + "</color> "
                        + (side.Length > 0 ? "<color=" + Dim + ">" + Esc(side) + "</color> " : "") + value;
                }
            }
        }

        // Every control has the same room, and ends on its last cell: a switch, a name, a key, a color, the ▼ of a
        // list, a slider's number. So the values of a page end on one column. A slider's bar starts on the first cell.
        private const int ControlCells = 20, NumberCells = 6, BarCells = ControlCells - NumberCells - 1;
        private static readonly string BarGap = new string(' ', BarCells + 1);
        private static readonly Color GreyFill = new Color32(0x64, 0x6A, 0x64, 0xFF);
        private static readonly Color KnobCur = new Color32(0xF0, 0xFC, 0x9D, 0xFF), KnobRest = new Color32(0xAD, 0xB3, 0xAC, 0xFF);

        // what a setting is set to, drawn as what it is: a switch, a key, a color, one of a list (▼ opens the list),
        // or a number with a bar that shows where it sits between its lowest and highest
        private string ValueText(MenuRow row, int cols, out int used)
        {
            ConfigEntryBase e = row.Entry; Type t = e.SettingType;
            string v;
            used = ControlCells;
            if (row == _bindRow || (row == _editRow && _capture)) return "<color=" + Hot + ">" + Esc(Right(Lang.T("press a key…"), ControlCells)) + "</color>";
            if (row == _editRow)
            {
                // text being typed has its cursor in the last cell, and takes room from the name once it is longer
                v = Fit(_edit, Mathf.Clamp(cols - Lang.T(row.Label).Length - 2, ControlCells - 1, cols / 2));
                used = Mathf.Max(ControlCells, v.Length + 1);
                return new string(' ', used - v.Length - 1) + Typing(v, _editFresh);
            }
            if (row.Bind) return "<color=" + Val + ">" + Esc(Right(Lang.T(Monolith.Keys.Name(e.GetSerializedValue(), row.Empty)), ControlCells)) + "</color>";
            if (t == typeof(Color))
            {
                v = Fit(Hex(e.GetSerializedValue()), ControlCells - 2);
                return new string(' ', ControlCells - 2 - v.Length) + "<color=#" + ColorUtility.ToHtmlStringRGB((Color)e.BoxedValue) + ">■</color> <color=" + Val + ">" + v + "</color>";
            }
            if (t == typeof(bool)) return "<color=" + Val + ">" + Right(row.Covered && Needs(row) != null ? "[x]" : Show(e), ControlCells) + "</color>";
            // The ▼ is for a list that drops down under its row, in the value's color: yellow is for keys, titles
            // and headings. Pictures open as a window of their own, as the colors do, so their row has the name alone.
            // a long name takes room from the row's own name, as text being typed does, and still ends on the column
            if (IsPick(row))
            {
                int arrow = row.Icon != null ? 0 : 2;   // (a list of pictures has none, also while its pictures load: the row stays the same)
                v = Fit(LabelOf(row, e.BoxedValue), Mathf.Clamp(cols - Lang.T(row.Label).Length - 2, ControlCells, cols / 2) - arrow);
                used = Mathf.Max(ControlCells, v.Length + arrow);
                return "<color=" + Val + ">" + Esc(v.PadLeft(used - arrow)) + (arrow > 0 ? " ▼" : "") + "</color>";
            }
            if (Range(e, out _, out _))
            {
                // the slider itself is drawn over these cells (Knob)
                v = (row.Percent ? Mathf.RoundToInt(Number(e) * 100f).ToString(CultureInfo.InvariantCulture) : Show(e)) + row.Unit; if (v.Length > NumberCells) v = v.Substring(0, NumberCells);
                return BarGap + "<color=" + Val + ">" + v.PadLeft(NumberCells) + "</color>";
            }
            return "<color=" + Val + ">" + Esc(Right(row.Empty != null && e.GetSerializedValue().Length == 0 ? Lang.T(row.Empty) : Show(e), ControlCells)) + "</color>";
        }

        // Some mods keep a key as text ("L", "Semicolon"): a text box made you type the name. A text setting called a key,
        // whose value is a key name or empty, asks for a key press like a real key setting, and gets the name written the
        // way it already was: the game's key names (KeyCode) or the input system's (Key: "Digit1", "Enter").
        private static bool TextKey(ConfigEntryBase e)
        {
            if (e == null || e.SettingType != typeof(string) || e.Definition == null) return false;
            string name = e.Definition.Key ?? "";
            if (!name.EndsWith("Key", StringComparison.OrdinalIgnoreCase) && !name.EndsWith("Keybind", StringComparison.OrdinalIgnoreCase) && !name.EndsWith("Hotkey", StringComparison.OrdinalIgnoreCase)) return false;
            string v = (e.BoxedValue as string ?? "").Trim();
            return v.Length == 0 || IsName<KeyCode>(v) || IsName<UnityEngine.InputSystem.Key>(v);
        }

        private static bool IsName<T>(string v) where T : struct { return Enum.TryParse(v, true, out T _) && !int.TryParse(v, out _); }

        private static string KeyName(ConfigEntryBase e, KeyCode k)
        {
            if (k == KeyCode.None) return "";
            string v = (e.BoxedValue as string ?? "").Trim();
            bool input = v.Length > 0 && !IsName<KeyCode>(v) && IsName<UnityEngine.InputSystem.Key>(v);
            if (input)
            {
                // the input system's name of the key just pressed
                var kb = UnityEngine.InputSystem.Keyboard.current;
                if (kb != null) foreach (var kc in kb.allKeys) if (kc != null && kc.wasPressedThisFrame) return kc.keyCode.ToString();
            }
            return k.ToString();
        }

        private static bool IsPick(MenuRow row)
        {
            if (row.Options != null) return true;
            ConfigEntryBase e = row.Entry; Type t = e.SettingType;
            if (t.IsEnum && t != typeof(KeyCode)) return true;
            AcceptableValueBase av = e.Description != null ? e.Description.AcceptableValues : null;
            if (av == null) return false;
            // a list of values to pick from: asked of the type once, a slider is asked every frame
            bool list; Type at = av.GetType();
            if (!ListTypes.TryGetValue(at, out list)) ListTypes[at] = list = at.GetProperty("AcceptableValues") != null;
            return list;
        }

        private static readonly Dictionary<Type, bool> ListTypes = new Dictionary<Type, bool>();
        // a slider's value, read without the box BoxedValue makes each time
        private static float Number(ConfigEntryBase e) { ConfigEntry<float> f = e as ConfigEntry<float>; return f != null ? f.Value : ((ConfigEntry<int>)e).Value; }

        private static readonly Dictionary<ConfigEntryBase, Vector2> Ranges = new Dictionary<ConfigEntryBase, Vector2>();

        // the lowest and highest value of a number that has them; false for anything else
        private static bool Range(ConfigEntryBase e, out float a, out float b)
        {
            a = b = 0f;
            if (e.SettingType != typeof(float) && e.SettingType != typeof(int)) return false;
            Vector2 v;
            if (!Ranges.TryGetValue(e, out v))
            {
                v = new Vector2(float.NaN, float.NaN);
                try
                {
                    AcceptableValueBase av = e.Description != null ? e.Description.AcceptableValues : null;
                    PropertyInfo min = av != null ? av.GetType().GetProperty("MinValue") : null, max = av != null ? av.GetType().GetProperty("MaxValue") : null;
                    if (min != null && max != null) v = new Vector2(Convert.ToSingle(min.GetValue(av, null)), Convert.ToSingle(max.GetValue(av, null)));
                }
                catch (Exception ex) { Warn("a setting's range", ex); }
                Ranges[e] = v;
            }
            if (float.IsNaN(v.x) || v.y <= v.x) return false;
            a = v.x; b = v.y; return true;
        }

        // A number with a lowest and highest value is a slider: a thin line, a knob where the value is, a tick where the
        // default is. The knob is one cell wide and its middle is the value, so it travels BarCells - 1 cells.
        private bool IsSlider(MenuRow row, out float a, out float b)
        {
            a = b = 0f;
            if (row == null || row.Kind != RowKind.Entry || row.Bind || row == _editRow || row == _bindRow) return false;
            return row.Entry.SettingType != typeof(Color) && !IsPick(row) && Range(row.Entry, out a, out b);
        }

        // where the controls start: the first cell of their room
        private float ControlX(int cols) { return _pageR.x + _cw * 1.5f + (cols - ControlCells) * _cw; }

        private void Knob(MenuRow row, float y, int cols, bool cur)
        {
            float a, b;
            if (!IsSlider(row, out a, out b)) return;
            float x = ControlX(cols), travel = (BarCells - 1) * _cw, t = Mathf.Max(2f, Px(_ch / 12f)), mid = Px(y + _ch * 0.5f);
            float kx = Px(x + Frac(Number(row.Entry), a, b) * travel);
            // grey with its row: the line and the knob, nothing lit
            bool grey = Needs(row) != null;
            Fill(new Rect(x, mid - t * 0.5f, BarCells * _cw, t), grey ? GreyFill : FrameDim);
            if (!grey)
            {
                Fill(new Rect(x, mid - t * 0.5f, kx - x + _cw * 0.5f, t), Color.white);
                Fill(new Rect(Px(x + _cw * 0.5f + DefaultFrac(row, a, b) * travel - t * 0.5f), mid + _ch * 0.2f, t, Px(_ch * 0.2f)), Frame);
            }
            Fill(new Rect(kx, Px(y + _ch * 0.17f), _cw, Px(_ch * 0.66f)), grey ? GreyFill : cur ? KnobCur : KnobRest);
        }

        // While a slider is held, its settings file is not written: that was the whole file again for every step. It is
        // written once, when the slider is let go.
        private bool _dragSaves;
        private void TakeHold(MenuRow row)
        {
            LetGo();
            _dragRow = row;
            _dragSaves = row.Entry.ConfigFile.SaveOnConfigSet;
            row.Entry.ConfigFile.SaveOnConfigSet = false;
        }

        private void LetGo()
        {
            if (_dragRow == null) return;
            if (_dragMoved) DragStep();
            BepInEx.Configuration.ConfigFile file = _dragRow.Entry.ConfigFile;
            _dragRow = null;
            file.SaveOnConfigSet = _dragSaves;
            if (_dragSaves) try { file.Save(); } catch (Exception e) { Warn("saving settings", e); }
        }

        // A held slider follows the mouse 60 times a second, not with every move of it (up to 1,000 a second), and once
        // more when it is let go.
        private bool _dragMoved;
        private float _dragX, _dragNext;
        private void DragStep()
        {
            _dragMoved = false;
            _dragNext = Time.unscaledTime + 1f / 60f;
            Slide(_dragRow, _dragX);
        }

        // the mouse on a slider: the knob goes where the mouse is, in whole steps, and onto the default when it is close to it
        private void Slide(MenuRow row, float mouseX)
        {
            float a, b;
            if (!IsSlider(row, out a, out b)) return;
            float travel = (BarCells - 1) * _cw;
            float f = Mathf.Clamp01((mouseX - ControlX(ColsFor()) - _cw * 0.5f) / travel), df = DefaultFrac(row, a, b);
            try
            {
                if (Mathf.Abs(f - df) * travel <= _cw * 0.4f) { row.Entry.BoxedValue = row.Entry.DefaultValue; return; }
                float step = Nice((b - a) / 100f), v = a + Px(f * (b - a) / step) * step;
                if (row.Entry.SettingType == typeof(int)) row.Entry.BoxedValue = (int)Math.Min(int.MaxValue, Math.Round((double)Mathf.Clamp(v, a, b)));
                else row.Entry.BoxedValue = Px(Mathf.Clamp(v, a, b) * 1000f) / 1000f;
            }
            catch (Exception e) { Warn("dragging a slider", e); }
        }

        // where a value sits between a slider's lowest and highest, from 0 to 1
        private static float Frac(float v, float a, float b) { return Mathf.Clamp01((v - a) / (b - a)); }
        private static float DefaultFrac(MenuRow row, float a, float b) { return Frac(Convert.ToSingle(row.Entry.DefaultValue), a, b); }

        private bool OnBar(MenuRow row, float mouseX)
        {
            if (!IsSlider(row, out _, out _)) return false;
            float x0 = ControlX(ColsFor());
            return mouseX >= x0 - _cw * 0.5f && mouseX <= x0 + (BarCells + 0.5f) * _cw;
        }

        // which row of the page the mouse is on, a grey one too, or -1; never a heading
        private int RowUnder(Vector2 m, MenuPage page)
        {
            if (!_pageR.Contains(m) || m.y < _rowY0) return -1;
            int i = page.Top + Mathf.FloorToInt((m.y - _rowY0) / _ch);
            if (i < 0 || i >= _vis.Count || i >= page.Top + VisRows || _vis[i].Kind == RowKind.Header) return -1;
            return i;
        }

        // the same, when it is a row that can be picked
        private int RowAt(Vector2 m, MenuPage page)
        {
            int i = RowUnder(m, page);
            return i >= 0 && Picks(_vis[i]) ? i : -1;
        }

        private static string Side(MenuRow row)
        {
            if (row.Dyn == null) return row.Kind == RowKind.Entry && row.Info != null ? Lang.T(row.Info) : "";
            try { return Lang.T(row.Dyn()) ?? ""; } catch { return ""; }
        }

        private static string Show(ConfigEntryBase e)
        {
            object v = e.BoxedValue; Type t = e.SettingType;
            if (t == typeof(bool)) return (bool)v ? "[x]" : "[ ]";
            if (t == typeof(float)) return ((float)v).ToString("0.###", CultureInfo.InvariantCulture);
            string s = e.GetSerializedValue();
            return t == typeof(string) && s.Length == 0 ? Lang.T("(empty)") : s;
        }

        // a color as text: RRGGBB, with its last two digits only when it is see-through
        private static string Hex(string rgba) { return rgba.Length == 8 && rgba.EndsWith("FF", StringComparison.OrdinalIgnoreCase) ? rgba.Substring(0, 6) : rgba; }

        private static MenuRow _hovered;

        // the cursor left a mod's row (onto nothing, or the menu shut): told, as Mod Menu tells it
        private static void Unhover()
        {
            if (_hovered == null) return;
            try { if (_hovered.Unhover != null) _hovered.Unhover(); } catch (Exception e) { Warn("a mod's hover", e); }
            _hovered = null;
        }

        private static string Describe(MenuRow row)
        {
            // a row a mod made with Mod Menu's API: told the cursor is on it, as Mod Menu tells it; the mod may then
            // put a text in the info panel, which is this line
            if (row != _hovered)
            {
                Unhover();
                try { if (row.Hover != null) row.Hover(); } catch (Exception e) { Warn("a mod's hover", e); }
                _hovered = row;
            }
            if (row.Says != null)
            {
                string said = null;
                try { said = row.Says(); } catch (Exception e) { Warn("a mod's info text", e); }
                if (!string.IsNullOrEmpty(said)) return said;
            }
            switch (row.Kind)
            {
                case RowKind.Up: return Lang.T("Back one page.");
                case RowKind.Link: return row.To != null ? Lang.T(row.To.Info) ?? "" : "";
                case RowKind.Action: case RowKind.Group: return Lang.T(row.Info) ?? "";
                case RowKind.Entry:
                {
                    // its default is added after it, see Foot
                    ConfigEntryBase e = row.Entry;
                    return row.Tip != null ? Lang.T(row.Tip) : Short(e.Description != null ? e.Description.Description ?? "" : "");
                }
                default: return "";
            }
        }

        // a mod's own description, cut to its first sentences: what fits in about two lines
        private static string Short(string d)
        {
            d = d.Replace('\n', ' ').Trim();
            if (d.Length <= 150) return d;
            int end = -1;
            for (int i = d.IndexOf(". ", StringComparison.Ordinal); i >= 0 && i < 150; i = d.IndexOf(". ", i + 1, StringComparison.Ordinal)) end = i;
            return end > 0 ? d.Substring(0, end + 1) : d.Substring(0, 147) + "…";
        }

        private static string ShowDefault(ConfigEntryBase e)
        {
            object d = e.DefaultValue;
            if (d is bool) return Lang.T((bool)d ? "on" : "off");
            if (d is Color) return Hex(ColorUtility.ToHtmlStringRGBA((Color)d));
            return d == null || d as string == "" ? Lang.T("empty") : LabelOf(null, d);
        }

        // lines of width cells
        private static string[] Wrap(string s, int width, int max)
        {
            var lines = new List<string>(); if (string.IsNullOrEmpty(s)) return lines.ToArray();
            var sb = new StringBuilder();
            foreach (string part in s.Split(' '))
            {
                string word = part.Length > width ? Fit(part, width) : part;   // a path with no space in it
                if (sb.Length > 0 && sb.Length + word.Length + 1 > width)
                {
                    lines.Add(sb.ToString()); sb.Length = 0;
                    if (lines.Count == max) { lines[max - 1] = Fit(lines[max - 1] + " " + word, width - 1) + "…"; return lines.ToArray(); }
                }
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(word);
            }
            if (sb.Length > 0) lines.Add(sb.ToString());
            return lines.ToArray();
        }

        // ---- the search: the settings the menu shows whose name, heading or page holds what you typed, under their
        // page's name; then the settings no page has a row for, by their own name

        // every setting that has a row, in the menu's order (a page's own rows, then the pages under it), with its
        // page and the heading it is under
        private List<MenuRow> _rows; private HashSet<ConfigEntryBase> _hasRow; private Dictionary<MenuRow, MenuPage> _pageOf; private Dictionary<MenuRow, string> _headOf;
        // the link each page under a page is reached by
        private Dictionary<MenuPage, MenuRow> _linkTo;

        private void Index(MenuPage page)
        {
            string head = null;
            foreach (MenuRow r in page.Rows)
            {
                if (r.Kind == RowKind.Header) head = r.Label;
                else if (r.Kind == RowKind.Entry && r.Entry != null && _hasRow.Add(r.Entry)) { _rows.Add(r); _pageOf[r] = page; if (!string.IsNullOrEmpty(head)) _headOf[r] = head; }
            }
            foreach (MenuRow r in page.Rows)
                if (r.Kind == RowKind.Link && r.To != null && r.To.Parent == page) { _linkTo[r.To] = r; Index(r.To); }
        }

        // A page under a page is searched while the menu shows the way to it and it has something in it. An empty
        // weapon slot (its link takes a weapon out, and there is none) answered "fov" with rows that cannot be set.
        private bool Reached(MenuPage page)
        {
            MenuRow link;
            for (MenuPage p = page; p.Parent != null; p = p.Parent)
                if (_linkTo.TryGetValue(p, out link) && (!Shows(link) || link.Remove != null && !Removable(link))) return false;
            return true;
        }

        private static bool Has(string text, string q) { return text != null && text.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0; }

        private MenuPage SearchPage()
        {
            if (_searchPage != null) return _searchPage;
            var p = new MenuPage(null, "search"); _litQuiet = true;
            string q = _query.Trim();
            if (q.Length == 0) return _searchPage = p;
            if (_rows == null)
            {
                _rows = new List<MenuRow>(); _hasRow = new HashSet<ConfigEntryBase>(); _pageOf = new Dictionary<MenuRow, MenuPage>(); _headOf = new Dictionary<MenuRow, string>(); _linkTo = new Dictionary<MenuPage, MenuRow>();
                foreach (MenuPage cat in _cats) Index(cat);
            }
            // The settings that have a row: found by what can be read of them, the row's name (in either language),
            // the heading it is under and its page. Not by the setting's own name, which the menu never shows: a
            // weapon's FOV is stored as "Viewmodel FOV", and "viewmodel" found every weapon's.
            MenuPage under = null;
            foreach (MenuRow r in _rows)
            {
                MenuPage on = _pageOf[r];
                string label = r.Label.Trim(), where = on.Path[on.Path.Length - 1], head;
                _headOf.TryGetValue(r, out head);
                if (!Has(label, q) && !Has(Lang.T(label), q) && !Has(where, q) && !Has(Lang.T(where), q) && !Has(Own(on), q) && !Has(head, q) && !Has(Lang.T(head), q)) continue;
                if (!Reached(on)) continue;
                if (on != under) { p.Head(PathText(on)); under = on; }
                p.Rows.Add(new MenuRow { Kind = RowKind.Entry, Label = label, Entry = r.Entry, If = r.If, Needs = r.Needs, Covered = r.Covered, Show = r.Show, Tip = r.Tip, Options = r.Options, Empty = r.Empty, Bind = r.Bind, Fixed = r.Fixed, Unit = r.Unit, Percent = r.Percent, Icon = r.Icon, IconReady = r.IconReady, OpenFolder = r.OpenFolder });
                if (p.Rows.Count >= 200) return _searchPage = p;
            }
            // and the ones no page has, by their own name
            bool loose = false;
            foreach (string mod in MenuLayout.Mods)
            {
                ConfigFile f = MenuLayout.File(mod);
                if (f == null) continue;
                foreach (ConfigDefinition def in f.Keys)
                {
                    ConfigEntryBase e = f[def];
                    if (e == null || def.Section == "Internal" || Hidden.Contains(e) || _hasRow.Contains(e)) continue;
                    string d = e.Description != null ? e.Description.Description : null;
                    if (d != null && d.IndexOf("Not used since", StringComparison.Ordinal) >= 0) continue;
                    if (!Has(def.Section + " " + def.Key, q)) continue;
                    if (!loose) { p.Head("Not in the menu"); loose = true; }
                    p.Rows.Add(new MenuRow { Kind = RowKind.Entry, Label = def.Key, Info = def.Section, Entry = e });
                    if (p.Rows.Count >= 200) return _searchPage = p;
                }
            }
            return _searchPage = p;
        }

        // ---- sounds

        // The menu's two sounds are the game's own: the hover and the press of its main menu, played lower and
        // quieter. They go through a source of the menu's own, so the pitch of the game's sounds stays what it is,
        // into the game's mixer at the game's volume. The clips are kept: a PauseManager may come without them.
        private const float SoundPitch = 0.7f, HoverVolume = 0.5f;
        private static AudioClip _hoverClip, _clickClip;
        private AudioSource _sound;
        private float _clickedAt = -1f;

        private void Play(bool click)
        {
            try
            {
                PauseManager pm = PauseManager.Instance;
                if (pm != null) { if (pm.genericMenuClip != null) _hoverClip = pm.genericMenuClip; if (pm.pressMenuClip != null) _clickClip = pm.pressMenuClip; }
                SoundManager sm = SoundManager.Instance;
                AudioClip clip = click ? _clickClip : _hoverClip;
                if (clip == null || sm == null || sm._effectsSource == null) return;
                if (_sound == null) { _sound = gameObject.AddComponent<AudioSource>(); _sound.playOnAwake = false; _sound.pitch = SoundPitch; }
                _sound.outputAudioMixerGroup = sm._effectsSource.outputAudioMixerGroup; _sound.volume = sm._effectsSource.volume;
                _sound.PlayOneShot(clip, click ? 1f : HoverVolume);
            }
            catch (Exception e) { Warn("a menu sound", e); }
        }

        // a press that does something; heard once a frame
        private void Click()
        {
            if (_clickedAt == Time.unscaledTime) return;
            _clickedAt = Time.unscaledTime; Play(true);
        }

        // The row, the page of the list or the item of an open list that is lit. Going onto another one is heard,
        // except right after a press, which has its own sound, and when the menu itself put the bar there (quiet:
        // the menu opened, the search found other rows).
        private object _litRow, _litPop; private int _litAt; private bool _litQuiet, _litMouse;
        // what the bar is on: a page of the list, or a row of the page
        private object BarOn(int ci) { return _inNav && !_searching ? (object)_cats[_cat] : ci >= 0 && ci < _vis.Count ? _vis[ci] : null; }
        private void Lit(object row)
        {
            bool heard = false;
            if (_pop != null)
            {
                if (_pop != _litPop) { _litPop = _pop; _litAt = _pop.Cur; }
                else if (_pop.Cur != _litAt) { _litAt = _pop.Cur; heard = true; }
            }
            else
            {
                _litPop = null;
                // on nothing: there is nothing the menu put the bar on, so the next row is heard
                if (row == null) _litQuiet = false;
                else { heard = row != _litRow && !_litQuiet; _litRow = row; _litQuiet = false; }
            }
            if (heard && Time.unscaledTime - _clickedAt > 0.05f) Play(false);
        }

        // ---- input

        private void Move(MenuPage p, int ci, int d)
        {
            int n = _vis.Count; if (n == 0) return;
            int i = Mathf.Max(ci, 0), last = ci, step = d > 0 ? 1 : -1, left = Mathf.Abs(d);
            while (left > 0)
            {
                i += step;
                if (i < 0 || i >= n) break;
                if (!Picks(_vis[i])) continue;
                last = i; left--;
            }
            if (last >= 0) { p.Cur = _vis[last]; p.Last = last; }
            _armed = null; _say = null;
        }

        // the wheel acts on the panel under the mouse: over the categories it changes category, over the page it scrolls the rows
        private void Wheel(MenuPage page, int ci, int d, Vector2 m)
        {
            if (_navR.Contains(m) && !_searching) SetCat(_cat + (d > 0 ? 1 : -1));
            else ScrollTo(page, ci, page.Top + d);
        }

        private void SetCat(int i)
        {
            _cat = Mathf.Clamp(i, 0, _cats.Count - 1); _page = _cats[_cat];
        }

        private void GoBack()
        {
            if (_page != null && _page.Parent != null) _page = _page.Parent; else _inNav = true;
        }

        // R resets the row under the mouse when there is one, else the row the cursor is on. The mouse as last drawn: a key
        // press does not always carry where it is.
        private MenuRow ResetTarget(Vector2 mouse, MenuPage page, MenuRow cursor)
        {
            int at = RowUnder(mouse, page);
            // a grey row under the mouse: nothing to reset, and not the cursor's row either, which the help is not about
            if (at >= 0) return Picks(_vis[at]) ? _vis[at] : null;
            return cursor;
        }

        /// <summary>A setting that is not at its default (for a group: one of its parts is not).</summary>
        private static bool Changed(MenuRow row)
        {
            try
            {
                if (Removable(row)) return true;
                if (row.Kind == RowKind.Entry && row.Entry != null) return !AtDefault(row.Entry);
                if (row.Kind == RowKind.Group) foreach (ConfigEntryBase e in row.Parts) if (!AtDefault(e)) return true;
            }
            catch (Exception e) { Warn("reading a default", e); }
            return false;
        }

        private static bool AtDefault(ConfigEntryBase e)
        {
            return e.GetSerializedValue() == TomlTypeConverter.ConvertToString(e.DefaultValue, e.SettingType);
        }

        private static bool Removable(MenuRow row) { return row.Remove != null && (row.CanRemove == null || row.CanRemove()); }

        // R on a row; heard only when it changes something
        private void ResetRow(MenuRow r)
        {
            if (r == null) return;
            bool does = Changed(r);
            Default(r);
            if (does) Click();
        }

        private static void Default(MenuRow row)
        {
            try
            {
                if (Removable(row)) { row.Remove(); return; }
                if (row.Kind == RowKind.Entry) row.Entry.BoxedValue = row.Entry.DefaultValue;
                else if (row.Kind == RowKind.Group) foreach (ConfigEntryBase e in row.Parts) e.BoxedValue = e.DefaultValue;
            }
            catch (Exception e) { Warn("resetting a setting", e); }
        }

        private void Keys(Event ev, MenuPage page, int ci)
        {
            KeyCode k = ev.keyCode; char ch = ev.character;
            MenuRow row = ci >= 0 ? _vis[ci] : null;
            // a key comes as two events, the key and then the character it types: the character of the key that just
            // started or ended an edit is not typed into anything
            if (k == KeyCode.None && Time.frameCount == _modeFrame) { ev.Use(); return; }
            // the menu's own key set to Escape: the press that opened it does not close it again
            if (k == KeyCode.Escape && Time.frameCount - _openFrame <= 1) { ev.Use(); return; }
            // a key being picked
            if (_capture)
            {
                if (k == KeyCode.None) { ev.Use(); return; }
                if (k != KeyCode.Escape)
                {
                    KeyCode set = k == KeyCode.Backspace ? KeyCode.None : k;
                    try
                    {
                        if (_editRow.Entry == Key && set == KeyCode.None) { }   // the menu's own key is never "none": there would be no way back in
                        else if (_editRow.Entry.SettingType == typeof(KeyCode)) _editRow.Entry.BoxedValue = set;
                        else if (_editRow.Entry.SettingType == typeof(string)) _editRow.Entry.BoxedValue = KeyName(_editRow.Entry, set);
                        else _editRow.Entry.BoxedValue = new KeyboardShortcut(set);
                    }
                    catch (Exception e) { Warn("setting a key", e); }
                }
                _editRow = null; _capture = false;
                _modeFrame = Time.frameCount;
                ev.Use(); return;
            }
            // a value being typed
            if (_editRow != null)
            {
                if (k == KeyCode.Escape) { _editRow = null; _modeFrame = Time.frameCount; }
                else if (k == KeyCode.Return || k == KeyCode.KeypadEnter)
                {
                    MenuRow done = _editRow;
                    _editRow = null; _modeFrame = Time.frameCount; Click();
                    if (done.Take != null) Took(done, _edit);
                    else SetTyped(done, _edit);
                }
                else if (k == KeyCode.Backspace) { _editFresh = false; if (_edit.Length > 0) _edit = _edit.Substring(0, _edit.Length - 1); }
                else if (ch >= ' ' && ch != 127) { if (_editFresh) { _edit = ""; _editFresh = false; } if (_edit.Length < EditMax) _edit += ch; }
                ev.Use(); return;
            }
            if (_searching)
            {
                if (k == KeyCode.Escape) { _searching = false; _searchPage = null; _litQuiet = true; }
                else if (k == KeyCode.UpArrow) Move(page, ci, -1);
                else if (k == KeyCode.DownArrow) Move(page, ci, 1);
                else if (k == KeyCode.LeftArrow || k == KeyCode.RightArrow) Nudge(row, k == KeyCode.RightArrow ? 1 : -1, ev.shift);
                else if (k == KeyCode.Return || k == KeyCode.KeypadEnter) { if (row != null) Activate(row); }
                else if (k == KeyCode.Delete) ResetRow(ResetTarget(_lastMouse, page, row));
                else if (k == KeyCode.Backspace) { if (_query.Length > 0) { _query = _query.Substring(0, _query.Length - 1); _searchPage = null; } }
                else if (_query.Length == 0 && (ch == '/' || ch == '.') && Time.frameCount - _modeFrame <= 1) { }   // the character of the key that opened the search
                else if (ch >= ' ' && ch != 127 && _query.Length < 40) { _query += ch; _searchPage = null; }
                ev.Use(); return;
            }
            // Esc closes the menu; held until let go, so the game never sees it
            if (k == KeyCode.Escape) { EscHeld = true; _escFrame = Time.frameCount; Close(); ev.Use(); return; }
            // the menu's own key is read by the key watcher (once per press, not once per key repeat)
            if (k == Key.Value && k != KeyCode.None) { ev.Use(); return; }
            if (k == KeyCode.Tab) { _inNav = !_inNav; ev.Use(); return; }
            if (k == KeyCode.W) k = KeyCode.UpArrow; else if (k == KeyCode.S) k = KeyCode.DownArrow; else if (k == KeyCode.A) k = KeyCode.LeftArrow; else if (k == KeyCode.D) k = KeyCode.RightArrow;
            else if (k == KeyCode.R) k = KeyCode.Delete;
            // Q back and E open or take: they sit either side of W, so one hand does it all (Backspace and Enter are not them)
            else if (k == KeyCode.Backspace || k == KeyCode.Return || k == KeyCode.KeypadEnter) { ev.Use(); return; }
            // the search starts on the character, so it is the same key on every keyboard layout
            if (ch == '/' || k == KeyCode.Slash) { _searching = true; _query = ""; _searchPage = null; _modeFrame = Time.frameCount; ev.Use(); return; }
            // reset: the row under the mouse, wherever the keys are; without one, the cursor's row on the page
            if (k == KeyCode.Delete)
            {
                ResetRow(ResetTarget(_lastMouse, page, _inNav ? null : row));
                ev.Use(); return;
            }
            if (_inNav)
            {
                if (k == KeyCode.UpArrow) SetCat(_cat - 1);
                else if (k == KeyCode.DownArrow) SetCat(_cat + 1);
                else if (k == KeyCode.E || k == KeyCode.Space) { _inNav = false; Click(); }
                else return;
                ev.Use(); return;
            }
            if (k == KeyCode.UpArrow) Move(page, ci, -1);
            else if (k == KeyCode.DownArrow) Move(page, ci, 1);
            else if (k == KeyCode.PageUp) Move(page, ci, -Mathf.Max(1, VisRows - 1));
            else if (k == KeyCode.PageDown) Move(page, ci, Mathf.Max(1, VisRows - 1));
            else if (k == KeyCode.Q) { GoBack(); Click(); }
            else if (k == KeyCode.LeftArrow || k == KeyCode.RightArrow) Nudge(row, k == KeyCode.RightArrow ? 1 : -1, ev.shift);
            else if (k == KeyCode.E || k == KeyCode.Space) { if (row != null) Activate(row); }
            else return;
            ev.Use();
        }

        private void Click(Vector2 m, MenuPage page, int button)
        {
            // a click away from a value being typed keeps it, if it is one the setting takes; an action's text is dropped
            if (_editRow != null)
            {
                if (!_capture && _editRow.Take == null && _edit.Length > 0)
                    SetTyped(_editRow, _edit);
                _editRow = null; _capture = false;
            }
            if (_navR.Contains(m))
            {
                int i = NavAt(m);
                // a click in a panel makes it the active one, as in Far; heard unless that page is open and active already
                if (button == 0 && i >= 0 && i < _cats.Count)
                {
                    bool goes = _searching || !_inNav || _page != _cats[i];
                    _searching = false; _searchPage = null; SetCat(i); _inNav = true;
                    if (goes) Click();
                }
                return;
            }
            int at = RowAt(m, page);
            if (at < 0) return;
            MenuRow row = _vis[at];
            // One click moves the cursor to the row and does what E does, as in a game's own settings. The row under
            // the mouse is shaded and described in the box below, so it can be read before it is clicked.
            _inNav = false;
            if (page.Cur != row) { _armed = null; _say = null; }
            page.Cur = row; page.Last = at;
            if (button != 0) return;
            // On a number's bar: the value goes to the mouse, and follows it while held.
            if (OnBar(row, m.x)) { TakeHold(row); Slide(row, m.x); Click(); return; }
            _clicking = true;
            try { Activate(row); } finally { _clicking = false; }
        }

        // A and D, as Left and Right in Far: they only move a value along (a slider, the choice of a list). A switch is
        // flipped and a page opened or left with E and Q alone, so each key has one job.
        private void Nudge(MenuRow row, int dir, bool shift)
        {
            if (row == null || row.Kind != RowKind.Entry || row.Entry == null || row.Entry.SettingType == typeof(bool)) return;
            Change(row, dir, shift);
        }

        private void Activate(MenuRow row)
        {
            if (row.Kind != RowKind.Action || row.Take != null) Click();   // a line of text does nothing
            switch (row.Kind)
            {
                case RowKind.Up: GoBack(); return;
                case RowKind.Link:
                    _searching = false; _searchPage = null; _page = row.To;
                    // a page opens on its first setting, never on the ".." it was left by
                    if (_page.Cur == UpRow) { _page.Cur = null; _page.Last = 0; }
                    return;
                case RowKind.Action:
                    if (row.Take == null) return;
                    if (row.Ask != null) { _editRow = row; _capture = false; _edit = ""; _editFresh = false; _modeFrame = Time.frameCount; return; }
                    if (row.Confirm && _armed != row) { _armed = row; _armedByClick = _clicking; return; }
                    Took(row, null);
                    return;
                case RowKind.Group:
                {
                    bool all = true; foreach (ConfigEntryBase p in row.Parts) if (!(bool)p.BoxedValue) all = false;
                    Change(row, all ? -1 : 1, false);
                    return;
                }
                case RowKind.Entry: break;
                default: return;
            }
            ConfigEntryBase e = row.Entry; Type t = e.SettingType;
            // MONOLITH's own keys are text (an input path); another mod's KeyCode or KeyboardShortcut is set by the key capture below
            if (row.Bind && t == typeof(string)) { _bindRow = row; _bindEnterUp = false; _modeFrame = Time.frameCount; return; }
            if (t == typeof(bool)) { e.BoxedValue = !(bool)e.BoxedValue; return; }
            if (t == typeof(KeyCode) || t == typeof(KeyboardShortcut) || TextKey(e)) { _editRow = row; _capture = true; _modeFrame = Time.frameCount; return; }
            // one of several, or a color: a list or the colors open
            if (t == typeof(Color) || IsPick(row))
            {
                if (t == typeof(Color)) OpenPalette(row); else OpenList(row);
                _modeFrame = Time.frameCount;
                return;
            }
            _editRow = row; _capture = false; _modeFrame = Time.frameCount;
            _edit = row.Percent ? Mathf.RoundToInt(Number(e) * 100f).ToString(CultureInfo.InvariantCulture)
                : t == typeof(float) ? ((float)e.BoxedValue).ToString("0.###", CultureInfo.InvariantCulture) : e.GetSerializedValue();
            _editFresh = true;
        }

        // a row's own action: its answer is shown, and a page that it took away is left
        private void Took(MenuRow row, string typed)
        {
            _armed = null;
            try { Say(row.Take(typed)); } catch (Exception ex) { Say(Lang.T("Did not work: ") + ex.Message); }
            while (_page != null && _page.Parent != null)
            {
                bool there = false;
                foreach (MenuRow r in _page.Parent.Rows) if (r.To == _page) there = true;
                if (there) break;
                _page = _page.Parent;
            }
        }

        // white, red, yellow, green, cyan, blue, magenta (the row ezCrosshair's own window had)
        private static readonly Color32[] MainColors =
        {
            new Color32(255, 255, 255, 255), new Color32(255, 0, 0, 255), new Color32(255, 255, 0, 255), new Color32(0, 255, 0, 255),
            new Color32(0, 255, 255, 255), new Color32(0, 0, 255, 255), new Color32(255, 0, 255, 255)
        };

        private static object[] Choices(MenuRow row)
        {
            ConfigEntryBase e = row.Entry;
            if (row.Options != null)
            {
                // empty first, then what the game has; a value that is not among them stays a choice
                var pick = row.Fixed ? new List<object>() : new List<object> { "" };
                string[] o = null; try { o = row.Options(); } catch (Exception ex) { Warn("a row's choices", ex); }
                if (o != null) foreach (string s in o) if (!string.IsNullOrEmpty(s) && !pick.Contains(s)) pick.Add(s);
                object now = e.BoxedValue;
                if (!pick.Contains(now)) pick.Add(now);
                return pick.ToArray();
            }
            Type t = e.SettingType;
            if (t == typeof(Color))
            {
                var colors = new List<object>();
                foreach (Color32 c in MainColors) colors.Add((Color)c);
                if (!colors.Contains(e.BoxedValue)) colors.Insert(0, e.BoxedValue);
                return colors.ToArray();
            }
            if (t.IsEnum && t != typeof(KeyCode)) return Boxed(Enum.GetValues(t));
            AcceptableValueBase av = e.Description != null ? e.Description.AcceptableValues : null;
            PropertyInfo p = av != null ? av.GetType().GetProperty("AcceptableValues") : null;
            return p != null ? Boxed(p.GetValue(av, null) as Array) : null;
        }

        private static object[] Boxed(Array a)
        {
            if (a == null) return null;
            var o = new object[a.Length]; a.CopyTo(o, 0); return o;
        }

        // a step that reads well: 1, 2 or 5 times a power of ten, the nearest to what was asked
        private static float Nice(float raw)
        {
            if (raw <= 0f) return 0.01f;
            float pow = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(raw))), m = raw / pow;
            return (m < 1.5f ? 1f : m < 3.5f ? 2f : m < 7.5f ? 5f : 10f) * pow;
        }

        /// <summary>Left or right on a row: off or on, the next choice, or a step of a number.</summary>
        private static void Change(MenuRow row, int dir, bool big)
        {
            try
            {
                if (row.Kind == RowKind.Group)
                {
                    foreach (ConfigEntryBase p in row.Parts) p.BoxedValue = dir > 0;
                    return;
                }
                if (row.Kind != RowKind.Entry) return;
                ConfigEntryBase e = row.Entry; Type t = e.SettingType;
                object[] c = Choices(row);
                if (c != null && c.Length > 0)
                {
                    int i = Array.IndexOf(c, e.BoxedValue);
                    e.BoxedValue = c[((i < 0 ? 0 : i) + dir + c.Length) % c.Length];
                    return;
                }
                if (t != typeof(float) && t != typeof(int)) return;
                AcceptableValueBase av = e.Description != null ? e.Description.AcceptableValues : null;
                PropertyInfo min = av != null ? av.GetType().GetProperty("MinValue") : null, max = av != null ? av.GetType().GetProperty("MaxValue") : null;
                bool ranged = min != null && max != null;
                if (t == typeof(int))
                {
                    long v = (int)e.BoxedValue, a = ranged ? (int)min.GetValue(av, null) : int.MinValue, b = ranged ? (int)max.GetValue(av, null) : int.MaxValue;
                    long step = ranged && b - a > 1000 ? Mathf.Max(1, Mathf.RoundToInt(Nice((b - a) / 300f))) : 1;
                    e.BoxedValue = (int)Math.Max(a, Math.Min(b, v + dir * step * (big ? 10 : 1)));
                }
                else
                {
                    float v = (float)e.BoxedValue, a = ranged ? (float)min.GetValue(av, null) : float.MinValue, b = ranged ? (float)max.GetValue(av, null) : float.MaxValue;
                    float step = ranged ? Nice((b - a) / 100f) : Nice(Mathf.Max(Mathf.Abs(v), 0.2f) / 20f);
                    v = Mathf.Clamp(v + dir * step * (big ? 10f : 1f), a, b);
                    e.BoxedValue = Px(v * 1000f) / 1000f;
                }
            }
            catch { }
        }
    }

    /// <summary>While the menu is open the game's pause script waits (it would lock the cursor again every frame), and the
    /// escape that closes the menu does not reach the game's own menus.</summary>
    internal static class MenuHooks
    {
        internal static void Install(Harmony h)
        {
            Type me = typeof(MenuHooks);
            h.Patch(AccessTools.Method(typeof(PauseManager), "Update"), new HarmonyMethod(me, nameof(PausePrefix)));
            h.Patch(AccessTools.Method(typeof(PauseManager), "Menu"), new HarmonyMethod(me, nameof(EscapePrefix)));
            MethodInfo tween = AccessTools.Method(typeof(WindowPositionTween), "Update");
            if (tween != null) h.Patch(tween, new HarmonyMethod(me, nameof(EscapePrefix)));
            // the match chat opens on Enter and then takes the keyboard every frame: it waits while the menu is open
            // (Enter is the menu's own key), the way the STRAFTH menu does it
            MethodInfo chat = AccessTools.Method(typeof(MatchChat), "Update");
            if (chat != null) h.Patch(chat, new HarmonyMethod(me, nameof(ChatPrefix)));
        }

        private static bool ChatPrefix() { return !BundleMenu.Opened; }

        // Other mods' prefixes on the chat's Update still run when ours skips it: ChatCommands opens the chat on "/", which is
        // the menu's search key. The first time the menu opens, each of those prefixes gets this one
        // in front of it, so it waits while the menu is open too. Once: the mods are all loaded by then.
        private static bool _othersHeld;
        internal static void HoldOtherChatPrefixes()
        {
            if (_othersHeld) return;
            _othersHeld = true;
            try
            {
                MethodInfo chat = AccessTools.Method(typeof(MatchChat), "Update");
                var info = chat != null ? Harmony.GetPatchInfo(chat) : null;
                if (info == null) return;
                var h = new Harmony("dorsth.straftat.monolith.chatwait");
                var wait = new HarmonyMethod(typeof(MenuHooks), nameof(ChatPrefix));
                foreach (var p in info.Prefixes)
                {
                    if (p.PatchMethod == null || p.PatchMethod.DeclaringType == typeof(MenuHooks)) continue;
                    try { h.Patch(p.PatchMethod, wait); } catch (Exception e) { BundleMenu.Warn("holding another mod's chat keys", e); }
                }
            }
            catch (Exception e) { BundleMenu.Warn("holding other mods' chat keys", e); }
        }

        private static bool PausePrefix(PauseManager __instance)
        {
            if (!BundleMenu.Opened) return true;
            __instance.pause = true;
            return false;
        }

        private static bool EscapePrefix() { return !BundleMenu.Opened && !BundleMenu.EscHeld; }
    }
}

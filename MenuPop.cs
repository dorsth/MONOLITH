// MONOLITH - the menu's dropdowns: a list to pick one of several from, and the colors to pick one from. Dorsth was here.
//
// Both open on E (or a click) on a row. What the cursor is on is applied at once, so you see or hear it; E or Enter
// keeps it, Q or Escape puts back what was there (a click beside a list does too; beside the colors it keeps the color).
// A list hangs under its row, inside the page, in the manner of a Far dropdown: it covers rows of that page and
// nothing else. Up and down, page up and down.
// A list whose choices have pictures (crosshairs, hitmarker line ends, outfits, hats) shows the pictures, up to seven in a row,
// with the name of the one the cursor is on in its frame. The colors: 24 in three rows, the keys to pick, a hex value
// typed for any other color, a slider for its opacity, R for the default.
// The pictures and the colors are a window of their own. Clicked open, it is at the bottom right of the mouse, as the
// picker of KovaaK's is; opened with a key, beside the menu, level with its row. It can be dragged by its frame. It
// may be over the game, so it has the shadow of a dialog in Far.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Monolith
{
    internal sealed partial class BundleMenu
    {
        private sealed class Pop
        {
            public MenuRow Row; public object Was;
            public object[] Values; public string[] Labels;
            public bool Palette; public int Cur, Top;
            public bool Grid; public int Across = 1;   // pictures, Across of them in a row: Top and Shown then count rows of pictures
            public bool Out { get { return Grid || Palette; } }   // a window of its own: the pictures, the colors
            public bool Placed, Moving; public Vector2 At, Grab;   // that window: where it is, once opened; held by the frame, and where on it
            public bool OnFade;                // the cursor is on the opacity, under the colors
            public string Typed = ""; public bool Editing;   // the hex value as typed so far; Editing: it was clicked
            public bool Free, Dragging;        // the view was scrolled away from the cursor (wheel, scroll bar); the scroll bar is held
            public Rect R; public int Shown;
            // A long list is searched as the menu is: / starts it, and the list then holds only the names with what is
            // typed in them. All: every choice, which also sets the size of the list, so it does not jump as you type
            public object[] AllValues; public string[] AllLabels; public string Query = ""; public bool Finding;
        }

        private Pop _pop;
        // the last choice of a list of files: none of them, it opens their folder (MenuRow.OpenFolder)
        private static readonly object FolderItem = new object();
        // a list shows up to 8 names at a time, as Far's dropdowns (CBoxMaxHeight), so it stays near its row
        private const int PaletteCols = 8, PaletteRows = 3, SwatchCols = 3, ListRows = 8, DefaultSlot = PaletteCols * PaletteRows;
        // a picture is 3 rows high and as wide, which fits a crosshair at its own size; up to 3 rows of 7 show at a time
        private const int IconRows = 3, GridCols = 7, GridRows = 3;
        // the 16 colors of Far's Color dialog, in its order: the dark eight, then the bright eight; then eight between them
        private static readonly Color32[] Swatches =
        {
            new Color32(0x00, 0x00, 0x00, 0xFF), new Color32(0x00, 0x00, 0x80, 0xFF), new Color32(0x00, 0x80, 0x00, 0xFF), new Color32(0x00, 0x80, 0x80, 0xFF),
            new Color32(0x80, 0x00, 0x00, 0xFF), new Color32(0x80, 0x00, 0x80, 0xFF), new Color32(0x80, 0x80, 0x00, 0xFF), new Color32(0xC0, 0xC0, 0xC0, 0xFF),
            new Color32(0x80, 0x80, 0x80, 0xFF), new Color32(0x00, 0x00, 0xFF, 0xFF), new Color32(0x00, 0xFF, 0x00, 0xFF), new Color32(0x00, 0xFF, 0xFF, 0xFF),
            new Color32(0xFF, 0x00, 0x00, 0xFF), new Color32(0xFF, 0x00, 0xFF, 0xFF), new Color32(0xFF, 0xFF, 0x00, 0xFF), new Color32(0xFF, 0xFF, 0xFF, 0xFF),
            new Color32(0x40, 0x40, 0x40, 0xFF), new Color32(0x00, 0x80, 0xFF, 0xFF), new Color32(0x80, 0xFF, 0x00, 0xFF), new Color32(0x00, 0xFF, 0x80, 0xFF),
            new Color32(0xFF, 0x80, 0x00, 0xFF), new Color32(0xFF, 0x00, 0x80, 0xFF), new Color32(0xFF, 0xC0, 0x00, 0xFF), new Color32(0x80, 0x00, 0xFF, 0xFF),
        };

        private static string LabelOf(MenuRow row, object v)
        {
            // a language reads as its own name, whatever language the menu is in
            if (v is Lang.Language) return (Lang.Language)v == Lang.Language.Russian ? "Русский" : "English";
            if (v is string) { string s = (string)v; return s.Length == 0 ? Lang.T(row != null && row.Empty != null ? row.Empty : "(empty)") : Lang.T(s); }
            if (v is float) return ((float)v).ToString("0.###", CultureInfo.InvariantCulture);
            if (v is DorsthTweaks.DorsthTweaksPlugin.LineEnds && v.ToString().StartsWith("Solid", StringComparison.Ordinal)) return Lang.T("Solid " + v.ToString().Substring(5).ToLowerInvariant());
            if (v is ViewmodelTweaks.Weapon) return Lang.T(ViewmodelTweaks.Weapons.Label((ViewmodelTweaks.Weapon)v));
            return v != null ? Lang.T(v.ToString()) : "";
        }

        // a list that shows pictures: its choices have them, and they can be drawn now
        private static bool Pictures(MenuRow row) { return row.Icon != null && (row.IconReady == null || row.IconReady()); }

        private void OpenList(MenuRow row)
        {
            object[] values = Choices(row);
            if (values == null || values.Length == 0) return;
            if (row.OpenFolder != null) { Array.Resize(ref values, values.Length + 1); values[values.Length - 1] = FolderItem; }
            var p = new Pop { Row = row, Was = row.Entry.BoxedValue, Values = values, Labels = new string[values.Length], Grid = Pictures(row) };
            for (int i = 0; i < values.Length; i++) p.Labels[i] = values[i] == FolderItem ? Lang.T("Open folder") : LabelOf(row, values[i]);
            p.Cur = Mathf.Max(0, Array.IndexOf(values, p.Was));
            p.AllValues = p.Values; p.AllLabels = p.Labels;
            Open(p);
        }

        // The list again, with only what holds the query, in its label or its own name. The cursor stays on the choice
        // in use when it is still there; else it is on none, so typing plays no sound and changes nothing until a name
        // is picked.
        private void PopFind(Pop p)
        {
            var values = new List<object>(); var labels = new List<string>();
            for (int i = 0; i < p.AllValues.Length; i++)
            {
                bool folder = p.AllValues[i] == FolderItem;
                if (p.Query.Length == 0 || (!folder && (Has(p.AllLabels[i], p.Query) || Has(p.AllValues[i].ToString(), p.Query)))) { values.Add(p.AllValues[i]); labels.Add(p.AllLabels[i]); }
            }
            p.Values = values.ToArray(); p.Labels = labels.ToArray();
            int at = Array.IndexOf(p.Values, p.Row.Entry.BoxedValue);
            p.Cur = p.Query.Length == 0 ? Mathf.Max(0, at) : at;
            p.Top = 0; p.Free = false; _listFor = null; _gridFor = null;
        }

        // clicked open, the pictures and the colors are at the bottom right of the mouse
        private void Open(Pop p)
        {
            if (p.Out && _clicking) { p.At = Event.current.mousePosition; p.Placed = true; }
            _pop = p;
        }

        private void OpenPalette(MenuRow row)
        {
            Color was = (Color)row.Entry.BoxedValue;
            var values = new List<object>();
            foreach (Color32 c32 in Swatches) values.Add((Color)c32);
            values.Add((Color)row.Entry.DefaultValue);
            var p = new Pop { Row = row, Was = was, Values = values.ToArray(), Palette = true, Cur = -1 };
            // the cursor starts on the color in use, if it is one of them; a color of your own has none
            for (int i = DefaultSlot - 1; i >= 0; i--) if (Same((Color)values[i], was)) { p.Cur = i; break; }
            Open(p);
        }

        private static bool Same(Color a, Color b) { return Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.004f; }

        // (with the cursor on "Open folder" the setting stays on what the cursor was on before)
        private void PopApply()
        {
            Pop p = _pop;
            if (p.Cur < 0 || p.Values[p.Cur] == FolderItem) return;
            try
            {
                object v = p.Values[p.Cur];
                if (p.Palette && p.Cur != DefaultSlot) { Color c = (Color)v; c.a = ((Color)p.Row.Entry.BoxedValue).a; v = c; }   // another color, as see-through as it was
                p.Row.Entry.BoxedValue = v;
            }
            catch (Exception e) { Warn("picking from a list", e); }
        }

        private static void Fade(Pop p, float to)
        {
            try { Color c = (Color)p.Row.Entry.BoxedValue; c.a = Mathf.Clamp01(Px(to * 20f) / 20f); p.Row.Entry.BoxedValue = c; } catch (Exception e) { Warn("the opacity of a color", e); }
        }

        // the mouse on the opacity: the knob goes where the mouse is
        private void FadeAt(Pop p, float mouseX) { Fade(p, (mouseX - HexField(p).x - (FadeCell + 0.5f) * _cw) / ((FadeCells - 1) * _cw)); }

        // "Open folder", taken: the folder opens, the list closes and the setting is what it was. False for any other choice.
        private bool PopFolder()
        {
            Pop p = _pop;
            if (p.Cur < 0 || p.Values[p.Cur] != FolderItem) return false;
            PopClose(false);
            try { p.Row.OpenFolder(); } catch (Exception e) { Warn("opening a folder", e); }
            return true;
        }

        private void PopClose(bool keep)
        {
            LetGo();
            Pop p = _pop; _pop = null;
            if (p == null) return;
            if (!keep) { try { if (!Equals(p.Row.Entry.BoxedValue, p.Was)) p.Row.Entry.BoxedValue = p.Was; } catch (Exception e) { Warn("closing a list", e); } }
            _modeFrame = Time.frameCount;
        }

        private void PopMove(int to)
        {
            Pop p = _pop;
            to = Mathf.Clamp(to, 0, p.Values.Length - 1);
            p.Free = false;
            if (to == p.Cur) return;
            p.Cur = to; p.Editing = false;
            PopApply();
        }

        private void PopKeys(Event ev)
        {
            Pop p = _pop; KeyCode k = ev.keyCode; char ch = ev.character;
            if (k == KeyCode.None && Time.frameCount == _modeFrame) { ev.Use(); return; }
            // the menu's own keys work here too: WASD move, E selects, Q cancels, R resets a color. In the hex value,
            // once clicked or started with a digit, A, D and E are hex digits instead
            bool hex = p.Palette && p.Editing;
            if (!p.Palette)
            {
                if (p.Finding)
                {
                    if (k == KeyCode.Escape) { p.Finding = false; p.Query = ""; PopFind(p); ev.Use(); return; }
                    if (k == KeyCode.Backspace) { if (p.Query.Length > 0) { p.Query = p.Query.Substring(0, p.Query.Length - 1); PopFind(p); } ev.Use(); return; }
                    if (k == KeyCode.None && ch >= ' ' && ch != 127) { if (p.Query.Length < 40) { p.Query += ch; PopFind(p); } ev.Use(); return; }
                }
                else if (ch == '/' || k == KeyCode.Slash) { p.Finding = true; p.Query = ""; _modeFrame = Time.frameCount; ev.Use(); return; }
            }
            // while a list is searched, letters are typed, so only the arrows move
            if (!(hex && (k == KeyCode.A || k == KeyCode.D || k == KeyCode.E)) && !p.Finding)
            {
                if (k == KeyCode.W) k = KeyCode.UpArrow; else if (k == KeyCode.S) k = KeyCode.DownArrow;
                else if (k == KeyCode.A) k = KeyCode.LeftArrow; else if (k == KeyCode.D) k = KeyCode.RightArrow;
                else if (k == KeyCode.E) k = KeyCode.Return; else if (k == KeyCode.Q) k = KeyCode.Escape;
                else if (k == KeyCode.R && p.Palette) k = KeyCode.Delete;
            }
            if (k == KeyCode.Escape) { PopClose(false); ev.Use(); return; }
            if (k == KeyCode.Return || k == KeyCode.KeypadEnter)
            {
                if (p.Palette && p.Typed.Length > 0 && !TryHex(p)) { p.Typed = ""; ev.Use(); return; }
                if (!PopFolder()) PopClose(true);
                Click(); ev.Use(); return;
            }
            // reset: the default, and the colors stay open
            if (p.Palette && k == KeyCode.Delete) { p.Typed = ""; p.Cur = -1; PopMove(DefaultSlot); ev.Use(); return; }
            int c = p.Cur;
            // a search that left the cursor on nothing: any move starts on the first name
            if (!p.Palette && c < 0 && p.Values.Length > 0 && (k == KeyCode.UpArrow || k == KeyCode.DownArrow || k == KeyCode.LeftArrow || k == KeyCode.RightArrow || k == KeyCode.PageUp || k == KeyCode.PageDown || k == KeyCode.Home || k == KeyCode.End)) { PopMove(0); ev.Use(); return; }
            // under the colors, and under a color of your own, is its opacity
            if (p.Palette && p.OnFade && (k == KeyCode.LeftArrow || k == KeyCode.RightArrow)) { Fade(p, ((Color)p.Row.Entry.BoxedValue).a + (k == KeyCode.LeftArrow ? -0.05f : 0.05f)); ev.Use(); return; }
            if (p.Palette && p.OnFade && (k == KeyCode.UpArrow || k == KeyCode.DownArrow)) { p.OnFade = k == KeyCode.DownArrow; ev.Use(); return; }
            if (p.Palette && !p.Row.NoFade && k == KeyCode.DownArrow && (c < 0 || c >= DefaultSlot - PaletteCols)) { p.Typed = ""; p.Editing = false; p.OnFade = true; ev.Use(); return; }
            // the colors move in their rows of eight; a typed hex value goes on below
            if (p.Palette && (k == KeyCode.UpArrow || k == KeyCode.DownArrow || k == KeyCode.LeftArrow || k == KeyCode.RightArrow))
            {
                p.Typed = "";
                if (k == KeyCode.UpArrow) PopMove(c >= PaletteCols ? c - PaletteCols : Mathf.Max(c, 0));
                else if (k == KeyCode.DownArrow) PopMove(c < 0 ? 0 : c < DefaultSlot - PaletteCols ? c + PaletteCols : c);
                else if (k == KeyCode.LeftArrow) PopMove(c < 0 ? 0 : c < DefaultSlot && c % PaletteCols > 0 ? c - 1 : c);
                else PopMove(c < 0 ? 0 : c < DefaultSlot && c % PaletteCols < PaletteCols - 1 ? c + 1 : c);
                ev.Use(); return;
            }
            // up and down go a name, or a row of pictures; from the first and the last row they stay, and a list
            // that was scrolled away shows the cursor again
            else if (k == KeyCode.UpArrow) PopMove(p.Cur >= p.Across ? p.Cur - p.Across : p.Cur);
            else if (k == KeyCode.DownArrow) PopMove(p.Cur / p.Across < (p.Values.Length - 1) / p.Across ? p.Cur + p.Across : p.Cur);
            else if (k == KeyCode.LeftArrow) PopMove(p.Cur - 1);
            else if (k == KeyCode.RightArrow) PopMove(p.Cur + 1);
            else if (k == KeyCode.PageUp && !p.Palette) PopMove(p.Cur - Mathf.Max(1, p.Shown - 1) * p.Across);
            else if (k == KeyCode.PageDown && !p.Palette) PopMove(p.Cur + Mathf.Max(1, p.Shown - 1) * p.Across);
            else if (k == KeyCode.Home && !p.Palette) PopMove(0);
            else if (k == KeyCode.End && !p.Palette) PopMove(p.Values.Length - 1);
            else if (k == KeyCode.Backspace) { if (p.Typed.Length > 0) p.Typed = p.Typed.Substring(0, p.Typed.Length - 1); }
            // a hex value, typed: taken as soon as it is whole
            else if (p.Palette && (hex ? Uri.IsHexDigit(ch) : char.IsDigit(ch)) && p.Typed.Length < 6) { p.Editing = true; p.OnFade = false; p.Typed += char.ToUpperInvariant(ch); if (p.Typed.Length == 6) TryHex(p); }
            ev.Use();
        }

        private static bool TryHex(Pop p)
        {
            Color c;
            if (!ColorUtility.TryParseHtmlString("#" + p.Typed, out c)) return false;
            c.a = ((Color)p.Row.Entry.BoxedValue).a;
            try { p.Row.Entry.BoxedValue = c; } catch { return false; }
            // the cursor goes to the color typed, if it is one of them
            p.Cur = -1;
            for (int i = p.Values.Length - 1; i >= 0; i--) if (Same((Color)p.Values[i], c)) { p.Cur = i; break; }
            return true;
        }

        // Where a dropdown is. Its frame is half a cell inside p.R and what it holds a cell inside the frame, from the
        // row after p.R's first; the pictures and the colors are GridPad inside the frame. False when the row is no longer on the page.
        private bool PopLay(Pop p)
        {
            MenuPage page = Current();
            int at = _vis.IndexOf(p.Row) - page.Top;
            if (at < 0 || at >= VisRows) return false;
            float w, h, y = _rowY0 + at * _ch;
            if (p.Out)
            {
                // the hex row half a row under the colors, the opacity under it
                if (p.Palette) { p.Shown = PaletteRows + (p.Row.NoFade ? 1 : 2); w = PaletteCols * SwatchW + 2f * GridPad + _cw; h = (p.Shown + 1) * _ch + 2f * GridPad + Px(0.5f * _ch); }
                else
                {
                    // a few more than one row holds: two even rows (the hitmarkers: the solid ones under the others)
                    int n = p.AllValues.Length;
                    p.Across = n > GridCols && n <= 2 * GridCols ? (n + 1) / 2 : Mathf.Min(GridCols, n);
                    int rows = (p.AllValues.Length + p.Across - 1) / p.Across;
                    p.Shown = Mathf.Min(rows, GridRows);
                    // room for the scroll bar beside the pictures when not all rows show
                    w = p.Across * IconRows * _ch + 2f * GridPad + (rows > p.Shown ? 2.5f : 1f) * _cw; h = p.Shown * IconRows * _ch + 2f * GridPad + _ch;
                    // with one or two pictures still wide enough for a name
                    w = Mathf.Max(w, 20f * _cw);
                }
                // Opened with a key: beside the menu, its first row level with the setting's row, and never lower than
                // the panel. Clicked open it is at the mouse already (Open). From there it goes where it is dragged,
                // and it stays on the screen, its shadow too.
                if (!p.Placed) { p.At = new Vector2(_win.xMax, Mathf.Min(y - _ch, _pageR.yMax - h)); p.Placed = true; }
                p.R = new Rect(Px(Mathf.Max(0f, Mathf.Min(p.At.x, Screen.width - w - 2f * _cw))), Px(Mathf.Max(0f, Mathf.Min(p.At.y, Screen.height - h - _ch))), w, h);
                return true;
            }
            // A list: under the row. Its names start on the column the controls' room starts on, and its frame ends
            // on the column the values end on.
            int longest = 0;
            foreach (string s in p.AllLabels) if (s.Length > longest) longest = s.Length;
            p.Shown = Mathf.Min(p.AllValues.Length, ListRows);
            // wider, to the left, only for a name that would not fit
            w = Mathf.Min(_pageR.width - 2f * _cw, Mathf.Max(_pageR.xMax - _cw - ControlX(ColsFor()) + NameIn, (Mathf.Min(longest, 40) + 9) * _cw));
            // It stays among the page's rows: near the bottom it shows fewer names, as long as 4 still fit, and else
            // it opens above its row. So many rows of it fit under its row and above it, its frame taken off:
            int under = VisRows - at - 3, above = at - 2;
            bool up = under < p.Shown && under < 4 && above > under;
            p.Shown = Mathf.Clamp(up ? above : under, 1, p.Shown);
            h = (p.Shown + 2) * _ch;
            p.R = new Rect(Px(_pageR.xMax - _cw - w), up ? y - h : y + _ch, w, h);
            return true;
        }

        // how far inside a list a name starts: half a cell to its frame, the frame and its gap, half a cell, the tick
        private float NameIn { get { return _cw * 3f + Thin * 3f + Gap; } }
        // what a dropdown scrolls by: names, or rows of pictures
        private static int PopRows(Pop p) { return p.Grid ? (p.Values.Length + p.Across - 1) / p.Across : p.Values.Length; }
        private float PopRowH(Pop p) { return p.Grid ? IconRows * _ch : _ch; }
        // the frame of a dropdown: half a cell inside it
        private Rect PopFrame(Pop p) { return new Rect(p.R.x + _cw * 0.5f, p.R.y + _ch * 0.5f, p.R.width - _cw, p.R.height - _ch); }
        // The room between the pictures and their frame, the same on every side: a row's height. The name of the
        // picture in hand stands half a row into it from the bottom line, and that half row touched the pictures.
        private float GridPad { get { return Px(_ch); } }
        // where the pictures start
        private float PopLeft(Pop p) { return Px(p.R.x + 0.5f * _cw) + GridPad; }
        // where what a dropdown holds starts
        private float PopTop(Pop p) { return p.Out ? Px(p.R.y + 0.5f * _ch) + GridPad : p.R.y + _ch; }

        // one color of the dropdown: three cells, on whole pixels so the colors touch
        private float SwatchW { get { return Px(SwatchCols * _cw); } }

        // which item of the dropdown the mouse is on, or -1
        private int PopAt(Vector2 m)
        {
            Pop p = _pop;
            if (!p.R.Contains(m)) return -1;
            // a list is one column, wherever the mouse is across it
            int across = p.Palette ? PaletteCols : p.Across, rows = p.Palette ? PaletteRows : p.Shown;
            int col = p.Out ? Mathf.FloorToInt((m.x - PopLeft(p)) / (p.Palette ? SwatchW : IconRows * _ch)) : 0, row = Mathf.FloorToInt((m.y - PopTop(p)) / PopRowH(p)), i = (p.Top + row) * across + col;
            return col < 0 || col >= across || row < 0 || row >= rows || i >= p.Values.Length ? -1 : i;
        }

        // the scroll bar of a long list: one cell wide on its right frame, over its rows
        private Rect PopBar(Pop p) { return new Rect(BarX(p.R.xMax - _cw * 0.5f), PopTop(p), _cw * BarW, p.Shown * PopRowH(p)); }

        // the list shows from where the mouse is on its scroll bar
        private void PopScrollTo(Pop p, float y) { p.Top = Mathf.RoundToInt(BarAt(PopBar(p), y) * Mathf.Max(0, PopRows(p) - p.Shown)); p.Free = true; }

        private void PopMouse(Event ev)
        {
            Pop p = _pop;
            bool scrolls = !p.Palette && PopRows(p) > p.Shown;
            // the wheel scrolls the list, as in Far; it does not change the setting
            if (ev.type == EventType.ScrollWheel) { if (scrolls) { int by = p.Grid ? 1 : 3; p.Top = Mathf.Clamp(p.Top + (ev.delta.y > 0 ? by : -by), 0, PopRows(p) - p.Shown); p.Free = true; } return; }
            if (ev.type == EventType.MouseUp) { p.Dragging = p.Moving = false; LetGo(); return; }
            if (ev.type == EventType.MouseDrag) { if (p.Dragging) PopScrollTo(p, ev.mousePosition.y); else if (p.Moving) p.At = ev.mousePosition - p.Grab; else if (_dragRow != null) { _dragX = ev.mousePosition.x; _dragMoved = true; } return; }
            if (ev.type != EventType.MouseDown) return;
            // a press starts afresh, should the release of the last one have been lost
            p.Dragging = p.Moving = false;
            if (scrolls && ev.button == 0 && PopBar(p).Contains(ev.mousePosition)) { p.Dragging = true; PopScrollTo(p, ev.mousePosition.y); return; }
            Vector2 m = ev.mousePosition;
            if (p.Palette && ev.button == 0 && HexField(p).Contains(m)) { p.Editing = true; p.OnFade = false; p.Typed = ""; return; }
            // a click anywhere else leaves the hex value, and a half-typed one with it
            if (p.Palette) { p.Editing = false; p.Typed = ""; }
            if (p.Palette && !p.Row.NoFade && ev.button == 0 && FadeField(p).Contains(m)) { p.OnFade = true; TakeHold(p.Row); _dragX = m.x; DragStep(); return; }
            int i = PopAt(m);
            // a click beside a list puts back what was there, since the mouse over it moved the cursor; beside the colors it
            // keeps the color picked, which only a key chose. A click on a list between its items does
            // nothing. The pictures and the colors are held by it: they go where the mouse goes until it is let go
            if (ev.button != 0 || i < 0)
            {
                if (ev.button != 0 || !p.R.Contains(m)) PopClose(p.Palette);
                else if (p.Out) { p.Moving = true; p.Grab = m - p.R.position; }
                return;
            }
            // a click takes it and closes, a color too, as every list does
            PopMove(i); PopApply(); Click();
            if (!PopFolder()) PopClose(true);
        }

        // the hex value: the row half a row under the colors, as wide as they are
        private Rect HexField(Pop p) { return new Rect(PopLeft(p), PopTop(p) + PaletteRows * _ch + Px(0.5f * _ch), PaletteCols * SwatchW, _ch); }

        // the opacity: the row under it. Its bar starts after the longest name, Видимость, and ends before 100%
        private const int FadeCell = 11, FadeCells = 7;
        private Rect FadeField(Pop p) { Rect f = HexField(p); f.y += _ch; return f; }

        private string _fadeName, _fadeText; private int _fadeLen;
        private string _hexName, _hexNow, _hexText; private int _hexStamp = -1;

        // The colors, touching, as in Far's Color dialog; under them the hex value of the color the row has, which a
        // click or a digit starts typing over. The default is under the panels with every other row's, and on R.
        private void PaletteDraw(Pop p, Vector2 mouse)
        {
            Rect f = HexField(p);
            float sw = SwatchW, y0 = PopTop(p);
            for (int i = 0; i < DefaultSlot; i++)
            {
                Rect s = new Rect(f.x + (i % PaletteCols) * sw, y0 + (i / PaletteCols) * _ch, sw, _ch);
                Color c = (Color)p.Values[i];
                Fill(s, new Color(c.r, c.g, c.b, 1f));
                if (i == p.Cur) Outline(s, p.OnFade ? Frame : KnobCur);
            }
            bool typing = p.Editing || p.Typed.Length > 0;
            if (typing) Fill(f, Bar); else if (f.Contains(mouse)) Fill(f, Hover);
            if (_hexStamp != _stamp)
            {
                _hexStamp = _stamp;
                _hexName = "<color=" + Txt + ">" + Esc(Lang.T("Hex")) + "</color>";
                Color now = (Color)p.Row.Entry.BoxedValue; string faint = Percent(now);
                _hexNow = Hex(now); _fadeLen = faint.Length;
                _fadeName = "<color=" + Txt + ">" + Esc(Lang.T("Opacity")) + "</color>"; _fadeText = "<color=" + Val + ">" + faint + "</color>";
                _hexText = "<color=" + Val + ">" + _hexNow + "</color>";
            }
            HexText(f, 1, _hexName);
            // The value ends a cell inside the row, as Hex starts one. Typed, it stands a cell further left: the
            // cell after it is the cursor's. Clicked and nothing typed yet: the value it has, grey, until the first
            // digit replaces it.
            if (!typing) HexText(f, -_hexNow.Length - 1, _hexText);
            else if (p.Typed.Length == 0) HexText(f, -_hexNow.Length - 2, Typing(_hexNow, true));
            else HexText(f, -p.Typed.Length - 2, Typing(p.Typed, false));
            if (p.Row.NoFade) return;
            f = FadeField(p);
            if (p.OnFade) Fill(f, Bar); else if (f.Contains(mouse)) Fill(f, Hover);
            HexText(f, 1, _fadeName); HexText(f, -_fadeLen - 1, _fadeText);
            // the same line and knob as a slider in the menu (Knob)
            float x = f.x + FadeCell * _cw, t = Mathf.Max(2f, Px(_ch / 12f)), mid = Px(f.y + _ch * 0.5f), kx = Px(x + ((Color)p.Row.Entry.BoxedValue).a * (FadeCells - 1) * _cw);
            Fill(new Rect(x, mid - t * 0.5f, FadeCells * _cw, t), FrameDim); Fill(new Rect(x, mid - t * 0.5f, kx - x + _cw * 0.5f, t), Color.white);
            Fill(new Rect(kx, Px(f.y + _ch * 0.17f), _cw, Px(_ch * 0.66f)), p.OnFade ? KnobCur : KnobRest);
        }

        // Text in the hex row, so many cells from its left end, or from its right end when below 0. Not with Line,
        // which cuts at the edge of the menu's window: the colors may be beside it.
        private void HexText(Rect f, int cell, string rich)
        {
            float x = cell < 0 ? f.xMax + cell * _cw : f.x + cell * _cw;
            Label(new Rect(x, f.y, f.xMax + _cw - x, _ch), rich, _st);
        }

        private void Outline(Rect s, Color c)
        {
            float t = Thin;
            Fill(new Rect(s.x, s.y, s.width, t), c); Fill(new Rect(s.x, s.yMax - t, s.width, t), c); Fill(new Rect(s.x, s.y, t, s.height), c); Fill(new Rect(s.xMax - t, s.y, t, s.height), c);
        }

        // the names a list shows, put together again only when the list moves
        private readonly string[] _listText = new string[ListRows];
        private Pop _listFor; private int _listTop, _listCur, _listCols, _listShown;

        // The pictures, the one the cursor is on in the cursor's bar with a line around it. Its name is in the bottom
        // line of the frame, ticked when it is the one that was in use.
        private Pop _gridFor; private int _gridCur, _gridLen; private string _gridName;

        private void GridDraw(Pop p)
        {
            float cell = IconRows * _ch, x0 = PopLeft(p), y0 = PopTop(p);
            for (int i = p.Top * p.Across, end = Mathf.Min(p.Values.Length, (p.Top + p.Shown) * p.Across); i < end; i++)
            {
                var c = new Rect(Px(x0 + (i % p.Across) * cell), y0 + (i / p.Across - p.Top) * cell, Px(cell), cell);
                if (i == p.Cur) { Fill(c, Bar); Outline(c, KnobCur); }
                if (p.Values[i] == FolderItem) FolderIcon(c); else p.Row.Icon(c, p.Values[i]);
            }
            if (p.Finding) { FindFooter(p); return; }
            if (_gridFor != p || _gridCur != p.Cur)
            {
                _gridFor = p; _gridCur = p.Cur;
                bool was = Equals(p.Values[p.Cur], p.Was);
                string name = Fit(p.Labels[p.Cur], (int)(p.R.width / _cw) - 9);
                _gridLen = name.Length + (was ? 2 : 0);
                _gridName = (was ? "<color=" + Hot + ">√ </color>" : "") + "<color=" + (p.Values[p.Cur] == FolderItem ? Mint : Val) + ">" + Esc(name) + "</color>";
            }
            Footer(PopFrame(p), _gridName, _gridLen, Drop);
        }

        // "Open folder" among the pictures: an open folder, in the color of the rows that do something. Its weight is
        // on the left: centered by its edges it looked left of the middle, by its weight right of it, so across it
        // stands halfway between the two.
        private void FolderIcon(Rect c)
        {
            if (_folderCh != _ch) MakeFolder();
            Rect r = new Rect(Px(c.x + c.width * 0.5f - (_folder.width * 0.5f + _folderMid) * 0.5f), Px(c.y + (c.height - _folder.height) * 0.5f), _folder.width, _folder.height);
            Color o = GUI.color; GUI.color = Badge; GUI.DrawTexture(r, _folder); GUI.color = o;
        }

        // The folder as a picture, made again only when the size of a row changes. Filled pixel by pixel its slopes
        // looked jagged, so each pixel takes how much of it the shape covers, from 4 by 4 points. The back has a tab
        // with a sloped end; the front leans right, with a clear line over it and down its sloped side, so the cell
        // shows between the two.
        private Texture2D _folder; private float _folderCh, _folderMid;

        private void MakeFolder()
        {
            float w = Px(_ch * 1.7f), h = Px(_ch * 1.25f), tab = Px(h * 0.2f), tw = Px(w * 0.42f), t = Thin, lean = Px(_ch * 0.4f), cut = Px(_ch * 0.3f), fy = tab + cut;
            int W = (int)w + 1, H = (int)h;
            if (_folder != null) Destroy(_folder);
            _folder = new Texture2D(W, H, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[W * H]; float sum = 0f, all = 0f;
            for (int j = 0; j < H; j++)
                for (int i = 0; i < W; i++)
                {
                    int n = 0;
                    for (int s = 0; s < 16; s++)
                    {
                        float x = i + (s % 4 + 0.5f) / 4f, y = j + (s / 4 + 0.5f) / 4f, l = lean * (h - y) / (h - fy);
                        bool front = y >= fy && x >= l && x < l + w + 1f - lean, gap = !front && y >= fy - t && x >= l - t;
                        if (front || (x < w - cut && (y >= tab || x < tw + y) && !gap)) n++;
                    }
                    // y goes down from the top, a texture's rows go up
                    px[(H - 1 - j) * W + i] = new Color32(255, 255, 255, (byte)(n * 255 / 16));
                    sum += n * (i + 0.5f); all += n;
                }
            _folder.SetPixels32(px); _folder.Apply(); _folderCh = _ch; _folderMid = sum / all;
        }

        private void PopDraw(Vector2 mouse, bool mouseMoved)
        {
            Pop p = _pop;
            if (!PopLay(p)) { PopClose(false); return; }
            int n = PopRows(p);
            bool bar = !p.Palette && n > p.Shown;
            // a list follows the mouse, as Far's menus do
            if (mouseMoved && !p.Palette && !p.Dragging && !p.Moving && !(bar && PopBar(p).Contains(mouse))) { int at = PopAt(mouse); if (at >= 0) PopMove(at); }
            // Filled a shade lighter than the page, with half a cell of room around its frame. The pictures and the
            // colors are not in the panel: they have the double frame of one, and the shadow of a dialog in Far, two
            // cells to the right and a row down
            if (p.Out) Fill(new Rect(p.R.x + 2f * _cw, p.R.y + _ch, p.R.width, p.R.height), Shadow);
            Fill(p.R, Drop);
            Box(PopFrame(p), null, false, p.Out ? 2 : 1);
            if (p.Palette) { PaletteDraw(p, mouse); return; }
            // the cursor is kept in view, unless the list was scrolled away from it
            int cur = p.Cur / p.Across;
            if (!p.Free && cur < p.Top) p.Top = cur;
            if (!p.Free && cur >= p.Top + p.Shown) p.Top = cur - p.Shown + 1;
            p.Top = Mathf.Clamp(p.Top, 0, Mathf.Max(0, n - p.Shown));
            if (p.Grid)
            {
                GridDraw(p);
                if (bar) { Rect b = PopBar(p); ScrollBar(b.x, b.y, p.Top * IconRows, p.Shown * IconRows, n * IconRows, Drop); }
                return;
            }
            // the rows the same small gap inside the frame on both sides, or, in a long list, before its scroll bar
            float inL = p.R.x + _cw * 0.5f + Thin * 3f + Gap, inR = bar ? PopBar(p).x - Gap : p.R.xMax - _cw * 0.5f - Thin * 3f - Gap;
            int cols = (int)((inR - inL) / _cw) - 3;
            if (_listFor != p || _listTop != p.Top || _listCur != p.Cur || _listCols != cols || _listShown != p.Shown)
            {
                _listFor = p; _listTop = p.Top; _listCur = p.Cur; _listCols = cols; _listShown = p.Shown;
                for (int i = 0; i < p.Shown; i++)
                {
                    int idx = p.Top + i;
                    if (idx >= p.Values.Length) { _listText[i] = i == 0 ? "<color=" + Txt + ">  " + Esc(Lang.T("Nothing found.")) + "</color>" : ""; continue; }
                    _listText[i] = "<color=" + Hot + ">" + (Equals(p.Values[idx], p.Was) ? "√ " : "  ") + "</color><color=" + (p.Values[idx] == FolderItem ? Mint : idx == p.Cur ? Val : Txt) + ">" + Esc(Fit(p.Labels[idx], cols)) + "</color>";
                }
            }
            for (int i = 0; i < p.Shown; i++)
            {
                Rect r = new Rect(inL, p.R.y + _ch + i * _ch, inR - inL, _ch);
                if (p.Top + i == p.Cur) Fill(r, Bar);
                Label(new Rect(r.x + _cw * 0.5f, r.y, r.width, _ch), _listText[i], _st);
            }
            if (bar) { Rect b = PopBar(p); ScrollBar(b.x, b.y, p.Top, p.Shown, n, Drop); }
            if (p.Finding) FindFooter(p);
        }

        // what is typed in a list, in the bottom line of its frame, as the search of the menu shows it in the title
        private void FindFooter(Pop p)
        {
            string q = Fit(p.Query, (int)(p.R.width / _cw) - 14), head = Lang.T("search: ");
            Footer(PopFrame(p), "<color=" + Val + ">" + Esc(head + q) + "_</color>", head.Length + q.Length + 1, Drop);
        }
    }
}

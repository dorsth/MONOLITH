// MONOLITH - the pictures a dropdown shows for its choices: crosshairs, hitmarker line ends, outfits, hats. Dorsth was here.
//
// Drawn only while that dropdown is open (the hitmarker in the middle of the screen: while one of its rows is in hand). Each one uses what the game or the mod itself uses, not a copy made for the
// menu: the crosshair's own picture, the hitmarker the mod draws for your settings, the wardrobe pictures the game has
// for its outfits and hats.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Monolith
{
    internal sealed partial class BundleMenu
    {
        // a line of text, centred on x
        private void Put(float x, float y, string text, string color, bool small = false)
        {
            float cw = small ? _cwSmall : _cw;
            Label(new Rect(Px(x - text.Length * cw * 0.5f), y, text.Length * cw + 2f, _ch), Rich(color, text), small ? _small : _st);
        }

        // A name in the middle of a cell that has no picture. On one line when that leaves room beside it, in small
        // letters when it only fits so. Else on two: split at the space nearest its middle, or, when it is one word,
        // in its middle with a hyphen. Each line is cut to the cell. The lines are kept by name: a cell is drawn
        // every frame.
        private sealed class Note { public int Cols = -1; public bool Ru, Small; public string A, B; }
        private readonly Dictionary<string, Note> _notes = new Dictionary<string, Note>();

        private void NoteIn(Rect cell, string name, string color)
        {
            int cols = (int)(cell.width / _cw);
            Note n;
            if (!_notes.TryGetValue(name, out n)) _notes[name] = n = new Note();
            if (n.Cols != cols || n.Ru != Lang.Ru)
            {
                n.Cols = cols; n.Ru = Lang.Ru;
                string text = Lang.T(name);
                int cut = -1, half = text.Length / 2;
                Func<int, bool> small = length => length >= cols && (length + 1) * _cwSmall <= cell.width;
                n.Small = small(text.Length);
                if (text.Length < cols || n.Small) { n.A = text; n.B = null; }
                else
                {
                    for (int i = text.IndexOf(' '); i >= 0; i = text.IndexOf(' ', i + 1))
                        if (cut < 0 || Mathf.Max(i, text.Length - i - 1) < Mathf.Max(cut, text.Length - cut - 1)) cut = i;
                    n.A = cut < 0 ? text.Substring(0, half) + "-" : text.Substring(0, cut);
                    n.B = text.Substring(cut < 0 ? half : cut + 1);
                    n.Small = small(Mathf.Max(n.A.Length, n.B.Length));
                    if (!n.Small) { n.A = Fit(n.A, cols); n.B = Fit(n.B, cols); }
                }
            }
            float x = cell.x + cell.width / 2f, y = cell.y + cell.height / 2f;
            if (n.B == null) Put(x, y - _ch / 2f, n.A, color, n.Small);
            else { Put(x, y - _ch, n.A, color, n.Small); Put(x, y, n.B, color, n.Small); }
        }

        // a picture stays a sixth of a row inside its cell, clear of the cursor's line; a name has the whole cell
        private Rect Inner(Rect cell) { float pad = Px(_ch / 6f); return new Rect(cell.x + pad, cell.y + pad, cell.width - 2f * pad, cell.height - 2f * pad); }

        // a sprite, as large as it fits in the box without changing its shape (or at the size given)
        private static void Pic(Rect box, Sprite s, Color tint, float w = 0f, float h = 0f)
        {
            Texture2D t = s.texture; Rect tr = s.textureRect;
            if (t == null || tr.width <= 0f || tr.height <= 0f) return;
            if (w <= 0f) { float k = Mathf.Min(box.width / tr.width, box.height / tr.height); w = tr.width * k; h = tr.height * k; }
            var at = new Rect(Px(box.x + (box.width - w) * 0.5f), Px(box.y + (box.height - h) * 0.5f), Px(w), Px(h));
            Color was = GUI.color; GUI.color = tint;
            GUI.DrawTextureWithTexCoords(at, t, new Rect(tr.x / t.width, tr.y / t.height, tr.width / t.width, tr.height / t.height), true);
            GUI.color = was;
        }

        // one crosshair: its picture at its own size, smaller only when the cell is, in your color. Default, the game's
        // own, is its name
        internal void CrosshairIcon(Rect cell, object value)
        {
            try
            {
                string name = value as string;
                bool file = !string.IsNullOrEmpty(name) && name != EzCrosshair.Custom.Game;
                Texture2D tex = file ? EzCrosshair.Pictures.Get(name) : null;
                if (tex == null) { NoteIn(cell, file ? "not a picture" : name ?? "", Dim); return; }
                cell = Inner(cell);
                Vector2Int s = EzCrosshair.Overlay.ScreenSize(tex, 1f);
                if (s.x < 1 || s.y < 1) return;
                float k = Mathf.Min(1f, Mathf.Min(cell.width / s.x, cell.height / s.y)), w = Mathf.Round(s.x * k), h = Mathf.Round(s.y * k);
                Color was = GUI.color; GUI.color = EzCrosshair.EzCrosshairPlugin.Tint.Value;
                GUI.DrawTexture(new Rect(Mathf.Floor(cell.x + (cell.width - w) / 2f), Mathf.Floor(cell.y + (cell.height - h) / 2f), w, h), tex);
                GUI.color = was;
            }
            catch (Exception e) { Warn("drawing a crosshair", e); }
        }

        private static GameObject _marker; private static float _markerAt = -99f;

        // the hitmarker most guns use: the mod knows it once a weapon is in the map; before that, any weapon the game has loaded
        private static GameObject Marker()
        {
            GameObject common = DorsthTweaks.Hitmarkers.Common();
            if (common != null) return common;
            if (_marker != null || Time.unscaledTime - _markerAt < 5f) return _marker;
            _markerAt = Time.unscaledTime;
            var users = new Dictionary<GameObject, int>(); int most = 0;
            foreach (Weapon w in Resources.FindObjectsOfTypeAll<Weapon>())
            {
                if (w == null || w.hitMarker == null) continue;
                int n; users.TryGetValue(w.hitMarker, out n); users[w.hitMarker] = ++n;
                if (n > most) { most = n; _marker = w.hitMarker; }
            }
            return _marker;
        }

        // the hitmarker's picture and its size on screen; false while the game has none loaded
        private static bool MarkerPic(out Sprite sp, out float px, out float py)
        {
            sp = null; px = py = 0f;
            GameObject marker = Marker();
            Image img = marker != null ? marker.GetComponent<Image>() : null;
            RectTransform rt = marker != null ? marker.transform as RectTransform : null;
            if (img == null || img.sprite == null || rt == null || rt.sizeDelta.x <= 0f) return false;
            PauseManager pm = PauseManager.Instance;
            px = DorsthTweaks.Hitmarkers.ScreenPx(pm != null ? pm.transform : null, rt.sizeDelta.x * marker.transform.localScale.x);
            if (px < 1f) return false;
            sp = img.sprite; py = px * rt.sizeDelta.y / rt.sizeDelta.x;
            return true;
        }

        // until the game has a hitmarker loaded that can be redrawn, the line ends are a list of names
        internal bool EndsReady()
        {
            try { Sprite sp; float px, py; return MarkerPic(out sp, out px, out py) && DorsthTweaks.GapKept.CanSample(sp); }
            catch (Exception) { return false; }
        }

        // the hitmarker with these line ends at your length, thickness and gap, and its size on screen
        private static bool MarkerWith(DorsthTweaks.DorsthTweaksPlugin.LineEnds ends, out Sprite sp, out float px, out float py)
        {
            if (!MarkerPic(out sp, out px, out py)) return false;
            float width = DorsthTweaks.Hitmarkers.Width, gap = DorsthTweaks.Hitmarkers.Gap, length = DorsthTweaks.Hitmarkers.Length;
            // the game's own picture as it is, unless it is drawn with other ends or its lines are resized or moved
            if (ends != DorsthTweaks.DorsthTweaksPlugin.LineEnds.Default || Mathf.Abs(length - 1f) > 0.001f || Mathf.Abs(width - 1f) > 0.001f || Mathf.Abs(gap - 1f) > 0.001f)
            {
                DorsthTweaks.GapKept.Made made = DorsthTweaks.GapKept.Sample(sp, ends, width, gap, length, px);
                if (made == null || made.Sprite == null) return false;
                sp = made.Sprite; px *= made.GrowX; py *= made.GrowY;
            }
            return true;
        }

        // one kind of line ends: the hitmarker with those ends, in your bodyshot color, at its size on screen and
        // smaller only when the cell is
        internal void EndsIcon(Rect cell, object value)
        {
            try
            {
                Sprite sp; float px, py;
                if (!MarkerWith((DorsthTweaks.DorsthTweaksPlugin.LineEnds)value, out sp, out px, out py)) return;
                cell = Inner(cell);
                float k = Mathf.Min(1f, Mathf.Min(cell.width / px, cell.height / py));
                Pic(cell, sp, DorsthTweaks.DorsthTweaksPlugin.BodyshotColor.Color, px * k, py * k);
            }
            catch (Exception) { }
        }

        // Your hitmarker in the middle of the screen, where a hit shows it, while one of its rows is in hand: the
        // sliders and the colors have no picture in the menu. It does not pop or fade here. In an open list of styles it
        // is the one the cursor is on. The colors and the pictures, which can be dragged, lie over it.
        internal void MarkerShow(bool head)
        {
            try
            {
                var shape = DorsthTweaks.DorsthTweaksPlugin.HitmarkerEnds.Value;
                if (_pop != null && _pop.Cur >= 0 && _pop.Cur < _pop.Values.Length && _pop.Values[_pop.Cur] is DorsthTweaks.DorsthTweaksPlugin.LineEnds v) shape = v;
                if (!MarkerWith(shape, out Sprite sp, out float px, out float py)) return;
                Color c = (head ? DorsthTweaks.DorsthTweaksPlugin.HeadshotColor : DorsthTweaks.DorsthTweaksPlugin.BodyshotColor).Color;
                Pic(new Rect(Screen.width * 0.5f - px * 0.5f, Screen.height * 0.5f - py * 0.5f, px, py), sp, c, px, py);
            }
            catch (Exception) { }
        }

        // one outfit or hat: the game's wardrobe picture of it, or its name when it has none
        internal void OutfitIcon(Rect cell, bool hat, object value)
        {
            try
            {
                string name = value as string;
                Sprite pic = Players.Picture(hat, name);
                if (pic != null) Pic(Inner(cell), pic, Color.white);
                else NoteIn(cell, string.IsNullOrEmpty(name) ? "their own" : name, Dim);
            }
            catch (Exception) { }
        }
    }
}

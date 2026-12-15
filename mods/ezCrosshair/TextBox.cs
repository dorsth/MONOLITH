#if !DORSTH_BUNDLE   // ezCrosshair's own window: MONOLITH has its menu instead
// ezCrosshair - a STRAFTAT mod (BepInEx 5). Dorsth was here.
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EzCrosshair
{
    // A text field in the menu (the size and the hex codes), the same as in the STRAFTH menu: darker than the window, a thin edge
    // that lights up while typing. It's a normal text field (click to place the cursor, drag, double-click or shift+arrows to select,
    // ctrl+a/c/v/x). A field made with a key keeps its focus and cursor when the page is built again under it.
    internal sealed class TextBox : TMP_InputField
    {
        private const float Size = 18f;
        // a see-through shade, never a solid block: darker over a dark window, lighter over a light one
        private static Color Back { get { return new Color(0f, 0f, 0f, Mathf.Lerp(0.38f, 0.14f, Mathf.InverseLerp(0.1f, 0.6f, Ui.Bg.grayscale))); } }
        private string key;
        private int pendingCaret = -1, caretFrames;
        private string pendingText;

        // the field that had the focus last, so a page built again can give it back
        private static string focusKey;
        private static int focusCaret, focusFrame = -10;

        // the wheel over the field scrolls the page, like anywhere else on it
        public override void OnScroll(PointerEventData e)
        {
            if (transform.parent != null) ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, e, ExecuteEvents.scrollHandler);
        }

        // The cursor: solid while you type or move it, blinking at the usual Windows pace once you stop.
        private string blinkText;
        private int blinkPos = -1;
        private float lastInput;
        private bool caretShown = true;

        private void Blink()
        {
            if (text != blinkText || stringPosition != blinkPos)
            {
                blinkText = text;
                blinkPos = stringPosition;
                lastInput = Time.unscaledTime;
            }
            float idle = Time.unscaledTime - lastInput;
            // on for 0.53 s, off for 0.53 s, starting over (on) with every key or cursor move
            bool show = idle % 1.06f < 0.53f;
            if (show == caretShown) return;
            caretShown = show;
            var c = Ui.Txt;
            c.a = show ? 1f : 0f;
            caretColor = c;
        }

        // the last frame any field was being typed in (escape there stops typing, it doesn't close the menu)
        public static int LastTypingFrame { get; private set; } = -10;

        protected override void LateUpdate()
        {
            base.LateUpdate();
            // the cursor goes back where it was once the field has the focus, and stays there the next few frames
            // (taking the focus moves it), until something is typed
            if (pendingCaret >= 0 && isFocused)
            {
                if (text != pendingText || caretFrames <= 0) pendingCaret = -1;
                else
                {
                    int c = Mathf.Clamp(pendingCaret, 0, text.Length);
                    stringPosition = selectionStringAnchorPosition = selectionStringFocusPosition = c;
                    caretFrames--;
                }
            }
            if (isFocused)
            {
                Blink();
                LastTypingFrame = Time.frameCount;
                if (key != null)
                {
                    focusKey = key;
                    focusCaret = stringPosition;
                    focusFrame = Time.frameCount;
                }
            }
        }

        // filter: turns a typed or pasted character into what goes in, or '\0' to drop it. prefix: shown in front and not part of
        // the text, like the "#" of a hex code. focus: a name under which it keeps its focus when the page is built again under it.
        public static TextBox Make(Transform parent, float x, float y, float w, float h, string start, int limit, Func<char, char> filter, Action<string> left,
            string prefix = null, string focus = null, Action<string> changed = null)
        {
            var bg = Ui.Panel(parent, Back, Ui.RoundSmall);
            bg.raycastTarget = true;
            Ui.At(bg.rectTransform, x, y, w, h);
            var edge = Ui.Edge(bg, Ui.Tint(0.2f));

            float textX = 12f;
            if (prefix != null)
            {
                var pre = Ui.Label(bg.transform, prefix, Size, Ui.Txt, TextAlignmentOptions.Left);
                pre.enableWordWrapping = false;
                pre.characterSpacing = 0f;
                Ui.Fill(pre.rectTransform);
                // measured without the margin, so the text starts right after it
                float pw = pre.GetPreferredValues(prefix).x;
                pre.margin = new Vector4(textX, 0f, 0f, 0f);
                textX += pw + 2f;
            }

            var area = Ui.Node("area", bg.transform);
            Ui.Fill(area);
            area.offsetMin = new Vector2(textX, 0f);
            area.offsetMax = new Vector2(-10f, 0f);
            area.gameObject.AddComponent<RectMask2D>();
            // middle by the font's line height, not the letters': the text doesn't move as you type
            var text = Ui.Label(area, "", Size, Ui.Txt, TextAlignmentOptions.Left);
            text.enableWordWrapping = false;
            text.richText = false;
            Ui.Fill(text.rectTransform);

            // set up while inactive, so the field starts with its parts in place
            var go = bg.gameObject;
            go.SetActive(false);
            var f = go.AddComponent<TextBox>();
            f.key = focus;
            f.textViewport = area;
            f.textComponent = text;
            f.targetGraphic = bg;
            f.transition = Selectable.Transition.None;
            f.navigation = new Navigation { mode = Navigation.Mode.None };
            f.lineType = LineType.SingleLine;
            f.contentType = ContentType.Custom;
            f.characterValidation = CharacterValidation.None;
            f.characterLimit = limit;
            f.richText = false;
            f.restoreOriginalTextOnEscape = focus == null;
            f.onFocusSelectAll = focus == null;
            f.onValidateInput = (s, i, c) => filter(c);
            f.customCaretColor = true;
            f.caretColor = Ui.Txt;
            f.caretWidth = 2;
            // blinking is done here (Blink), not by the field
            f.caretBlinkRate = 0f;
            f.selectionColor = Ui.A(Ui.Txt, 0.35f);
            f.SetTextWithoutNotify(start);
            if (changed != null) f.onValueChanged.AddListener(v => changed(v));
            // enter (or escape) ends typing too, like a click elsewhere
            f.onEndEdit.AddListener(v => left(v));
            f.onSelect.AddListener(v => edge.color = Ui.Tint(0.45f));
            f.onDeselect.AddListener(v =>
            {
                edge.color = Ui.Tint(0.2f);
                left(f.text);
            });
            go.SetActive(true);

            // typing in this field when the page was built again: carry on where the cursor was
            if (focus != null && focus == focusKey && Time.frameCount - focusFrame <= 2)
            {
                f.pendingCaret = focusCaret;
                f.pendingText = f.text;
                f.caretFrames = 4;
                f.Select();
                f.ActivateInputField();
            }
            return f;
        }
    }
}
#endif

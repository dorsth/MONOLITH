#if !DORSTH_BUNDLE   // ezCrosshair's own window: MONOLITH has its menu instead
// ezCrosshair - a STRAFTAT mod (BepInEx 5). Dorsth was here.
using UnityEngine;

namespace EzCrosshair
{
    // How every text field in the menu looks (TextBox), the same as in the STRAFTH menu: a shade darker than the
    // window with a thin edge that lights up while typing.
    internal static class FieldStyle
    {
        // a see-through shade, never a solid block: darker over a dark window, lighter over a light one
        public static Color Fill
        {
            get
            {
                float t = Mathf.InverseLerp(0.1f, 0.6f, Ui.Bg.grayscale);
                return new Color(0f, 0f, 0f, Mathf.Lerp(0.38f, 0.14f, t));
            }
        }
        public static Color EdgeIdle { get { return Ui.Tint(0.2f); } }
        public static Color EdgeTyping { get { return Ui.Tint(0.45f); } }
    }
}
#endif

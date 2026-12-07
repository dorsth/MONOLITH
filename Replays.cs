// STREPLAY replays and renders show what MONOLITH shows: its viewmodel, crosshair, hitmarkers and bullet trails.
// This was the mod MONOLITH-STREPLAY. STREPLAY is not referenced: its parts are found by name, once, after every mod
// has loaded. Without STREPLAY nothing is set up, and all that is left is the question "is a replay playing",
// answered no without a call: the crosshair asks it once a frame and a bullet trail once when it is made.
// If a name is missing (STREPLAY changed), that part says why in the log and stays off; the rest still works.
using System;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace Monolith
{
    internal static class Replays
    {
        private const string Streplay = "1nf.streplay", OldMod = "dorsth.straftat.monolithstreplay";
        private static Func<bool> _playing;
        private static bool _hud;
        private static FieldInfo _player, _cam, _weaponCam;

        /// <summary>A STREPLAY replay is on screen.</summary>
        internal static bool Playing { get { return _playing != null && _playing(); } }
        /// <summary>A STREPLAY replay is on screen and STREPLAY shows MONOLITH's crosshair in it.</summary>
        internal static bool HudPlaying { get { return _hud && _playing(); } }

        internal static void Start()
        {
            if (!Chainloader.PluginInfos.ContainsKey(Streplay)) return;
            Type player = AccessTools.TypeByName("Streplay.ReplayPlayer");
            MethodInfo active = player != null ? AccessTools.PropertyGetter(player, "Active") : null;
            if (active == null || !active.IsStatic) { BundlePlugin.Log.LogWarning("STREPLAY's replay player was not found: its replays show the game's own viewmodel, crosshair, hitmarkers and bullet trails."); return; }
            // the mod this was does the same once more (a trail's end would be moved twice): its hooks are taken out
            if (Chainloader.PluginInfos.ContainsKey(OldMod))
            {
                Harmony.UnpatchID(OldMod);
                BundlePlugin.Log.LogWarning("MONOLITH-STREPLAY is still installed. MONOLITH does its job now and has switched its hooks off for this session. You can remove MONOLITH-STREPLAY.");
            }
            _playing = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), active);
            Part("viewmodel", Viewmodel);
            Part("crosshair and hitmarkers", () =>
            {
                MethodInfo bind = AccessTools.Method(Need("Streplay.HudReplay"), "Bind") ?? throw new Exception("HudReplay.Bind not found");
                new Harmony(BundlePlugin.Guid + ".replays").Patch(bind, prefix: new HarmonyMethod(typeof(Replays), nameof(HudBound)));
                _hud = true;
            });
            Part("bullet trails", () =>
            {
                FieldInfo instance = Field(player, "Instance"), cam = Field(player, "_cam"), weaponCam = Field(player, "_weaponCam");
                _player = instance; _cam = cam; _weaponCam = weaponCam;
            });
        }

        private static void Part(string name, Action install)
        {
            try { install(); BundlePlugin.Log.LogInfo("STREPLAY replays use MONOLITH's " + name); }
            catch (Exception e) { BundlePlugin.Log.LogWarning("STREPLAY replays use the game's " + name + ": " + e.Message); }
        }

        private static Type Need(string name) { return AccessTools.TypeByName(name) ?? throw new Exception(name + " not found"); }
        private static FieldInfo Field(Type t, string name) { return AccessTools.Field(t, name) ?? throw new Exception(t.Name + "." + name + " not found"); }

        // STREPLAY can draw the viewmodel with the settings of Minimal Viewmodels Reborn, which it keeps in fields of
        // its own. MONOLITH's viewmodel has the same settings (hidden weapon, hidden arms, mirror, FOV, offset), so
        // those go into the fields and STREPLAY reads them as they are at that moment. In STREPLAY pick the viewmodel
        // option named Kestrel. A weapon's own settings are not used in a replay: the general ones are.
        private static void Viewmodel()
        {
            if (ViewmodelTweaks.View.Fov == null) throw new Exception("MONOLITH's viewmodel is not loaded");
            Type kestrel = Need("Streplay.KestrelViewmodels");
            string[] names = { "_hideWeapon", "_hideArms", "_mirror", "_fov", "_x", "_y", "_z", "_looked" };
            object[] values = { ViewmodelTweaks.View.NoWeapon, ViewmodelTweaks.View.NoArms, ViewmodelTweaks.View.Mirror, ViewmodelTweaks.View.Fov, ViewmodelTweaks.View.X, ViewmodelTweaks.View.Y, ViewmodelTweaks.View.Z, true };
            var fields = new FieldInfo[names.Length];
            for (int i = 0; i < names.Length; i++) fields[i] = Field(kestrel, names[i]);
            for (int i = 0; i < names.Length; i++) fields[i].SetValue(null, values[i]);
        }

        // STREPLAY shows in a replay what exists when it binds the HUD, and finds the recorded hitmarker pictures by
        // name then. So just before that the crosshair is built and the hitmarker pictures are made.
        private static void HudBound()
        {
            try { var o = UnityEngine.Object.FindObjectOfType<EzCrosshair.Overlay>(); if (o != null) o.ForReplay(); }
            catch (Exception e) { BundlePlugin.Log.LogWarning("Replay crosshair: " + e.Message); }
            try { DorsthTweaks.Hitmarkers.Prepare(); }
            catch (Exception e) { BundlePlugin.Log.LogWarning("Replay hitmarkers: " + e.Message); }
        }

        /// <summary>
        /// A trail of the weapon in hand, made in a replay. Your weapon is drawn there by the replay's viewmodel camera (its
        /// own FOV and offset), and a trail drawn by the main camera from the weapon's place in the world seemed to come
        /// out of your head. As in the game it goes on the viewmodel layer while it is made, and its end is moved by that
        /// camera's offset, so it leaves the gun and still ends where you aimed.
        /// </summary>
        internal static void Trail(global::Weapon w, ref Vector3 hitPoint)
        {
            if (_weaponCam == null || w.gameObject.layer != ViewmodelTweaks.View.HeldLayer) return;
            object player = _player.GetValue(null);
            if (player == null) return;
            Camera cam = _cam.GetValue(player) as Camera, weaponCam = _weaponCam.GetValue(player) as Camera;
            LineRenderer line = w.bulletTrailLocal;
            if (cam == null || weaponCam == null || line == null) return;
            hitPoint = weaponCam.transform.position + (hitPoint - cam.transform.position);
            ViewmodelTweaks.View.Lift(line.gameObject);
        }
    }
}

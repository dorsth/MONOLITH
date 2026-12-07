// STREPLAY's replays and renders show MONOLITH's viewmodel, crosshair, hitmarkers and bullet trails: ViewmodelTweaks,
// ezCrosshair and DorsthTweaks each see to their own part. The mod MONOLITH-STREPLAY did that before, and still
// installed it does the same once more (a trail's end would be moved twice): its hooks are taken out here, after
// every mod has loaded.
using BepInEx.Bootstrap;
using HarmonyLib;

namespace Monolith
{
    internal static class Replays
    {
        private const string OldMod = "dorsth.straftat.monolithstreplay";

        internal static void Start()
        {
            if (!Chainloader.PluginInfos.ContainsKey(OldMod)) return;
            Harmony.UnpatchID(OldMod);
            BundlePlugin.Log.LogWarning("MONOLITH-STREPLAY is still installed. MONOLITH does its job now and has switched its hooks off for this session. You can remove MONOLITH-STREPLAY.");
        }
    }
}

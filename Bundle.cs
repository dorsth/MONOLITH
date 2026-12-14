// MONOLITH - every Dorsth mod for STRAFTAT in one file. Dorsth was here.
//
// Each mod in here is the same source as its own release, built together into one plugin file. BepInEx finds every
// one of them in it and loads them as before: same names, same settings files. Their settings are changed in the
// bundle's own menu (Menu.cs, F2). Mod Menu itself is not needed next to it: modmenu/ stands in for it, under
// its plugin id, so mods made for Mod Menu still load. With kestrel's Mod Menu installed, his loads instead and the
// other mods are set there.
// A mod that is ALSO installed on its own is loaded once: BepInEx skips the second copy and says so in its log.
using System.Reflection;
using BepInEx;
using ComputerysModdingUtilities;

[assembly: AssemblyTitle("MONOLITH")]
[assembly: AssemblyDescription("Competitive STRAFTAT mods and configs to customize your game and get more FPS.")]
[assembly: AssemblyVersion("2.0.0.0")]
// only changes things on your own screen: fine to play with people who don't have it
[assembly: StraftatMod(isVanillaCompatible: true)]

namespace Monolith
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(ModMenuGuid, BepInDependency.DependencyFlags.SoftDependency)]
    public sealed class BundlePlugin : BaseUnityPlugin
    {
        public const string Guid = "dorsth.straftat.monolith", Name = "MONOLITH", Version = "2.10.0";
        // filled in by build.sh: the mods and versions this file was built from
        internal const string Contents = "@CONTENTS@";

        // the stand-in for Mod Menu in modmenu/: loaded first, so the mods in here that talk to Mod Menu find it
        internal const string ModMenuGuid = "kestrel.straftat.modmenu";
        internal static BepInEx.Logging.ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            Logger.LogInfo(Name + " " + Version + " loaded. Dorsth was here.");
            Logger.LogInfo("It holds: " + Contents);
            // as the mods in here do: the object BepInEx keeps its plugins on is hidden, so the game does not destroy it
            gameObject.hideFlags = UnityEngine.HideFlags.HideAndDontSave;
            BundleMenu.Key = Config.Bind("Keys", "Menu", UnityEngine.KeyCode.F2, "Opens the menu with the settings of every mod in the bundle.");
            Lang.Bind(Config);
            GameConfig.Bind(Config);
            try
            {
                // the menu: a script that is off until the key is pressed, and one that only watches the key
                gameObject.AddComponent<BundleMenu>();
                gameObject.AddComponent<MenuKeyWatch>();
                MenuHooks.Install(new HarmonyLib.Harmony(Guid));
            }
            catch (System.Exception e) { Logger.LogError("The menu could not be set up (settings can still be changed in the .cfg files): " + e); }
            try { Keys.Bind(Config); Keys.Install(new HarmonyLib.Harmony(Guid + ".keys")); }
            catch (System.Exception e) { Logger.LogWarning("Extra keys are off: " + e.Message); }
            try { Players.Bind(Config); Players.Install(new HarmonyLib.Harmony(Guid + ".players")); }
            catch (System.Exception e) { Logger.LogWarning("Forced outfits and hats are off: " + e.Message); }
            try { FrameCap.Bind(Config); }
            catch (System.Exception e) { Logger.LogWarning("Frame cap is off: " + e.Message); }
            // before the first pause menu: Mod Menu builds its list there
            if (MenuLayout.RealModMenu()) try { ModMenuRow(); } catch (System.Exception e) { Logger.LogInfo("Mod Menu: " + e.Message); }
        }

        private void Start()
        {
            // settings that one switch of the menu stands for: not in the search, not in a profile
            foreach (var e in MenuLayout.Inert()) if (e != null) BundleMenu.Hidden.Add(e);
            if (BundleMenu.I != null) StartCoroutine(BundleMenu.I.Warm());
            try { Updates.Start(this); } catch (System.Exception e) { Logger.LogInfo("Updates: " + e.Message); }
            try { Replays.Start(); } catch (System.Exception e) { Logger.LogWarning("MONOLITH-STREPLAY could not be switched off: " + e.Message); }
        }

        // With kestrel's Mod Menu installed, MONOLITH is one row in it: the mods in here are left out of its list, and the
        // row of MONOLITH has its menu key and a button that opens this menu. Done each time Mod Menu builds its list (when
        // a pause menu is made), never per frame. If his Mod Menu changes inside, the patch fails and every mod has its
        // own row with its settings again. A method of its own, so its Mod Menu types are only looked up when it runs.
        private static System.Reflection.FieldInfo _mmMods, _mmInfo, _mmGuid;
        private static void ModMenuRow()
        {
            // in Mod Menu's own dll: by name alone every class of every dll is gone through (30 ms)
            System.Type mgr = typeof(ModMenu.Api.ModMenuCustomisation).Assembly.GetType("ModMenu.ModMenuManager");
            _mmMods = HarmonyLib.AccessTools.Field(mgr, "mods");
            _mmInfo = HarmonyLib.AccessTools.Field(_mmMods.FieldType.GetElementType(), "info");
            _mmGuid = HarmonyLib.AccessTools.Field(_mmInfo.FieldType, "guid");
            var builders = (System.Collections.IDictionary)HarmonyLib.AccessTools.Property(typeof(ModMenu.Api.ModMenuCustomisation), "Builders").GetValue(null, null);
            builders[Guid] = new System.Action<ModMenu.Api.OptionListContext>(c => c.AppendButton("", Lang.T("Open MONOLITH"), () => { if (BundleMenu.I != null) BundleMenu.I.Open(); }));
            new HarmonyLib.Harmony(Guid + ".modmenu").Patch(HarmonyLib.AccessTools.Method(mgr, "Init"),
                new HarmonyLib.HarmonyMethod(typeof(BundlePlugin), nameof(BeforeModList)), new HarmonyLib.HarmonyMethod(typeof(BundlePlugin), nameof(AfterModList)));
        }

        // every setting of MONOLITH but its menu key stays out of its row (all are bound by now)
        private static void BeforeModList()
        {
            foreach (var kv in BepInEx.Bootstrap.Chainloader.PluginInfos[Guid].Instance.Config)
                if (kv.Value != BundleMenu.Key) ModMenu.Api.ModMenuCustomisation.HideEntry(kv.Value);
        }

        private static void AfterModList()
        {
            var all = (System.Array)_mmMods.GetValue(null);
            var keep = new System.Collections.ArrayList(all.Length);
            foreach (object m in all) if (System.Array.IndexOf(MenuLayout.Mods, (string)_mmGuid.GetValue(_mmInfo.GetValue(m))) < 0) keep.Add(m);
            _mmMods.SetValue(null, keep.ToArray(all.GetType().GetElementType()));
        }
    }
}

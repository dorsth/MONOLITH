// MatchFilter - a STRAFTAT mod (BepInEx 5) by balu, made part of MONOLITH by Dorsth.
//
// For the list of lobbies to join: the host's rank and score in the name, the highest score first, filters, and a list
// that refreshes itself. Only changes your own list.
// No per-frame code outside that list: Browser sits on the list itself, so it only runs while the list is open.

using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using HarmonyLib;
using Steamworks;
using UnityEngine;

[assembly: AssemblyTitle("MatchFilter")]
[assembly: AssemblyVersion("1.2.0.0")]
[assembly: StraftatMod(isVanillaCompatible: true)]

namespace MatchFilter
{
    public enum FilterOption { Any, Yes, No }

    // balu's own id, so settings from his release carry over, and BepInEx skips one when both are installed
    [BepInPlugin("com.balu.straftat.matchfilter", "MatchFilter", "1.2.0")]
    public sealed class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> On, Friends, HideFull, Refresh, OnlyWhenEmpty, Tooltip, RankInTooltip, RankInName, Sort;
        internal static ConfigEntry<FilterOption> MidMatch, Swapper, Randomizer, Outlines, FriendlyFire;
        internal static ConfigEntry<int> MaxKicks, MaxBans;
        internal static ConfigEntry<float> Every;
        internal static ConfigEntry<string> NameFormat, UnrankedFormat;

        private void Awake()
        {
            Log = Logger;
            Scores.Host = this;
            const string Filters = "2. Lobby Filters", Auto = "3. Auto Refresh", Tip = "4. Lobby Tooltip", Rank = "5. Host Rank & Score";
            On = Config.Bind("1. General", "Enabled", true, "Everything MatchFilter does.");
            Friends = Config.Bind(Filters, "AlwaysShowFriends", true, "Lobbies of your Steam friends show whatever the filters say.");
            MidMatch = Config.Bind(Filters, "MidMatch", FilterOption.Any, "Lobbies with a match in progress. Yes: only those. No: none of those.");
            Swapper = Config.Bind(Filters, "UsingSwapper", FilterOption.Any, "Lobbies with the weapon swapper. Yes: only those. No: none of those.");
            Randomizer = Config.Bind(Filters, "UsingRandomizer", FilterOption.Any, "Lobbies with the weapon randomizer. Yes: only those. No: none of those.");
            Outlines = Config.Bind(Filters, "UsingOutlines", FilterOption.Any, "Lobbies with player outlines. Yes: only those. No: none of those.");
            FriendlyFire = Config.Bind(Filters, "FriendlyFire", FilterOption.Any, "Lobbies with friendly fire. Yes: only those. No: none of those.");
            MaxKicks = Config.Bind(Filters, "MaxHostKicks", -1, "Lobbies whose host kicked more players than this are hidden. -1: no limit.");
            MaxBans = Config.Bind(Filters, "MaxHostBans", -1, "Lobbies whose host banned more players than this are hidden. -1: no limit.");
            HideFull = Config.Bind(Filters, "HideFullLobbies", false, "Lobbies without a free place are hidden.");
            Refresh = Config.Bind(Auto, "Enabled", true, "The list refreshes itself while it is open.");
            OnlyWhenEmpty = Config.Bind(Auto, "OnlyWhenEmpty", true, "The list only refreshes itself while no lobby shows.");
            Every = Config.Bind(Auto, "IntervalSeconds", 5f, new ConfigDescription("Seconds between refreshes.", new AcceptableValueRange<float>(1f, 60f)));
            Tooltip = Config.Bind(Tip, "FormatTooltipYesNo", true, "The text over a lobby says Yes and No, and if the host is your friend.");
            RankInTooltip = Config.Bind(Tip, "ShowRankInTooltip", true, "The text over a lobby has the host's rank and score.");
            RankInName = Config.Bind(Rank, "ShowHostRankInLobbyName", true, "The host's rank and score after the lobby name.");
            Sort = Config.Bind(Rank, "SortByScore", true, "The host with the highest score comes first.");
            NameFormat = Config.Bind(Rank, "LobbyNameRankFormat", "{name} #{rank} ({score})", "How the name, rank and score are written.");
            UnrankedFormat = Config.Bind(Rank, "LobbyNameUnrankedFormat", "{name} (Unranked)", "How the name is written when the host is not on the leaderboard.");
            Config.SettingChanged += (s, e) => Browser.Again();

            try
            {
                var harmony = new Harmony(Info.Metadata.GUID);
                Type list = typeof(LobbiesListManager), me = typeof(Plugin);
                harmony.Patch(AccessTools.Method(list, "Awake"), postfix: new HarmonyMethod(me, nameof(ListMade)));
                harmony.Patch(AccessTools.Method(list, "DisplayLobbyWithData"), prefix: new HarmonyMethod(me, nameof(Shows)));
                harmony.Patch(AccessTools.Method(list, "GetListOfLobbies"), postfix: new HarmonyMethod(typeof(Browser), nameof(Browser.Wait)));
                harmony.Patch(AccessTools.Method(typeof(LobbyDataEntry), "RenderLobby"), postfix: new HarmonyMethod(typeof(Browser), nameof(Browser.Changed)));
            }
            catch (Exception e) { Log.LogWarning("The lobby list stays as the game has it: " + e.Message); }
        }

        private static void ListMade(LobbiesListManager __instance) { __instance.lobbyListContent.AddComponent<Browser>(); }

        private static bool Shows(CSteamID lobbyID)
        {
            if (!On.Value) return true;
            if (Friends.Value && Scores.IsFriend(HostOf(lobbyID))) return true;
            return Passes(MidMatch, lobbyID, "MidMatch") && Passes(Swapper, lobbyID, "UsingCustomSwapper") && Passes(Randomizer, lobbyID, "UsingRandomizer")
                && Passes(Outlines, lobbyID, "UsingOutlines") && Passes(FriendlyFire, lobbyID, "UsingFriendlyFire")
                && (MaxKicks.Value < 0 || Count(lobbyID, "HostKickCount") <= MaxKicks.Value) && (MaxBans.Value < 0 || Count(lobbyID, "BannedPlayerCount") <= MaxBans.Value)
                && !(HideFull.Value && SteamMatchmaking.GetNumLobbyMembers(lobbyID) >= SteamMatchmaking.GetLobbyMemberLimit(lobbyID));
        }

        private static bool Passes(ConfigEntry<FilterOption> filter, CSteamID lobby, string key) { return filter.Value == FilterOption.Any || Flag(lobby, key) == (filter.Value == FilterOption.Yes); }

        internal static bool Flag(CSteamID lobby, string key) { return string.Equals(SteamMatchmaking.GetLobbyData(lobby, key), "true", StringComparison.OrdinalIgnoreCase); }
        internal static int Count(CSteamID lobby, string key) { int.TryParse(SteamMatchmaking.GetLobbyData(lobby, key), out int n); return Math.Max(0, n); }
        internal static ulong HostOf(CSteamID lobby) { ulong.TryParse(SteamMatchmaking.GetLobbyData(lobby, "HostAddress"), out ulong host); return host; }
    }
}

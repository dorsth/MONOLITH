// AutoScoreBan - a STRAFTAT mod (BepInEx 5) by balu, made part of MONOLITH by Dorsth.
//
// In a lobby you host, a player with a score under your minimum is banned from that lobby. Does nothing in other lobbies.
// No per-frame code: each player is looked at once, when they join.

using System;
using System.Collections;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using FishNet;
using HarmonyLib;
using MatchFilter;
using UnityEngine;

[assembly: AssemblyTitle("AutoScoreBan")]
[assembly: AssemblyVersion("1.0.1.0")]
[assembly: StraftatMod(isVanillaCompatible: true)]

namespace AutoScoreBan
{
    // balu's own id, so settings from his release carry over, and BepInEx skips one when both are installed
    [BepInPlugin("com.balu.straftat.autoscoreban", "AutoScoreBan", "1.0.1")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private static Plugin I;
        private static ManualLogSource Log;
        internal static ConfigEntry<bool> On, IgnoreFriends, BanUnranked, Notify;
        internal static ConfigEntry<int> MinScore;
        internal static ConfigEntry<string> Reason;

        private void Awake()
        {
            I = this; Log = Logger;
            Scores.Host = this;
            const string S = "Settings";
            // off until you want it: on, it bans new players from every lobby you host
            On = Config.Bind("General", "Enabled", false, "Players with a score under the minimum are banned from lobbies you host.");
            MinScore = Config.Bind(S, "MinScore", 1000, "The lowest score that can stay.");
            IgnoreFriends = Config.Bind(S, "IgnoreFriends", true, "Your Steam friends can stay with any score.");
            BanUnranked = Config.Bind(S, "BanUnranked", true, "Players who are not on the leaderboard count as a score of 0.");
            Reason = Config.Bind(S, "BanReason", "Your score is too low for this lobby.", "What a banned player reads.");
            Notify = Config.Bind(S, "NotifyInChat", true, "Everyone in the lobby sees who was banned and why.");
            try { new Harmony(Info.Metadata.GUID).Patch(AccessTools.Method(typeof(ClientInstance), "RpcLogic___AddNewPlayer_2166193949"), postfix: new HarmonyMethod(typeof(Plugin), nameof(Joined))); }
            catch (Exception e) { Log.LogWarning("Score bans are off: " + e.Message); }
        }

        private static void Joined(ClientInstance __instance)
        {
            if (On.Value && InstanceFinder.IsServer && !__instance.IsOwner && __instance.PlayerSteamID != 0) I.StartCoroutine(Check(__instance));
        }

        private static IEnumerator Check(ClientInstance player)
        {
            ulong id = player.PlayerSteamID;
            // the ban message only reaches a player whose game has loaded the lobby
            var wait = new WaitForSecondsRealtime(1f);
            yield return wait;
            Scores.Entry score;
            while (!Scores.Get(id, out score)) { if (player == null) yield break; yield return wait; }
            if (player == null || !On.Value || !InstanceFinder.IsServer || score.Score >= MinScore.Value || score.Rank == 0 && !BanUnranked.Value || IgnoreFriends.Value && Scores.IsFriend(id)) yield break;
            Log.LogInfo("Banned " + player.PlayerName + ": score " + score.Score + ", minimum " + MinScore.Value + ".");
            // as the game's own ban button
            SteamLobby.Instance.AddLobbyBan(id);
            if (Notify.Value) PauseManager.Instance.WriteLog(player.PlayerNameTag + " was banned by the host (score " + score.Score + ", minimum " + MinScore.Value + ")");
            GameManager.Instance.CmdKickPlayer(player.Owner, Reason.Value);
        }
    }
}

// MatchFilter - the leaderboard place and score of players, for MatchFilter and AutoScoreBan. From MatchFilter by balu.
//
// Steam answers one question about the leaderboard at a time, so everybody whose score is wanted meanwhile is asked for
// together in the next one. Each player is asked for once per launch.

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using HeathenEngineering.SteamworksIntegration;
using Steamworks;
using UnityEngine;

namespace MatchFilter
{
    internal static class Scores
    {
        // Rank 0: not on the leaderboard
        internal struct Entry { public int Rank, Score; }

        private static readonly Dictionary<ulong, Entry> Known = new Dictionary<ulong, Entry>();
        private static readonly HashSet<ulong> Wanted = new HashSet<ulong>();
        private static bool _asking;
        internal static int Answers;        // goes up with each answer, so what shows scores knows when to look again
        internal static MonoBehaviour Host; // what the wait before another try runs on

        private static readonly AccessTools.FieldRef<Settings, LeaderboardManager> Board = AccessTools.FieldRefAccess<Settings, LeaderboardManager>("leaderboardManager");

        /// <summary>The score of a player, or false while it is not known yet. Then Steam is asked for it.</summary>
        internal static bool Get(ulong player, out Entry entry)
        {
            if (Known.TryGetValue(player, out entry)) return true;
            if (Wanted.Add(player)) Ask();
            return false;
        }

        private static void Ask()
        {
            if (_asking || Wanted.Count == 0) return;
            _asking = true;
            LeaderboardManager board = Settings.Instance != null ? Board(Settings.Instance) : null;
            if (board == null || board.leaderboard == null || !board.leaderboard.Valid) { Host.StartCoroutine(AskLater()); return; }
            ulong[] players = Wanted.Take(100).ToArray();   // Steam's limit
            board.leaderboard.GetEntries(players.Select(UserData.Get).ToArray(), (found, error) =>
            {
                // no answer says nothing about the score: asked again, never taken for "not on the leaderboard"
                if (error) { Host.StartCoroutine(AskLater()); return; }
                foreach (ulong p in players) { Known[p] = default(Entry); Wanted.Remove(p); }
                foreach (LeaderboardEntry e in found) Known[e.entry.m_steamIDUser.m_SteamID] = new Entry { Rank = e.Rank, Score = e.Score };
                Answers++;
                _asking = false;
                Ask();
            });
        }

        private static IEnumerator AskLater()
        {
            yield return new WaitForSecondsRealtime(3f);
            _asking = false;
            Ask();
        }

        internal static bool IsFriend(ulong player) { return SteamFriends.GetFriendRelationship(new CSteamID(player)) == EFriendRelationship.k_EFriendRelationshipFriend; }
    }
}

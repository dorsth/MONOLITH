// MatchFilter - what it does to the open list of lobbies. By balu, made part of MONOLITH by Dorsth.

using System.Collections.Generic;
using System.Linq;
using System.Text;
using Steamworks;
using UnityEngine;

namespace MatchFilter
{
    internal sealed class Browser : MonoBehaviour
    {
        private static float _next;             // when the list refreshes itself
        private static bool _again, _changed;   // a setting changed: refresh soon; a lobby came in: names and order to do
        private static int _answers;

        internal static void Wait() { _next = Time.unscaledTime + Plugin.Every.Value; }
        internal static void Changed() { _changed = true; }
        // half a second after the last change, so a name you type or a number you drag is not a refresh for each step
        internal static void Again() { _again = true; _next = Time.unscaledTime + 0.5f; }

        private void OnEnable() { if (!_again) Wait(); }

        private void Update()
        {
            if (Time.unscaledTime < _next || !_again && !(Plugin.On.Value && Plugin.Refresh.Value)) return;
            SteamLobby lobby = SteamLobby.Instance;
            LobbiesListManager list = LobbiesListManager.Instance;
            if (lobby == null || lobby.inSteamLobby || lobby.findingQuickMatchLobby || !_again && Plugin.OnlyWhenEmpty.Value && list.listOfLobbies.Exists(o => o != null)) { Wait(); return; }
            _again = false;
            list.GetListOfLobbies();
        }

        // once for all the lobbies that came in this frame
        private void LateUpdate()
        {
            if (!_changed && _answers == Scores.Answers) return;
            _changed = false; _answers = Scores.Answers;
            if (!Plugin.On.Value) return;
            var known = new List<KeyValuePair<Transform, Scores.Entry>>();
            foreach (GameObject o in LobbiesListManager.Instance.listOfLobbies)
            {
                if (o == null) continue;
                LobbyDataEntry entry = o.GetComponent<LobbyDataEntry>();
                Scores.Entry score = default(Scores.Entry);
                ulong host = Plugin.HostOf(entry.lobbyID);
                bool has = host != 0 && (Plugin.RankInName.Value || Plugin.Sort.Value || Plugin.Tooltip.Value && Plugin.RankInTooltip.Value) && Scores.Get(host, out score);
                if (has && Plugin.RankInName.Value) entry.lobbyNameText.text = Name(string.IsNullOrEmpty(entry.lobbyName) ? "Empty" : entry.lobbyName, score);
                if (Plugin.Tooltip.Value) entry.GetComponent<Tooltip>().customText = Tip(entry.lobbyID, host, has, score);
                // a score that is still on its way comes after the ones without a place on the leaderboard
                if (!has) score.Score = -2; else if (score.Rank == 0) score.Score = -1;
                known.Add(new KeyValuePair<Transform, Scores.Entry>(o.transform, score));
            }
            if (!Plugin.Sort.Value) return;
            int i = 0;
            foreach (var k in known.OrderByDescending(k => k.Value.Score).ThenBy(k => k.Value.Rank)) k.Key.SetSiblingIndex(i++);
        }

        private static string Name(string name, Scores.Entry score)
        {
            return score.Rank == 0 ? Plugin.UnrankedFormat.Value.Replace("{name}", name)
                : Plugin.NameFormat.Value.Replace("{rank}", score.Rank.ToString()).Replace("{score}", score.Score.ToString()).Replace("{name}", name);
        }

        private static readonly string[] Flags = { "Mid Match", "MidMatch", "Using Swapper", "UsingCustomSwapper", "Using Randomizer", "UsingRandomizer", "Using Outlines", "UsingOutlines", "Friendly Fire", "UsingFriendlyFire" };

        private static string Tip(CSteamID lobby, ulong host, bool has, Scores.Entry score)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < Flags.Length; i += 2) sb.Append(Flags[i]).AppendLine(Plugin.Flag(lobby, Flags[i + 1]) ? ": Yes" : ": No");
            sb.Append("Host Kicks: ").Append(Plugin.Count(lobby, "HostKickCount")).AppendLine();
            sb.Append("Host Bans: ").Append(Plugin.Count(lobby, "BannedPlayerCount")).AppendLine();
            if (host != 0 && Scores.IsFriend(host)) sb.AppendLine("Steam Friend: Yes");
            if (has && Plugin.RankInTooltip.Value)
                if (score.Rank == 0) sb.AppendLine("Host Rank: Unranked"); else sb.Append("Host Rank: #").Append(score.Rank).AppendLine().Append("Host Score: ").Append(score.Score).AppendLine();
            return sb.ToString();
        }
    }
}

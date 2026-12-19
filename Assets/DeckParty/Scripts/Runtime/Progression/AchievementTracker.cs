using System.Collections.Generic;
using DeckParty.Core;

namespace DeckParty
{
    /// <summary>What kind of game a finished season was (for the achievements that care).</summary>
    public enum SeasonKind
    {
        /// <summary>A classic single-player season: Puzzles or Free Play.</summary>
        Solo,
        /// <summary>The Puzzles tutorial (it counts as a game played, never as a win).</summary>
        Tutorial,
        /// <summary>A solo Endless run.</summary>
        Endless,
        /// <summary>Versus the AI.</summary>
        Versus,
        /// <summary>Couch Competitive.</summary>
        Couch,
        /// <summary>An online competitive match (Take Turns, Free For All, 2v2).</summary>
        Online,
        /// <summary>Online Co-op Endless.</summary>
        Coop,
    }

    /// <summary>
    /// Feeds the achievements from play (2026-12-18). The game screen calls <see cref="OwnState"/> for every update of your own
    /// season (never a player you're watching): it counts what happened (streams scored, Deplatforms, recruits, actions...)
    /// and the season's bests (Sub Cap, Influence banked, streak, and the chat feats the engine keeps in
    /// <see cref="SeasonFeats"/>). <see cref="SeasonFinished"/> and <see cref="MatchWon"/> count the results. Puzzles progress
    /// (stars, areas) is counted by <see cref="PuzzleProgress"/>; streamers and emotes by <see cref="Unlocks"/>.
    /// </summary>
    public static class AchievementTracker
    {
        /// <summary>A win by this stream (or earlier) counts as a fast win.</summary>
        public const int FastWinStream = 10;

        /// <summary>
        /// Your season changed. <paramref name="member"/>: your place in a team (your own Sub Cap). <paramref name="partnerActed"/>:
        /// your teammate made the move, so their recruits and actions aren't counted as yours (shared outcomes still are).
        /// </summary>
        public static void OwnState(PlayerState s, IReadOnlyList<GameEvent> events, int member, bool partnerActed)
        {
            if (s == null) return;
            if (events != null)
            {
                for (int i = 0; i < events.Count; i++)
                {
                    var e = events[i];
                    switch (e.Type)
                    {
                        case GameEventType.PartyEnded:
                            Achievements.Add(AchievementStat.StreamsScored);
                            Achievements.ReportBest(AchievementStat.BestStreamCash, e.A);
                            Achievements.ReportBest(AchievementStat.BestStreamInfluence, e.B);
                            Achievements.ReportBest(AchievementStat.BestStreamTrophies, e.C);
                            break;
                        case GameEventType.PoliceRaid:
                            Achievements.Add(AchievementStat.Deplatforms);
                            break;
                        case GameEventType.FireMarshal:
                            Achievements.Add(AchievementStat.ServerDowns);
                            break;
                        case GameEventType.InfluenceShortfall:
                            Achievements.Add(AchievementStat.InfluenceShortfalls);
                            break;
                        case GameEventType.ScoredNow:
                            // A Hype Man's guest scoring as it arrives (the source is the Hype Man who brought it).
                            var source = e.C >= 0 && e.C != e.GuestId ? s.Find(e.C) : null;
                            if (source != null && GuestCatalog.InCommunity(source.Kind, Community.HypeMen)) Achievements.Add(AchievementStat.HypeArrivalScorings);
                            break;
                        case GameEventType.GuestRemoved:
                            // Kicked out of chat by one of the Mods.
                            var actor = e.A >= 0 ? s.Find(e.A) : null;
                            if (actor != null && GuestCatalog.InCommunity(actor.Kind, Community.Mods) &&
                                (e.B == (int)LeaveReason.SentOutside || e.B == (int)LeaveReason.Evicted))
                                Achievements.Add(AchievementStat.ViewersKicked);
                            break;
                    }
                    if (partnerActed) continue;
                    switch (e.Type)
                    {
                        case GameEventType.GuestPurchased:
                            Achievements.Add(AchievementStat.ViewersBought);
                            if (GuestCatalog.Get(e.Guest).IsDiamond) Achievements.Add(AchievementStat.TrophyViewersBought);
                            break;
                        case GameEventType.AbilityUsed:
                            Achievements.Add(AchievementStat.ViewerActionsUsed);
                            break;
                        case GameEventType.PowerUsed:
                            Achievements.Add(AchievementStat.StreamerActivesUsed);
                            break;
                        case GameEventType.GuestDismissed:
                            Achievements.Add(AchievementStat.ViewersRemoved);
                            break;
                        case GameEventType.EarlyRetirement:
                            Achievements.Add(AchievementStat.EarlyRetirements);
                            break;
                        case GameEventType.CopyPasted:
                            if (e.B == 1) Achievements.Add(AchievementStat.PermanentCopies);
                            break;
                        case GameEventType.AuctionWon:
                            Achievements.Add(AchievementStat.AuctionsWon);
                            break;
                    }
                }
            }

            // The season's bests so far.
            Achievements.ReportBest(AchievementStat.BestSubCap, s.CapacityOf(member));
            Achievements.ReportBest(AchievementStat.BestInfluenceHeld, s.Influence);
            Achievements.ReportBest(AchievementStat.BestStreak, s.Streak);
            Achievements.ReportBest(AchievementStat.BestChatSize, SeasonFeats.Get(s, SeasonFeat.BiggestChatScored));
            Achievements.ReportBest(AchievementStat.BestCommunitiesScored, SeasonFeats.Get(s, SeasonFeat.MostCommunitiesScored));
            Achievements.ReportBest(AchievementStat.BestCommunitiesMaxed, SeasonFeats.Get(s, SeasonFeat.MostCommunitiesMaxed));
            Achievements.ReportBest(AchievementStat.EdgeStreams, SeasonFeats.Get(s, SeasonFeat.EdgeStreams));
            Achievements.Evaluate();
        }

        /// <summary>
        /// A season reached its end screen (once per game): the games-played counters, the single-player wins and how they
        /// were won, Endless and co-op runs. Online competitive wins are counted when the results are in (<see cref="MatchWon"/>).
        /// </summary>
        public static void SeasonFinished(PlayerState s, SeasonKind kind)
        {
            if (s == null) return;
            bool multiplayer = kind == SeasonKind.Online || kind == SeasonKind.Coop || kind == SeasonKind.Couch;
            Achievements.Add(multiplayer ? AchievementStat.MultiplayerGamesPlayed : AchievementStat.SinglePlayerGamesPlayed);
            if (s.IsEndless) Achievements.Add(AchievementStat.EndlessGamesPlayed);

            switch (kind)
            {
                case SeasonKind.Endless:
                    Achievements.ReportBest(AchievementStat.BestEndlessStreams, PartyEngine.StreamsLasted(s));
                    break;
                case SeasonKind.Coop:
                    Achievements.ReportBest(AchievementStat.BestCoopStreams, PartyEngine.StreamsLasted(s));
                    break;
                case SeasonKind.Solo:
                case SeasonKind.Versus:
                    if (s.Phase != GamePhase.Victory) break;
                    Achievements.Add(AchievementStat.SinglePlayerWins);
                    if (kind == SeasonKind.Versus) Achievements.Add(AchievementStat.VersusWins);
                    if (s.Raids == 0 && s.FireMarshals == 0) Achievements.Add(AchievementStat.CleanWins);
                    if (s.WinNight > 0 && s.WinNight <= FastWinStream) Achievements.Add(AchievementStat.FastWins);
                    CountWinDetails(s);
                    break;
            }
            Achievements.ReportBest(AchievementStat.BestRandomStreak, ProgressStore.BestRandomStreak);
            Achievements.Evaluate();
        }

        /// <summary>
        /// A competitive match was won (online: you or your team came first; couch: somebody won rather than a draw).
        /// <paramref name="team"/>: a 2v2 match.
        /// </summary>
        public static void MatchWon(PlayerState s, bool team)
        {
            Achievements.Add(AchievementStat.CompetitiveWins);
            if (team) Achievements.Add(AchievementStat.TeamWins);
            CountWinDetails(s);
            Achievements.Evaluate();
        }

        /// <summary>Things every kind of win counts: on the last stream, with a Custom Set, with which streamer.</summary>
        static void CountWinDetails(PlayerState s)
        {
            if (s == null) return;
            if (s.WinNight > 0 && s.WinNight == s.TotalNights) Achievements.Add(AchievementStat.LastStreamWins);
            if (s.ScenarioId == ScenarioCatalog.CustomScenarioId) Achievements.Add(AchievementStat.CustomSetWins);
            if (s.Streamer != StreamerType.None && !StreamerCatalog.IsTutorialOnly(s.Streamer))
                Achievements.AddDistinct(AchievementStat.StreamersWonWith, s.Streamer.ToString());
        }

        /// <summary>Counts what earlier play already earned (the runner calls it once at start-up): Puzzles, the win streak.</summary>
        public static void SyncExisting()
        {
            Achievements.ReportBest(AchievementStat.BestRandomStreak, ProgressStore.BestRandomStreak);
            Achievements.ReportBest(AchievementStat.BestEndlessStreams, ProgressStore.BestEndlessRun);
            Achievements.ReportBest(AchievementStat.VersusWins, ProgressStore.VersusWins);
            PuzzleProgress.SyncAchievements();
        }
    }
}

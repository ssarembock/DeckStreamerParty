using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>
    /// What a season has pulled off so far (2026-12-09, state format v22): the Puzzles levels' themed stars read these when
    /// the season is won ("all five Dancing Jens in one stream", "the Mods kick 5 viewers in one stream"...). Kept in
    /// <see cref="PlayerState.Feats"/> as key / value pairs, so a new kind of goal doesn't need a new save format.
    /// <para>The best-of feats only ever go up. The "this stream" counters (<see cref="SeasonFeat.StreamKicks"/>,
    /// <see cref="SeasonFeat.StreamPermanentCopies"/>) are cleared when a stream ends.</para>
    /// </summary>
    public enum SeasonFeat : byte
    {
        None = 0,
        /// <summary>Per viewer (sub = GuestType): the most copies of it in chat when a stream was scored.</summary>
        MostCopiesScored = 1,
        /// <summary>Per viewer (sub = GuestType): the highest printed Cash one card of it reached (its own plus its permanent bonus).</summary>
        TopCash = 2,
        /// <summary>Per viewer (sub = GuestType): the highest printed Influence one card of it reached.</summary>
        TopInfluence = 3,
        /// <summary>Boomers' Early Retirements used.</summary>
        EarlyRetirements = 4,
        /// <summary>Streams scored with nothing but Lurkers in chat.</summary>
        LurkerStreams = 5,
        /// <summary>The most viewers the Mods kicked out of chat in one stream.</summary>
        MostKicks = 6,
        /// <summary>The most Copy Pastes made for good in one stream.</summary>
        MostPermanentCopies = 7,
        /// <summary>The most inheritances one card has received.</summary>
        MostInheritances = 8,
        /// <summary>The most Influence banked at once.</summary>
        MostInfluenceHeld = 9,
        /// <summary>Per community (sub = Community): the most points it had when a stream was scored (2026-12-09, second batch).</summary>
        MostCommunityPoints = 10,
        /// <summary>Times the Influence a stream cost was more than the bank held (the shortfall became a Cash penalty).</summary>
        InfluenceShortfalls = 11,

        // 2026-12-18 (achievements): more about the chat each scored stream had.
        /// <summary>The most viewers in chat when a stream was scored.</summary>
        BiggestChatScored = 12,
        /// <summary>The most communities scoring (1 point or more) in one scored stream.</summary>
        MostCommunitiesScored = 13,
        /// <summary>The most communities at their full bonus in one scored stream.</summary>
        MostCommunitiesMaxed = 14,
        /// <summary>Streams scored one Risk away from being deplatformed.</summary>
        EdgeStreams = 15,

        // Running counts behind the best-of feats (not goals themselves).
        /// <summary>Viewers the Mods kicked this stream.</summary>
        StreamKicks = 64,
        /// <summary>Copy Pastes made for good this stream.</summary>
        StreamPermanentCopies = 65,
        /// <summary>Per card (sub = instance id): inheritances it received.</summary>
        CardInheritances = 66,
    }

    public static class SeasonFeats
    {
        const int SubBits = 20;
        const int SubMask = (1 << SubBits) - 1;

        public static int Key(SeasonFeat feat, int sub = 0) => ((int)feat << SubBits) | (sub & SubMask);

        public static SeasonFeat FeatOf(int key) => (SeasonFeat)((key >> SubBits) & 0xFF);

        public static int Get(PlayerState s, SeasonFeat feat, int sub = 0) =>
            s != null && s.Feats.TryGetValue(Key(feat, sub), out int value) ? value : 0;

        /// <summary>Per-viewer feats: the viewer's value.</summary>
        public static int Get(PlayerState s, SeasonFeat feat, GuestType viewer) => Get(s, feat, (int)viewer);

        /// <summary>Raises a best-of feat to <paramref name="value"/> (never lowers it).</summary>
        public static void Raise(PlayerState s, SeasonFeat feat, int value, int sub = 0)
        {
            if (s == null || value <= 0) return;
            int key = Key(feat, sub);
            if (!s.Feats.TryGetValue(key, out int now) || value > now) s.Feats[key] = value;
        }

        /// <summary>Adds to a count and returns the new total.</summary>
        public static int Add(PlayerState s, SeasonFeat feat, int amount = 1, int sub = 0)
        {
            if (s == null || amount == 0) return Get(s, feat, sub);
            int key = Key(feat, sub);
            s.Feats.TryGetValue(key, out int now);
            now += amount;
            s.Feats[key] = now;
            return now;
        }

        // ================================================================== engine hooks (PartyEngine calls these)

        /// <summary>A stream was scored (not an Early Retirement's mid-stream scoring): copies in chat and a Lurkers-only chat.</summary>
        internal static void StreamScored(PlayerState s)
        {
            if (s == null || s.House.Count == 0) return;
            var counts = new Dictionary<GuestType, int>();
            bool onlyLurkers = true;
            for (int i = 0; i < s.House.Count; i++)
            {
                var g = s.Find(s.House[i]);
                if (g == null) continue;
                counts.TryGetValue(g.Kind, out int n);
                counts[g.Kind] = n + 1;
                if (!GuestCatalog.InCommunity(g.Kind, Community.Lurkers)) onlyLurkers = false;
            }
            foreach (var pair in counts) Raise(s, SeasonFeat.MostCopiesScored, pair.Value, (int)pair.Key);
            if (onlyLurkers) Add(s, SeasonFeat.LurkerStreams);
            // Each community's points as the stream scored (capped at what still pays: the full bonus counts as the cap).
            var points = PartyEngine.CommunityScores(s);
            int scoring = 0, maxed = 0;
            for (int c = 0; c < points.Length; c++)
            {
                int max = Communities.MaxPoints((Community)c);
                Raise(s, SeasonFeat.MostCommunityPoints, max > 0 ? System.Math.Min(points[c], max) : points[c], c);
                if (points[c] <= 0 || System.Array.IndexOf(Communities.All, (Community)c) < 0) continue;
                scoring++;
                if (max > 0 && points[c] >= max) maxed++;
            }
            // 2026-12-18 (achievements): the chat's size, how many communities scored and how many were maxed, and whether it
            // scored right at the edge of a Deplatform.
            Raise(s, SeasonFeat.BiggestChatScored, s.House.Count);
            Raise(s, SeasonFeat.MostCommunitiesScored, scoring);
            Raise(s, SeasonFeat.MostCommunitiesMaxed, maxed);
            int limit = PartyEngine.RiskLimit(s);
            if (limit > 1 && PartyEngine.NetTrouble(s) == limit - 1) Add(s, SeasonFeat.EdgeStreams);
        }

        /// <summary>The bank couldn't pay the Influence a scoring cost (salaries): the shortfall became a Cash penalty.</summary>
        internal static void ShortOfInfluence(PlayerState s) => Add(s, SeasonFeat.InfluenceShortfalls);

        /// <summary>
        /// A stream ended (any way): every permanent card's printed Cash and Influence (its own plus what it grew), so growth
        /// from any source counts, then this stream's counters reset.
        /// </summary>
        internal static void StreamEnded(PlayerState s)
        {
            if (s == null) return;
            NoteGrowth(s);
            s.Feats.Remove(Key(SeasonFeat.StreamKicks));
            s.Feats.Remove(Key(SeasonFeat.StreamPermanentCopies));
        }

        /// <summary>The highest printed Cash / Influence each viewer's cards have reached.</summary>
        public static void NoteGrowth(PlayerState s)
        {
            if (s == null) return;
            foreach (var g in s.Rolodex)
            {
                if (g == null || g.Temporary) continue;
                var info = g.BaseInfo;
                Raise(s, SeasonFeat.TopCash, info.Cash + g.BonusCash, (int)g.Identity);
                Raise(s, SeasonFeat.TopInfluence, info.Influence + g.BonusInfluence, (int)g.Identity);
            }
        }

        /// <summary>The Mods kicked <paramref name="count"/> viewers out of chat.</summary>
        internal static void Kicked(PlayerState s, int count)
        {
            if (count <= 0) return;
            Raise(s, SeasonFeat.MostKicks, Add(s, SeasonFeat.StreamKicks, count));
        }

        /// <summary>A Copy Pasta card copied someone for good.</summary>
        internal static void CopiedForGood(PlayerState s) => Raise(s, SeasonFeat.MostPermanentCopies, Add(s, SeasonFeat.StreamPermanentCopies));

        /// <summary>A Millennial inherited from a retiring Boomer.</summary>
        internal static void Inherited(PlayerState s, GuestInstance heir)
        {
            if (heir == null) return;
            Raise(s, SeasonFeat.MostInheritances, Add(s, SeasonFeat.CardInheritances, 1, heir.Id));
        }

        internal static void EarlyRetirementUsed(PlayerState s) => Add(s, SeasonFeat.EarlyRetirements);

        /// <summary>Influence was banked: the most held at once.</summary>
        internal static void Banked(PlayerState s)
        {
            if (s != null) Raise(s, SeasonFeat.MostInfluenceHeld, s.Influence);
        }
    }
}

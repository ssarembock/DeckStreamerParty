using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// How the hidden auction's rewards look and read (special event, 2026-11-26): names and descriptions from the strings CSV
    /// (auction.reward.*), pictures from the Game Database (the two special cards' art, and the Special Event section's Risk
    /// and Shield images), with the resource icons as placeholders.
    /// </summary>
    public static class AuctionVisuals
    {
        /// <summary>The reward's name ("Angel Investor", "+2 Risk for everyone else"...).</summary>
        public static string RewardName(AuctionReward reward)
        {
            if (SpecialEvents.TryGetCard(reward, out var card)) return GuestVisuals.DisplayName(card);
            switch (reward)
            {
                case AuctionReward.RiskForRivals:
                    return Loc.Get("auction.reward.risk_name", "count", SpecialEvents.RivalRisk);
                case AuctionReward.ShieldForWinner:
                    return Loc.Get("auction.reward.shield_name", "count", SpecialEvents.WinnerShield);
                default: return string.Empty;
            }
        }

        /// <summary>What the reward does, in one or two lines.</summary>
        public static string RewardDescription(AuctionReward reward)
        {
            if (SpecialEvents.TryGetCard(reward, out var card))
                return Loc.Get("auction.reward.card_desc", "stats", GuestVisuals.ScoringIcons(GuestCatalog.Get(card)));
            switch (reward)
            {
                case AuctionReward.RiskForRivals:
                    return Loc.Get("auction.reward.risk_desc", "count", SpecialEvents.RivalRisk, "streams", SpecialEvents.EffectStreams);
                case AuctionReward.ShieldForWinner:
                    return Loc.Get("auction.reward.shield_desc", "count", SpecialEvents.WinnerShield, "streams", SpecialEvents.EffectStreams);
                default: return string.Empty;
            }
        }

        /// <summary>
        /// The Risk or Shield reward's picture (Game Database > Special Event), or null for a card reward or when no art is set
        /// (the view then shows <see cref="PlaceholderIcon"/>).
        /// </summary>
        public static Sprite RewardImage(AuctionReward reward)
        {
            var db = GameDatabase.Instance;
            if (db == null) return null;
            switch (reward)
            {
                case AuctionReward.RiskForRivals: return db.auctionRiskImage;
                case AuctionReward.ShieldForWinner: return db.auctionShieldImage;
                default: return null;
            }
        }

        /// <summary>The UI Skin icon standing in for a reward picture that has no art (Deplatform Risk, Shield).</summary>
        public static SkinSlot PlaceholderIcon(AuctionReward reward) =>
            reward == AuctionReward.ShieldForWinner ? SkinSlot.IconCancel : SkinSlot.IconTrouble;
    }
}

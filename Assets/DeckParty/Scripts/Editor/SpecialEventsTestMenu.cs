using DeckParty.Core;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// Deck Party > Testing > Hidden Auction (2026-11-26): makes the next shop open the hidden auction (special event) in
    /// this editor, whatever its 10% chance, the Trophy condition or an earlier auction this match, so it can be tried
    /// without waiting for it. Works in competitive multiplayer on the host's editor (the main editor with Multiplayer Play
    /// Mode) and in Couch Competitive. It can be set before pressing Play (it survives the domain reload) and is used once.
    /// </summary>
    [InitializeOnLoad]
    internal static class SpecialEventsTestMenu
    {
        const string Root = "Deck Party/Testing/Hidden Auction/";
        const string ForceKey = "DeckParty.ForceAuction";
        const string RewardKey = "DeckParty.ForceAuctionReward";

        static SpecialEventsTestMenu()
        {
            // Entering Play reloads the scripts, which clears the flag: bring it back from this editor session.
            SpecialEvents.ForceNextAuction = SessionState.GetBool(ForceKey, false);
            SpecialEvents.ForcedReward = (AuctionReward)SessionState.GetInt(RewardKey, 0);
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnPlayModeChanged(PlayModeStateChange change)
        {
            // Used during play: don't force the next session too.
            if (change == PlayModeStateChange.ExitingPlayMode && !SpecialEvents.ForceNextAuction) Clear(false);
        }

        [MenuItem(Root + "Open at the Next Shop (Random Reward)", priority = 300)]
        static void ForceRandom() => Force(AuctionReward.None);

        [MenuItem(Root + "Open at the Next Shop: Angel Investor", priority = 311)]
        static void ForceAngel() => Force(AuctionReward.AngelInvestor);

        [MenuItem(Root + "Open at the Next Shop: Internet Darling", priority = 312)]
        static void ForceDarling() => Force(AuctionReward.InternetDarling);

        [MenuItem(Root + "Open at the Next Shop: +2 Risk for Everyone Else", priority = 313)]
        static void ForceRisk() => Force(AuctionReward.RiskForRivals);

        [MenuItem(Root + "Open at the Next Shop: +2 Shield for the Winner", priority = 314)]
        static void ForceShield() => Force(AuctionReward.ShieldForWinner);

        [MenuItem(Root + "Cancel", priority = 330)]
        static void Cancel() => Clear(true);

        static void Force(AuctionReward reward)
        {
            SpecialEvents.ForceNextAuction = true;
            SpecialEvents.ForcedReward = reward;
            SessionState.SetBool(ForceKey, true);
            SessionState.SetInt(RewardKey, (int)reward);
            Debug.Log("[DeckParty] The next shop opens the hidden auction" + (reward == AuctionReward.None ? "" : " (" + reward + ")") +
                      ". Competitive multiplayer on this editor's host, or Couch Competitive.");
        }

        static void Clear(bool log)
        {
            SpecialEvents.ForceNextAuction = false;
            SpecialEvents.ForcedReward = AuctionReward.None;
            SessionState.EraseBool(ForceKey);
            SessionState.EraseInt(RewardKey);
            if (log) Debug.Log("[DeckParty] The hidden auction is no longer forced.");
        }
    }
}

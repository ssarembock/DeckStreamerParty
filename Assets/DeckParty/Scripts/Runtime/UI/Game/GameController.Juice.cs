using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Game feel: banners, sounds, Feel feedbacks and shader pulses for engine events, the end-of-stream scoring sequence
    /// and link lines. Everything here is driven by the shared events, so watchers see exactly what the active player sees.
    /// </summary>
    public sealed partial class GameController
    {
        bool m_Scoring;
        bool m_SkipScoring;
        /// <summary>The running scoring sequence, and the board it belongs to (multiplayer: yours or the one you were watching).</summary>
        Coroutine m_ScoringRoutine;
        ulong m_ScoringBoard;
        /// <summary>True while the events of a stream whose scoring sequence just played are processed (its chips already flew).</summary>
        bool m_AfterSequence;
        PlayerState m_LastLive;
        /// <summary>The frame the Risk meter last got its punch and wobble.</summary>
        int m_RiskPipFrame = -1;

        /// <summary>
        /// The Risk meter's punch and wobble, at most once a frame. One arrival can raise several Risk events at once (a
        /// Hate-Watcher's mood flip and its Risk); stacking the wobble on itself left the meter tilted (FxRestPose eases it
        /// back as well).
        /// </summary>
        void PlayRiskPip(float intensity = 1f)
        {
            if (m_RiskPipFrame == Time.frameCount) return;
            m_RiskPipFrame = Time.frameCount;
            Fx.Play(FxCue.RiskPip, hud.RiskAnchor, intensity);
        }

        int m_PendingSeatPops;

        /// <summary>
        /// Boomers (2026-12-08): a retiring Boomer whose seat the community keeps. The chat is redrawn without it (the others
        /// close up), then a fresh empty seat pops in at the end, one per Boomer.
        /// </summary>
        void PopEmptySeatsSoon()
        {
            m_PendingSeatPops++;
            if (m_PendingSeatPops == 1) StartCoroutine(PopEmptySeatsLater());
        }

        IEnumerator PopEmptySeatsLater()
        {
            // The redraw comes after the events (and a scoring sequence may still be on screen).
            yield return null;
            while (m_Scoring) yield return null;
            yield return null;
            int count = m_PendingSeatPops;
            m_PendingSeatPops = 0;
            if (house != null && count > 0)
            {
                house.PopNewEmptySeats(count);
                AudioService.Play(Sfx.Notify, 0.5f);
            }
        }

        /// <summary>
        /// The next stream pop-up (2026-12-05): the menu bar's stream icon and "<paramref name="night"/> - 1 / total" rolling over to
        /// "<paramref name="night"/> / total". False when UI Skin > Next stream pop-up is switched off (the caller shows the old banner).
        /// </summary>
        bool ShowStreamCount(int night, int total, string whose)
        {
            if (!StreamPopUpLook.OrDefault.enabled || banner == null) return false;
            Sprite icon = hud != null && hud.nightIcon != null ? hud.nightIcon.sprite : null;
            if (icon == null && GameDatabase.Instance != null && GameDatabase.Instance.skin != null) icon = GameDatabase.Instance.skin.GetSprite(SkinSlot.IconNight);
            var iconColour = hud != null && hud.nightIcon != null ? hud.nightIcon.color : GameIcons.SlotTint(SkinSlot.IconNight, SitePalette.Text);
            string line = string.IsNullOrEmpty(whose) ? null : Loc.Get("game.whose_stream", "player", whose);
            banner.ShowStreamCount(night - 1, night, total, line, icon, iconColour, UIPalette.Purple);
            return true;
        }

        /// <summary>A new stream: the next stream pop-up (UI Skin > Next stream pop-up), else the old banner.</summary>
        void AnnounceStream(PlayerState s, int night, string whose)
        {
            if (ShowStreamCount(night, s.TotalNights, whose) || banner == null) return;
            string left = s.NightsRemaining > 0 ? Loc.Get("game.nights_left", "count", s.NightsRemaining) : Loc.Get("game.final_night");
            banner.Show(Loc.Get("game.night_banner", "night", night), whose == null ? left : Loc.Get("game.whose_stream", "player", whose) + "  -  " + left, UIPalette.Purple, 1.0f);
        }

        // ------------------------------------------------------------------ rival actives that hit you (2026-12-08)
        // A rival's active that hits your season is called out at the start of your next stream, after the stream count:
        // Fate's Raid (HeatApplied, which the engine raises then), EthicalFboi's Wealth Tax (paid at once, so the hit waits
        // here until your next stream starts) and AsmonPyrite's Unclean The Room (RoomUncleaned). Keyed by board: couch
        // seats each have their own.

        sealed class RivalHits
        {
            public string RaidedBy;
            public string TaxedBy;
            public int Taxed;
            public string UncleanedBy;
        }

        readonly Dictionary<int, RivalHits> m_RivalHits = new Dictionary<int, RivalHits>();

        RivalHits HitsForThisBoard()
        {
            int key = IsCouch ? m_Local.ActiveSeat : 0;
            if (!m_RivalHits.TryGetValue(key, out var hits)) m_RivalHits[key] = hits = new RivalHits();
            return hits;
        }

        /// <summary>Your stream started: a Wealth Tax paid since your last stream is called out now (after the stream count).</summary>
        void AnnounceTaxHit()
        {
            var hits = HitsForThisBoard();
            if (hits.Taxed <= 0 || banner == null) return;
            banner.ShowAfter(Loc.Get("power.taxed_title"),
                Loc.Get("game.taxed_sub", "player", hits.TaxedBy ?? Loc.Get("common.rival"), "influence", GuestVisuals.InfluenceText(-hits.Taxed)),
                StreamerVisuals.Color(StreamerType.EthicalFboi), 1.5f);
            hits.Taxed = 0;
            hits.TaxedBy = null;
        }

        /// <summary>Banners, sounds and effects for events on the board being shown. <paramref name="who"/> is null for your own stream.</summary>
        /// <param name="partner">Teams: your teammate's name when the events come from their move on your shared season (null otherwise).
        /// Their purchases, removals, Sub Cap raises and actives then skip the feedback meant for your own buttons.</param>
        void ProcessEvents(PlayerState s, IReadOnlyList<GameEvent> events, string who, string partner = null)
        {
            m_Arrivals.Clear();
            m_Pulses.Clear();
            m_ScoredNowRepeats.Clear();
            if (events == null) return;

            Sfx sound = Sfx.Click;
            int soundPriority = -1;
            void Consider(Sfx candidate, int priority)
            {
                if (priority > soundPriority)
                {
                    sound = candidate;
                    soundPriority = priority;
                }
            }

            foreach (var e in events)
            {
                SignatureFx.OnEvent(e, house, effects);

                switch (e.Type)
                {
                    case GameEventType.NightStarted:
                    {
                        string whose = who ?? CouchWho;
                        // The tutorial's last panel comes first: the pop-up waits for its Keep Playing (2026-12-05).
                        if (who == null && HoldStreamCountForTutorial(e.A, whose))
                        {
                            Consider(Sfx.Notify, 1);
                            break;
                        }
                        AnnounceStream(s, e.A, whose);
                        if (who == null) AnnounceTaxHit();
                        Consider(Sfx.Notify, 1);
                        break;
                    }
                    // A rival's Raid / Wealth Tax landed on your season: remembered for your next stream's start.
                    case GameEventType.RaidReceived:
                        if (who == null) HitsForThisBoard().RaidedBy = EventText.PlayerLabel(e.B);
                        break;
                    case GameEventType.TaxPaid:
                        if (who == null)
                        {
                            var hits = HitsForThisBoard();
                            hits.Taxed += e.A;
                            hits.TaxedBy = EventText.PlayerLabel(e.B);
                        }
                        break;
                    case GameEventType.GuestArrived:
                        m_Arrivals.Add(e.GuestId);
                        if (GuestCatalog.Get(e.Guest).IsDiamond)
                        {
                            Consider(Sfx.StarArrive, 5);
                            AudioService.Duck(0.8f);
                            Fx.Play(FxCue.DiamondTracker, hud.PlaysAnchor);
                        }
                        else Consider(e.A < 0 ? Sfx.DoorKnock : Sfx.GuestArrive, 2);
                        break;
                    case GameEventType.GuestRemoved:
                    case GameEventType.GuestRejected:
                        Consider(Sfx.Boot, 3);
                        break;
                    case GameEventType.GuestPeeked:
                    case GameEventType.AttractionRevealed:
                        Consider(Sfx.Peek, 3);
                        break;
                    case GameEventType.GuestScored:
                        if (e.C == 0)
                        {
                            m_Pulses.Add(e.GuestId);
                            Consider(Sfx.Coin, 3);
                        }
                        break;
                    case GameEventType.ScoredNow:
                    {
                        // A paced move (2026-12-08, GameController.Staging): its scorings play after the newcomer pops in,
                        // counting the menu bar up as the chips land.
                        if (m_StagedScores != null)
                        {
                            m_StagedScores.Add(e);
                            break;
                        }
                        // Banked mid-stream (Crypto Guy, a Hype Man's guest): the take flies straight to the wallet. A Hype
                        // Man's guest scores once more per Hype Men point (2026-12-07): each repeat is its own event, in a
                        // row, so its chips follow a beat later, marked x2, x3...
                        m_Pulses.Add(e.GuestId);
                        m_ScoredNowRepeats.TryGetValue(e.GuestId, out int repeat);
                        m_ScoredNowRepeats[e.GuestId] = repeat + 1;
                        var card = house.FindCard(e.GuestId);
                        if (card != null)
                        {
                            string mark = repeat > 0 ? GameIcons.Tag(Community.HypeMen) + GuestVisuals.Colored("x" + (repeat + 1), CommunityVisuals.Color(Community.HypeMen)) : null;
                            FlyResources(card.AnimRoot.position, e.A, e.B, false, mark, 0, repeat * ScoredNowRepeatGap);
                        }
                        Fx.Play(FxCue.CounterPunch, hud.cashLabel.transform, 1.2f);
                        Consider(Sfx.Coin, 4);
                        break;
                    }
                    case GameEventType.InterviewGiven:
                    case GameEventType.InfluenceBoosted:
                        m_Pulses.Add(e.GuestId);
                        if (e.Type == GameEventType.InterviewGiven) Fx.Play(FxCue.CounterPunch, hud.influenceLabel.transform, 1.2f);
                        Consider(Sfx.Coin, 3);
                        break;
                    case GameEventType.MoodFlipped:
                        m_Pulses.Add(e.GuestId);
                        if (e.A != 0) PlayRiskPip();
                        break;
                    case GameEventType.GuestGained:
                    case GameEventType.PartyPotGained:
                        m_Pulses.Add(e.GuestId);
                        Consider(Sfx.Coin, 1);
                        break;
                    case GameEventType.AbilityUsed:
                        Consider(Sfx.Ability, 2);
                        PlayActionImpact(e);
                        break;
                    case GameEventType.TroubleAdded:
                        PlayRiskPip();
                        break;
                    case GameEventType.EveryoneOutside:
                    case GameEventType.Transformed:
                    case GameEventType.Struck:
                    case GameEventType.Infected:
                    case GameEventType.PositionsSwapped:
                    case GameEventType.PrintedExchanged:
                    case GameEventType.ShieldBlocked:
                    case GameEventType.PermanentChange:
                        m_Pulses.Add(e.GuestId);
                        Consider(Sfx.Ability, 3);
                        break;
                    case GameEventType.ThisIsFine:
                        banner.Show(Loc.Get("game.this_is_fine"), Loc.Get("game.this_is_fine_sub"), UIPalette.Orange, 1.6f);
                        effects.Flash(UIPalette.Orange);
                        Consider(Sfx.Ability, 8);
                        break;
                    case GameEventType.PoliceRaid:
                        // No pop-up at all (2026-12-09, user request): the image went on 2026-12-08, and the DEPLATFORMED!
                        // banner now too, because it covered the Temporary Ban picker. The picker (titled DEPLATFORMED!) opens
                        // straight away; the board still shakes and flashes. A rival's Deplatform shows on their Players
                        // panel card (PlayersPanelAlert).
                        Deplatformed();
                        if (facecam != null) facecam.React(CharacterState.Hit);
                        Consider(Sfx.Raid, 9);
                        break;
                    case GameEventType.FireMarshal:
                        // No pop-up either (2026-12-09, user request): the stream summary shows the Server Down and the last
                        // viewers in (ServerDownStrip).
                        ServerDown();
                        if (facecam != null) facecam.React(CharacterState.Hit);
                        Consider(Sfx.FireMarshal, 9);
                        break;
                    // --- communities ---
                    case GameEventType.CommunityBonus:
                        if (e.C == 0) m_Pulses.Add(e.GuestId);
                        break;
                    case GameEventType.ServerRestored:
                        // Shown before the scoring sequence (TryStartScoring); without it, a quick banner and flash.
                        if (!FxLibrary.Current.scoringSequence) banner.Show(Loc.Get("game.server_restored"), Loc.Get("game.server_restored_sub", "value", e.A), UIPalette.Teal, 1.6f);
                        effects.Flash(UIPalette.Teal);
                        Consider(Sfx.PartySuccess, 8);
                        break;
                    case GameEventType.CommunityReward:
                        // Boomer / Millennial / Zoomer payouts fly from their chip during the scoring sequence; without it, float up.
                        if (!m_AfterSequence)
                        {
                            var community = (Community)e.A;
                            effects.FloatText(GameIcons.Tag(community) + " " + EventText.Amounts(e.B, e.C), new Vector2(0f, 10f - 40f * (e.A % 3)));
                        }
                        Consider(Sfx.Coin, 5);
                        break;
                    case GameEventType.TrollsPaid:
                        effects.FloatText(GuestVisuals.Colored(Loc.Get("game.trolls_paid"), UIPalette.Orange) + "  " + EventText.Amounts(e.A, e.B), new Vector2(0f, -40f));
                        Fx.Play(FxCue.CounterPunch, hud.cashLabel.transform, 1.2f);
                        Consider(Sfx.Coin, 7);
                        break;
                    case GameEventType.DoomApplied:
                        ToastView.Show(Loc.Get(who == null ? "game.doom_you" : "game.doom_other", "value", e.B, "player", who ?? string.Empty), ToastKind.Error);
                        effects.Flash(UIPalette.Red);
                        Consider(Sfx.Raid, 5);
                        break;
                    case GameEventType.MemeticsRepeat:
                        // Announced mid-sequence (ScoringSequence); without the sequence, a banner.
                        if (!m_AfterSequence)
                            banner.Show(Loc.Get("game.memetics_repeat"), Loc.Get("game.memetics_repeat_sub", "value", e.A), CommunityVisuals.Color(Community.MemeticsDivision), 1.4f);
                        Consider(Sfx.PartySuccess, 8);
                        break;
                    // --- 2026-12-07: AsmonPyrite's Unclean The Room ---
                    case GameEventType.UncleanReceived:
                        // Your (or your teammate's) use (A < 0) or a rival's: say what comes back for your next stream (your board only).
                        if (who == null)
                        {
                            string key = e.A < 0 ? (e.B > 0 ? "game.unclean_ready" : "game.unclean_ready_none")
                                : (e.B > 0 ? "game.unclean_received" : "game.unclean_received_none");
                            ToastView.Show(Loc.Get(key, "count", e.B, "player", e.A < 0 ? string.Empty : EventText.PlayerLabel(e.A)),
                                e.A < 0 || e.B == 0 ? ToastKind.Info : ToastKind.Warning);
                            if (e.A >= 0) HitsForThisBoard().UncleanedBy = EventText.PlayerLabel(e.A);
                        }
                        Consider(Sfx.Notify, 4);
                        break;
                    case GameEventType.RoomUncleaned:
                        // 2026-12-08: a callout after the stream count (it used to be a toast, so it wouldn't cut the count off).
                        if (who == null)
                        {
                            var hits = HitsForThisBoard();
                            string sub = hits.UncleanedBy != null
                                ? Loc.Get("game.room_uncleaned_by", "player", hits.UncleanedBy, "count", e.A)
                                : Loc.Get("game.room_uncleaned", "count", e.A);
                            hits.UncleanedBy = null;
                            if (banner != null)
                                banner.ShowAfter(Loc.Get("power.uncleaned_title"), sub, StreamerVisuals.Color(Core.StreamerType.AsmonPyrite), 1.5f);
                        }
                        Consider(Sfx.Notify, 5);
                        break;
                    // --- 2026-12-20: the new streamers ---
                    case GameEventType.WorldTourArrived:
                        // Jinny Tea's IRL World Tour: a callout after the stream count, like the Unclean The Room one.
                        if (who == null && banner != null)
                            banner.ShowAfter(Loc.Get("power.world_tour_title"), Loc.Get("game.world_tour", "count", e.A),
                                StreamerVisuals.Color(Core.StreamerType.JinnyTea), 1.5f);
                        Consider(Sfx.Notify, 5);
                        break;
                    case GameEventType.BotsArrived:
                        ToastView.Show(GameIcons.Tag(Community.Bots) + " " + Loc.Get(who == null ? "game.bots_you" : "game.bots_other", "count", e.A, "player", who ?? string.Empty), ToastKind.Warning);
                        Consider(Sfx.Notify, 4);
                        break;
                    case GameEventType.BotsSent:
                        if (m_Net != null && who == null)
                            effects.FloatText(GameIcons.Tag(Community.Bots) + " " + GuestVisuals.Colored(Loc.Get("game.bots_sent", "count", e.A), CommunityVisuals.Color(Community.Bots)), new Vector2(0f, -90f), 40f);
                        break;

                    // --- V5 communities ---
                    case GameEventType.ActionRefreshed:
                    {
                        // Gatekeepers / Marketers / Voyeurs: the card's action lights up again.
                        var community = (Community)e.A;
                        m_Pulses.Add(e.GuestId);
                        effects.FloatText(GameIcons.Tag(community) + " " + GuestVisuals.Colored(Loc.Get("game.action_again"), CommunityVisuals.Color(community)), new Vector2(0f, -60f), 36f);
                        Consider(Sfx.Ability, 4);
                        break;
                    }
                    case GameEventType.SentBack:
                        m_Pulses.Add(e.GuestId);
                        Consider(Sfx.Boot, 4);
                        break;
                    case GameEventType.GenZGrowth:
                        if (who == null)
                            ToastView.Show(GameIcons.Tag(Community.GenZ) + " " + Loc.Get("game.genz_growth", "viewer", GuestVisuals.NameTag(e.Guest), "values", EventText.Amounts(e.A, e.B)), ToastKind.Success);
                        Consider(Sfx.Coin, 3);
                        break;
                    case GameEventType.ModsShield:
                        if (who == null)
                            effects.FloatText(GameIcons.Tag(Community.Mods) + " " + GuestVisuals.Colored(Loc.Get(e.A == 2 ? "game.mods_applied" : "game.mods_ready"), CommunityVisuals.Color(Community.Mods)), new Vector2(0f, -120f), 40f);
                        Consider(Sfx.Notify, 3);
                        break;
                    case GameEventType.BoomerRetired:
                        // Satire, not subtle: a Boomer leaves the Audience for good.
                        if (who == null)
                        {
                            // Since 2026-11-19 its seat goes too (Sub Cap -1), unless the Sub Cap was already at its minimum;
                            // since 2026-12-08 the Boomers' point keeps it (B = 1: an empty seat takes its place).
                            string key = e.B == 1 ? "game.boomer_retired_kept" : e.A > 0 ? "game.boomer_retired_seat" : "game.boomer_retired";
                            ToastView.Show(GameIcons.Tag(Community.Boomer) + " " + Loc.Get(key, "viewer", GuestVisuals.NameTag(e.Guest)), ToastKind.Warning);
                            effects.Flash(CommunityVisuals.Color(Community.Boomer));
                        }
                        // The seat stays: the chat closes up and a fresh empty seat pops in at the end (once the chat is redrawn).
                        if (e.B == 1) PopEmptySeatsSoon();
                        Consider(Sfx.Defeat, 6);
                        break;
                    case GameEventType.EarlyRetirement:
                        // A Boomer cashed out the chat. With the scoring sequence it already played; without it, a banner and the chips.
                        if (!m_AfterSequence)
                        {
                            banner.Show(Loc.Get("game.early_retirement"), Loc.Get("game.scored_total", "cash", GuestVisuals.CashText(e.A), "influence", GuestVisuals.InfluenceText(e.B)),
                                CommunityVisuals.Color(Community.Boomer), 1.4f);
                            var boomerCard = house.FindCard(e.GuestId);
                            FlyResources(boomerCard != null ? boomerCard.AnimRoot.position : partyRoot.transform.position, e.A, e.B, false, GameIcons.Tag(Community.Boomer));
                        }
                        Consider(Sfx.PartySuccess, 7);
                        break;
                    case GameEventType.BoomerStayed:
                        // The other Boomers talked it out of retiring: it stays (its action is used for this stream).
                        effects.FloatText(GameIcons.Tag(Community.Boomer) + " " + GuestVisuals.Colored(Loc.Get("game.boomer_stayed", "viewer", GuestVisuals.NameTag(e.Guest)),
                            CommunityVisuals.Color(Community.Boomer)), new Vector2(0f, -120f), 40f);
                        m_Pulses.Add(e.GuestId);
                        Consider(Sfx.Notify, 5);
                        break;
                    case GameEventType.Inheritance:
                        if (who == null)
                        {
                            // 2026-12-08: Cash and Influence (C), both for good.
                            string inherited = EventText.Amounts(e.A, e.C);
                            ToastView.Show(GameIcons.Tag(Community.Millennial) + " " + Loc.Get("game.inheritance", "viewer", GuestVisuals.NameTag(e.Guest), "amount", inherited), ToastKind.Success);
                            effects.FloatText(GameIcons.Tag(Community.Millennial) + " " + inherited, new Vector2(0f, -40f), 40f);
                        }
                        Consider(Sfx.Coin, 6);
                        break;

                    case GameEventType.PartyEnded:
                        effects.FloatText($"{GuestVisuals.CashText(e.A)}   {GuestVisuals.InfluenceText(e.B)}", new Vector2(0f, 60f));
                        if (facecam != null) facecam.React(CharacterState.Celebrate);
                        Consider(Sfx.PartySuccess, 7);
                        break;
                    case GameEventType.InfluenceShortfall:
                        if (who == null) ToastView.Show(Loc.Get("game.shortfall_you", "influence", e.A, "penalty", e.B), ToastKind.Error);
                        else ToastView.Show(Loc.Get("game.shortfall_other", ("player", who), ("influence", e.A), ("penalty", e.B)), ToastKind.Info);
                        break;
                    case GameEventType.GuestPurchased:
                        Consider(Sfx.Purchase, 4);
                        if (partner == null) PurchaseFlourish(e.Guest);
                        break;
                    case GameEventType.GuestDismissed:
                        if (who == null && partner == null) ToastView.Show(Loc.Get("game.removed_you", "viewer", GuestVisuals.NameTag(e.Guest)), ToastKind.Info);
                        Consider(Sfx.Boot, 4);
                        break;
                    case GameEventType.PalCaught:
                        Consider(Sfx.Purchase, 5);
                        if (partner == null) PurchaseFlourish(e.Guest);
                        break;
                    case GameEventType.HouseExpanded:
                        Consider(Sfx.Expand, 4);
                        // The menu bar no longer shows the Sub Cap: punch the shop's Raise Sub Cap button (or the old counter).
                        // A teammate raised their own Sub Cap: not yours to punch.
                        if (partner != null) break;
                        if (hud.capacityLabel != null) Fx.Play(FxCue.CounterPunch, hud.capacityLabel.transform);
                        else if (planning != null && planning.expandButton != null) Fx.Play(FxCue.CounterPunch, planning.ExpandButtonRect);
                        break;
                    case GameEventType.PowerUsed:
                    {
                        var streamer = (StreamerType)e.A;
                        banner.Show(StreamerVisuals.PowerName(streamer), StreamerVisuals.Name(streamer), StreamerVisuals.Color(streamer), 1.2f);
                        // Your teammate's active: the banner says so; your own active button and facecam stay still.
                        if (partner != null) { Consider(Sfx.Ability, 6); break; }
                        if (planning.power != null) Fx.Play(FxCue.PowerUsed, planning.power.transform);
                        if (facecam != null) facecam.React(CharacterState.Select);
                        Consider(Sfx.Ability, 6);
                        break;
                    }
                    case GameEventType.HeatApplied:
                    {
                        // After the stream count (2026-12-08), naming the raider when this client saw the Raid land.
                        string raider = null;
                        if (who == null)
                        {
                            var hits = HitsForThisBoard();
                            raider = hits.RaidedBy;
                            hits.RaidedBy = null;
                        }
                        banner.ShowAfter(Loc.Get("power.raided_title"),
                            raider != null ? Loc.Get("game.heat_sub_by", "player", raider, "count", e.A) : Loc.Get("game.heat_sub", "count", e.A),
                            UIPalette.Red, 1.4f);
                        PlayRiskPip(1.5f);
                        Consider(Sfx.Raid, 6);
                        break;
                    }
                    // --- Special event: the hidden auction (2026-11-26) ---
                    // Both come at a stream's start: after the stream count (2026-12-08).
                    case GameEventType.AuctionRiskApplied:
                        banner.ShowAfter(Loc.Get("auction.risk_banner"), Loc.Get("auction.risk_banner_sub", "count", e.A, "left", e.B), UIPalette.Red, 1.4f);
                        PlayRiskPip(1.5f);
                        Consider(Sfx.Raid, 6);
                        break;
                    case GameEventType.AuctionShieldApplied:
                        banner.ShowAfter(Loc.Get("auction.shield_banner"), Loc.Get("auction.shield_banner_sub", "count", e.A, "left", e.B), UIPalette.Teal, 1.4f);
                        Consider(Sfx.Notify, 5);
                        break;
                    case GameEventType.AuctionWon:
                    case GameEventType.AuctionRiskReceived:
                        Consider(Sfx.Notify, 5);
                        break;
                    case GameEventType.ShieldApplied:
                    case GameEventType.GiveawayActive:
                    case GameEventType.DoubleMoveActive:
                    case GameEventType.XRayActive:
                    case GameEventType.ExtraSeatActive:
                    case GameEventType.BarkActive:
                    case GameEventType.SoftLandingReady:
                    case GameEventType.SubathonReady:
                    case GameEventType.DoubleDownReady:
                    case GameEventType.ReactReady:
                        Consider(Sfx.Notify, 4);
                        break;
                    case GameEventType.EasyInterview:
                        // Soviet Softball's Easy Interview (2026-12-30): which card lost its Risk, and a nod from the Audience button.
                        if (partner == null && who == null)
                        {
                            ToastView.Show(Loc.Get("game.easy_interview", "viewer", GuestVisuals.NameTag(e.Guest)), ToastKind.Success);
                            var audience = AudienceButtonRect();
                            if (audience != null) Fx.Play(FxCue.CounterPunch, audience, 1.2f);
                        }
                        Consider(Sfx.Coin, 5);
                        break;
                    // --- 2026-12-05 (second batch) ---
                    case GameEventType.FreeBuyArmed:
                        // Student Discount: the shop's prices drop to 0 until the next purchase (the tiles re-render).
                        if (partner == null && who == null)
                            ToastView.Show(Loc.Get("game.free_buy_armed"), ToastKind.Success);
                        Consider(Sfx.Coin, 5);
                        break;
                    case GameEventType.FlashSaleArmed:
                        // The Lipstick Emperor's OMG, Buy It!: the shop's prices drop by the discount until the next purchase.
                        if (partner == null && who == null)
                            ToastView.Show(Loc.Get("game.flash_sale_armed", "cash", GameIcons.Amount(ResourceIcon.Cash, e.A)), ToastKind.Success);
                        Consider(Sfx.Coin, 5);
                        break;
                    case GameEventType.FreeBuyUsed:
                        if (partner == null && who == null)
                            effects.FloatText(GuestVisuals.Colored(Loc.Get("game.free_buy_used", "cash", GameIcons.Amount(ResourceIcon.Cash, e.A)),
                                StreamerVisuals.Color(Core.StreamerType.TheStudent)), new Vector2(0f, -60f), 40f);
                        break;
                    case GameEventType.ReactScored:
                        // React Content: the newest viewer's second scoring already played in the scoring sequence.
                        if (!m_AfterSequence && who == null)
                            effects.FloatText(GuestVisuals.Colored(Loc.Get("game.react_scored", "values", EventText.Amounts(e.A, e.B)),
                                StreamerVisuals.Color(Core.StreamerType.XQueue)), new Vector2(0f, -120f), 40f);
                        Consider(Sfx.Coin, 5);
                        break;
                    case GameEventType.BanClipViral:
                        if (who == null && partner == null)
                        {
                            ToastView.Show(Loc.Get("game.ban_clip", "viewer", GuestVisuals.NameTag(e.Guest), "cash", GuestVisuals.CashText(e.A)), ToastKind.Success);
                            Fx.Play(FxCue.CounterPunch, hud.cashLabel.transform, 1.3f);
                        }
                        Consider(Sfx.Coin, 6);
                        break;
                    case GameEventType.AccountBurned:
                        // Since 2026-12-09 Burn It is a mid-stream scoring: its +10 flies from the card (ScoredNow, paced in
                        // GameController.Staging). The floating text is only for when the scoring sequence is switched off.
                        if (who == null && !FxLibrary.Current.scoringSequence)
                        {
                            effects.FloatText(GuestVisuals.Colored(Loc.Get("game.account_burned", "influence", GuestVisuals.InfluenceText(e.A)), UIPalette.Orange),
                                new Vector2(0f, -120f), 40f);
                            if (hud.influenceLabel != null) Fx.Play(FxCue.CounterPunch, hud.influenceLabel.transform, 1.3f);
                        }
                        Consider(Sfx.Boot, 6);
                        break;
                    case GameEventType.CopyPasted:
                    {
                        // Copy Paste: the card glitches into its new face; a copy for good says so.
                        m_Pulses.Add(e.GuestId);
                        if (who == null && partner == null)
                        {
                            string key = e.B != 0 ? "game.copy_pasted_good" : "game.copy_pasted";
                            effects.FloatText(GuestVisuals.Colored(Loc.Get(key, "viewer", GuestVisuals.NameTag((Core.GuestType)e.A)),
                                CommunityVisuals.Color(Core.Community.CopyPasta)), new Vector2(0f, -120f), 40f);
                        }
                        Consider(Sfx.Ability, e.B != 0 ? 6 : 4);
                        break;
                    }
                    // --- Game modes (2026-11-16) ---
                    case GameEventType.TrophiesBanked:
                        // Endless: Trophies bank like the other resources.
                        effects.FloatText($"+{e.A} {GameIcons.Tag(ResourceIcon.Plays)}", new Vector2(0f, 0f), 46f);
                        Fx.Play(FxCue.CounterPunch, hud.PlaysAnchor, 1.4f);
                        Consider(Sfx.StarArrive, 7);
                        break;
                    case GameEventType.StreamBought:
                        ToastView.Show(Loc.Get("game.stream_bought", "total", e.B), ToastKind.Success);
                        Fx.Play(FxCue.CounterPunch, hud.nightLabel != null ? hud.nightLabel.transform : hud.PlaysAnchor, 1.3f);
                        Consider(Sfx.Coin, 6);
                        break;
                    case GameEventType.ShopViewerAdded:
                        ToastView.Show(Loc.Get("game.shop_viewer_added", "viewer", GuestVisuals.NameTag((GuestType)e.A)), ToastKind.Success);
                        Consider(Sfx.Coin, 6);
                        break;
                    case GameEventType.MemberStreamEnded:
                        // Teams: one of you ended their side; the stream is scored when the other does too.
                        ToastView.Show(Loc.Get(e.A == m_Member ? "game.side_ended_you" : "game.side_ended_partner"), ToastKind.Info);
                        Consider(Sfx.Notify, 4);
                        break;
                    case GameEventType.RivalVictory:
                        banner.Show(Loc.Get("game.rival_won_banner", "rival", m_RivalName ?? string.Empty), Loc.Get("game.rival_won_sub", "count", PartyEngine.TrophiesToWin(s)),
                            UIPalette.Red, 2f);
                        Consider(Sfx.Defeat, 9);
                        break;
                    case GameEventType.HypeSeatTaken:
                        // Hype Men: the viewer took a spare seat past the Sub Cap instead of crashing the server.
                        if (who == null)
                            effects.FloatText(GameIcons.Tag(Community.HypeMen) + " " + GuestVisuals.Colored(Loc.Get("game.hype_seat"), CommunityVisuals.Color(Community.HypeMen)), new Vector2(0f, -120f), 40f);
                        Consider(Sfx.Notify, 5);
                        break;
                    case GameEventType.SoftLanding:
                    case GameEventType.StreakBonus:
                        Fx.Play(FxCue.CounterPunch, hud.cashLabel.transform, 1.3f);
                        Consider(Sfx.Coin, 6);
                        break;
                    case GameEventType.SubathonSaved:
                        // Subathon: the viewer who would have crashed the server went back to the queue.
                        if (who == null) effects.FloatText(GuestVisuals.Colored(Loc.Get("game.subathon_saved"), StreamerVisuals.Color(Core.StreamerType.KaiSonnet)), new Vector2(0f, -120f), 40f);
                        Consider(Sfx.Notify, 6);
                        break;
                    case GameEventType.DoubleDownPaid:
                        Fx.Play(FxCue.CounterPunch, hud.cashLabel.transform, 1.4f);
                        Consider(Sfx.Coin, 7);
                        break;
                    case GameEventType.DoubleDownLost:
                        Consider(Sfx.Error, 6);
                        break;
                    case GameEventType.Victory:
                        // Couch play: a player hit 4 Trophies, but if they went first the other still gets their turn.
                        if (who == null && IsCouch)
                            banner.Show(Loc.Get("couch.reached_title", "player", CouchWho, "count", PartyEngine.TrophiesToWin(s)),
                                m_Local.ActiveSeat == 0 ? Loc.Get("couch.reached_sub", "player", CouchName(1)) : null, UIPalette.Gold, 2.2f);
                        else banner.Show(who == null ? Loc.Get("over.victory") : Loc.Get("over.player_wins", "player", who), Loc.Get("game.victory_sub", "count", PartyEngine.TrophiesToWin(s)), UIPalette.Gold, 2.2f);
                        effects.Confetti(140);
                        effects.Flash(UIPalette.Gold);
                        effects.Sparkles(banner.transform.position, UIPalette.Gold, 30);
                        AudioService.Duck(2.5f);
                        Fx.Play(FxCue.Victory, banner.transform);
                        if (facecam != null) facecam.React(CharacterState.Celebrate);
                        Consider(Sfx.Victory, 10);
                        break;
                    case GameEventType.Defeat:
                        string loser = who ?? CouchWho;
                        banner.Show(Loc.Get("over.season_over"), loser == null ? Loc.Get("game.defeat_sub", "count", PartyEngine.TrophiesToWin(s)) : Loc.Get("game.defeat_sub_other", "player", loser), UIPalette.TextDim, 2f);
                        Fx.Play(FxCue.Defeat, banner.transform);
                        Consider(Sfx.Defeat, 10);
                        break;
                }
            }

            if (soundPriority >= 0) AudioService.Play(sound);
        }

        /// <summary>C11: Deplatformed! A strong shake, the strobing lights, a red flash and every card glitching.</summary>
        void Deplatformed()
        {
            Fx.Play(FxCue.Deplatform, Fx.ShakeRoot != null ? Fx.ShakeRoot : partyRoot.transform);
            Fx.Shake(24f, 0.5f);
            effects.Flash(UIPalette.Red);
            background.PoliceLights();
            AudioService.Duck(1.6f);
            foreach (var card in house.Cards)
                if (card.gameObject.activeSelf && card.Fx != null) card.Fx.Pulse(CardPulse.Glitch);
        }

        // Server Down's last viewers in are in the stream summary since 2026-11-28 (GameController.Recap, ServerDownStrip).

        /// <summary>C12: Server Down (chat over the Sub Cap): cards vibrate and pixelate.</summary>
        void ServerDown()
        {
            Fx.Play(FxCue.ServerDown, Fx.ShakeRoot != null ? Fx.ShakeRoot : partyRoot.transform);
            Fx.Shake(18f, 0.45f);
            effects.Flash(UIPalette.Orange);
            AudioService.Duck(1.4f);
            foreach (var card in house.Cards)
            {
                if (!card.gameObject.activeSelf || card.Fx == null) continue;
                card.Fx.Pulse(CardPulse.Vibrate);
                card.Fx.Pulse(CardPulse.Pixelate);
            }
        }

        /// <summary>C4/C5: the acting card winds up, then the targets react according to the action's family.</summary>
        void PlayActionImpact(GameEvent e)
        {
            var actor = house.FindCard(e.GuestId);
            if (actor != null) actor.PlayActive();

            FxCue cue;
            switch (GuestCatalog.Get(e.Guest).ActionCategory)
            {
                case ActionCategory.Recruit: cue = FxCue.ImpactRecruit; break;
                case ActionCategory.Remove: cue = FxCue.ImpactRemove; break;
                case ActionCategory.Shuffle: cue = FxCue.ImpactShuffle; break;
                case ActionCategory.Scout: cue = FxCue.ImpactScout; break;
                case ActionCategory.Economy: cue = FxCue.ImpactEconomy; break;
                default: cue = FxCue.ImpactModify; break;
            }
            foreach (var id in new[] { e.A, e.B })
            {
                var target = id >= 0 ? house.FindCard(id) : null;
                if (target == null) continue;
                Fx.Play(cue, target.AnimRoot);
                if (target.Portrait != null) target.Portrait.Play(CharacterState.Hit);
            }
        }

        /// <summary>The Audience button a bought viewer flies to: the shop's own in older scenes, else the menu bar's.</summary>
        RectTransform AudienceButtonRect()
        {
            var own = planning.RolodexButtonRect;
            if (own != null) return own;
            return hud != null && hud.rolodexButton != null ? (RectTransform)hud.rolodexButton.transform : null;
        }

        /// <summary>A bought (or caught) viewer flies from the shop to the Audience button.</summary>
        void PurchaseFlourish(GuestType type)
        {
            if (!planning.gameObject.activeInHierarchy) return;
            var item = planning.FindItem(type);
            var from = item != null ? item.PortraitRect.position : planning.transform.position;
            // No names on screen: a "+1" flies to the Audience button (the bought viewer's name is in the tooltip and the log).
            var audience = AudienceButtonRect();
            if (audience != null) effects.FlyChip(GuestVisuals.Colored("+1", GuestVisuals.Tint(type)), from, audience.position);
            if (item != null) Fx.Play(FxCue.Purchase, item.AnimRoot);
            if (audience != null) Fx.Play(FxCue.CounterPunch, audience, 1.2f);
        }

        void PlayCardAnimations(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            AnimateCards(s);
            if (s.Phase == GamePhase.Party) m_LastLive = s.Clone();
        }

        /// <summary>The arrivals pop in and the touched cards pulse (from the last <see cref="ProcessEvents"/>).</summary>
        void AnimateCards(PlayerState s)
        {
            float delay = 0f;
            foreach (var id in m_Arrivals)
            {
                var card = house.FindCard(id);
                if (card == null) continue;
                var g = s.Find(id);
                card.PlayArrive(delay, g != null && g.Info.IsDiamond);
                delay += 0.12f;
            }

            foreach (var id in m_Pulses)
            {
                if (id < 0 || m_Arrivals.Contains(id)) continue;
                var card = house.FindCard(id);
                if (card != null) card.PlayPulse();
            }
        }

        // ------------------------------------------------------------------ C13: the end-of-stream scoring sequence

        /// <summary>
        /// When a stream ends successfully, the chat stays on screen while each viewer (in joining order) plays Score and
        /// sends its take flying to the HUD, the pitch climbing with every viewer. Click or Space skips it.
        /// </summary>
        bool TryStartScoring(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            if (!FxLibrary.Current.scoringSequence || m_LastLive == null || events == null) return false;
            var scored = new List<GameEvent>();
            bool ended = false;
            bool restored = false;
            int restoreChance = 0;
            GameEvent? retirement = null;
            foreach (var e in events)
            {
                if (e.Type == GameEventType.GuestScored && e.C != 0) scored.Add(e);
                if (e.Type == GameEventType.PartyEnded) ended = true;
                // A Boomer's Early Retirement scores the chat in the middle of the stream: the same sequence plays.
                if (e.Type == GameEventType.EarlyRetirement) retirement = e;
                if (e.Type == GameEventType.ServerRestored)
                {
                    restored = true;
                    restoreChance = e.A;
                }
            }
            if ((!ended && !retirement.HasValue) || scored.Count == 0) return false;
            // Techspertise saved a downed server: say so before the chat scores.
            if (restored) banner.Show(Loc.Get("game.server_restored"), Loc.Get("game.server_restored_sub", "value", restoreChance), UIPalette.Teal, 1.4f);
            m_ScoringBoard = m_ViewId;
            m_ScoringRoutine = StartCoroutine(ScoringSequence(m_LastLive, s, events, scored, ended ? null : retirement));
            m_LastLive = null;
            return true;
        }

        /// <param name="retirement">A Boomer's Early Retirement (the chat scored in the middle of the stream, which goes on);
        /// null for the end of a stream.</param>
        IEnumerator ScoringSequence(PlayerState before, PlayerState after, IReadOnlyList<GameEvent> events, List<GameEvent> scored,
            GameEvent? retirement = null)
        {
            m_Scoring = true;
            m_SkipScoring = false;
            CancelTargeting(false);

            // Keep the final chat on screen.
            partyRoot.SetActive(true);
            planning.gameObject.SetActive(false);
            raidBlame.gameObject.SetActive(false);
            house.Render(before);
            partyControls.Render(before, false, false);

            if (retirement.HasValue)
            {
                // The Boomer cashes out: a banner and a stamp on its card, then the chat scores as at the end of a stream.
                var boomer = retirement.Value;
                var color = CommunityVisuals.Color(Community.Boomer);
                banner.Show(Loc.Get("game.early_retirement"), Loc.Get("game.early_retirement_sub", "viewer", GuestVisuals.NameTag(boomer.Guest)), color, 1.2f);
                Fx.Play(FxCue.BannerSlam, banner.transform);
                var card = house.FindCard(boomer.GuestId);
                if (card != null)
                {
                    card.PlayActive();
                    if (card.Fx != null) card.Fx.Pulse(CardPulse.Shine);
                }
                if (facecam != null) facecam.React(CharacterState.Celebrate);
                AudioService.Play(Sfx.Ability);
                yield return Wait(0.6f * AppSettings.AnimationTimeScale);
            }

            float step = Mathf.Clamp(3f / scored.Count, 0.12f, 0.28f) * AppSettings.AnimationTimeScale;
            int i = 0;
            // The menu bar counts up as each chip lands (2026-11-18), from the numbers it showed during the stream.
            m_ChipsInFlight = 0;
            int tally = hud.BeginTally(before);
            // In engine order: each viewer's take, then the stream-wide community rewards, and the same again if the Memetics
            // Division made the stream score twice.
            foreach (var e in events)
            {
                if (m_SkipScoring) break;
                if (e.Type == GameEventType.MemeticsRepeat)
                {
                    banner.Show(Loc.Get("game.memetics_repeat"), Loc.Get("game.memetics_repeat_sub", "value", e.A), CommunityVisuals.Color(Community.MemeticsDivision), 1.2f);
                    Fx.Play(FxCue.BannerSlam, banner.transform);
                    effects.Flash(CommunityVisuals.Color(Community.MemeticsDivision));
                    AudioService.Play(Sfx.Notify);
                    yield return Wait(0.7f * AppSettings.AnimationTimeScale);
                    continue;
                }
                if (e.Type == GameEventType.CommunityReward)
                {
                    // Boomer, Millennial and Zoomer fly from their Community Beats chips.
                    var community = (Community)e.A;
                    var from = communityBeats != null ? communityBeats.ChipPosition(community) : null;
                    FlyResources(from ?? partyRoot.transform.position, e.B, e.C, false, GameIcons.Tag(community), tally);
                    AudioService.PlayPitched(Sfx.Coin, 1.3f, 0.8f);
                    yield return Wait(step);
                    continue;
                }
                if (e.Type != GameEventType.GuestScored || e.C == 0) continue;

                var card = house.FindCard(e.GuestId);
                if (card != null)
                {
                    if (card.Portrait == null || !card.Portrait.Play(CharacterState.Score)) Fx.Play(FxCue.ScoreTick, card.AnimRoot);
                    else Fx.Play(FxCue.ScoreTick, card.AnimRoot, 0.6f);
                    if (card.Fx != null) card.Fx.Pulse(CardPulse.Shine, 0.7f);
                    // Each resource flies to its own icon in the menu bar: Cash to Cash, Influence to Influence, a Trophy to the Trophies.
                    // Community bonuses this viewer rolled in this scoring (Influence doubled...) ride along on the first chip. A viewer
                    // who scores twice (Core Fanbase) plays again for the second scoring, tagged as the encore.
                    bool encore = e.C == PartyEngine.EncoreScoringTag || e.C == PartyEngine.EncoreRepeatScoringTag;
                    int pass = e.C == 2 || e.C == PartyEngine.EncoreRepeatScoringTag ? 2 : 0;
                    string tags = CommunityTags(events, e.GuestId, pass, encore);
                    var scorer = State != null ? View?.Find(e.GuestId) : null;
                    bool trophy = scorer != null ? scorer.Info.IsDiamond : GuestCatalog.Get(e.Guest).IsDiamond;
                    FlyResources(card.AnimRoot.position, e.A, e.B, trophy && e.C == 1, tags.Length > 0 ? tags : null, tally);
                    if (tags.Length > 0 && card.Fx != null) card.Fx.Pulse(CardPulse.Shine);
                }
                else hud.Tally(tally, e.A, e.B, 0);
                AudioService.PlayPitched(Sfx.Coin, 1f + i * 0.06f, 0.8f);
                i++;
                yield return Wait(step);
            }

            if (!m_SkipScoring) yield return Wait(0.35f * AppSettings.AnimationTimeScale);
            // The last chips are still in the air: let them land (and count) before the final totals replace the running ones.
            for (float t = 0f; m_ChipsInFlight > 0 && !m_SkipScoring && t < ChipLandingWait; t += Time.unscaledDeltaTime) yield return null;

            m_Scoring = false;
            hud.EndTally();
            ApplyVenue(false);
            m_AfterSequence = true;
            m_ScoringRoutine = null;
            // Named after the board the sequence belongs to (a board switch stops the sequence first, see StopScoring).
            try { ProcessEvents(after, events, m_Net == null || m_ScoringBoard == LocalId ? null : NameOf(m_ScoringBoard)); }
            finally { m_AfterSequence = false; }
            if (retirement.HasValue)
            {
                // Early Retirement: what the chat banked; the stream goes on (unless the Boomer's exit got it deplatformed).
                if (after.Phase == GamePhase.Party)
                    banner.Show(Loc.Get("game.early_retirement"), Loc.Get("game.scored_total", "cash", GuestVisuals.CashText(retirement.Value.A),
                        "influence", GuestVisuals.InfluenceText(retirement.Value.B)), CommunityVisuals.Color(Community.Boomer), 1.4f);
                RenderAll();
                // Back to the live stream: the card animations, and the next scoring starts from this chat.
                PlayCardAnimations(after, events);
                yield break;
            }
            // When the stream summary is about to open it says this (with the numbers), so the banner would only repeat it.
            if (!StreamRecapPending)
            {
                banner.Show(Loc.Get("result.success"), Loc.Get("game.scored_total", "cash", GuestVisuals.CashText(after.LastCash), "influence", GuestVisuals.InfluenceText(after.LastInfluence)), UIPalette.Gold, 1.4f);
                Fx.Play(FxCue.BannerSlam, banner.transform);
            }
            RenderAll();
        }

        /// <summary>Chips of the scoring sequence still flying to the menu bar (it waits for them before the final totals).</summary>
        int m_ChipsInFlight;

        /// <summary>The longest the scoring sequence waits for its last chips to land (they take about 0.8 s).</summary>
        const float ChipLandingWait = 1.5f;

        /// <summary>
        /// Sends a take up to the menu bar, each resource to its own icon: Cash to the Cash icon, Influence to the Influence icon and a
        /// Trophy (a Trophy viewer scoring) to the Trophies count. <paramref name="prefix"/> (community tags or icon) rides on the
        /// first chip. Zero amounts don't fly; with nothing at all, a "+0" goes to Cash so the viewer still visibly scores.
        /// </summary>
        /// <param name="tally">The scoring sequence's run (<see cref="HudView.BeginTally"/>): each chip adds its amount to the
        /// menu bar's number as it lands. 0 = the numbers are already up to date (money banked mid-stream).</param>
        /// <summary>Seconds between a Hype Man guest's repeated arrival scorings (their chips follow one another).</summary>
        const float ScoredNowRepeatGap = 0.3f;

        /// <summary>ScoredNow events per viewer in the batch being processed (the Hype Men's repeat scorings, 2026-12-07).</summary>
        readonly Dictionary<int, int> m_ScoredNowRepeats = new Dictionary<int, int>();

        void FlyResources(Vector3 from, int cash, int influence, bool trophy, string prefix, int tally = 0, float delay = 0f)
        {
            var cashTarget = hud.cashIcon != null ? hud.cashIcon.transform.position : hud.cashLabel.transform.position;
            var influenceTarget = hud.influenceIcon != null ? hud.influenceIcon.transform.position : hud.influenceLabel.transform.position;
            var trophyTarget = hud.starsMeter != null ? hud.starsMeter.position : cashTarget;
            string lead = string.IsNullOrEmpty(prefix) ? string.Empty : prefix + "  ";
            bool any = false;
            // Fanned slightly so chips from the same viewer don't stack on top of each other.
            if (cash != 0 || (influence == 0 && !trophy))
            {
                effects.FlyChip(lead + GuestVisuals.CashText(cash), from, cashTarget, delay, Landing(tally, cash, 0, 0));
                lead = string.Empty;
                any = true;
            }
            if (influence != 0)
            {
                effects.FlyChip(lead + GuestVisuals.InfluenceText(influence), from + new Vector3(0f, any ? -34f : 0f, 0f), influenceTarget, delay + (any ? 0.06f : 0f),
                    Landing(tally, 0, influence, 0));
                lead = string.Empty;
                any = true;
            }
            if (trophy)
                effects.FlyChip(lead + "+1 " + GameIcons.Tag(ResourceIcon.Plays), from + new Vector3(0f, any ? 34f : 0f, 0f), trophyTarget, delay + (any ? 0.12f : 0f),
                    Landing(tally, 0, 0, 1));
        }

        /// <summary>What a scoring-sequence chip does when it lands: adds its amount to the menu bar. Null outside a sequence.</summary>
        System.Action Landing(int tally, int cash, int influence, int trophies)
        {
            if (tally <= 0) return null;
            m_ChipsInFlight++;
            return () =>
            {
                m_ChipsInFlight = Mathf.Max(0, m_ChipsInFlight - 1);
                hud.Tally(tally, cash, influence, trophies);
            };
        }

        /// <summary>
        /// The community bonus tags for one viewer's end-of-stream score ("[Content] x2", "[Staff] FREE", "[Clout] +1"...).
        /// <paramref name="pass"/>: 0 for the stream's scoring, 2 for the Memetics Division repeat.
        /// </summary>
        /// <param name="encore">The second scoring of a viewer who scored twice: only the "scores twice" tag; the first scoring
        /// carries the other tags.</param>
        static string CommunityTags(IReadOnlyList<GameEvent> events, int guestId, int pass, bool encore)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var e in events)
            {
                if (e.Type != GameEventType.CommunityBonus || e.GuestId != guestId || e.C != pass) continue;
                var community = (Community)e.A;
                bool twice = community == Community.CoreFanbase || community == Community.Content;
                if (twice != encore) continue;
                string label;
                switch (community)
                {
                    case Community.CoreFanbase:
                    case Community.Content: label = Loc.Get("score.tag.encore"); break;
                    case Community.Staff: label = Loc.Get("score.tag.free"); break;
                    case Community.FinanceBros: label = Loc.Get("score.tag.influence_double"); break;
                    case Community.Doomsdayers: label = Loc.Get("score.tag.doomed"); break;
                    case Community.ArmchairActivists: label = Loc.Get("score.tag.all_talk"); break;
                    case Community.Clout: label = "+" + e.B; break;
                    default: continue;
                }
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(GameIcons.Tag(community)).Append(GuestVisuals.Colored(label, CommunityVisuals.Color(community)));
            }
            return sb.ToString();
        }

        IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds && !m_SkipScoring; t += Time.unscaledDeltaTime) yield return null;
        }

        void SkipScoring()
        {
            m_SkipScoring = true;
            m_SkipFrame = Time.frameCount;
        }

        /// <summary>
        /// Multiplayer (2026-11-28): another board comes on screen in the middle of a scoring sequence. The sequence belongs to
        /// the board it started on, so it stops here: it would otherwise keep drawing that chat, count its chips into the menu
        /// bar over the new board, and finish by playing that player's results as if they were the new board's. The log, the
        /// summaries and the real totals are unaffected (they never waited for the sequence).
        /// </summary>
        void StopScoring()
        {
            // The donation pop-up (2026-12-08) belongs to the board too, even after its move finished playing.
            if (anxiety != null) anxiety.EndDonation();
            if (!m_Scoring) return;
            // A paced move (GameController.Staging): drop it; the new board renders from its own state.
            if (m_Staging)
            {
                FinishStaging(false);
                m_AfterSequence = false;
                return;
            }
            if (m_ScoringRoutine != null) StopCoroutine(m_ScoringRoutine);
            m_ScoringRoutine = null;
            m_Scoring = false;
            m_SkipScoring = false;
            m_AfterSequence = false;
            m_ChipsInFlight = 0;
            hud.EndTally();
        }

        // ------------------------------------------------------------------ N14: link lines

        void RenderLinks(PlayerState s)
        {
            if (links == null) return;
            links.Begin();
            if (s.Phase == GamePhase.Party)
            {
                for (int i = 0; i < s.House.Count; i++)
                {
                    var g = s.Find(s.House[i]);
                    if (g == null) continue;

                    if (g.Kind == GuestType.OverlyAttachedGirlfriend)
                    {
                        var partner = PartyEngine.AttachedPartner(s, g);
                        if (partner != null) links.Link(house.FindCard(g.Id)?.AnimRoot, house.FindCard(partner.Id)?.AnimRoot, false);
                    }
                    else if (g.Kind == GuestType.NyanCat && g.Counter > 0)
                    {
                        // The current unbroken chain: the last Counter arrivals after Nyan Cat.
                        int end = s.House.Count - 1;
                        int start = Mathf.Max(i + 1, end - g.Counter + 1);
                        var previous = house.FindCard(g.Id)?.AnimRoot;
                        for (int j = start; j <= end; j++)
                        {
                            var next = house.FindCard(s.House[j])?.AnimRoot;
                            links.Link(previous, next, true);
                            previous = next;
                        }
                    }
                }
            }
            links.End();
        }
    }
}

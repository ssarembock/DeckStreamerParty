using System.Collections.Generic;
using System.Text;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Puzzle tips (2026-12-09, user request): short pop-ups in the Puzzles levels after the tutorial, with The Student as
    /// the guide.
    /// <list type="bullet">
    /// <item><b>Intro</b>: when a level's first stream starts, what the level is about and its three stars.</item>
    /// <item><b>Context tips</b>: the first time something comes up in a run: a Hype Man brings someone in, chat is one seat
    /// from full with a Hype Man still to come, a viewer with a negative Influence joins (staff on a salary), a peek, two
    /// copies of a group card in chat, a viewer kicked back to the queue, a Boomer who can retire, a Lurker who loves an
    /// empty chat, a Burner Account, a Copy Pasta account.</item>
    /// </list>
    /// <para>"Got it!" closes the tip: it comes back the next time the level is played. "Never Show This Again" hides it for good
    /// on that level (<see cref="PuzzleTipsStore"/>). Each tip shows at most once per run, one at a time (queued), and never over
    /// the scoring, a dialog, a summary or the stream pop-up. Only Puzzles levels (not the tutorial, Free Play, other modes).</para>
    /// <para>The tips use their own <see cref="TutorialOverlay"/> (UI Skin > Tutorial look). Text: CSV tip.*.</para>
    /// </summary>
    public sealed partial class GameController
    {
        enum PuzzleTip
        {
            Intro,
            HypeMen,
            SubCap,
            Salary,
            Peek,
            Group,
            Rejoin,
            EarlyRetirement,
            Lurkers,
            Burner,
            CopyPasta,
        }

        struct QueuedTip
        {
            public PuzzleTip Tip;
            /// <summary>The viewer the tip is about (a card id; -1 = none).</summary>
            public int Subject;
            /// <summary>A group card's type (the Group tip).</summary>
            public GuestType Kind;
            /// <summary>The stream it belongs to: a stream tip whose stream is over is dropped.</summary>
            public int Night;
            public float ShowAt;
        }

        /// <summary>A tip about a viewer who just joined waits for the arrival (and its pacing) to play.</summary>
        const float TipArrivalDelay = 0.9f;
        /// <summary>The gap between two queued tips.</summary>
        const float TipGap = 0.45f;

        TutorialOverlay m_TipOverlay;
        /// <summary>Tips shown or queued in this run (each shows once a run).</summary>
        readonly HashSet<PuzzleTip> m_TipsSeen = new HashSet<PuzzleTip>();
        readonly List<QueuedTip> m_TipQueue = new List<QueuedTip>();
        QueuedTip m_TipShown;
        bool m_TipShowing;

        /// <summary>This run shows puzzle tips: a Puzzles level (not the tutorial or Free Play), played solo.</summary>
        bool TipsWanted => m_TipOverlay != null && IsPuzzleRun && !m_TutorialRun && !string.IsNullOrEmpty(m_PuzzleLevel) &&
                           m_PuzzleLevel != PuzzleLibrary.FreePlayId && m_PuzzleLevel != PuzzleLibrary.TutorialId;

        /// <summary>A tip's panel is on screen (the game's keys wait for it).</summary>
        bool TipOpen => m_TipShowing && m_TipOverlay != null && m_TipOverlay.IsVisible;

        static string TipId(PuzzleTip tip)
        {
            switch (tip)
            {
                case PuzzleTip.Intro: return "intro";
                case PuzzleTip.HypeMen: return "hype_men";
                case PuzzleTip.SubCap: return "sub_cap";
                case PuzzleTip.Salary: return "salary";
                case PuzzleTip.Peek: return "peek";
                case PuzzleTip.Group: return "group";
                case PuzzleTip.Rejoin: return "rejoin";
                case PuzzleTip.EarlyRetirement: return "early_retirement";
                case PuzzleTip.Lurkers: return "lurkers";
                case PuzzleTip.Burner: return "burner";
                default: return "copy_pasta";
            }
        }

        // ================================================================== starting

        /// <summary>Called once the session exists (Start), after the tutorial's own setup.</summary>
        void SetupPuzzleTips()
        {
            if (m_TutorialRun || State == null || !IsPuzzleRun || string.IsNullOrEmpty(m_PuzzleLevel) ||
                m_PuzzleLevel == PuzzleLibrary.FreePlayId || m_PuzzleLevel == PuzzleLibrary.TutorialId)
                return;
            m_TipOverlay = TutorialOverlay.Create();
            m_TipOverlay.name = "PuzzleTipCanvas";
            m_TipOverlay.NextClicked += OnTipGotIt;
            m_TipOverlay.ExtraClicked += OnTipNeverShow;
            // A fresh level (its first stream): what it's about. A run carried on from a later stream doesn't repeat it.
            if (State.Night <= 1 && State.Phase == GamePhase.Party) QueueTip(PuzzleTip.Intro, -1, 0f);
        }

        void TeardownPuzzleTips()
        {
            if (m_TipOverlay != null) Destroy(m_TipOverlay.gameObject);
            m_TipOverlay = null;
            m_TipShowing = false;
            m_TipQueue.Clear();
        }

        void QueueTip(PuzzleTip tip, int subject, float delay, GuestType kind = GuestType.LoyalFan)
        {
            if (!TipsWanted || m_TipsSeen.Contains(tip)) return;
            if (PuzzleTipsStore.IsHidden(m_PuzzleLevel, TipId(tip))) return;
            m_TipsSeen.Add(tip);
            m_TipQueue.Add(new QueuedTip
            {
                Tip = tip,
                Subject = subject,
                Kind = kind,
                Night = State != null ? State.Night : 0,
                ShowAt = Time.unscaledTime + Mathf.Max(0f, delay) * AppSettings.AnimationTimeScale,
            });
        }

        // ================================================================== triggers

        /// <summary>Every snapshot of your own season: what just happened may call for a tip.</summary>
        void PuzzleTipsOnState(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            if (!TipsWanted || s == null || s.IsGameOver) return;

            if (events != null)
            {
                foreach (var e in events)
                {
                    switch (e.Type)
                    {
                        case GameEventType.GuestArrived:
                        {
                            var guest = s.Find(e.GuestId);
                            // Brought in by a Hype Man (the source is the bringer).
                            if (e.A >= 0 && PartyEngine.IsHypeMan(s.Find(e.A))) QueueTip(PuzzleTip.HypeMen, e.GuestId, TipArrivalDelay);
                            // Staff on a salary: a viewer who costs Influence when scored.
                            if (guest != null && !guest.Temporary && PartyEngine.PrintedInfluence(guest) < 0)
                                QueueTip(PuzzleTip.Salary, e.GuestId, TipArrivalDelay);
                            break;
                        }
                        case GameEventType.GuestPeeked:
                            QueueTip(PuzzleTip.Peek, e.GuestId, 0.35f);
                            break;
                        case GameEventType.GuestRemoved:
                            // Kicked back to the queue by a viewer's action (the Mods, the Gatekeepers).
                            if (e.B == (int)LeaveReason.SentOutside && e.A >= 0) QueueTip(PuzzleTip.Rejoin, -1, 0.5f);
                            break;
                    }
                }
            }

            if (s.Phase != GamePhase.Party) return;

            // Who's in chat now.
            for (int i = 0; i < s.House.Count; i++)
            {
                var g = s.Find(s.House[i]);
                if (g == null) continue;
                var ability = g.Info.Ability;
                if (ability == AbilityKind.EarlyRetirement) QueueTip(PuzzleTip.EarlyRetirement, g.Id, TipArrivalDelay);
                else if (ability == AbilityKind.CopyPaste) QueueTip(PuzzleTip.CopyPasta, g.Id, TipArrivalDelay);
                else if (ability == AbilityKind.BurnAccount) QueueTip(PuzzleTip.Burner, g.Id, TipArrivalDelay);
                if (g.Kind == GuestType.ForeverAlone || g.Kind == GuestType.TerminallyOnline) QueueTip(PuzzleTip.Lurkers, g.Id, TipArrivalDelay);
            }
            foreach (var kind in new[] { GuestType.DancingJen, GuestType.CryptoEnthusiast })
                if (PartyEngine.CopiesInChat(s, kind) >= 2) QueueTip(PuzzleTip.Group, -1, TipArrivalDelay, kind);

            // One seat left while a Hype Man is still in the queue: the next one could bring a viewer past the Sub Cap.
            if (s.House.Count > 0 && s.EmptySpaces == 1 && HypeManQueued(s)) QueueTip(PuzzleTip.SubCap, -1, TipArrivalDelay);
        }

        static bool HypeManQueued(PlayerState s)
        {
            foreach (var id in s.Pool)
            {
                var g = s.Find(id);
                if (g != null && GuestCatalog.BringsOnJoin(g.Identity)) return true;
            }
            return false;
        }

        // ================================================================== every frame

        void UpdatePuzzleTips()
        {
            if (m_TipOverlay == null) return;
            var s = State;
            bool covered = m_Scoring || m_GameOverShown || ModalDialog.IsOpen || pauseMenu.IsOpen || RecapOpen || AuctionViewOpen ||
                           (outcomeSplash != null && outcomeSplash.IsShowing) || (banner != null && banner.IsShowingStreamCount);
            m_TipOverlay.SetHidden(covered);
            if (m_TipShowing || covered || s == null) return;
            if (s.IsGameOver)
            {
                m_TipQueue.Clear();
                return;
            }
            // A stream tip whose stream is over is dropped (the intro waits for nothing).
            m_TipQueue.RemoveAll(t => t.Tip != PuzzleTip.Intro && (t.Night != s.Night || s.Phase != GamePhase.Party));
            if (m_TipQueue.Count == 0 || Time.unscaledTime < m_TipQueue[0].ShowAt) return;
            // A new tip waits for any other banner to finish ("Great stream!").
            if (banner != null && banner.IsBusy) return;
            var next = m_TipQueue[0];
            m_TipQueue.RemoveAt(0);
            ShowTip(s, next);
        }

        /// <summary>Enter, Space or Esc (or the pad's Confirm / Back) on a tip: Got it. Nothing else reacts meanwhile.</summary>
        bool PuzzleTipInput()
        {
            if (!TipOpen) return false;
            if (InputHelper.Pressed(HotKey.Enter) || InputHelper.Pressed(HotKey.Space) || InputHelper.Pressed(HotKey.Escape)) OnTipGotIt();
            return true;
        }

        void ShowTip(PlayerState s, QueuedTip queued)
        {
            var step = new TutorialOverlay.Step
            {
                Dim = true,
                HideSkip = true,
                Next = Loc.Get("tutorial.got_it"),
                Extra = Loc.Get("tip.never_show"),
            };
            var subject = queued.Subject >= 0 ? s.Find(queued.Subject) : null;
            string name = subject != null ? Bold(subject.Kind) : queued.Tip == PuzzleTip.Group ? Bold(queued.Kind) : string.Empty;
            var args = new (string, object)[] { ("viewer", name), ("cap", s.CapacityOf(m_Member)) };

            if (queued.Tip == PuzzleTip.Intro)
            {
                int index = PuzzleLibrary.Current.IndexOf(m_PuzzleLevel);
                step.Title = ContentText.ScenarioName(s.ScenarioId);
                // CSV tip.intro.<level id>; a level the user added to the Puzzle Library falls back to its set's description.
                string introKey = "tip.intro." + m_PuzzleLevel;
                step.Body = (Loc.Has(introKey) ? Loc.Get(introKey) : ContentText.ScenarioDescription(s.ScenarioId)) + StarLines(index);
            }
            else
            {
                string key = "tip." + TipId(queued.Tip);
                step.Title = Loc.Get(key + ".title", args);
                step.Body = Loc.Get(key + ".body", args);
                switch (queued.Tip)
                {
                    case PuzzleTip.HypeMen:
                        step.Target = ChatCard(subject);
                        if (communityBeats != null)
                        {
                            var chip = communityBeats.ChipRect(Community.HypeMen);
                            if (chip != null && chip.gameObject.activeInHierarchy)
                            {
                                if (step.Target == null) step.Target = chip;
                                else step.Marks = new[] { chip };
                                step.MarksOutsideTarget = true;
                                step.MarkColour = UIPalette.Gold;
                            }
                        }
                        break;
                    case PuzzleTip.SubCap:
                        step.Targets = TutorialSeats();
                        break;
                    case PuzzleTip.Salary:
                    {
                        var card = subject != null && house != null ? house.FindCard(subject.Id) : null;
                        step.Target = card != null && card.StatsRect != null ? card.StatsRect : ChatCard(subject);
                        break;
                    }
                    case PuzzleTip.Peek:
                        step.Target = partyControls != null && partyControls.peekPanel != null && partyControls.peekPanel.activeInHierarchy
                            ? partyControls.peekPanel.transform as RectTransform : null;
                        break;
                    case PuzzleTip.Group:
                    {
                        var cards = new List<RectTransform>();
                        foreach (var id in s.House)
                        {
                            var g = s.Find(id);
                            if (g != null && g.Kind == queued.Kind) AddChatMark(cards, g);
                        }
                        step.Targets = cards.Count > 0 ? cards.ToArray() : null;
                        break;
                    }
                    case PuzzleTip.EarlyRetirement:
                    case PuzzleTip.Lurkers:
                    case PuzzleTip.Burner:
                    case PuzzleTip.CopyPasta:
                        step.Target = ChatCard(subject);
                        break;
                }
            }

            m_TipShown = queued;
            m_TipShowing = true;
            var guide = StreamerVisuals.Portrait(StreamerType.TheStudent);
            m_TipOverlay.Show(step, guide != null ? guide : StreamerVisuals.Portrait(s.StreamerOf(m_Member)));
        }

        /// <summary>A viewer's card in chat, or null.</summary>
        RectTransform ChatCard(GuestInstance g)
        {
            if (g == null || house == null || State == null || !State.House.Contains(g.Id)) return null;
            var card = house.FindCard(g.Id);
            return card != null && card.gameObject.activeInHierarchy ? card.transform as RectTransform : null;
        }

        /// <summary>The level's stars under its intro: the win, then each star goal.</summary>
        static string StarLines(int index)
        {
            int max = PuzzleProgress.MaxStars(index);
            var level = PuzzleProgress.At(index);
            if (max <= 0 || level == null) return string.Empty;
            var text = new StringBuilder();
            text.Append("\n\n<b>").Append(Loc.Get("tip.stars_header")).Append("</b>");
            for (int slot = 0; slot < max; slot++)
            {
                string line = slot == 0
                    ? Loc.Get("puzzles.goal_clear", "trophies", GameRules.DiamondsToWin)
                    : PuzzleProgress.GoalInSlot(index, slot)?.Describe();
                if (!string.IsNullOrEmpty(line)) text.Append("\n• ").Append(line);
            }
            return text.ToString();
        }

        void OnTipGotIt() => CloseTip(false);

        void OnTipNeverShow() => CloseTip(true);

        void CloseTip(bool never)
        {
            if (!m_TipShowing) return;
            if (never) PuzzleTipsStore.Hide(m_PuzzleLevel, TipId(m_TipShown.Tip));
            m_TipShowing = false;
            if (m_TipOverlay != null) m_TipOverlay.Close();
            // The next queued tip after a short breath.
            for (int i = 0; i < m_TipQueue.Count; i++)
            {
                var t = m_TipQueue[i];
                t.ShowAt = Mathf.Max(t.ShowAt, Time.unscaledTime + TipGap * AppSettings.AnimationTimeScale);
                m_TipQueue[i] = t;
            }
        }
    }
}

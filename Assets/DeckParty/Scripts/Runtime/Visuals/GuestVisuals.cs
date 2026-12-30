using System.Text;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Presentation helpers for viewers: localized names, colours, portraits and rich-text stat lines.
    /// Text keys: char.&lt;GuestType&gt;.name / .desc / .action, ability.&lt;AbilityKind&gt;.opt&lt;n&gt;, family.*, card.*.
    /// </summary>
    public static class GuestVisuals
    {
        public static string DisplayName(GuestType type) => Loc.RawOr($"char.{type}.name", GuestCatalog.Get(type).Name);

        /// <summary>
        /// What the viewer does, without its action's or effect's name (2026-12-22: the name is a title above it, see
        /// <see cref="EffectName"/> / <see cref="ActionName"/>), with its numbers in brackets at their normal value.
        /// </summary>
        public static string Description(GuestType type) => Description(type, null, null);

        /// <summary>
        /// What the viewer does (char.&lt;type&gt;.desc), without its action's or effect's name. Numbers that can change are in
        /// brackets, Hearthstone style (2026-12-22, user request): the PR Manager's send-back (Gatekeepers), the Junior PR
        /// Manager's (grows permanently with each use), how many times a Hype Man's guests score on arrival. For a viewer in chat
        /// (<paramref name="instance"/> in <paramref name="state"/>'s chat during a stream) they show the value right now.
        /// </summary>
        public static string Description(GuestType type, GuestInstance instance, PlayerState state)
        {
            var info = GuestCatalog.Get(type);
            string text = Loc.RawOr($"char.{type}.desc", info.Description);
            text = WithoutLead(text, info.HasAbility && !info.HasCommunityAbility ? null : EffectName(type));
            // {hype}: the Hype Men's "they score (1) time immediately" (card.hype_scores), only while the card is a Hype Man
            // (your Game Database decides) or the Generous Donator, whose guest always scores.
            if (!ScoresWhatItBrings(type)) text = WithoutToken(text, HypeToken);
            return Loc.Format(text, BracketArgs(info, instance, state));
        }

        /// <summary>Where a bringer's description says its guests score on arrival (2026-12-30): card.hype_scores.</summary>
        const string HypeToken = "{hype}";

        /// <summary>
        /// Whether the viewers this card brings into chat score on arrival: every Hype Man's guest does (1 + the Hype Men's
        /// points times), and the Generous Donator's even outside the Hype Men (once).
        /// </summary>
        public static bool ScoresWhatItBrings(GuestType type) =>
            GuestCatalog.InCommunity(type, Community.HypeMen) || GuestCatalog.BehavesAs(type) == GuestType.GenerousDonator;

        /// <summary>A text with a {placeholder} taken out, with the space beside it ("joining. {hype} Can" -> "joining. Can").</summary>
        static string WithoutToken(string text, string token)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf(token, System.StringComparison.Ordinal) < 0) return text;
            return text.Replace(" " + token, string.Empty).Replace(token + " ", string.Empty).Replace(token, string.Empty).Trim();
        }

        /// <summary>
        /// The name of the viewer's effect, a power that works on its own (Safe-House, Viral Moment, You Shall Not Watch!...),
        /// or null when it has none (an action viewer, a plain card, Promo Code User). From char.&lt;type&gt;.effect (2026-12-22);
        /// without that row, the "Name:" its description starts with (English catalogue text).
        /// </summary>
        public static string EffectName(GuestType type)
        {
            string key = $"char.{type}.effect";
            if (Loc.Has(key))
            {
                string name = Loc.Raw(key);
                return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            }
            var info = GuestCatalog.Get(type);
            if (info.HasAbility && !info.HasCommunityAbility) return null;
            string lead = LeadOf(Loc.RawOr($"char.{type}.desc", info.Description));
            return lead == null || IsActionWord(lead) ? null : lead;
        }

        /// <summary>
        /// What the viewer does, for a card face or a list row (the shop card's Description part, How to Play's viewer rows):
        /// each name in bold in its colour on a line, the explanation under it.
        /// </summary>
        /// <param name="actionTitle">False when the card shows the action's name itself (the shop card's Action part).</param>
        public static string CardDescription(GuestType type, bool actionTitle = true)
        {
            var sb = new StringBuilder();
            foreach (var (title, body, isAction) in Behaviour(type, null, null))
            {
                if (sb.Length > 0) sb.Append('\n');
                if (title != null && (actionTitle || !isAction)) sb.Append(title).Append('\n');
                sb.Append(body);
            }
            return sb.ToString().TrimEnd('\n');
        }

        /// <summary>The viewer's action name: its own (char.&lt;type&gt;.action), or its community's (ability.&lt;kind&gt;.name: a Boomer's Early Retirement).</summary>
        public static string ActionName(GuestType type)
        {
            var info = GuestCatalog.Get(type);
            return info.HasCommunityAbility
                ? Loc.RawOr($"ability.{info.Ability}.name", info.AbilityName)
                : Loc.RawOr($"char.{type}.action", info.AbilityName);
        }

        /// <summary>
        /// What a community's action does (viewer pop-ups), or null for a card's own action (its description says it).
        /// Only the basic effect since 2026-12-22 (user request): how more members change it is in the community's own pop-up.
        /// The part the community changes is in brackets (2026-12-22): how long a Copy Paste lasts (permanently with Copy
        /// Pasta's point), the Sub Cap a retiring Boomer takes (0 with the Boomers' point); for a viewer in chat, right now.
        /// </summary>
        public static string CommunityActionText(GuestInfo info, GuestInstance instance = null, PlayerState state = null)
        {
            if (info == null || !info.HasCommunityAbility) return null;
            if (info.Ability == AbilityKind.CopyPaste) return Loc.Get("ability.CopyPaste.desc", BracketArgs(info, instance, state));
            if (info.Ability == AbilityKind.EarlyRetirement) return Loc.Get("ability.EarlyRetirement.desc", BracketArgs(info, instance, state));
            return null;
        }

        /// <summary>
        /// The bracketed numbers of a viewer's text (2026-12-22): {sendback}, {times}, {seats}, {duration} as "(3)", with {n} the
        /// same number for plurals. The normal value outside a stream; for a viewer in chat the value right now, in the UI Skin's
        /// changed colour when it differs.
        /// </summary>
        static (string name, object value)[] BracketArgs(GuestInfo info, GuestInstance g, PlayerState s)
        {
            var args = new System.Collections.Generic.List<(string, object)>(3);
            if (info == null) return args.ToArray();
            var type = info.Type;
            bool live = g != null && s != null && s.Phase == GamePhase.Party && s.House.Contains(g.Id);

            if (info.Ability == AbilityKind.SendBack)
            {
                bool gatekeeper = GuestCatalog.InCommunity(type, Community.Gatekeepers);
                int normal = gatekeeper ? Communities.GatekeeperSendBack(0) : type == GuestType.PrManager ? GameRules.PrManagerSendBack : 1;
                int now = normal;
                // The Junior PR Manager's count grows for good with its uses, so an owned card shows it anywhere.
                if (live) now = PartyEngine.SendBackCount(s, g);
                else if (g != null && !GuestCatalog.InCommunity(g.Kind, Community.Gatekeepers)) now = PartyEngine.SendBackCount(null, g);
                // "Everyone else" (the Gatekeepers' top level): how many that is right now.
                if (now == int.MaxValue) now = live ? OthersToSendBack(s, g) : normal;
                args.Add(("sendback", Bracket(now.ToString(), now != normal)));
                args.Add(("n", now));
            }
            else if (info.Ability == AbilityKind.EarlyRetirement)
            {
                // A temporary Boomer takes no seat; with the Boomers' point none does.
                int now = live && (g.Temporary || PartyEngine.EarlyRetirementKeepsSeat(s)) ? 0 : 1;
                args.Add(("seats", Bracket(now.ToString(), now != 1)));
                args.Add(("n", now));
            }
            else if (info.Ability == AbilityKind.CopyPaste)
            {
                bool permanent = live && !g.Temporary && Communities.CopiesForGood(PartyEngine.CommunityScore(s, Community.CopyPasta));
                args.Add(("duration", Bracket(Loc.Get(permanent ? "card.duration_permanent" : "card.duration_stream"), permanent)));
            }

            if (ScoresWhatItBrings(type))
            {
                // Every Hype Man's guest (2026-12-30; only the Generous Donator's said so before) scores on arrival once, and
                // once more per Hype Men point: (1) normally, the number right now for a Hype Man in chat. {hype} is the whole
                // sentence (card.hype_scores); {times} and {n} stay for older rows that spell it out.
                int now = live && PartyEngine.IsHypeMan(g) ? PartyEngine.HypeArrivalScorings(s) : 1;
                string times = Bracket(now.ToString(), now != 1);
                args.Add(("times", times));
                args.Add(("n", now));
                args.Add(("hype", Loc.Get("card.hype_scores", ("times", times), ("n", now))));
            }
            return args.ToArray();
        }

        /// <summary>Viewers a send-back can reach right now: everyone else in chat who can be removed.</summary>
        static int OthersToSendBack(PlayerState s, GuestInstance actor)
        {
            int count = 0;
            for (int i = 0; i < s.House.Count; i++)
            {
                if (s.House[i] == actor.Id) continue;
                if (!PartyEngine.IsUnremovable(s.Find(s.House[i]))) count++;
            }
            return count;
        }

        /// <summary>A changing number in brackets: "(3)", in the UI Skin's changed colour when it isn't the normal value.</summary>
        static string Bracket(string value, bool changed)
        {
            string text = "(" + value + ")";
            var look = ViewerPopUpLook.OrDefault;
            return changed && look.colourChanged ? Colored(text, look.changedColour) : text;
        }

        /// <summary>The localized labels of an action's choices (Pepe's moods, Stonks' investments...), or null.</summary>
        public static string[] Options(GuestType type)
        {
            var info = GuestCatalog.Get(type);
            var options = info.Options;
            if (options == null) return null;
            var result = new string[options.Length];
            for (int i = 0; i < options.Length; i++) result[i] = Loc.RawOr($"ability.{info.Ability}.opt{i}", options[i]);
            return result;
        }

        public static string OptionLabel(GuestType type, int option)
        {
            var options = Options(type);
            return options != null && option >= 0 && option < options.Length ? options[option] : string.Empty;
        }

        public static Sprite Portrait(GuestType type) => GameDatabase.Instance.GetGuestArt(type)?.portrait;

        /// <summary>The viewer's accent colour: the Game Database tint, else their first community's colour.</summary>
        public static Color Tint(GuestType type)
        {
            var art = GameDatabase.Instance.GetGuestArt(type);
            if (art != null && art.tint.a > 0.01f) return art.tint;
            var mask = GuestCatalog.CommunitiesOf(type);
            foreach (var community in Communities.All)
                if (Communities.Has(mask, community)) return CommunityVisuals.Color(community);
            return UIPalette.Blue;
        }

        // The old character families (no longer used in the game; kept in case they come back).
        public static Color FamilyColor(GuestCategory category)
        {
            switch (category)
            {
                case GuestCategory.Community: return UIPalette.Blue;
                case GuestCategory.Animal: return UIPalette.Orange;
                case GuestCategory.Wojak: return UIPalette.Teal;
                case GuestCategory.RageComic: return UIPalette.Pink;
                case GuestCategory.Reaction: return UIPalette.Purple;
                case GuestCategory.Brainrot: return UIPalette.Green;
                case GuestCategory.Tbd: return UIPalette.Blue;
                default: return UIPalette.Gold;
            }
        }

        public static string FamilyName(GuestCategory category) => Loc.Get($"family.{category}");

        /// <summary>The character group's icon from the Game Database (Viewer Groups section), or null while none is assigned.</summary>
        public static Sprite FamilyIcon(GuestCategory category) => GameDatabase.Instance.GetGroupIcon(category);

        public static string ActionTypeName(ActionCategory category) => category == ActionCategory.None ? string.Empty : Loc.Get($"actiontype.{category}");

        public static string Initials(GuestType type)
        {
            var name = GuestCatalog.Get(type).Name.Replace(".", string.Empty);
            var parts = name.Split(new[] { ' ', '-' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2) return (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpperInvariant();
            if (name.Length >= 2) return name.Substring(0, 1).ToUpperInvariant() + name.Substring(1, 1).ToLowerInvariant();
            return name.ToUpperInvariant();
        }

        public static string Colored(string text, Color color) => $"<color={UIPalette.Tag(color)}>{text}</color>";

        public static string NameTag(GuestType type) => Colored(DisplayName(type), Tint(type));

        static string Signed(int value) => (value >= 0 ? "+" : "") + value;

        // Resources are always icons, never words (the icons name themselves on hover).
        public static string CashText(int value) => Colored(Loc.Get("fmt.cash", "value", Signed(value), "n", value), UIPalette.Gold);

        public static string InfluenceText(int value) => Colored(Loc.Get("fmt.influence", "value", Signed(value), "n", value), UIPalette.Green);

        public static string RiskText(int value) => Colored(Loc.Get("fmt.risk", "value", Signed(value), "n", value), UIPalette.Red);

        /// <summary>A Cash amount (wallets, prices): the icon, then the number.</summary>
        public static string CashBankedText(int value) => Colored(Loc.Get("fmt.cash_banked", "value", value, "n", value), UIPalette.Gold);

        /// <summary>
        /// The key section of the shop tooltip: what the viewer changes when scored, as the three resource icons with their
        /// printed values (Cash, Influence, Deplatform Risk). Conditional bonuses are in the description.
        /// </summary>
        /// <param name="bonus">Permanent Cash and Influence the copy comes with (the next Power User in the shop: +1 / +1 per copy bought before).</param>
        public static string ScoringIcons(GuestInfo info, int bonus = 0) => ScoringIcons(info, bonus, bonus);

        /// <summary>The scoring icons with separate permanent Cash and Influence bonuses (an owned card's own upgrades).</summary>
        /// <param name="riskFree">An owned card that lost its Risk to an Easy Interview (2026-12-30): its Risk shows 0.</param>
        public static string ScoringIcons(GuestInfo info, int bonusCash, int bonusInfluence, bool riskFree = false)
        {
            string Item(ResourceIcon icon, string value, bool zero, Color color) =>
                GameIcons.Tag(icon) + " " + Colored(value, zero ? UIPalette.TextDim : color);

            string risk = riskFree ? (info.CancelsTrouble ? "-1" : "0")
                : info.Trouble ? "+1" : info.CancelsTrouble ? "-1" : info.Type == GuestType.HateWatcher ? "0/+1" : "0";
            // Group-scoring cards: +X on their resource (the hover pop-up has X's table, GroupSteps). Since 2026-12-30 that's
            // Influence for Dancing Jen and Cash for the Crypto Bro.
            bool groupCash = IsGroupCard(info.Type) && !GameRules.GroupScoresInfluence(info.Type);
            bool groupInfluence = IsGroupCard(info.Type) && GameRules.GroupScoresInfluence(info.Type);
            string cash = groupCash ? GroupX : Signed(info.Cash + bonusCash);
            string influence = groupInfluence ? GroupX : Signed(info.Influence + bonusInfluence);
            return Item(ResourceIcon.Cash, cash, info.Cash + bonusCash == 0 && !groupCash, UIPalette.Gold) + "     " +
                   Item(ResourceIcon.Influence, influence, info.Influence + bonusInfluence == 0 && !groupInfluence, UIPalette.Green) + "     " +
                   Item(ResourceIcon.Risk, risk, risk == "0", info.CancelsTrouble ? UIPalette.Teal : UIPalette.Red);
        }

        /// <summary>
        /// The Cash a viewer scores, as a plain number for a card ("+2", "0"). The Crypto Bro shows +X (2026-11-28: its steps by
        /// how many are in chat are in the hover pop-up, not on the card).
        /// </summary>
        public static string CashValue(GuestInfo info, int bonus = 0) =>
            IsGroupCard(info.Type) && !GameRules.GroupScoresInfluence(info.Type) ? GroupX : PlainSigned(info.Cash + bonus);

        /// <summary>The Influence a viewer scores, as a plain number for a card. Dancing Jen shows +X (its steps are in the hover pop-up).</summary>
        public static string InfluenceValue(GuestInfo info, int bonus = 0) =>
            IsGroupCard(info.Type) && GameRules.GroupScoresInfluence(info.Type) ? GroupX : PlainSigned(info.Influence + bonus);

        static string PlainSigned(int value) => (value > 0 ? "+" : string.Empty) + value;

        // ------------------------------------------------------------------ group-scoring cards (Dancing Jen, Crypto Bro)

        /// <summary>The cards whose copies in chat score one total together, by how many there are (Dancing Jen, Crypto Bro).</summary>
        public static bool IsGroupCard(GuestType type) => GameRules.IsGroupCard(type);

        /// <summary>What a group card shows for its varying score: "+X" (2026-11-28; the steps used to be printed on the card).</summary>
        static string GroupX => Loc.Get("card.x_value");

        /// <summary>
        /// The hover pop-up's table of X for a group card: what the whole group scores with 1 to 5 of them in chat
        /// ("1: +1 · 2: +4 · 3: +9..."), the step matching <paramref name="inChat"/> highlighted. Null for other cards.
        /// </summary>
        public static string GroupSteps(GuestType type, int inChat = 0)
        {
            if (!IsGroupCard(type)) return null;
            bool influence = GameRules.GroupScoresInfluence(type);
            var color = influence ? UIPalette.Green : UIPalette.Gold;
            var steps = new StringBuilder();
            for (int n = 1; n <= GameRules.GroupCardMaxCopies; n++)
            {
                string step = Loc.Get("card.group_step", "count", n, "value", PlainSigned(GameRules.GroupTotal(type, n)));
                if (steps.Length > 0) steps.Append(TipText.Faint("  ·  "));
                steps.Append(n == Mathf.Min(inChat, GameRules.GroupCardMaxCopies) ? Colored("<b>" + step + "</b>", color) : step);
            }
            string title = Loc.Get("card.group_steps", "icon", GameIcons.Tag(influence ? ResourceIcon.Influence : ResourceIcon.Cash));
            return title + "\n" + steps;
        }

        /// <summary>The always-true summary of what a viewer scores, ignoring live conditions.</summary>
        public static string BaseStats(GuestInfo info)
        {
            var sb = new StringBuilder();
            switch (info.Type)
            {
                case GuestType.NpcWojak:
                    sb.Append(Colored(Loc.Get("card.copies_previous"), UIPalette.Gold));
                    break;
                case GuestType.PopCat:
                case GuestType.DistraughtCat:
                    sb.Append(Colored(Loc.Get("card.grows"), UIPalette.Gold));
                    break;
                case GuestType.PromoCodeUser:
                    // +1 Cash, and +3 Influence only if chat is full (2026-11-10).
                    if (info.Cash != 0) sb.Append(CashText(info.Cash)).Append("  ");
                    sb.Append(Colored(Loc.Get("card.if_full", "value", InfluenceText(GameRules.PromoCodeFullInfluence)), UIPalette.Green));
                    break;
                case GuestType.ExecutivePr:
                    sb.Append(Colored(Loc.Get("card.per_risky", "value", CashText(GameRules.PerRiskyViewerBonus)), UIPalette.Gold));
                    break;
                // 2026-12-08: the Gen Z with Job grows its Cash; the Binge Bunny took its old Influence growth.
                case GuestType.GenZWithJob:
                    sb.Append(Colored(Loc.Get("card.grows_cash"), UIPalette.Gold));
                    break;
                case GuestType.BingeBunny:
                    if (info.Cash != 0) sb.Append(CashText(info.Cash)).Append("  ");
                    sb.Append(Colored(Loc.Get("card.grows_influence"), UIPalette.Green));
                    break;
                // Group-scoring cards: +X (one total for all the copies in chat; X's steps are in the hover pop-up). Dancing
                // Jen's X is Influence and the Crypto Bro's Cash since 2026-12-30.
                case GuestType.DancingJen:
                case GuestType.CryptoEnthusiast:
                    sb.Append(GameRules.GroupScoresInfluence(info.Type)
                        ? Colored(Loc.Get("fmt.influence", "value", GroupX, "n", 2), UIPalette.Green)
                        : Colored(Loc.Get("fmt.cash", "value", GroupX, "n", 2), UIPalette.Gold));
                    break;
                default:
                    if (info.Cash != 0) sb.Append(CashText(info.Cash));
                    break;
            }

            if (info.Influence != 0)
            {
                if (sb.Length > 0) sb.Append("  ");
                sb.Append(InfluenceText(info.Influence));
            }

            if (sb.Length == 0) sb.Append(Colored(Loc.Get(info.HasAbility ? "card.action_viewer" : "card.no_base"), UIPalette.TextDim));
            return sb.ToString();
        }

        /// <summary>
        /// What this exact viewer would score right now in this stream, under it in chat: the resources it scores, each with
        /// its icon. A viewer scoring nothing shows "+0" on the resource it normally earns (2026-12-30 fix: it always showed
        /// "+0 Cash", so a Crypto Bro alone, or the second of two, whose group's point goes to the first copy, read as a Cash
        /// card while it scored Influence).
        /// </summary>
        public static string LiveStats(PlayerState state, GuestInstance g)
        {
            PartyEngine.ScoreGuest(state, g, out int cash, out int influence);
            if (cash == 0 && influence == 0) return EarnsInfluence(g) ? InfluenceText(0) : CashText(0);
            var sb = new StringBuilder();
            if (cash != 0) sb.Append(CashText(cash));
            if (influence != 0)
            {
                if (sb.Length > 0) sb.Append("  ");
                sb.Append(InfluenceText(influence));
            }
            return sb.ToString();
        }

        /// <summary>
        /// Whether Influence is what this viewer normally earns (for showing its "+0"): a group card's resource (Dancing Jen),
        /// otherwise Influence printed with no Cash (Loyal Fan, Billionaire Benefactor...).
        /// </summary>
        static bool EarnsInfluence(GuestInstance g)
        {
            var kind = g.Kind;
            if (IsGroupCard(kind)) return GameRules.GroupScoresInfluence(kind);
            return PartyEngine.PrintedCash(g) == 0 && PartyEngine.PrintedInfluence(g) != 0;
        }

        /// <summary>The card's key facts as coloured tags (Trophy, Risk, cancels, brings, size, action), dot-separated.</summary>
        public static string Tags(GuestInfo info) => Tags(info, true, TipText.Faint("  ·  "));

        /// <param name="scoringFacts">
        /// False in the hover pop-up (2026-12-21): Risk and what it cancels are in its row of scoring icons, and what it brings
        /// is in its effect line, so only the Trophy (and a two-seat size) stay as tags.
        /// </param>
        static string Tags(GuestInfo info, bool withAction, string separator, bool scoringFacts = true)
        {
            var sb = new StringBuilder();
            void Tag(string text, Color color)
            {
                if (sb.Length > 0) sb.Append(separator);
                sb.Append(Colored(text, color));
            }
            if (info.IsDiamond) Tag(Loc.Get("card.tag.diamond"), UIPalette.Gold);
            if (scoringFacts && info.Trouble) Tag(Loc.Get("card.tag.risk"), UIPalette.Red);
            else if (scoringFacts && info.Type == GuestType.HateWatcher) Tag(Loc.Get("card.tag.risk_sometimes"), UIPalette.Red);
            if (scoringFacts && info.CancelsTrouble) Tag(Loc.Get("card.tag.cancels"), UIPalette.Teal);
            if (scoringFacts && info.Brings > 0) Tag(Loc.Get("card.tag.brings", "count", info.Brings), UIPalette.Orange);
            if (info.Size > 1) Tag(Loc.Get("card.tag.size", "count", info.Size), UIPalette.Orange);
            if (withAction && info.HasAbility) Tag(Loc.Get("card.tag.action", "action", ActionName(info.Type)), UIPalette.Purple);
            return sb.ToString();
        }

        /// <summary>
        /// The localised word an action description starts with ("Action:", "技能：", "Действие:"...), taken from the
        /// card.tag.action template ("Action: {action}").
        /// </summary>
        static string ActionWord()
        {
            string template = Loc.Raw("card.tag.action");
            int at = template.IndexOf("{action}", System.StringComparison.Ordinal);
            return at > 0 ? template.Substring(0, at).Trim() : "Action:";
        }

        /// <summary>
        /// What the viewer does, at the top of its pop-up. One explanation per viewer (2026-12-22), and since the same day each
        /// name is a title with its explanation underneath (no colon):
        /// <list type="bullet">
        /// <item>An action (its own, or its community's: a Boomer's Early Retirement, Copy Pasta's Copy Paste): the action icon
        /// and its name in the action colour, then what it does. A card with a community's action that also has its own,
        /// different power (Executive PR's No Bad Press, the Billionaires' You Shall Not Watch!) shows that power as an effect
        /// under it.</item>
        /// <item>An effect (a power that works on its own): its name in the effect colour, no icon, then what it does.</item>
        /// <item>A card with an unnamed power (Promo Code User, Hate-Watcher) or flavour text: just the text.</item>
        /// </list>
        /// Colours and the icon: UI Skin > Viewer pop-ups.
        /// </summary>
        static void AddBehaviour(TipText tip, GuestType type, GuestInstance instance, PlayerState state)
        {
            bool first = true;
            foreach (var (title, body, _) in Behaviour(type, instance, state))
            {
                if (!first) tip.Section();
                first = false;
                tip.Line(title);
                tip.Line(body);
            }
        }

        /// <summary>The viewer's powers as (title, explanation, is it an action), in the order they're shown.</summary>
        static System.Collections.Generic.List<(string title, string body, bool action)> Behaviour(GuestType type, GuestInstance instance, PlayerState state)
        {
            var info = GuestCatalog.Get(type);
            var result = new System.Collections.Generic.List<(string, string, bool)>(2);
            string body = Description(type, instance, state);
            if (info.HasAbility)
            {
                string action = ActionName(type);
                string communityAction = CommunityActionText(info, instance, state);
                if (communityAction == null)
                {
                    result.Add((ActionTitle(action), body, true));
                    return result;
                }
                result.Add((ActionTitle(action), communityAction, true));
                // The card's own power, unless its description only restates the action (it names it).
                if (!string.IsNullOrEmpty(body) && (string.IsNullOrEmpty(action) || body.IndexOf(action, System.StringComparison.OrdinalIgnoreCase) < 0))
                    result.Add((EffectTitle(EffectName(type)), body, false));
                return result;
            }
            if (!string.IsNullOrEmpty(body)) result.Add((EffectTitle(EffectName(type)), body, false));
            return result;
        }

        /// <summary>An action's name as a title: the action icon, then the name in bold in the action colour.</summary>
        static string ActionTitle(string action)
        {
            if (string.IsNullOrEmpty(action)) return null;
            var look = ViewerPopUpLook.OrDefault;
            string name = Colored("<b>" + action + "</b>", look.actionColour);
            return look.actionIcon ? GameIcons.ActiveTag + " " + name : name;
        }

        /// <summary>An effect's name as a title: bold in the effect colour, no icon (null without a name).</summary>
        static string EffectTitle(string effect) =>
            string.IsNullOrEmpty(effect) ? null : Colored("<b>" + effect + "</b>", ViewerPopUpLook.OrDefault.effectColour);

        /// <summary>
        /// The description without a leading name: the action word ("Action:", "技能："...) or the effect's name followed by a
        /// colon. The strings CSV has had no names in descriptions since 2026-12-22, but Unity's string tables keep the old text
        /// until the next Build Everything, and the English catalogue fallbacks still start with one.
        /// </summary>
        static string WithoutLead(string text, string effect)
        {
            if (string.IsNullOrEmpty(text)) return text;
            string lead = LeadOf(text);
            if (lead == null) return text.Trim();
            bool strip = IsActionWord(lead) || (!string.IsNullOrEmpty(effect) && string.Equals(lead, effect.Trim(), System.StringComparison.OrdinalIgnoreCase));
            if (!strip) return text.Trim();
            int colon = text.IndexOf(lead, System.StringComparison.Ordinal) + lead.Length;
            while (colon < text.Length && (text[colon] == ':' || text[colon] == '：' || char.IsWhiteSpace(text[colon]))) colon++;
            string body = text.Substring(colon).Trim();
            return body.Length > 0 && char.IsLower(body[0]) ? char.ToUpperInvariant(body[0]) + body.Substring(1) : body;
        }

        /// <summary>
        /// The "Name" of a text that starts "Name: ..." (a colon outside {placeholders}, before the first full stop), or null.
        /// </summary>
        static string LeadOf(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            int depth = 0;
            for (int i = 0; i < text.Length && i <= 48; i++)
            {
                char c = text[i];
                if (c == '{') depth++;
                else if (c == '}') depth--;
                else if (depth > 0) continue;
                else if (c == '.' || c == '。' || c == '।') return null;
                else if (c == ':' || c == '：')
                {
                    string lead = text.Substring(0, i).Trim();
                    if (lead.Length == 0 || lead[0] == '+' || lead[0] == '-' || lead[0] == '{' || char.IsDigit(lead[0])) return null;
                    return lead;
                }
            }
            return null;
        }

        /// <summary>Whether a lead is the action word ("Action", "技能", "Действие"... in this language or English).</summary>
        static bool IsActionWord(string lead)
        {
            string Clean(string word) => word.Trim().TrimEnd(':', '：').Trim();
            string word = Clean(lead);
            return word == Clean(ActionWord()) || word == "Action";
        }

        /// <summary>What a viewer in chat scores right now, as the shop's row of resource icons (Cash, Influence, Risk).</summary>
        public static string LiveIcons(PlayerState state, GuestInstance g)
        {
            PartyEngine.ScoreGuest(state, g, out int cash, out int influence);
            int risk = PartyEngine.GuestTrouble(state, g);
            bool shield = risk <= 0 && g.Info.CancelsTrouble;
            string Item(ResourceIcon icon, string value, bool zero, Color color) =>
                GameIcons.Tag(icon) + " " + Colored(value, zero ? UIPalette.TextDim : color);
            return Item(ResourceIcon.Cash, Signed(cash), cash == 0, UIPalette.Gold) + "     " +
                   Item(ResourceIcon.Influence, Signed(influence), influence == 0, UIPalette.Green) + "     " +
                   Item(ResourceIcon.Risk, risk > 0 ? "+" + risk : shield ? "-1" : "0", risk <= 0 && !shield, shield ? UIPalette.Teal : UIPalette.Red);
        }

        /// <summary>
        /// A viewer's hover pop-up (simplified 2026-12-20): name (and price where it's for sale), what it does (action icon and
        /// name, or the description), its key facts and communities; in the shop its scoring icons and how many remain; in
        /// chat what it scores now as the same icons, and this stream's modifiers.
        /// </summary>
        /// <param name="shopState">In the shop: the player whose shop it is, for the copies-remaining number.</param>
        /// <param name="catalogue">Outside a season (the character set screen, the Custom Set pop-up): adds how it scores.</param>
        /// <param name="shopMember">Teams: which player of the team is shopping.</param>
        /// <param name="catalogueDiscount">A catalogue card the player put on discount in their custom set (2026-12-30): its price
        /// is the sale price.</param>
        public static string Tooltip(GuestType type, GuestInstance instance = null, PlayerState state = null, PlayerState shopState = null,
            int shopMember = 0, bool catalogue = false, bool catalogueDiscount = false)
        {
            var info = GuestCatalog.Get(type);
            // The price only where the card is for sale (shop, catalogue), not on a viewer you already have. A card on discount
            // (a Random Mix sale, a custom set's pick) just shows what it costs: the card's own Discount Badge says it's on
            // discount, and the pop-up doesn't explain the rate (2026-12-30, user request).
            string price = !info.Purchasable || instance != null ? null
                : shopState != null ? GameIcons.Amount(ResourceIcon.Cash, PartyEngine.ShopPrice(shopState, type))
                : GameIcons.Amount(ResourceIcon.Cash, catalogueDiscount ? ShopDiscounts.SalePrice(info.Cost) : info.Cost);
            var tip = TipText.Titled(DisplayName(type), price);
            AddBehaviour(tip, type, instance, state);

            // At a glance: Trophy and its communities (Risk, what it cancels and what it brings are in the scoring icons and
            // the effect line since 2026-12-21).
            tip.Section().Line(TipText.Small(TipText.Join(Tags(info, false, TipText.Faint("  ·  "), scoringFacts: false), CommunityVisuals.Inline(type))));

            // Group cards (2026-11-28): what X is by how many are in chat (the card itself only says +X); in chat, the step now.
            if (IsGroupCard(type))
            {
                int inChat = instance != null && state != null && state.House.Contains(instance.Id) ? PartyEngine.CopiesInChat(state, type) : 0;
                tip.Section().Line(TipText.Small(GroupSteps(type, inChat)));
            }

            // Outside a season (2026-11-29): just how it scores, as in the shop.
            if (catalogue && shopState == null && info.Purchasable)
                tip.Section().Line(ScoringIcons(info, 0));

            // In the shop: how it scores (the three resource icons in a row, no caption since 2026-12-20) and how many remain.
            if (shopState != null && info.Purchasable)
            {
                // A growing card (the Power User) scores what the next copy comes with.
                int bonus = PartyEngine.NextCopyBonus(shopState, type);
                tip.Section().Line(ScoringIcons(info, bonus));
                if (info.GrowthPerPurchase > 0)
                    tip.Line(TipText.Small(Colored(Loc.Get("shop.tip_growth", "count", PartyEngine.BoughtInMatch(shopState, type), "step", info.GrowthPerPurchase), UIPalette.Green)));
                // One per shop, then a wait (2026-12-30: the Power User skips the next shop after a purchase).
                if (info.OnePerShop) tip.Line(TipText.Small(Loc.Get("shop.tip_one_per_shop", "count", info.ShopsBlockedAfterPurchase)));
                int left = PartyEngine.ShopLeft(shopState, type, shopMember);
                tip.Detail(left == int.MaxValue ? Loc.Get("shop.left_unlimited") : Loc.Get("shop.tip_remaining", "count", left));
            }

            if (instance != null)
            {
                tip.Section();
                // A disguise for this stream: a Copy Pasta card's copy (2026-12-06), or the old Rickroll.
                if (instance.IsDisguised)
                {
                    bool copy = GuestCatalog.InCommunity(instance.Identity, Community.CopyPasta);
                    tip.Line(Colored(Loc.Get(copy ? "card.copied_now" : "card.rickrolled", "viewer", DisplayName(instance.Identity)),
                        copy ? CommunityVisuals.Color(Community.CopyPasta) : UIPalette.Pink));
                }
                // A Copy Pasta card that copied this viewer for good: what it was bought as.
                if (instance.IsMimic)
                    tip.Line(Colored(Loc.Get("card.copied_for_good", "viewer", DisplayName(instance.Type)), CommunityVisuals.Color(Community.CopyPasta)));
                // Permanent bonuses (Checkout Code, Gen Z with Job, the Power User...): only here since 2026-11-27, as one line
                // (the viewer in chat shows just its total score).
                if (instance.BonusCash != 0 || instance.BonusInfluence != 0)
                {
                    string values = TipText.Join(instance.BonusCash != 0 ? CashText(instance.BonusCash) : null,
                        instance.BonusInfluence != 0 ? InfluenceText(instance.BonusInfluence) : null);
                    tip.Line(Colored(Loc.Get("card.permanent", "value", values), UIPalette.Pink));
                }
                // Soviet Softball's Easy Interview (2026-12-30): this card's Risk is gone for the rest of the game.
                if (instance.RiskFree)
                    tip.Line(Colored(Loc.Get("card.risk_removed"), StreamerVisuals.Color(StreamerType.SovietSoftball)));
                else if (instance.Identity == GuestType.HateWatcher)
                    tip.Line(Colored(Loc.Get(instance.Wolf ? "card.hate_watching" : "card.next_hate_watch"), UIPalette.Red));
                if (instance.StrikeCount > 0) tip.Line(Colored(Loc.Get("card.strikes", "count", instance.StrikeCount), UIPalette.Orange));
                if (instance.TrolledCount > 0) tip.Detail(Loc.Get("card.trolled", "count", instance.TrolledCount));
                if (instance.Temporary) tip.Detail(Loc.Get("card.temporary"));

                // In chat (2026-12-20): what it scores now, as the shop's icon row without a caption.
                if (state != null && state.House.Contains(instance.Id))
                {
                    tip.Line(LiveIcons(state, instance));
                    tip.Line(StatusLine(state, instance));
                }
                if (state != null && state.BannedThisParty == instance.Id) tip.Warn(Loc.Get("card.banned_tonight"));
            }
            return tip;
        }

        /// <summary>Tonight's modifiers on a viewer in chat, as one line.</summary>
        public static string StatusLine(PlayerState state, GuestInstance g)
        {
            var sb = new StringBuilder();
            void Add(string text, Color color)
            {
                if (sb.Length > 0) sb.Append("  ");
                sb.Append(Colored(text, color));
            }

            if (g.Infected) Add(Loc.Get("status.infected"), UIPalette.Green);
            if (g.Immune) Add(Loc.Get("status.immune"), UIPalette.Teal);
            if (g.Zeroed) Add(Loc.Get("status.zeroed"), UIPalette.Red);
            if (g.CashMuted) Add(Loc.Get("status.no_cash"), UIPalette.Red);
            if (g.DoubleMode == 1) Add(Loc.Get("status.double_cash"), UIPalette.Gold);
            if (g.DoubleMode == 2) Add(Loc.Get("status.double_influence"), UIPalette.Green);
            if (g.ConvertMode == 1) Add(Loc.Get("status.cash_to_influence"), UIPalette.Green);
            if (g.ConvertMode == 2) Add(Loc.Get("status.influence_to_cash"), UIPalette.Gold);
            if (g.HasOverride) Add(Loc.Get("status.printed", "value", g.PrintedOverride), UIPalette.Pink);
            if (g.HasCopy) Add(Loc.Get("status.copied", "cash", g.CopyCash, "influence", g.CopyInfluence), UIPalette.Teal);
            if (g.TroubleCleared) Add(Loc.Get("status.risk_cleared"), UIPalette.Teal);
            if (g.Mood != PepeMood.None) Add(MoodName(g.Mood), UIPalette.Purple);
            if (g.ShieldUsed) Add(Loc.Get("status.bad_luck_used"), UIPalette.TextDim);
            if (PartyEngine.IsProtected(state, g)) Add(Loc.Get("status.protected"), UIPalette.Pink);
            var partner = PartyEngine.AttachedPartner(state, g);
            if (partner != null) Add(Loc.Get("status.attached_to", "viewer", DisplayName(partner.Kind)), UIPalette.Pink);
            else if (g.AttachedTo == GuestInstance.AttachPending) Add(Loc.Get("status.attach_pending"), UIPalette.Pink);
            return sb.ToString();
        }

        public static string MoodName(PepeMood mood) => Loc.Get($"status.mood.{mood}");
    }
}

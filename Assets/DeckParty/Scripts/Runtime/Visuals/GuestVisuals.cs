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

        public static string Description(GuestType type) => Loc.RawOr($"char.{type}.desc", GuestCatalog.Get(type).Description);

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
        /// Only the basic effect since 2026-12-22 (user request): Copy Paste lasts this stream, a retiring Boomer takes its
        /// seat. What more members change (a copy for good, the seat kept) is in the community's own pop-up.
        /// </summary>
        public static string CommunityActionText(GuestInfo info)
        {
            if (info == null || !info.HasCommunityAbility) return null;
            if (info.Ability == AbilityKind.CopyPaste) return Loc.Get("ability.CopyPaste.desc");
            if (info.Ability == AbilityKind.EarlyRetirement) return Loc.Get("ability.EarlyRetirement.desc");
            return null;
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
        public static string ScoringIcons(GuestInfo info, int bonusCash, int bonusInfluence)
        {
            string Item(ResourceIcon icon, string value, bool zero, Color color) =>
                GameIcons.Tag(icon) + " " + Colored(value, zero ? UIPalette.TextDim : color);

            string risk = info.Trouble ? "+1" : info.CancelsTrouble ? "-1" : info.Type == GuestType.HateWatcher ? "0/+1" : "0";
            // Group-scoring cards: +X (the hover pop-up has X's table, GroupSteps).
            bool jen = info.Type == GuestType.DancingJen, crypto = info.Type == GuestType.CryptoEnthusiast;
            string cash = jen ? GroupX : Signed(info.Cash + bonusCash);
            string influence = crypto ? GroupX : Signed(info.Influence + bonusInfluence);
            return Item(ResourceIcon.Cash, cash, info.Cash + bonusCash == 0 && !jen, UIPalette.Gold) + "     " +
                   Item(ResourceIcon.Influence, influence, info.Influence + bonusInfluence == 0 && !crypto, UIPalette.Green) + "     " +
                   Item(ResourceIcon.Risk, risk, risk == "0", info.CancelsTrouble ? UIPalette.Teal : UIPalette.Red);
        }

        /// <summary>
        /// The Cash a viewer scores, as a plain number for a card ("+2", "0"). Dancing Jen shows +X (2026-11-28: its steps by
        /// how many are in chat are in the hover pop-up, not on the card).
        /// </summary>
        public static string CashValue(GuestInfo info, int bonus = 0) =>
            info.Type == GuestType.DancingJen ? GroupX : PlainSigned(info.Cash + bonus);

        /// <summary>The Influence a viewer scores, as a plain number for a card. Crypto Bro shows +X (its steps are in the hover pop-up).</summary>
        public static string InfluenceValue(GuestInfo info, int bonus = 0) =>
            info.Type == GuestType.CryptoEnthusiast ? GroupX : PlainSigned(info.Influence + bonus);

        static string PlainSigned(int value) => (value > 0 ? "+" : string.Empty) + value;

        // ------------------------------------------------------------------ group-scoring cards (Dancing Jen, Crypto Bro)

        /// <summary>The cards whose copies in chat score one total together, by how many there are (Dancing Jen, Crypto Bro).</summary>
        public static bool IsGroupCard(GuestType type) => type == GuestType.DancingJen || type == GuestType.CryptoEnthusiast;

        /// <summary>What a group card shows for its varying score: "+X" (2026-11-28; the steps used to be printed on the card).</summary>
        static string GroupX => Loc.Get("card.x_value");

        /// <summary>
        /// The hover pop-up's table of X for a group card: what the whole group scores with 1 to 5 of them in chat
        /// ("1: +1 · 2: +4 · 3: +9..."), the step matching <paramref name="inChat"/> highlighted. Null for other cards.
        /// </summary>
        public static string GroupSteps(GuestType type, int inChat = 0)
        {
            if (!IsGroupCard(type)) return null;
            bool jen = type == GuestType.DancingJen;
            var color = jen ? UIPalette.Gold : UIPalette.Green;
            var steps = new StringBuilder();
            for (int n = 1; n <= GameRules.GroupCardMaxCopies; n++)
            {
                int total = jen ? GameRules.DancingJenCash(n) : GameRules.CryptoEnthusiastInfluence(n);
                string step = Loc.Get("card.group_step", "count", n, "value", PlainSigned(total));
                if (steps.Length > 0) steps.Append(TipText.Faint("  ·  "));
                steps.Append(n == Mathf.Min(inChat, GameRules.GroupCardMaxCopies) ? Colored("<b>" + step + "</b>", color) : step);
            }
            string title = Loc.Get("card.group_steps", "icon", GameIcons.Tag(jen ? ResourceIcon.Cash : ResourceIcon.Influence));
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
                // Group-scoring cards: +X (one total for all the copies in chat; X's steps are in the hover pop-up).
                case GuestType.DancingJen:
                    sb.Append(Colored(Loc.Get("fmt.cash", "value", GroupX, "n", 2), UIPalette.Gold));
                    break;
                case GuestType.CryptoEnthusiast:
                    sb.Append(Colored(Loc.Get("fmt.influence", "value", GroupX, "n", 2), UIPalette.Green));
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

        /// <summary>What this exact viewer would score right now in this stream.</summary>
        public static string LiveStats(PlayerState state, GuestInstance g)
        {
            PartyEngine.ScoreGuest(state, g, out int cash, out int influence);
            var sb = new StringBuilder();
            if (cash != 0 || influence == 0) sb.Append(CashText(cash));
            if (influence != 0)
            {
                if (sb.Length > 0) sb.Append("  ");
                sb.Append(InfluenceText(influence));
            }
            return sb.ToString();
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
        /// What the viewer does, at the top of its pop-up. One explanation per viewer (2026-12-22, user request: the action's
        /// explanation was shown twice on some cards):
        /// <list type="bullet">
        /// <item>Its own action: only the action line (icon, name, what it does). Nothing from the description is shown above
        /// it; a description without the "Action:" word becomes the action's text.</item>
        /// <item>A community's action (a Boomer's Early Retirement, Copy Pasta's Copy Paste): the action line with the basic
        /// effect. How more members of the community change it is in the community's own pop-up, not on each viewer. A card
        /// that also has its own, different power (Executive PR's No Bad Press, the Billionaires' Cash per empty seat) shows
        /// it under the action line; a description that only restates the action (it names it) is left out.</item>
        /// <item>No action: just the description.</item>
        /// </list>
        /// </summary>
        static void AddBehaviour(TipText tip, GuestType type, GuestInfo info)
        {
            string description = Description(type);
            if (!info.HasAbility)
            {
                tip.Line(description);
                return;
            }

            string action = ActionName(type);
            string ActionLine(string text) => Loc.Get("card.action_line", ("icon", GameIcons.ActiveTag),
                ("action", Colored("<b>" + action + "</b>", UIPalette.Purple)), ("text", text ?? string.Empty)).TrimEnd(' ', ':', '：');

            string communityAction = CommunityActionText(info);
            if (communityAction != null)
            {
                tip.Line(ActionLine(communityAction));
                if (!string.IsNullOrEmpty(description) && !string.IsNullOrEmpty(action)
                    && description.IndexOf(action, System.StringComparison.OrdinalIgnoreCase) < 0)
                    tip.Line(description);
                return;
            }

            tip.Line(ActionLine(OwnActionText(description)));
        }

        /// <summary>
        /// What a card's own action does: its description after the action word (the current language's, else English, for
        /// a description that isn't translated yet), or the whole description when it has no action word.
        /// </summary>
        static string OwnActionText(string description)
        {
            if (string.IsNullOrEmpty(description)) return null;
            string word = ActionWord();
            int at = description.IndexOf(word, System.StringComparison.Ordinal);
            if (at < 0 && word != "Action:")
            {
                word = "Action:";
                at = description.IndexOf(word, System.StringComparison.Ordinal);
            }
            return at < 0 ? description.Trim() : description.Substring(at + word.Length).Trim();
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
        public static string Tooltip(GuestType type, GuestInstance instance = null, PlayerState state = null, PlayerState shopState = null,
            int shopMember = 0, bool catalogue = false)
        {
            var info = GuestCatalog.Get(type);
            // The price only where the card is for sale (shop, catalogue), not on a viewer you already have.
            var tip = TipText.Titled(DisplayName(type), info.Purchasable && instance == null ? GameIcons.Amount(ResourceIcon.Cash, info.Cost) : null);
            AddBehaviour(tip, type, info);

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
                if (info.OnePerShop) tip.Line(TipText.Small(Loc.Get("shop.tip_one_per_shop")));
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
                if (instance.Identity == GuestType.HateWatcher)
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

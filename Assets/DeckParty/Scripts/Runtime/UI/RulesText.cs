using System.Text;

namespace DeckParty.UI
{
    /// <summary>How-to-play copy shared by the main menu and the in-game menu (keys "rules.*").</summary>
    public static class RulesText
    {
        static readonly (string key, string color)[] s_Sections =
        {
            ("goal", "#FFC94A"),
            ("night", "#FFC94A"),
            ("risk", "#FF5A5A"),
            ("subcap", "#FF9A3D"),
            ("money", "#6BE38B"),
            ("communities", "#5FD3FF"),
            ("actions", "#A77BFF"),
            ("streamers", "#FF9AD5"),
            ("controls", "#3DDBD9"),
            ("multiplayer", "#FF4F8B"),
        };

        public static string Full
        {
            get
            {
                var sb = new StringBuilder();
                foreach (var (key, color) in s_Sections)
                {
                    if (sb.Length > 0) sb.Append("\n\n");
                    sb.Append("<size=125%><b><color=").Append(color).Append('>').Append(Loc.Get($"rules.{key}.title")).Append("</color></b></size>\n");
                    sb.Append(Loc.Get($"rules.{key}.body"));
                }
                return sb.ToString();
            }
        }

        // The quick rules (the in-game menu's column) were removed on 2026-11-21: the full rules are in How to Play.

        /// <summary>
        /// How to Play's Communities tab (2026-11-29): how communities score, then every community in the game with its icon,
        /// its rule (the same text as its hover pop-up, with the real numbers) and the viewers in it. Built from the live data,
        /// so it follows the Game Database's community edits and the language.
        /// </summary>
        public static string Communities
        {
            get
            {
                var sb = new StringBuilder();
                sb.Append(Loc.Get("howto.communities_intro"));
                foreach (var community in Core.Communities.All)
                {
                    string colour = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(CommunityVisuals.Color(community));
                    sb.Append("\n\n<size=125%><b>").Append(GameIcons.Tag(community)).Append(' ')
                        .Append("<color=").Append(colour).Append('>').Append(CommunityVisuals.Name(community)).Append("</color></b></size>\n");
                    sb.Append(CommunityVisuals.Description(community));
                    string members = MembersOf(community);
                    sb.Append("\n<size=90%><color=#B9AED6>")
                        .Append(members.Length > 0 ? Loc.Get("howto.community_members", "viewers", members) : Loc.Get("howto.community_no_members"))
                        .Append("</color></size>");
                }
                return sb.ToString();
            }
        }

        /// <summary>The roster viewers in a community, by name ("Loyal Fan, Whale, ...").</summary>
        static string MembersOf(Core.Community community)
        {
            var names = new System.Collections.Generic.List<string>();
            foreach (var info in Core.GuestCatalog.Roster)
                if (Core.GuestCatalog.InCommunity(info.Type, community)) names.Add(GuestVisuals.DisplayName(info.Type));
            names.Sort(string.CompareOrdinal);
            return string.Join(", ", names);
        }
    }
}

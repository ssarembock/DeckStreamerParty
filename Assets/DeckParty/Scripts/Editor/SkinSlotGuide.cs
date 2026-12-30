using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// What every UI Skin entry is: a readable name, the part of the game it belongs to and where it shows. The UI Skin
    /// inspector, the Skinned Image inspector and the Game Database's UI Icons list all read this table. When a builder
    /// starts using a slot somewhere new, add that place to the slot's description here.
    /// </summary>
    internal static class SkinSlotGuide
    {
        /// <summary>The part of the game an entry belongs to (the UI Skin inspector's sections, in this order).</summary>
        internal enum Area
        {
            Resources,
            MenuBar,
            Stream,
            Shop,
            Players,
            Cards,
            Menus,
            Controller,
            NotShown,
        }

        /// <summary>What kind of art an entry takes.</summary>
        internal enum Kind
        {
            /// <summary>A single picture (drawn as a Simple image).</summary>
            Icon,
            /// <summary>A panel, frame or button background that stretches (a 9-slice sprite).</summary>
            Frame,
            /// <summary>A plain shape: a circle, a ring or a soft glow.</summary>
            Shape,
        }

        internal sealed class Info
        {
            public readonly SkinSlot Slot;
            public readonly Area Area;
            public readonly string Name;
            public readonly Kind Kind;
            /// <summary>Where it shows in the game.</summary>
            public readonly string Where;
            /// <summary>The game sets this image's colour itself (by state or owner), so Override Colour has no lasting effect.</summary>
            public readonly bool GameColoured;

            public Info(SkinSlot slot, Area area, string name, Kind kind, string where, bool gameColoured = false)
            {
                Slot = slot;
                Area = area;
                Name = name;
                Kind = kind;
                Where = where;
                GameColoured = gameColoured;
            }
        }

        static readonly Dictionary<Area, (string title, string summary)> s_Areas = new Dictionary<Area, (string, string)>
        {
            { Area.Resources, ("Resources", "The resource icons: in the menu bar, on viewers and cards, and the small icons inside text.") },
            { Area.MenuBar, ("Menu bar", "The bar along the top of the stream and the shop: its icons and the rounded frames around them.") },
            { Area.Stream, ("Stream", "The Stream Chat window (risk pips in its title band, the two main buttons along its bottom with their backgrounds and pressed looks), the chat avatars and the waiting-viewer panel.") },
            { Area.Shop, ("Shop", "The shop's toolbar buttons.") },
            { Area.Players, ("Players", "Player rows in the lobby and in the Players panel (multiplayer).") },
            { Area.Cards, ("Viewer cards and placeholders", "The big viewer cards (Audience overview, viewer pickers, the Deplatformed screen) and the placeholder shown while a viewer has no art.") },
            { Area.Menus, ("Menus and dark pop-ups", "The dark menu look: main menu, character sets, multiplayer, lobby, settings, How to Play, streamer select, and in the game the pause menu and game over screen.") },
            { Area.Controller, ("Controller (gamepad)", "The gamepad selector frame and the button glyphs shown on the stream and shop buttons (and in Settings > Controller) while a controller is in use. Their size, corner and pulse are in the Controller section above.") },
            { Area.NotShown, ("Not shown at the moment", "Nothing visible uses these right now. Changing them has no effect in the current UI.") },
        };

        /// <summary>What every menu-bar frame entry says about its colour and art.</summary>
        const string FrameNote =
            "Override Colour sets its colour (without art it tints the built-in outline). Filled art works too: it's drawn behind what it frames. Art: a 9-slice sprite (the frames stretch to fit what they hold).";

        static readonly Info[] s_All =
        {
            // --- Resources ---
            new Info(SkinSlot.IconCash, Area.Resources, "Cash icon", Kind.Icon,
                "The Cash counter in the menu bar, prices in the shop, and the small Cash icon inside text (card descriptions, tooltips, recaps and scores)."),
            new Info(SkinSlot.IconInfluence, Area.Resources, "Influence icon", Kind.Icon,
                "The Influence counter in the menu bar, and the small Influence icon inside text (card descriptions, tooltips, recaps and scores)."),
            new Info(SkinSlot.IconTrouble, Area.Resources, "Deplatform Risk icon", Kind.Icon,
                "The lit risk pips in the title band at the top of the Stream Chat window, the risk badge on chat avatars and viewer cards, and the small Risk icon inside text. " +
                "The pips not lit yet use the \"Deplatform Risk pip: empty\" entry when it has art (else this icon, faded)."),
            new Info(SkinSlot.RiskPipEmpty, Area.Stream, "Deplatform Risk pip: empty", Kind.Icon,
                "The Deplatform Risk pips in the title band at the top of the Stream Chat window that aren't lit yet (since 2026-12-30): one per point of Risk you can still take before you're deplatformed. " +
                "Your art shows in its own colours (tick Override Colour to tint it) at the pips' size. Empty: the Deplatform Risk icon, faded (the old look). The lit pips are the Deplatform Risk icon."),
            new Info(SkinSlot.IconStar, Area.Resources, "Trophy icon", Kind.Icon,
                "The Trophies count in the middle of the menu bar (the icon and \"in chat / needed to win\"; in Endless, the Trophies banked), the Trophy badge on chat avatars, viewer cards, viewer rows and shop tiles, the Trophies in the Players panel, the Trophy prices of the Endless shop buttons, and the small Trophy icon inside text."),
            new Info(SkinSlot.IconCancel, Area.Resources, "Cancels Risk badge", Kind.Icon,
                "The shield badge on chat avatars and viewer cards whose viewer cancels 1 Deplatform Risk (for example the Normie)."),

            // --- Menu bar ---
            new Info(SkinSlot.IconNight, Area.MenuBar, "Stream counter icon", Kind.Icon,
                "Beside the stream count (for example 3 / 25) at the left end of the menu bar (where the platform logo was until 2026-12-09)."),
            new Info(SkinSlot.IconDoor, Area.Shop, "Sub Cap icon", Kind.Icon,
                "The Raise Sub Cap button in the shop toolbar, and (since 2026-12-09) beside each player's Sub Cap in multiplayer's Players panel " +
                "(UI Skin > Shop > Raise Sub Cap > Icon art wins there too when set). Without art the panel's icon takes the text colour. " +
                "(The menu bar no longer shows the Sub Cap: the chat's seats show it.)"),
            new Info(SkinSlot.IconAudience, Area.MenuBar, "Audience button icon", Kind.Icon,
                "The Audience button in the menu bar (it opens the Audience overview)."),
            new Info(SkinSlot.IconMenu, Area.MenuBar, "Menu button icon", Kind.Icon,
                "The Menu button at the right end of the menu bar (it opens the pause menu)."),
            new Info(SkinSlot.IconTimer, Area.MenuBar, "Countdown timer icon", Kind.Icon,
                "The hourglass beside the stream countdown (on the facecam, next to LIVE) and the shop countdown (just above Go Live / Ready). It only shows in matches that use timers."),
            new Info(SkinSlot.FrameNight, Area.MenuBar, "Stream counter frame", Kind.Frame,
                "The rounded frame around the stream counter (its icon and number) at the left end of the menu bar. Built-in: a thin black outline. " + FrameNote),
            new Info(SkinSlot.FrameCash, Area.MenuBar, "Cash frame", Kind.Frame,
                "The rounded frame around the Cash counter (its icon and number) in the middle of the menu bar. " + FrameNote),
            new Info(SkinSlot.FrameInfluence, Area.MenuBar, "Influence frame", Kind.Frame,
                "The rounded frame around the Influence counter (its icon and number) in the middle of the menu bar. " + FrameNote),
            new Info(SkinSlot.FrameStars, Area.MenuBar, "Trophies frame", Kind.Frame,
                "The rounded frame around the Trophies count (its icon and \"in chat / needed\") in the middle of the menu bar. " + FrameNote),
            new Info(SkinSlot.FrameAudience, Area.MenuBar, "Audience button frame", Kind.Frame,
                "The border of the Audience button in the menu bar, around its icon and the number of viewers still in the queue (the button stays white inside it). " + FrameNote),
            new Info(SkinSlot.FrameMenu, Area.MenuBar, "Menu button frame", Kind.Frame,
                "The border of the Menu button at the right end of the menu bar (the button stays white inside it). " + FrameNote),

            // --- Stream ---
            new Info(SkinSlot.IconStreamChat, Area.NotShown, "Stream Chat title (not used)", Kind.Icon,
                "Nothing shows it at the moment: the Stream Chat window's title band now holds the Deplatform Risk pips (the Deplatform Risk icon entry)."),
            new Info(SkinSlot.IconCommunityBeats, Area.Stream, "Community Beats title", Kind.Icon,
                "The 60 px icon at the top of the Community Beats panel beside the chat, on the left of the word \"Communities\" (CSV beats.communities_title; since 2026-11-26). Also the 40 px icon left of \"Communities\" in the Audience (A), above its community list (since 2026-11-29). Square art works best."),
            new Info(SkinSlot.IconAddViewer, Area.Stream, "Add Viewer button icon", Kind.Icon,
                "The icon on the Add Viewer button at the bottom of the Stream Chat window. The button's background is the \"Add Viewer button\" entry (and its pressed look the \"Add Viewer button: pressed\" entry); the icon never changes when it's pressed."),
            new Info(SkinSlot.IconEndStream, Area.Stream, "End the Stream button icon", Kind.Icon,
                "The icon on the End the Stream button at the bottom of the Stream Chat window. The button's background is the \"End the Stream button\" entry (and its pressed look the \"End the Stream button: pressed\" entry); the icon never changes when it's pressed."),
            new Info(SkinSlot.AddViewerButton, Area.Stream, "Add Viewer button", Kind.Frame,
                "The background of the Add Viewer button at the bottom of the Stream Chat window: the shape behind its icon (since 2026-12-09). Empty: the built-in green rounded rectangle. " +
                "Your art shows in its own colours (tick Override Colour to tint it). A 9-slice sprite keeps its corners; other art is stretched to the button. While it can't be pressed (a full chat) it shows the \"Inactive button: Add Viewer (stream)\" entry (in the Shop section, under the shop's) when that has art, else it fades."),
            new Info(SkinSlot.InactiveButton, Area.Shop, "Inactive button: shop", Kind.Frame,
                "The background of every shop toolbar button you can't use right now (since 2026-12-30): the streamer active, Sub Cap +1, Remove a Viewer, Go Live and the two Endless buttons " +
                "when you can't afford them, it isn't your turn or you're watching. " +
                "It replaces the button's background at full strength, in its own colours (tick Override Colour to tint it); the button's icon and text stay on top, unchanged. " +
                "Empty: those buttons fade instead (their Unavailable opacity), the old look. Built when the game runs, so Find shows the buttons that use it. " +
                "The stream's Add Viewer has its own entry just below (since 2026-12-30)."),
            new Info(SkinSlot.InactiveStreamButton, Area.Shop, "Inactive button: Add Viewer (stream)", Kind.Frame,
                "The background of Add Viewer in the Stream Chat window while it can't be pressed (since 2026-12-30; before that it shared the shop's entry above): the chat is full, the queue is empty, " +
                "you're watching someone else or it isn't your turn. It replaces the button's background at full strength, in its own colours (tick Override Colour to tint it); the icon stays on top. " +
                "Empty: Add Viewer fades instead (the \"Add Viewer button\" entry's Unavailable opacity). It started as a copy of the shop's inactive art, so put your stream art here. " +
                "End the Stream never uses it. Built when the game runs, so Find shows nothing in the scene."),
            new Info(SkinSlot.AddViewerPressed, Area.Stream, "Add Viewer button: pressed", Kind.Frame,
                "The Add Viewer button's background while it's held down (and for a moment after Space or a controller press). Only the background swaps: the icon stays. " +
                "Empty: the button keeps its background and darkens a little, as before. Override Colour with no art: the normal background in that colour while pressed."),
            new Info(SkinSlot.EndStreamButton, Area.Stream, "End the Stream button", Kind.Frame,
                "The background of the End the Stream button at the bottom of the Stream Chat window: the shape behind its icon (since 2026-12-09). Empty: the built-in red rounded rectangle. " +
                "Your art shows in its own colours (tick Override Colour to tint it). With a winning stream in chat it pulses (red, or a warm glow over your art)."),
            new Info(SkinSlot.EndStreamPressed, Area.Stream, "End the Stream button: pressed", Kind.Frame,
                "The End the Stream button's background while it's held down (and for a moment after E or a controller press). Only the background swaps: the icon stays. " +
                "Empty: the button keeps its background and darkens a little, as before. Override Colour with no art: the normal background in that colour while pressed."),
            new Info(SkinSlot.AddViewerBase, Area.NotShown, "Add Viewer button base (removed)", Kind.Frame,
                "Removed on 2026-12-09: the rounded rectangle that sat under the Add Viewer button. Nothing shows it any more (older scenes hide it); " +
                "the button's own background is the \"Add Viewer button\" entry."),
            new Info(SkinSlot.EndStreamBase, Area.NotShown, "End the Stream button base (removed)", Kind.Frame,
                "Removed on 2026-12-09: the rounded rectangle that sat under the End the Stream button. Nothing shows it any more (older scenes hide it); " +
                "the button's own background is the \"End the Stream button\" entry."),
            new Info(SkinSlot.AvatarRing, Area.Stream, "Avatar ring", Kind.Shape,
                "The round border of every chat avatar (with its highlight ring and the empty-seat ring), including the waiting viewer, and the round frames of the streamer portrait (on the shop's streamer active button) and in the stream recap. The game colours it by state.",
                gameColoured: true),
            new Info(SkinSlot.IconAction, Area.Stream, "Action button icon", Kind.Icon,
                "The small action button on chat avatars whose action is ready, and the icon beside the streamer's portrait on the streamer active button in the shop. Since 2026-12-08 also the active alert above a Players panel card and the active badge in the card's icon row (in the streamer's colour; a star while this is empty). Since 2026-12-09 also the Has Active filter in the shop's filter tray and How to Play's viewer filter (pink star while this is empty)."),
            new Info(SkinSlot.IconCheck, Area.Stream, "Tick icon (Approve, Confirm, Ready)", Kind.Icon,
                "Approve on the waiting-viewer panel, Confirm on the targeting bar, the ready tick in player rows, the tick on an armed streamer power, and the cleared tick on character sets. Also the confirm button of the Custom Set pop-up (unless UI Skin > Custom set pop-up > Tick picture is set; since 2026-11-30)."),
            new Info(SkinSlot.IconClose, Area.Stream, "Cross icon (Deny, Cancel, Sold out)", Kind.Icon,
                "Deny on the waiting-viewer panel, Cancel on the targeting bar, and the red cross over sold-out shop tiles."),
            new Info(SkinSlot.IconCopied, Area.Stream, "Copy Pasta copy badge", Kind.Icon,
                "The small badge on the top-left of a chat avatar or viewer card that is a Copy Pasta card in disguise: it used Copy Paste to become " +
                "another viewer (for this stream, or for good; since 2026-12-06). Override Colour tints it. Without art: the Copy Pasta community icon."),

            // --- Shop ---
            new Info(SkinSlot.IconGoLive, Area.Shop, "Go Live button icon", Kind.Icon,
                "The play icon on the big Go Live button at the end of the shop toolbar."),
            new Info(SkinSlot.IconGoLiveReady, Area.Shop, "Go Live button: Ready (pressed) icon", Kind.Icon,
                "Free For All, 2v2 and co-op: the icon on the Go Live button once you press Ready for the next stream (the button then stays locked; Ready can't be taken back). The pressed button's fill and icon colours are in UI Skin > Shop > Go Live > Pressed (Ready) look. Without art: a tick."),
            new Info(SkinSlot.IconRemoveViewer, Area.Shop, "Remove a Viewer button icon", Kind.Icon,
                "The Remove a Viewer button in the shop toolbar."),
            new Info(SkinSlot.IconAddStream, Area.Shop, "Add a Stream button icon (Endless)", Kind.Icon,
                "Endless mode only: the Add a Stream button in the shop toolbar (it buys one more stream with Trophies). The rest of its look is in UI Skin > Shop > Add Stream."),
            new Info(SkinSlot.IconAddShopViewer, Area.Shop, "Add a Viewer to the Shop button icon (Endless)", Kind.Icon,
                "Endless mode only: the Add a Viewer to the Shop button in the shop toolbar (it adds a viewer the shop doesn't sell yet, for Trophies). The rest of its look is in UI Skin > Shop > Add Shop Viewer."),
            new Info(SkinSlot.IconFilter, Area.Shop, "Shop filter icon", Kind.Icon,
                "The filter button above the shop's viewer cards (it opens the row of community, Risk, Shield and Trophy filters) and the tray's All option. Without art: a funnel."),

            // --- Players panel alerts (2026-12-05) ---
            new Info(SkinSlot.IconDeplatformed, Area.Players, "Deplatformed badge icon", Kind.Icon,
                "Multiplayer's Players panel: the icon on the alert and on a player's row when their stream ended Deplatformed (the badge stays until their next stream). Colours and timing: UI Skin > Players panel alerts. Without art: the Risk icon."),
            new Info(SkinSlot.IconServerDown, Area.Players, "Server Down badge icon", Kind.Icon,
                "Multiplayer's Players panel: the icon on the alert and on a player's row when their stream ended Server Down (the badge stays until their next stream). Colours and timing: UI Skin > Players panel alerts. Without art: a built-in plug."),
            new Info(SkinSlot.IconPlayersTitle, Area.Players, "Streamers title icon", Kind.Icon,
                "Multiplayer's Players panel (also couch play and Versus the AI): the icon left of its title \"Streamers\" (since 2026-12-09; built when the game starts, so Find shows nothing in the scene). " +
                "Empty: no icon (the title starts at the left). Its size, and the line under the title, are in UI Skin > Players and emotes > Panel title. Your art keeps its colours unless Override Colour is ticked."),

            // --- Game modes ---
            new Info(SkinSlot.TeamDivider, Area.Stream, "Team divider (2v2 and co-op)", Kind.Frame,
                "Team modes only: the vertical line between the two players' sides of the Stream Chat window. Override Colour sets its colour; art is stretched to the line."),
            new Info(SkinSlot.ModeButton, Area.Menus, "Mode buttons (single player and multiplayer)", Kind.Frame,
                "The background of the three big buttons on the single-player mode screen (Campaign, Endless, Versus the AI) and on the multiplayer mode screen (Online Competitive, Online Co-Op Endless, Couch Competitive)."),
            new Info(SkinSlot.IconModePuzzles, Area.Menus, "Campaign button icon", Kind.Icon,
                "The icon on the Campaign button of the single-player mode screen (it opens the map of levels; called Puzzles until 2026-12-30)."),
            new Info(SkinSlot.IconModeEndless, Area.Menus, "Endless button icon", Kind.Icon,
                "The icon on the Endless button of the single-player mode screen."),
            new Info(SkinSlot.IconModeVersusAi, Area.Menus, "Versus the AI button icon", Kind.Icon,
                "The icon on the Versus the AI button of the single-player mode screen."),
            new Info(SkinSlot.IconSwitchTeam, Area.Players, "Switch Team button icon (2v2)", Kind.Icon,
                "2v2 lobbies only: the Switch Team button beside the player list."),
            new Info(SkinSlot.IconModeOnlineCompetitive, Area.Menus, "Online Competitive button icon", Kind.Icon,
                "The icon on the Online Competitive button of the multiplayer mode screen (the button uses the Mode Button background)."),
            new Info(SkinSlot.IconModeOnlineCoop, Area.Menus, "Online Co-Op Endless button icon", Kind.Icon,
                "The icon on the Online Co-Op Endless button of the multiplayer mode screen."),
            new Info(SkinSlot.IconModeCouch, Area.Menus, "Couch Competitive button icon", Kind.Icon,
                "The icon on the Couch Competitive button of the multiplayer mode screen."),

            // --- Controller (gamepad) ---
            new Info(SkinSlot.PadFocus, Area.Controller, "Selector frame", Kind.Frame,
                "The frame drawn around whatever the controller has highlighted (menu buttons, shop cards, viewers in chat). Art: a 9-slice outline. Override Colour sets its colour (otherwise UI Skin > Controller > Focus Colour)."),
            new Info(SkinSlot.PadSouth, Area.Controller, "A button (Cross)", Kind.Icon,
                "The A button's glyph: on the buttons it presses while a controller is in use, and in Settings > Controller. Without art: a green circle with an A."),
            new Info(SkinSlot.PadEast, Area.Controller, "B button (Circle)", Kind.Icon,
                "The B button's glyph (Back by default). Without art: a red circle with a B."),
            new Info(SkinSlot.PadWest, Area.Controller, "X button (Square)", Kind.Icon,
                "The X button's glyph (Add Viewer and Raise Sub Cap by default). Without art: a blue circle with an X."),
            new Info(SkinSlot.PadNorth, Area.Controller, "Y button (Triangle)", Kind.Icon,
                "The Y button's glyph (End the Stream and Go Live by default). Without art: a yellow circle with a Y."),
            new Info(SkinSlot.PadLeftShoulder, Area.Controller, "Left bumper", Kind.Icon,
                "The left bumper's glyph (Remove a Viewer by default)."),
            new Info(SkinSlot.PadRightShoulder, Area.Controller, "Right bumper", Kind.Icon,
                "The right bumper's glyph (the streamer's active by default)."),
            new Info(SkinSlot.PadLeftTrigger, Area.Controller, "Left trigger", Kind.Icon,
                "The left trigger's glyph (Add a Stream in Endless by default)."),
            new Info(SkinSlot.PadRightTrigger, Area.Controller, "Right trigger", Kind.Icon,
                "The right trigger's glyph (Add a Viewer to the Shop in Endless by default)."),
            new Info(SkinSlot.PadSelect, Area.Controller, "View button", Kind.Icon,
                "The View / Back / Share button's glyph (the Audience by default)."),
            new Info(SkinSlot.PadStart, Area.Controller, "Menu button", Kind.Icon,
                "The Menu / Start / Options button's glyph (the game menu by default)."),
            new Info(SkinSlot.PadLeftStick, Area.Controller, "Left stick press", Kind.Icon,
                "The left stick press's glyph (unbound by default)."),
            new Info(SkinSlot.PadRightStick, Area.Controller, "Right stick press", Kind.Icon,
                "The right stick press's glyph (unbound by default)."),

            // --- Players ---
            new Info(SkinSlot.IconCrown, Area.Players, "Host crown", Kind.Icon,
                "Beside the host's name in the lobby and in the Players panel."),
            new Info(SkinSlot.IconMute, Area.Players, "Mute emotes button icon", Kind.Icon,
                "The small round mute button on each player in the Players panel."),

            // --- Viewer cards and placeholders ---
            new Info(SkinSlot.CardFrame, Area.Cards, "Viewer card frame", Kind.Frame,
                "The frame of the big viewer cards (Audience overview, viewer pickers, the Deplatformed screen) and of the streamer tiles on the streamer select screen. The game colours it by the card's state.",
                gameColoured: true),
            new Info(SkinSlot.CardFrameStar, Area.Cards, "Trophy card frame", Kind.Frame,
                "Used instead of the viewer card frame on Trophy cards. Leave it empty to use the normal frame (tinted gold).",
                gameColoured: true),
            new Info(SkinSlot.SlotEmpty, Area.Cards, "Empty card outline", Kind.Frame,
                "The outline drawn where a big viewer card's spot is empty."),
            new Info(SkinSlot.Badge, Area.Cards, "Small badge", Kind.Frame,
                "The small badges on the big viewer cards (a permanent bonus, and the copies count in the Audience overview), and the countdown box on the streamer select screen."),
            new Info(SkinSlot.Circle, Area.Cards, "Circle (portrait placeholder)", Kind.Shape,
                "The coloured circle shown instead of a portrait while a viewer has no art (chat avatars, cards, rows and shop tiles), and the player colour dot in player rows. The game colours it with the viewer's or player's colour.",
                gameColoured: true),

            // --- Menus and dark pop-ups ---
            new Info(SkinSlot.Panel, Area.Menus, "Menu panel", Kind.Frame,
                "The dark panels of the menus: the main menu's button column, character sets, multiplayer, lobby (players, match settings, chat, join code), settings, How to Play and streamer select. In the game: the pause menu, the game over screen, the Deplatformed screen and the Activity log panel."),
            new Info(SkinSlot.PanelAlt, Area.Menus, "Inner panel and list row", Kind.Frame,
                "Rows and inner panels on top of a menu panel: character set list items, viewer rows (character set details, How to Play), player rows (lobby, Players panel, final standings) and the quick rules column of the pause menu."),
            new Info(SkinSlot.Button, Area.Menus, "Standard menu button", Kind.Frame,
                "Most menu buttons: Settings, How to Play, Back, Quit (main menu), Leave, Copy, the How to Play tabs, the < > arrows and ON/OFF switches in settings, the Activity and Chat tabs, and the second button on the game over screen."),
            new Info(SkinSlot.ButtonPrimary, Area.Menus, "Main choice button", Kind.Frame,
                "The main choice on each screen: Single Player, Host Online, Host LAN, Start, Continue, Confirm (streamer select), Resume, Send, the Rules tab, and the first button on the game over screen. The pink and the gold buttons both use this entry."),
            new Info(SkinSlot.ButtonSecondary, Area.Menus, "Secondary button", Kind.Frame,
                "Multiplayer, Join Online, Join LAN, Ready and Streamer in the menus, Apply in settings, and the action button on the big viewer cards."),
            new Info(SkinSlot.ButtonDanger, Area.Menus, "Danger button", Kind.Frame,
                "Quit in the pause menu, and Reset Progress in Settings."),
            new Info(SkinSlot.InputField, Area.Menus, "Text field and value box", Kind.Frame,
                "Text boxes (player name, join code, IP and port, chat, custom timer seconds) and the value box between the < > arrows of the settings selectors."),
            new Info(SkinSlot.ScrollHandle, Area.Menus, "Scrollbar handle", Kind.Frame,
                "The handle you drag on every scrollbar."),
            new Info(SkinSlot.Logo, Area.Menus, "Game logo (main menu)", Kind.Icon,
                "The game's logo at the top of the main menu. Leave it empty to show the title as text instead."),

            // --- Not shown at the moment ---
            new Info(SkinSlot.Glow, Area.NotShown, "Background glow", Kind.Shape,
                "The soft light spots of the stream setup background. The website page covers that background in the current look, so changes don't show."),
            new Info(SkinSlot.TopBar, Area.NotShown, "Top bar (not used)", Kind.Frame,
                "Nothing in the current UI uses it. The menu bar's colours are in Site Colours (Menu bar), at the top of the UI Skin."),
            new Info(SkinSlot.Tooltip, Area.NotShown, "Tooltip background (not used)", Kind.Frame,
                "Nothing in the current UI uses it. The tooltip box's colours are in Site Colours (Tooltips), at the top of the UI Skin."),
        };

        static Dictionary<SkinSlot, Info> s_Lookup;

        /// <summary>Every entry, in the order the UI Skin inspector shows them.</summary>
        public static IReadOnlyList<Info> All => s_All;

        public static string Title(Area area) => s_Areas[area].title;

        public static string Summary(Area area) => s_Areas[area].summary;

        public static Info Get(SkinSlot slot)
        {
            if (s_Lookup == null)
            {
                s_Lookup = new Dictionary<SkinSlot, Info>();
                foreach (var info in s_All) s_Lookup[info.Slot] = info;
            }
            // A slot added to the enum but not described here yet still gets a readable row.
            return s_Lookup.TryGetValue(slot, out var found)
                ? found
                : new Info(slot, Area.NotShown, ObjectNames.NicifyVariableName(slot.ToString()), Kind.Icon, "Not described yet (add it to SkinSlotGuide).");
        }

        /// <summary>
        /// The file name Deck Party > Art > Auto-Assign Sprites by Name puts into this entry (anywhere under Assets/DeckParty/Art):
        /// icons are "icon_...", everything else needs the "ui_" prefix.
        /// </summary>
        public static string FileName(SkinSlot slot)
        {
            string snake = Regex.Replace(slot.ToString(), "(?<=[a-z0-9])(?=[A-Z])", "_").ToLowerInvariant();
            return (snake.StartsWith("icon_") ? snake : "ui_" + snake) + ".png";
        }

        /// <summary>What art works for this kind of entry.</summary>
        public static string ArtAdvice(Kind kind)
        {
            switch (kind)
            {
                case Kind.Frame: return "Art: a 9-slice sprite. Set its borders in the Sprite Editor so the corners don't stretch.";
                case Kind.Shape: return "Art: a white shape on a transparent background (the game colours it).";
                default: return "Art: a square PNG with a transparent background, about 128 x 128 px.";
            }
        }
    }
}

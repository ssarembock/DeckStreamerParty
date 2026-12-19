using DeckParty.UI;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// Builds Assets/DeckParty/Scenes/MainMenu.unity: title, Select Your Streamer, single player, multiplayer, lobby,
    /// settings, how to play. Static captions are localization keys (see EditorLoc).
    /// </summary>
    internal static class MainMenuSceneBuilder
    {
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Opening a scene unloads unreferenced assets, so load art and prefabs only after it.
            EditorUI.LoadArt();
            var prefabs = DeckPartyAssets.LoadUIPrefabs();

            SceneCommon.CreateCamera();
            SceneCommon.CreateEventSystem();

            var backgroundCanvas = SceneCommon.CreateCanvas("BackgroundCanvas", -10, false);
            BuildBackground(backgroundCanvas);

            var canvas = SceneCommon.CreateCanvas("MenuCanvas", 0);
            var screens = EditorUI.Rect(canvas, "Screens").Stretch();
            // Every menu screen lays out in the 16:9 design frame (2026-11-29); the background stretches across the rest.
            DesignFrame.Ensure(screens, DesignFrame.Fit.Frame, DesignFrame.Fit.Frame);

            var main = BuildMainScreen(screens);
            var modes = BuildSinglePlayerModeScreen(screens);
            var multiModes = BuildMultiplayerModeScreen(screens);
            var single = BuildSinglePlayerScreen(screens, prefabs);
            var multi = BuildMultiplayerScreen(screens);
            var lobby = BuildLobbyScreen(screens, prefabs);
            var settings = BuildSettingsScreen(screens);
            var controllerSettings = BuildControllerScreen(screens);
            var howTo = BuildHowToPlayScreen(screens, prefabs);
            var select = StreamerSelectBuilder.Build(screens);
            MarkBackdropText(screens);

            var overlay = SceneCommon.CreateCanvas("OverlayCanvas", 100);
            // The dialog, notices and hover pop-ups follow UI Skin > Site Colours > Pop-ups / Tooltips, as in the game (2026-11-29).
            using (EditorUI.SiteColourScope()) SceneCommon.CreateOverlays(overlay);

            var controllerGo = new GameObject("MainMenuController");
            var controller = controllerGo.AddComponent<MainMenuController>();
            controller.mainScreen = main;
            controller.singlePlayerScreen = single;
            controller.multiplayerScreen = multi;
            controller.lobbyScreen = lobby;
            controller.settingsScreen = settings;
            controller.howToPlayScreen = howTo;
            controller.streamerSelectScreen = select;
            controller.singlePlayerModeScreen = modes;
            controller.multiplayerModeScreen = multiModes;
            controller.controllerScreen = controllerSettings;
            controller.builtInCard = prefabs.ShopItem;

            EditorSceneManager.SaveScene(scene, DeckPartyPaths.MainMenuScene);
        }

        // ------------------------------------------------------------------ single-player modes

        /// <summary>Card size of the three single-player mode buttons.</summary>
        static readonly Vector2 ModeCardSize = new Vector2(500, 560);
        const float ModeCardGap = 48f;
        const float ModeIconSize = 190f;

        /// <summary>
        /// Single Player's first screen (2026-11-16): Puzzles (the character sets), Endless and Versus the AI, as three big
        /// cards. Each card's background is the UI Skin's Mode Button entry and its icon has its own entry.
        /// </summary>
        static SinglePlayerModeScreen BuildSinglePlayerModeScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "SinglePlayerModeScreen");
            SceneCommon.Header(screen, "modes.title", "modes.subtitle");

            var row = EditorUI.Rect(screen, "Modes").Place(new Vector2(0.5f, 0.5f), new Vector2(0, -30),
                new Vector2(ModeCardSize.x * 3 + ModeCardGap * 2, ModeCardSize.y));
            EditorUI.HLayout(row, ModeCardGap, null, TextAnchor.MiddleCenter, false, false, false, false);

            var puzzles = ModeCard(row, "Puzzles", EditorUI.Check, SkinSlot.IconModePuzzles, "modes.puzzles", "modes.puzzles_desc", UIPalette.Gold, out var puzzlesProgress);
            var endless = ModeCard(row, "Endless", EditorUI.Night, SkinSlot.IconModeEndless, "modes.endless", "modes.endless_desc", UIPalette.Teal, out var endlessBest);
            var versus = ModeCard(row, "VersusAi", EditorUI.Action, SkinSlot.IconModeVersusAi, "modes.versus", "modes.versus_desc", UIPalette.Pink, out var versusNote);
            versusNote.gameObject.SetActive(false);

            var back = SceneCommon.BackButton(screen);

            var view = screen.gameObject.AddComponent<SinglePlayerModeScreen>();
            view.puzzlesButton = puzzles;
            view.endlessButton = endless;
            view.versusButton = versus;
            view.backButton = back;
            view.endlessBestLabel = endlessBest;
            view.puzzlesProgressLabel = puzzlesProgress;
            return view;
        }

        /// <summary>
        /// Multiplayer's first screen (2026-11-17): Online Competitive, Online Co-Op Endless and Couch Competitive, as three big
        /// cards like the single-player mode screen (UI Skin: Mode Button background, its own icon entry per card).
        /// </summary>
        static MultiplayerModeScreen BuildMultiplayerModeScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "MultiplayerModeScreen");
            SceneCommon.Header(screen, "mpmodes.title", "mpmodes.subtitle");

            var row = EditorUI.Rect(screen, "Modes").Place(new Vector2(0.5f, 0.5f), new Vector2(0, -30),
                new Vector2(ModeCardSize.x * 3 + ModeCardGap * 2, ModeCardSize.y));
            EditorUI.HLayout(row, ModeCardGap, null, TextAnchor.MiddleCenter, false, false, false, false);

            var competitive = ModeCard(row, "OnlineCompetitive", EditorUI.Action, SkinSlot.IconModeOnlineCompetitive, "mpmodes.competitive", "mpmodes.competitive_desc", UIPalette.Pink, out var competitiveNote);
            var coop = ModeCard(row, "OnlineCoop", EditorUI.Night, SkinSlot.IconModeOnlineCoop, "mpmodes.coop", "mpmodes.coop_desc", UIPalette.Teal, out var coopNote);
            var couch = ModeCard(row, "Couch", EditorUI.Audience, SkinSlot.IconModeCouch, "mpmodes.couch", "mpmodes.couch_desc", UIPalette.Gold, out var couchNote);
            competitiveNote.gameObject.SetActive(false);
            coopNote.gameObject.SetActive(false);
            couchNote.gameObject.SetActive(false);

            var back = SceneCommon.BackButton(screen);

            var view = screen.gameObject.AddComponent<MultiplayerModeScreen>();
            view.competitiveButton = competitive;
            view.coopButton = coop;
            view.couchButton = couch;
            view.backButton = back;
            PadDefaultFocus.Mark(competitive, 1);
            return view;
        }

        /// <summary>
        /// Settings > Controller (2026-11-17): one row per gamepad action (its name, then a button showing the pad button it's
        /// on: press it, then press the new pad button), grouped by where it works, with Reset and Back.
        /// </summary>
        static ControllerSettingsScreen BuildControllerScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "ControllerScreen");
            SceneCommon.Header(screen, "controller.title", "controller.subtitle");

            var panel = EditorUI.Panel(screen, "Panel");
            panel.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1100, 760));
            var status = EditorUI.Text(panel.transform, "Status", "-", 24, UIPalette.TextDim, TextAlignmentOptions.Center, false, false, false);
            status.rectTransform.TopBand(22, 40, 40, 40);
            var scroll = EditorUI.Scroll(panel.transform, "Bindings", out var list, 8, EditorUI.Pad(20, 8));
            scroll.GetComponent<RectTransform>().Box(Vector2.zero, Vector2.one, new Vector2(30, 120), new Vector2(-30, -76));

            // A section title ("Everywhere", "In a stream", "In the shop").
            var header = EditorUI.Text(list, "HeaderTemplate", "-", 26, UIPalette.Gold, TextAlignmentOptions.BottomLeft, true, true, false);
            EditorUI.Layout(header, -1, 52);

            // One action: its name on the left, the button it's on at the right (press to change).
            var row = EditorUI.Image(list, "RowTemplate", UIPalette.PanelAlt, EditorUI.RoundedSmall, SkinSlot.PanelAlt);
            row.type = Image.Type.Sliced;
            EditorUI.Layout(row, -1, 72);
            var label = EditorUI.Text(row.transform, "Label", "-", 28, UIPalette.Text, TextAlignmentOptions.MidlineLeft, false, false, false);
            label.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(28, 0), new Vector2(-420, 0));
            var binding = EditorUI.Button(row.transform, "Binding", "-", ButtonStyle.Secondary, 24, out var bindingText);
            ((RectTransform)binding.transform).Place(new Vector2(1, 0.5f), new Vector2(-12, 0), new Vector2(380, 58), new Vector2(1, 0.5f));
            bindingText.name = "Text";
            bindingText.alignment = TextAlignmentOptions.MidlineLeft;
            bindingText.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(74, 0), new Vector2(-14, 0));
            var bindingLoc = bindingText.GetComponent<LocalizedLabel>();
            if (bindingLoc != null) Object.DestroyImmediate(bindingLoc);
            var glyph = EditorUI.Image(binding.transform, "Glyph", Color.white, EditorUI.Circle);
            glyph.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(46, 46), new Vector2(0, 0.5f));
            glyph.preserveAspect = true;
            var glyphLabel = EditorUI.Text(glyph.transform, "Label", "A", 22, Color.white, TextAlignmentOptions.Center, true, false, false);
            glyphLabel.rectTransform.Stretch();

            var reset = EditorUI.Button(panel.transform, "Reset", "controller.reset", ButtonStyle.Danger, 26);
            ((RectTransform)reset.transform).Place(new Vector2(0.5f, 0), new Vector2(0, 26), new Vector2(380, 72), new Vector2(0.5f, 0));

            var back = SceneCommon.BackButton(screen);

            var view = screen.gameObject.AddComponent<ControllerSettingsScreen>();
            view.list = list;
            view.rowTemplate = row.gameObject;
            view.headerTemplate = header;
            view.statusLabel = status;
            view.resetButton = reset;
            view.backButton = back;
            return view;
        }

        /// <summary>One big mode button: the skinnable card, its icon, a title, a short description and a progress line.</summary>
        static Button ModeCard(Transform row, string name, Sprite icon, SkinSlot iconSlot, string titleKey, string descriptionKey, Color accent,
            out TextMeshProUGUI progress)
        {
            var card = EditorUI.SkinShape(row, name, EditorUI.Rounded, UIPalette.Panel.WithAlpha(0.92f), SkinSlot.ModeButton, 1f, true);
            card.type = Image.Type.Sliced;
            card.rectTransform.sizeDelta = ModeCardSize;
            EditorUI.Layout(card, ModeCardSize.x, ModeCardSize.y, 0, 0, ModeCardSize.x, ModeCardSize.y);

            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = card;
            var colors = button.colors;
            colors.normalColor = new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.selectedColor = new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            EditorUI.NoNavigation(button);
            card.gameObject.AddComponent<ButtonFeedback>();

            var iconImage = EditorUI.Icon(card.transform, "Icon", icon, accent, iconSlot, ModeIconSize);
            iconImage.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(ModeIconSize, ModeIconSize), new Vector2(0.5f, 1));

            var title = EditorUI.Text(card.transform, "Title", titleKey, 46, accent, TextAlignmentOptions.Center, true, true, false);
            title.rectTransform.TopBand(ModeIconSize + 70, 64, 24, 24);
            var description = EditorUI.Text(card.transform, "Description", descriptionKey, 24, UIPalette.Text, TextAlignmentOptions.Top);
            description.rectTransform.TopBand(ModeIconSize + 146, 150, 34, 34);
            progress = EditorUI.Text(card.transform, "Progress", string.Empty, 22, UIPalette.TextDim, TextAlignmentOptions.Center, false, false, false);
            progress.rectTransform.BottomBand(28, 36, 24, 24);
            return button;
        }

        // ------------------------------------------------------------------ background

        /// <summary>Plain white, two image layers (for the fade) and a darkening layer; the view fills them from the Game Database.</summary>
        static void BuildBackground(Transform canvas)
        {
            var root = EditorUI.Rect(canvas, "MainMenuBackground").Stretch();
            EditorUI.Image(root, "PlainWhite", Color.white).rectTransform.Stretch();

            var view = root.gameObject.AddComponent<MainMenuBackgroundView>();
            view.current = CoverImage(root, "Current", out view.currentFitter);
            view.next = CoverImage(root, "Next", out view.nextFitter);
            view.dim = EditorUI.Image(root, "Dim", new Color(0.03f, 0.02f, 0.08f, 0.28f));
            view.dim.rectTransform.Stretch();
            view.dim.enabled = false;
        }

        static Image CoverImage(Transform parent, string name, out AspectRatioFitter fitter)
        {
            var image = EditorUI.Image(parent, name, Color.white);
            image.rectTransform.Stretch();
            image.enabled = false;
            fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = 16f / 9f;
            return image;
        }

        /// <summary>Marks the text with no panel behind it, which sits straight on the background (see <see cref="MenuBackdropText"/>).</summary>
        static void MarkBackdropText(Transform screens)
        {
            foreach (var text in screens.GetComponentsInChildren<TMP_Text>(true))
            {
                bool onPanel = false;
                for (var parent = text.transform.parent; parent != screens && !onPanel; parent = parent.parent)
                    onPanel = parent.GetComponent<Graphic>() != null;
                if (!onPanel) text.gameObject.AddComponent<MenuBackdropText>();
            }
        }

        // ------------------------------------------------------------------ main

        static MainMenuScreen BuildMainScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "MainScreen");

            var titleGroup = EditorUI.Rect(screen, "TitleGroup").Place(new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(1500, 210), new Vector2(0.5f, 1));
            var shadow = EditorUI.Text(titleGroup, "TitleShadow", "menu.title", 156, UIPalette.Pink.WithAlpha(0.85f), TextAlignmentOptions.Center, true, true, false);
            shadow.rectTransform.Stretch(0, 8, -8, -8);
            var title = EditorUI.Text(titleGroup, "Title", "menu.title", 156, UIPalette.Gold, TextAlignmentOptions.Center, true, true, false);
            title.rectTransform.Stretch();
            title.gameObject.AddComponent<TitleShine>();

            var logo = EditorUI.Image(screen, "Logo", Color.white, null, SkinSlot.Logo);
            logo.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(900, 280), new Vector2(0.5f, 1));
            logo.preserveAspect = true;
            logo.gameObject.SetActive(false);

            var tagline = EditorUI.Text(screen, "Tagline", "-", 32, UIPalette.Text, TextAlignmentOptions.Center, false, false, false);
            tagline.rectTransform.Place(new Vector2(0.5f, 1), new Vector2(0, -292), new Vector2(1500, 50), new Vector2(0.5f, 1));

            var column = EditorUI.Panel(screen, "Buttons", UIPalette.Panel.WithAlpha(0.75f));
            // No Continue button (2026-12-05): each game choice carries on with its own save.
            column.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(640, 604));
            EditorUI.VLayout(column, 16, EditorUI.Pad(36, 32), TextAnchor.UpperCenter, true, true, true, false);

            var singleButton = EditorUI.Button(column.transform, "SinglePlayer", "menu.single_player", ButtonStyle.Primary, 34);
            EditorUI.Layout(singleButton, -1, 86);
            var multiButton = EditorUI.Button(column.transform, "Multiplayer", "menu.multiplayer", ButtonStyle.Secondary, 34);
            EditorUI.Layout(multiButton, -1, 86);
            var howButton = EditorUI.Button(column.transform, "HowToPlay", "menu.how_to_play", ButtonStyle.Normal, 30);
            EditorUI.Layout(howButton, -1, 72);
            // Achievements (2026-12-18), under How to Play.
            var achievementsButton = EditorUI.Button(column.transform, "Achievements", "menu.achievements", ButtonStyle.Normal, 30);
            EditorUI.Layout(achievementsButton, -1, 72);
            var settingsButton = EditorUI.Button(column.transform, "Settings", "menu.settings", ButtonStyle.Normal, 30);
            EditorUI.Layout(settingsButton, -1, 72);
            var quitButton = EditorUI.Button(column.transform, "Quit", "menu.quit", ButtonStyle.Ghost, 28);
            EditorUI.Layout(quitButton, -1, 66);

            // No sets cleared / streak line at the bottom any more (2026-12-05).
            var version = EditorUI.Text(screen, "Version", "v", 20, UIPalette.TextDim, TextAlignmentOptions.BottomRight, false, false, false);
            version.rectTransform.Place(new Vector2(1, 0), new Vector2(-24, 16), new Vector2(300, 30), new Vector2(1, 0));

            var view = screen.gameObject.AddComponent<MainMenuScreen>();
            view.titleLabel = title;
            view.logoImage = logo;
            view.titleGroup = titleGroup.gameObject;
            view.taglineLabel = tagline;
            view.singlePlayerButton = singleButton;
            view.multiplayerButton = multiButton;
            view.howToPlayButton = howButton;
            view.achievementsButton = achievementsButton;
            view.settingsButton = settingsButton;
            view.quitButton = quitButton;
            view.versionLabel = version;
            return view;
        }

        // ------------------------------------------------------------------ single player

        /// <summary>Width of the character set screen's Edit Set button (custom set only).</summary>
        const float EditSetWidth = 220f;

        static SinglePlayerScreen BuildSinglePlayerScreen(Transform parent, UIPrefabs prefabs)
        {
            var screen = SceneCommon.Screen(parent, "SinglePlayerScreen");
            SceneCommon.Header(screen, "single.title", "single.subtitle");

            var left = EditorUI.Panel(screen, "Scenarios");
            left.rectTransform.Box(new Vector2(0, 0), new Vector2(0, 1), new Vector2(60, 150), new Vector2(640, -170));
            var leftTitle = EditorUI.Text(left.transform, "Header", "single.sets_header", 30, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, true, false);
            leftTitle.rectTransform.TopBand(18, 40, 26, 26);
            EditorUI.Scroll(left.transform, "List", out var scenarioList, 10, EditorUI.Pad(6)).GetComponent<RectTransform>()
                .Box(Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -70));

            var right = EditorUI.Panel(screen, "Details");
            right.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(680, 150), new Vector2(-60, -170));
            var title = EditorUI.Text(right.transform, "Title", "-", 52, UIPalette.Gold, TextAlignmentOptions.MidlineLeft, true, true, false);
            title.rectTransform.TopBand(20, 64, 32, 32);
            var tagline = EditorUI.Text(right.transform, "Tagline", "-", 28, UIPalette.Teal, TextAlignmentOptions.MidlineLeft, false, false, false);
            tagline.rectTransform.TopBand(86, 38, 32, 32);
            var description = EditorUI.Text(right.transform, "Description", "-", 25, UIPalette.Text, TextAlignmentOptions.TopLeft);
            description.rectTransform.TopBand(130, 70, 32, 32);
            var progress = EditorUI.Text(right.transform, "Progress", string.Empty, 23, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            progress.rectTransform.TopBand(204, 34, 32, 32);
            // The set's viewers as the shop's cards in a scrolling grid (2026-11-29; SinglePlayerScreen sizes the cells from UI Skin >
            // Custom set pop-up). The Custom Set adds Edit Set on the right of the header.
            var shopHeader = EditorUI.Text(right.transform, "ShopHeader", "-", 23, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, false, false);
            shopHeader.rectTransform.TopBand(244, 34, 32, 32 + EditSetWidth + 16);
            var editSet = EditorUI.Button(right.transform, "EditSet", "single.edit_set", ButtonStyle.Normal, 24);
            editSet.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(-32, -238), new Vector2(EditSetWidth, 50), new Vector2(1, 1));
            editSet.gameObject.SetActive(false);
            var shopScroll = EditorUI.Scroll(right.transform, "Shop", out var shopList, 24, EditorUI.Pad(14), new Vector2(150, 204));
            shopScroll.GetComponent<RectTransform>().Box(Vector2.zero, Vector2.one, new Vector2(20, 18), new Vector2(-20, -294));

            var back = SceneCommon.BackButton(screen);

            // Stream setups are no longer picked (2026-11-17): no selector, preview or description here.

            var start = EditorUI.Button(screen, "Start", "single.start", ButtonStyle.Primary, 34);
            start.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-60, 34), new Vector2(340, 88), new Vector2(1, 0));
            // Restart (2026-12-05): beside Start, which says Continue while the set has a season in progress (each set has its own save).
            var restart = EditorUI.Button(screen, "Restart", "single.restart", ButtonStyle.Normal, 28);
            restart.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-416, 34), new Vector2(260, 88), new Vector2(1, 0));
            restart.gameObject.SetActive(false);

            var view = screen.gameObject.AddComponent<SinglePlayerScreen>();
            view.scenarioList = scenarioList;
            view.scenarioItemPrefab = prefabs.ScenarioItem;
            view.titleLabel = title;
            view.taglineLabel = tagline;
            view.descriptionLabel = description;
            view.progressLabel = progress;
            view.shopHeader = shopHeader;
            view.shopList = shopList;
            view.guestRowPrefab = prefabs.GuestRow;
            view.editSetButton = editSet;
            view.startButton = start;
            view.restartButton = restart;
            view.backButton = back;
            return view;
        }

        // ------------------------------------------------------------------ multiplayer

        static MultiplayerScreen BuildMultiplayerScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "MultiplayerScreen");
            SceneCommon.Header(screen, "mp.title", "mp.subtitle");

            var nameRow = EditorUI.Rect(screen, "NameRow").Place(new Vector2(0.5f, 1), new Vector2(0, -186), new Vector2(820, 70), new Vector2(0.5f, 1));
            EditorUI.HLayout(nameRow, 16, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            var nameLabel = EditorUI.Text(nameRow, "Label", "mp.your_name", 28, UIPalette.Text, TextAlignmentOptions.MidlineRight, true, false, false);
            EditorUI.Layout(nameLabel, 220, -1, 0);
            var nameInput = EditorUI.Input(nameRow, "NameInput", "settings.player_name", 28, 16);
            EditorUI.Layout(nameInput, -1, 70, 1);

            // Online card
            var online = EditorUI.Panel(screen, "OnlineCard");
            // One card in the middle (2026-11-21: the Direct IP / LAN card that sat on the right is gone).
            online.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(MultiplayerScreen.CardWidth, 540));
            EditorUI.VLayout(online, 16, EditorUI.Pad(36, 30), TextAnchor.UpperCenter, true, true, true, false);
            var onlineTitle = EditorUI.Text(online.transform, "Title", "mp.online_header", 38, UIPalette.Teal, TextAlignmentOptions.MidlineLeft, true, true, false);
            EditorUI.Layout(onlineTitle, -1, 52);
            var onlineNote = EditorUI.Text(online.transform, "Note", "-", 22, UIPalette.TextDim, TextAlignmentOptions.TopLeft);
            EditorUI.Layout(onlineNote, -1, 62);
            var hostOnline = EditorUI.Button(online.transform, "HostOnline", "mp.host_online", ButtonStyle.Primary, 32);
            EditorUI.Layout(hostOnline, -1, 88);
            var orOnline = EditorUI.Text(online.transform, "Or", "mp.or_join", 22, UIPalette.TextDim, TextAlignmentOptions.Center, false, false, false);
            EditorUI.Layout(orOnline, -1, 34);
            var codeRow = EditorUI.Rect(online.transform, "CodeRow");
            EditorUI.Layout(codeRow, -1, 76);
            EditorUI.HLayout(codeRow, 12, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            var codeInput = EditorUI.Input(codeRow, "CodeInput", "mp.code_placeholder", 30, 12);
            EditorUI.Layout(codeInput, -1, 76, 1);
            var joinOnline = EditorUI.Button(codeRow, "JoinOnline", "mp.join_online", ButtonStyle.Secondary, 30);
            EditorUI.Layout(joinOnline, 200, 76, 0);

            // Online platform card (Steam, Epic): sits where the join-code card is and replaces it while a platform runs
            // multiplayer. The last row joins any lobby by its code (every online lobby has one, whatever platform made it).
            var platform = EditorUI.Panel(screen, "PlatformCard");
            platform.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(MultiplayerScreen.CardWidth, 540));
            EditorUI.VLayout(platform, 12, EditorUI.Pad(36, 30), TextAnchor.UpperCenter, true, true, true, false);
            var platformTitle = EditorUI.Text(platform.transform, "Title", "-", 38, UIPalette.Teal, TextAlignmentOptions.MidlineLeft, true, true, false);
            EditorUI.Layout(platformTitle, -1, 48);
            var platformNote = EditorUI.Text(platform.transform, "Note", "-", 22, UIPalette.TextDim, TextAlignmentOptions.TopLeft);
            EditorUI.Layout(platformNote, -1, 56);
            var visibility = EditorUI.Selector(platform.transform, "Visibility", "mp.visibility");
            EditorUI.Layout(visibility, -1, 94);
            var hostPlatform = EditorUI.Button(platform.transform, "HostPlatform", "mp.host_platform", ButtonStyle.Primary, 32);
            EditorUI.Layout(hostPlatform, -1, 76);
            var findRow = EditorUI.Rect(platform.transform, "FindRow");
            EditorUI.Layout(findRow, -1, 64);
            EditorUI.HLayout(findRow, 12, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, true, true);
            var quickMatch = EditorUI.Button(findRow, "QuickMatch", "mp.quick_match", ButtonStyle.Secondary, 28);
            var findGames = EditorUI.Button(findRow, "FindGames", "mp.find_games", ButtonStyle.Normal, 28);
            var platformCodeRow = EditorUI.Rect(platform.transform, "CodeRow");
            EditorUI.Layout(platformCodeRow, -1, 64);
            EditorUI.HLayout(platformCodeRow, 12, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            var platformCodeInput = EditorUI.Input(platformCodeRow, "CodeInput", "mp.code_placeholder_any", 28, 64);
            EditorUI.Layout(platformCodeInput, -1, 64, 1);
            var platformJoinCode = EditorUI.Button(platformCodeRow, "JoinCode", "mp.join_online", ButtonStyle.Secondary, 28);
            EditorUI.Layout(platformJoinCode, 200, 64, 0);
            platform.gameObject.SetActive(false);

            var status = EditorUI.Text(screen, "Status", string.Empty, 26, UIPalette.Text, TextAlignmentOptions.Center);
            status.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(0, 140), new Vector2(1500, 70), new Vector2(0.5f, 0));
            var back = SceneCommon.BackButton(screen);
            var browser = BuildLobbyBrowser(screen);

            var view = screen.gameObject.AddComponent<MultiplayerScreen>();
            view.nameInput = nameInput;
            view.hostOnlineButton = hostOnline;
            view.codeInput = codeInput;
            view.joinOnlineButton = joinOnline;
            view.onlineNote = onlineNote;
            view.statusLabel = status;
            view.backButton = back;
            view.nameRow = nameRow.gameObject;
            view.onlineCard = online.gameObject;
            view.lanCard = null;
            view.platformCard = platform.gameObject;
            view.platformTitle = platformTitle;
            view.platformNote = platformNote;
            view.visibilitySelector = visibility;
            view.hostPlatformButton = hostPlatform;
            view.quickMatchButton = quickMatch;
            view.findGamesButton = findGames;
            view.platformCodeRow = platformCodeRow.gameObject;
            view.platformCodeInput = platformCodeInput;
            view.platformJoinCodeButton = platformJoinCode;
            view.lobbyBrowser = browser;
            return view;
        }

        /// <summary>Find Games: a modal list of public platform lobbies (rows copied from an inactive template) and join by lobby id.</summary>
        static LobbyBrowserView BuildLobbyBrowser(Transform screen)
        {
            var host = EditorUI.ModalShell(screen, "LobbyBrowser", new Vector2(1240, 800), out var root, out var panel);

            var title = EditorUI.Text(panel, "Title", "platform.find_games_title", 40, UIPalette.Gold, TextAlignmentOptions.MidlineLeft, true, true, false);
            title.rectTransform.TopBand(24, 56, 40, 40);
            var status = EditorUI.Text(panel, "Status", "-", 22, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            status.rectTransform.TopBand(82, 34, 40, 40);

            // Column captions over the list.
            var columns = EditorUI.Rect(panel, "Columns").TopBand(122, 30, 48, 64);
            var gameCaption = EditorUI.Text(columns, "Game", "platform.col_game", 19, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, true, false, false);
            gameCaption.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(12, 0), new Vector2(-460, 0));
            var playersCaption = EditorUI.Text(columns, "Players", "platform.col_players", 19, UIPalette.TextDim, TextAlignmentOptions.Center, true, false, false);
            playersCaption.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-346, 0), new Vector2(120, 30), new Vector2(0.5f, 0.5f));
            var pingCaption = EditorUI.Text(columns, "Ping", "platform.col_ping", 19, UIPalette.TextDim, TextAlignmentOptions.Center, true, false, false);
            pingCaption.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-226, 0), new Vector2(110, 30), new Vector2(0.5f, 0.5f));

            EditorUI.Scroll(panel, "List", out var list, 10, EditorUI.Pad(4)).GetComponent<RectTransform>()
                .Box(Vector2.zero, Vector2.one, new Vector2(32, 132), new Vector2(-32, -160));

            // Row template: host + set / mode on the left, players, ping, Join on the right.
            var row = EditorUI.Image(list, "RowTemplate", UIPalette.PanelAlt, EditorUI.Rounded, SkinSlot.PanelAlt);
            EditorUI.Layout(row, -1, 92);
            var rowName = EditorUI.Text(row.transform, "Name", "-", 26, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, false, false);
            rowName.rectTransform.Box(new Vector2(0, 1), new Vector2(1, 1), new Vector2(20, -46), new Vector2(-440, -8));
            rowName.overflowMode = TextOverflowModes.Ellipsis;
            var rowDetail = EditorUI.Text(row.transform, "Detail", "-", 19, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            rowDetail.rectTransform.Box(new Vector2(0, 0), new Vector2(1, 0), new Vector2(20, 8), new Vector2(-440, 42));
            rowDetail.overflowMode = TextOverflowModes.Ellipsis;
            var rowPlayers = EditorUI.Text(row.transform, "Players", "-", 26, UIPalette.Text, TextAlignmentOptions.Center, true, false, false);
            rowPlayers.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-330, 0), new Vector2(120, 60), new Vector2(0.5f, 0.5f));
            var rowPing = EditorUI.Text(row.transform, "Ping", "-", 22, UIPalette.Text, TextAlignmentOptions.Center, false, false, false);
            rowPing.rectTransform.Place(new Vector2(1, 0.5f), new Vector2(-210, 0), new Vector2(110, 60), new Vector2(0.5f, 0.5f));
            var rowJoin = EditorUI.Button(row.transform, "Join", "mp.join_online", ButtonStyle.Secondary, 26);
            rowJoin.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(-16, 0), new Vector2(130, 64), new Vector2(1, 0.5f));
            var rowView = row.gameObject.AddComponent<LobbyBrowserRowView>();
            rowView.nameLabel = rowName;
            rowView.detailLabel = rowDetail;
            rowView.playersLabel = rowPlayers;
            rowView.pingLabel = rowPing;
            rowView.joinButton = rowJoin;
            row.gameObject.SetActive(false);

            // Bottom: join by lobby id, refresh, close.
            var bottom = EditorUI.Rect(panel, "Bottom").BottomBand(30, 76, 32, 32);
            EditorUI.HLayout(bottom, 12, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            // 64 characters: EOS lobby ids are 32, and join codes work here too.
            var idInput = EditorUI.Input(bottom, "LobbyIdInput", "platform.lobby_id_placeholder", 24, 64);
            idInput.contentType = TMP_InputField.ContentType.IntegerNumber;
            EditorUI.Layout(idInput, -1, 76, 1);
            var joinId = EditorUI.Button(bottom, "JoinId", "mp.join_online", ButtonStyle.Secondary, 26);
            EditorUI.Layout(joinId, 150, 76, 0);
            var refresh = EditorUI.Button(bottom, "Refresh", "platform.refresh", ButtonStyle.Normal, 26);
            EditorUI.Layout(refresh, 190, 76, 0);
            var close = EditorUI.Button(bottom, "Close", "common.close", ButtonStyle.Ghost, 26);
            EditorUI.Layout(close, 160, 76, 0);

            var view = host.gameObject.AddComponent<LobbyBrowserView>();
            view.root = root;
            view.statusLabel = status;
            view.list = list;
            view.rowTemplate = rowView;
            view.lobbyIdInput = idInput;
            view.joinIdButton = joinId;
            view.refreshButton = refresh;
            view.closeButton = close;
            root.SetActive(false);
            return view;
        }

        // ------------------------------------------------------------------ lobby

        static LobbyScreen BuildLobbyScreen(Transform parent, UIPrefabs prefabs)
        {
            var screen = SceneCommon.Screen(parent, "LobbyScreen");
            var title = SceneCommon.Header(screen, "-", null);

            var codePanel = EditorUI.Panel(screen, "CodePanel");
            codePanel.rectTransform.Place(new Vector2(1, 1), new Vector2(-60, -30), new Vector2(680, 150), new Vector2(1, 1));
            var codeHint = EditorUI.Text(codePanel.transform, "Hint", "-", 21, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            codeHint.rectTransform.TopBand(14, 30, 24, 24);
            var code = EditorUI.Text(codePanel.transform, "Code", "------", 54, UIPalette.Gold, TextAlignmentOptions.MidlineLeft, true, true, false);
            code.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(24, 14), new Vector2(-190, -48));
            code.enableAutoSizing = true;
            code.fontSizeMin = 24;
            code.fontSizeMax = 54;
            var copy = EditorUI.Button(codePanel.transform, "Copy", "lobby.copy", ButtonStyle.Normal, 26);
            copy.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-20, 22), new Vector2(150, 64), new Vector2(1, 0));
            // Steam lobbies: Invite Friends in place of Copy.
            var invite = EditorUI.Button(codePanel.transform, "Invite", "lobby.invite_friends", ButtonStyle.Primary, 24);
            invite.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-20, 22), new Vector2(170, 64), new Vector2(1, 0));
            invite.gameObject.SetActive(false);

            // Players
            var players = EditorUI.Panel(screen, "Players");
            // The players and the match settings share the screen half and half (2026-11-27: the Lobby News panel on the right is gone).
            players.rectTransform.Box(new Vector2(0, 0), new Vector2(0.5f, 1), new Vector2(60, 150), new Vector2(-20, -200));
            var playerCount = EditorUI.Text(players.transform, "Header", "-", 30, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, true, false);
            playerCount.rectTransform.TopBand(18, 40, 24, 24);
            var list = EditorUI.Rect(players.transform, "List").Box(Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -70));
            EditorUI.VLayout(list, 10, EditorUI.Pad(0), TextAnchor.UpperCenter, true, true, true, false);
            // No Change Streamer button: streamers are picked after the lobby, once everyone is ready and the host starts.
            // 2v2 only: move to the other team (its icon is the UI Skin's Switch Team entry).
            var switchTeam = EditorUI.Button(players.transform, "SwitchTeam", "lobby.switch_team", ButtonStyle.Normal, 22, out var switchLabel);
            switchTeam.GetComponent<RectTransform>().Place(new Vector2(1, 1), new Vector2(-16, -14), new Vector2(240, 50), new Vector2(1, 1));
            var switchIcon = EditorUI.Icon(switchTeam.transform, "Icon", EditorUI.Audience, UIPalette.Text, SkinSlot.IconSwitchTeam, 30);
            switchIcon.rectTransform.Place(new Vector2(0, 0.5f), new Vector2(14, 0), new Vector2(30, 30), new Vector2(0, 0.5f));
            switchLabel.rectTransform.Stretch(52, 4, 10, 4);
            switchTeam.gameObject.SetActive(false);

            // Settings
            var settings = EditorUI.Panel(screen, "Settings");
            settings.rectTransform.Box(new Vector2(0.5f, 0), new Vector2(1, 1), new Vector2(20, 150), new Vector2(-60, -200));
            EditorUI.VLayout(settings, 12, EditorUI.Pad(28, 22), TextAnchor.UpperCenter, true, true, true, false);
            var settingsTitle = EditorUI.Text(settings.transform, "Header", "lobby.match_settings", 30, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, true, false);
            EditorUI.Layout(settingsTitle, -1, 40);
            var scenario = EditorUI.Selector(settings.transform, "Scenario", "term.character_set");
            EditorUI.Layout(scenario, -1, 96);
            var mode = EditorUI.Selector(settings.transform, "Mode", "lobby.mode");
            EditorUI.Layout(mode, -1, 96);
            var nights = EditorUI.Selector(settings.transform, "Nights", "lobby.season_length");
            EditorUI.Layout(nights, -1, 96);
            var timerRow = EditorUI.Rect(settings.transform, "TimerRow");
            EditorUI.Layout(timerRow, -1, 96);
            EditorUI.HLayout(timerRow, 10, EditorUI.Pad(0), TextAnchor.LowerCenter, true, true, false, false);
            var timer = EditorUI.Selector(timerRow, "TurnTimer", "lobby.turn_timer");
            EditorUI.Layout(timer, -1, 96, 1);
            var customTimer = EditorUI.Input(timerRow, "CustomSeconds", "lobby.custom_seconds", 24, 3);
            customTimer.contentType = TMP_InputField.ContentType.IntegerNumber;
            EditorUI.Layout(customTimer, 130, 60, 0);
            // The shop timer (Take Turns and Free For All): its own countdown for the shop half.
            var shopTimer = EditorUI.Selector(settings.transform, "ShopTimer", "lobby.shop_timer");
            EditorUI.Layout(shopTimer, -1, 96);
            var summary = EditorUI.Text(settings.transform, "Summary", string.Empty, 19, UIPalette.TextDim, TextAlignmentOptions.TopLeft);
            // One short line on the mode (and a warning when the players don't fit it).
            EditorUI.Layout(summary, -1, 64, -1, 1);
            summary.enableAutoSizing = true;
            summary.fontSizeMin = 13;
            summary.fontSizeMax = 19;

            // No Lobby News panel (2026-11-27): players don't need it (the players list shows who's in).

            // Bottom bar
            var leave = EditorUI.Button(screen, "Leave", "lobby.leave_button", ButtonStyle.Ghost, 28);
            leave.GetComponent<RectTransform>().Place(new Vector2(0, 0), new Vector2(60, 40), new Vector2(240, 84), new Vector2(0, 0));
            var status = EditorUI.Text(screen, "Status", string.Empty, 26, UIPalette.Text, TextAlignmentOptions.Center);
            status.rectTransform.Place(new Vector2(0.5f, 0), new Vector2(-40, 44), new Vector2(900, 76), new Vector2(0.5f, 0));
            var ready = EditorUI.Button(screen, "Ready", "-", ButtonStyle.Secondary, 32, out var readyLabel);
            ready.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-60, 40), new Vector2(340, 88), new Vector2(1, 0));
            var start = EditorUI.Button(screen, "Start", "lobby.start", ButtonStyle.Primary, 32);
            start.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-60, 40), new Vector2(340, 88), new Vector2(1, 0));
            var friends = BuildFriendsPanel(screen);

            var view = screen.gameObject.AddComponent<LobbyScreen>();
            view.inviteButton = invite;
            view.friendsPanel = friends;
            view.titleLabel = title;
            view.codeLabel = code;
            view.codeHintLabel = codeHint;
            view.copyCodeButton = copy;
            view.playerList = list;
            view.playerRowPrefab = prefabs.PlayerRow;
            view.playerCountLabel = playerCount;
            view.scenarioSelector = scenario;
            view.modeSelector = mode;
            view.nightsSelector = nights;
            view.timerSelector = timer;
            view.customTimerInput = customTimer;
            view.shopTimerSelector = shopTimer;
            view.streamerButton = null;
            view.streamerLabel = null;
            view.switchTeamButton = switchTeam;
            view.settingsSummary = summary;
            view.readyButton = ready;
            view.readyLabel = readyLabel;
            view.startButton = start;
            view.leaveButton = leave;
            view.statusLabel = status;
            view.chat = null;
            return view;
        }

        /// <summary>Invite Friends (Steam lobbies): online friends with Invite buttons, a name filter and the platform's own invite dialog.</summary>
        static FriendsInviteView BuildFriendsPanel(Transform screen)
        {
            var host = EditorUI.ModalShell(screen, "InviteFriends", new Vector2(980, 860), out var root, out var panel);

            var title = EditorUI.Text(panel, "Title", "platform.invite_title", 40, UIPalette.Gold, TextAlignmentOptions.MidlineLeft, true, true, false);
            title.rectTransform.TopBand(24, 56, 40, 40);
            var status = EditorUI.Text(panel, "Status", "-", 22, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            status.rectTransform.TopBand(82, 34, 40, 40);
            var search = EditorUI.Input(panel, "Search", "platform.search_friends", 24, 32);
            search.GetComponent<RectTransform>().TopBand(124, 64, 32, 32);

            EditorUI.Scroll(panel, "List", out var list, 8, EditorUI.Pad(4)).GetComponent<RectTransform>()
                .Box(Vector2.zero, Vector2.one, new Vector2(32, 132), new Vector2(-32, -204));

            // Row template: avatar, name and status, Invite.
            var row = EditorUI.Image(list, "RowTemplate", UIPalette.PanelAlt, EditorUI.Rounded, SkinSlot.PanelAlt);
            EditorUI.Layout(row, -1, 84);
            var avatarFrame = EditorUI.Rect(row.transform, "Avatar").Place(new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(64, 64), new Vector2(0, 0.5f));
            var placeholder = EditorUI.Image(avatarFrame, "Placeholder", UIPalette.Purple, EditorUI.Rounded);
            placeholder.rectTransform.Stretch();
            var avatar = EditorUI.Rect(avatarFrame, "Image").Stretch().gameObject.AddComponent<RawImage>();
            avatar.raycastTarget = false;
            avatar.enabled = false;
            var name = EditorUI.Text(row.transform, "Name", "-", 26, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, false, false);
            name.rectTransform.Box(new Vector2(0, 1), new Vector2(1, 1), new Vector2(92, -44), new Vector2(-210, -6));
            name.overflowMode = TextOverflowModes.Ellipsis;
            var statusLine = EditorUI.Text(row.transform, "Status", "-", 19, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            statusLine.rectTransform.Box(new Vector2(0, 0), new Vector2(1, 0), new Vector2(92, 6), new Vector2(-210, 38));
            var inviteButton = EditorUI.Button(row.transform, "Invite", "platform.invite", ButtonStyle.Secondary, 24, out var inviteLabel);
            inviteButton.GetComponent<RectTransform>().Place(new Vector2(1, 0.5f), new Vector2(-14, 0), new Vector2(180, 60), new Vector2(1, 0.5f));
            var rowView = row.gameObject.AddComponent<FriendRowView>();
            rowView.avatar = avatar;
            rowView.avatarPlaceholder = placeholder;
            rowView.nameLabel = name;
            rowView.statusLabel = statusLine;
            rowView.inviteButton = inviteButton;
            rowView.inviteLabel = inviteLabel;
            row.gameObject.SetActive(false);

            // Bottom: the platform's own invite dialog (the Steam overlay), close.
            var bottom = EditorUI.Rect(panel, "Bottom").BottomBand(30, 76, 32, 32);
            EditorUI.HLayout(bottom, 12, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            var overlay = EditorUI.Button(bottom, "Overlay", "-", ButtonStyle.Normal, 24, out var overlayLabel);
            EditorUI.Layout(overlay, -1, 76, 1);
            var close = EditorUI.Button(bottom, "Close", "common.close", ButtonStyle.Ghost, 26);
            EditorUI.Layout(close, 200, 76, 0);

            var view = host.gameObject.AddComponent<FriendsInviteView>();
            view.root = root;
            view.statusLabel = status;
            view.searchInput = search;
            view.list = list;
            view.rowTemplate = rowView;
            view.overlayButton = overlay;
            view.overlayLabel = overlayLabel;
            view.closeButton = close;
            root.SetActive(false);
            return view;
        }

        // ------------------------------------------------------------------ settings

        static SettingsScreen BuildSettingsScreen(Transform parent)
        {
            var screen = SceneCommon.Screen(parent, "SettingsScreen");
            SceneCommon.Header(screen, "settings.title", null);

            // Left: name, audio, animations, reset. Right: display and language.
            var panel = EditorUI.Panel(screen, "Panel");
            // 760 tall (2026-11-29): room for every row, Apply in its own row, and long translations.
            panel.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(-470, 0), new Vector2(900, 760));
            EditorUI.VLayout(panel, 18, EditorUI.Pad(44, 40), TextAnchor.UpperCenter, true, true, true, false);

            EditorUI.LabelledRow(panel.transform, "NameRow", "settings.player_name", 70, out var nameSlot, 260);
            var nameInput = EditorUI.Input(nameSlot, "NameInput", "settings.player_name", 28, 16);
            nameInput.GetComponent<RectTransform>().Stretch(0, 2, 0, 2);

            var master = SliderRow(panel.transform, "Master", "settings.master", 260);
            var music = SliderRow(panel.transform, "Music", "settings.music", 260);
            var sfx = SliderRow(panel.transform, "Sfx", "settings.sfx", 260);

            var fast = EditorUI.Toggle(panel.transform, "FastAnimations", "settings.fast_animations");
            EditorUI.Layout(fast, -1, 62);

            var spacer = EditorUI.Rect(panel.transform, "Spacer");
            EditorUI.Layout(spacer, -1, 10, -1, 1);
            // Gamepad mapping (Settings > Controller).
            var controllerButton = EditorUI.Button(panel.transform, "Controller", "settings.controller", ButtonStyle.Secondary, 28);
            EditorUI.Layout(controllerButton, -1, 72);
            var reset = EditorUI.Button(panel.transform, "ResetProgress", "settings.reset_progress", ButtonStyle.Danger, 28);
            EditorUI.Layout(reset, -1, 72);

            var displayPanel = EditorUI.Panel(screen, "DisplayPanel");
            displayPanel.rectTransform.Place(new Vector2(0.5f, 0.5f), new Vector2(470, 0), new Vector2(900, 760));
            EditorUI.VLayout(displayPanel, 10, EditorUI.Pad(44, 30), TextAnchor.UpperCenter, true, true, true, false);
            var displayHeader = EditorUI.Text(displayPanel.transform, "Header", "settings.display", 30, UIPalette.Gold, TextAlignmentOptions.MidlineLeft, true, true, false);
            EditorUI.Layout(displayHeader, -1, 40);
            // Apply sits in its own row at this panel's bottom right (2026-11-29; it floated over the corner before).
            var display = SceneCommon.DisplayBlock(displayPanel.transform, displayPanel.rectTransform);

            var back = SceneCommon.BackButton(screen);

            var view = screen.gameObject.AddComponent<SettingsScreen>();
            view.nameInput = nameInput;
            view.masterSlider = master;
            view.musicSlider = music;
            view.sfxSlider = sfx;
            view.fastAnimationsToggle = fast;
            view.display = display;
            view.resetProgressButton = reset;
            view.controllerButton = controllerButton;
            view.backButton = back;
            return view;
        }

        internal static Slider SliderRow(Transform parent, string name, string label, float labelWidth = 300)
        {
            EditorUI.LabelledRow(parent, name + "Row", label, 58, out var slot, labelWidth);
            var slider = EditorUI.Slider(slot, name + "Slider");
            slider.GetComponent<RectTransform>().Stretch(0, 16, 0, 16);
            return slider;
        }

        // ------------------------------------------------------------------ how to play

        static HowToPlayScreen BuildHowToPlayScreen(Transform parent, UIPrefabs prefabs)
        {
            var screen = SceneCommon.Screen(parent, "HowToPlayScreen");
            SceneCommon.Header(screen, "howto.title", null);

            // Rules, Viewers and (2026-11-29) Communities.
            var tabs = EditorUI.Rect(screen, "Tabs").Place(new Vector2(0, 1), new Vector2(80, -136), new Vector2(HowToPlayScreen.TabsWidth, 64), new Vector2(0, 1));
            EditorUI.HLayout(tabs, 12, EditorUI.Pad(0), TextAnchor.MiddleLeft, true, true, true, true);
            var rulesTab = EditorUI.Button(tabs, "RulesTab", "howto.rules_tab", ButtonStyle.Primary, 28);
            var guestsTab = EditorUI.Button(tabs, "GuestsTab", "howto.viewers_tab", ButtonStyle.Normal, 28);
            var communitiesTab = EditorUI.Button(tabs, "CommunitiesTab", "howto.communities_tab", ButtonStyle.Normal, 28);

            var content = EditorUI.Panel(screen, "Content");
            content.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(80, 140), new Vector2(-80, -220));

            var rulesPanel = EditorUI.Rect(content.transform, "Rules").Stretch(20, 18, 20, 18);
            EditorUI.Scroll(rulesPanel, "Scroll", out var rulesContent, 0, EditorUI.Pad(16, 10)).GetComponent<RectTransform>().Stretch();
            var rulesText = EditorUI.Text(rulesContent, "Text", string.Empty, 25, UIPalette.Text, TextAlignmentOptions.TopLeft);

            var guestsPanel = EditorUI.Rect(content.transform, "Guests").Stretch(20, 18, 20, 18);
            // The shop's filter above the list (2026-12-06): same control, the shop's Site Colours (UI Skin > How to Play viewer
            // filter changes the panel, sizes and gap at runtime).
            var filterLook = new ViewerFilterLook();
            var filterBand = EditorUI.Rect(guestsPanel, "Filter");
            filterBand.anchorMin = new Vector2(0, 1);
            filterBand.anchorMax = new Vector2(1, 1);
            filterBand.pivot = new Vector2(0.5f, 1);
            filterBand.anchoredPosition = Vector2.zero;
            filterBand.sizeDelta = new Vector2(0, ViewerFilterLook.BandHeight);
            filterBand.gameObject.AddComponent<SiteAreaTag>().Area = SiteArea.Shop;
            var guestFilter = filterBand.gameObject.AddComponent<ShopFilterView>();
            guestFilter.height = filterLook.height;
            guestFilter.buttonWidth = filterLook.buttonWidth;
            guestFilter.optionSize = filterLook.optionSize;
            EditorUI.Scroll(guestsPanel, "Scroll", out var guestList, 10, EditorUI.Pad(6)).GetComponent<RectTransform>()
                .Stretch(0, ViewerFilterLook.BandHeight + filterLook.gap, 0, 0);
            guestsPanel.gameObject.SetActive(false);

            // Communities: how they score, each one's rule and the viewers in it (HowToPlayScreen fills it from the live data).
            var communitiesPanel = EditorUI.Rect(content.transform, "Communities").Stretch(20, 18, 20, 18);
            EditorUI.Scroll(communitiesPanel, "Scroll", out var communitiesContent, 0, EditorUI.Pad(16, 10)).GetComponent<RectTransform>().Stretch();
            var communitiesText = EditorUI.Text(communitiesContent, "Text", string.Empty, 25, UIPalette.Text, TextAlignmentOptions.TopLeft);
            communitiesPanel.gameObject.SetActive(false);

            var back = SceneCommon.BackButton(screen);
            // Play the Tutorial (2026-12-05): the Puzzles map's interactive tutorial, bottom right.
            var tutorial = EditorUI.Button(screen, "PlayTutorial", "howto.play_tutorial", ButtonStyle.Primary, 28);
            tutorial.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-60, 40), new Vector2(HowToPlayScreen.TutorialButtonWidth, 80), new Vector2(1, 0));

            var view = screen.gameObject.AddComponent<HowToPlayScreen>();
            view.tutorialButton = tutorial;
            view.rulesTab = rulesTab;
            view.guestsTab = guestsTab;
            view.rulesTabImage = rulesTab.GetComponent<Image>();
            view.guestsTabImage = guestsTab.GetComponent<Image>();
            view.rulesPanel = rulesPanel.gameObject;
            view.guestsPanel = guestsPanel.gameObject;
            view.rulesText = rulesText;
            view.guestList = guestList;
            view.guestRowPrefab = prefabs.GuestRow;
            view.filter = guestFilter;
            view.communitiesTab = communitiesTab;
            view.communitiesTabImage = communitiesTab.GetComponent<Image>();
            view.communitiesPanel = communitiesPanel.gameObject;
            view.communitiesText = communitiesText;
            view.backButton = back;
            return view;
        }
    }
}

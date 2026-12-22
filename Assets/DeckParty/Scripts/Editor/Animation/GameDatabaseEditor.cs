using DeckParty.Core;
using DeckParty.UI;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// The Game Database inspector (Deck Party > Select Game Database): the stream art (viewer emojis, multiplayer emotes,
    /// Deplatform / Server Down images, community icons), the platforms (animated logos), one compact row
    /// per streamer with their platform and quotes, and one row per viewer with search and filters, the sprite (always the
    /// fallback), the round chat avatar, an optional Character Prefab and Animator Controller (which override the sprite),
    /// framing, and a checklist of the animation states the game looks for.
    /// </summary>
    [CustomEditor(typeof(GameDatabase))]
    internal sealed partial class GameDatabaseEditor : Editor
    {
        enum Filter
        {
            All,
            MissingArt,
            HasAction,
            Animated,
        }

        /// <summary>The stream art fields, drawn in their own section (and left out of the generic list at the bottom).</summary>
        static readonly string[] s_StreamArt =
        {
            "viewerEmojis", "emotes", "communityIcons",
        };

        /// <summary>Fields drawn elsewhere or no longer used (the V5 Stream Chat window replaced the chat bubble and its tail).</summary>
        static readonly string[] s_Hidden =
        {
            "chatBubble", "chatBubbleTail", "chatBubbleTint", "platforms", "noStreamerPlatform",
            "mainMenuBackgrounds", "mainMenuBackgroundSeconds", "mainMenuBackgroundDim",
            // The chat footer picture was removed (the footer band now only holds the near-deplatform warning).
            "chatFooterImage",
            // 2026-12-08: Deplatform and Server Down show only their text banner (the pictures are kept in the asset, unused).
            "deplatformImage", "serverDownImage",
            // Drawn next to each emote in Stream Art.
            "emoteUnlocks",
            // Drawn in the Special Event section (2026-11-26).
            "auctionRiskImage", "auctionShieldImage", "auctionBanner",
            // Drawn at the top of the Streamers section (2026-12-20).
            "algorithmPortrait",
        };

        string m_Search = string.Empty;
        Filter m_Filter;
        bool m_ShowMainMenu = true;
        bool m_ShowStreamArt = true;
        bool m_ShowIcons = true;

        /// <summary>The UI Skin's icon slots used by the stream and the shop (names and descriptions: SkinSlotGuide).</summary>
        static readonly SkinSlot[] s_UiIcons =
        {
            // In the UI Skin inspector's order: resources, menu bar, stream, shop, players.
            SkinSlot.IconCash,
            SkinSlot.IconInfluence,
            SkinSlot.IconTrouble,
            SkinSlot.IconStar,
            SkinSlot.IconCancel,
            SkinSlot.IconNight,
            SkinSlot.IconDoor,
            SkinSlot.IconAudience,
            SkinSlot.IconMenu,
            SkinSlot.IconTimer,
            SkinSlot.IconCommunityBeats,
            SkinSlot.IconAddViewer,
            SkinSlot.IconEndStream,
            SkinSlot.AvatarRing,
            SkinSlot.IconAction,
            SkinSlot.IconCheck,
            SkinSlot.IconClose,
            SkinSlot.IconCopied,
            SkinSlot.IconGoLive,
            SkinSlot.IconGoLiveReady,
            SkinSlot.IconRemoveViewer,
            SkinSlot.IconCrown,
            SkinSlot.IconMute,
            SkinSlot.IconPlayersTitle,
        };

        /// <summary>The UI Skin's frames and bases of the stream (art and colour), drawn under the icons.</summary>
        static readonly SkinSlot[] s_UiFrames =
        {
            SkinSlot.FrameNight,
            SkinSlot.FrameCash,
            SkinSlot.FrameInfluence,
            SkinSlot.FrameStars,
            SkinSlot.FrameAudience,
            SkinSlot.FrameMenu,
            // 2026-12-09: the main buttons' own backgrounds and pressed looks (the bases under them were removed).
            SkinSlot.AddViewerButton,
            SkinSlot.AddViewerPressed,
            SkinSlot.EndStreamButton,
            SkinSlot.EndStreamPressed,
        };
        bool m_ShowPlatforms = true;
        bool m_ShowViewers = true;
        bool m_ShowStreamers = true;
        bool m_ShowSpecialEvent = true;
        int m_Expanded = -1;
        int m_ExpandedStreamer = -1;
        int m_ExpandedPlatform = -1;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var db = (GameDatabase)target;

            EditorGUILayout.HelpBox(
                "Each viewer shows its Portrait sprite unless it has a Character Prefab or Animator Controller, which animate instead. " +
                "States the game plays: Idle (no action) or Idle_Pre_Active / Active / Idle_Post_Active (with an action), Score, and optional Enter, Exit, Hit, Celebrate. " +
                "Deck Party > Art > Validate Character Animations checks everything.", MessageType.Info);

            m_ShowMainMenu = EditorGUILayout.Foldout(m_ShowMainMenu, $"Main Menu Backgrounds ({db.mainMenuBackgrounds.Count}: plain white when empty)", true, EditorStyles.foldoutHeader);
            if (m_ShowMainMenu) DrawMainMenuBackgrounds();

            EditorGUILayout.Space(8);
            m_ShowStreamArt = EditorGUILayout.Foldout(m_ShowStreamArt, "Stream Art (emojis, emotes, stream endings, community icons)", true, EditorStyles.foldoutHeader);
            if (m_ShowStreamArt) DrawStreamArt();

            EditorGUILayout.Space(8);
            m_ShowIcons = EditorGUILayout.Foldout(m_ShowIcons, "UI Icons (stream and shop)", true, EditorStyles.foldoutHeader);
            if (m_ShowIcons) DrawUiIcons(db);

            EditorGUILayout.Space(8);
            m_ShowPlatforms = EditorGUILayout.Foldout(m_ShowPlatforms, $"Platforms ({db.platforms.Count}: animated logos)", true, EditorStyles.foldoutHeader);
            if (m_ShowPlatforms) DrawPlatforms(db);

            EditorGUILayout.Space(8);
            m_ShowStreamers = EditorGUILayout.Foldout(m_ShowStreamers, $"Streamers ({db.streamers.Count})", true, EditorStyles.foldoutHeader);
            if (m_ShowStreamers) DrawStreamers(db);

            EditorGUILayout.Space(8);
            m_ShowViewers = EditorGUILayout.Foldout(m_ShowViewers, $"Viewers ({GuestCatalog.Roster.Count} in the roster; the 2 special event cards are in their own section below)", true, EditorStyles.foldoutHeader);
            if (m_ShowViewers) DrawViewers(db);

            EditorGUILayout.Space(8);
            m_ShowSpecialEvent = EditorGUILayout.Foldout(m_ShowSpecialEvent, "Special Event: Hidden Auction (multiplayer; its 2 cards and reward pictures)", true, EditorStyles.foldoutHeader);
            if (m_ShowSpecialEvent) DrawSpecialEvent(db);

            EditorGUILayout.Space(8);
            var excluded = new System.Collections.Generic.List<string> { "m_Script", "guests", "streamers" };
            excluded.AddRange(s_StreamArt);
            excluded.AddRange(s_Hidden);
            DrawPropertiesExcluding(serializedObject, excluded.ToArray());
            serializedObject.ApplyModifiedProperties();
        }

        void DrawMainMenuBackgrounds()
        {
            EditorGUILayout.HelpBox(
                "The images behind every main menu screen, shown in list order and fading from one to the next (one image just stays). " +
                "Select images in the Project window and drag them onto the list. Author them at 21:9 (e.g. 2520x1080) and keep anything important " +
                "inside the central 16:9: they always fill the screen, so other shapes get cropped. Images in Art/Backgrounds import as sprites automatically. " +
                "With no images the background is plain white and the menu's text turns dark. Stream setups (Venues) don't affect this.", MessageType.None);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mainMenuBackgrounds"), new GUIContent("Images"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mainMenuBackgroundSeconds"), new GUIContent("Seconds Per Image"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("mainMenuBackgroundDim"), new GUIContent("Darken Images"));
            }
        }

        void DrawStreamArt()
        {
            EditorGUILayout.HelpBox(
                "Viewer Emojis: animated emoji prefabs per mood (see their own box). Emotes: slice the sheet (Sprite Mode Multiple), select every slice in the Project window and drag them onto the list. " +
                "Stream Endings show full-screen when a stream gets deplatformed or the server goes down. " +
                "Community Icons appear on cards, shop tiles, tooltips, inside text and on the Community Beats chips. " +
                "The resource icons (Cash, Influence, Deplatform Risk, Trophies) and the button icons live in the UI Skin: IconCash, IconInfluence, IconTrouble, " +
                "IconStar, and IconAddViewer, IconEndStream, IconAudience, IconMenu, IconAction, IconGoLive, IconClose, IconNight.", MessageType.None);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                foreach (var name in s_StreamArt)
                {
                    var property = serializedObject.FindProperty(name);
                    if (property == null) continue;
                    if (name == "viewerEmojis") DrawViewerEmojis(property);
                    else if (name == "communityIcons") DrawCommunityIcons(property);
                    else EditorGUILayout.PropertyField(property, true);
                    if (name == "emotes") DrawEmoteUnlocks();
                }
            }
        }

        bool m_ShowEmoteUnlocks = true;

        /// <summary>
        /// Each emote's unlock condition, next to its picture (or its text while there are no sprites): None = players have it
        /// from the start, an achievement = locked until it unlocks.
        /// </summary>
        void DrawEmoteUnlocks()
        {
            var db = (GameDatabase)target;
            int count = Networking.Emotes.Count;
            var list = serializedObject.FindProperty("emoteUnlocks");
            if (list == null) return;
            if (list.arraySize < count)
            {
                serializedObject.ApplyModifiedProperties();
                Undo.RecordObject(db, "Emote unlock conditions");
                db.EnsureEmoteUnlocks();
                EditorUtility.SetDirty(db);
                serializedObject.Update();
                list = serializedObject.FindProperty("emoteUnlocks");
            }

            m_ShowEmoteUnlocks = EditorGUILayout.Foldout(m_ShowEmoteUnlocks, $"Emote Unlock Conditions ({count})", true);
            if (!m_ShowEmoteUnlocks) return;
            EditorGUILayout.LabelField("None = every player has it. An achievement = locked (dimmed in the emote bar) until it unlocks.", EditorStyles.miniLabel);
            for (int i = 0; i < count && i < list.arraySize; i++)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    var sprite = Networking.Emotes.SpriteAt(i);
                    var preview = sprite != null ? AssetPreview.GetAssetPreview(sprite) : null;
                    if (preview != null) GUILayout.Label(preview, GUILayout.Width(24), GUILayout.Height(24));
                    else GUILayout.Label(Networking.Emotes.TextAt(i), GUILayout.Width(60));
                    var rect = EditorGUILayout.GetControlRect();
                    AchievementIdDrawer.Popup(rect, list.GetArrayElementAtIndex(i), new GUIContent($"Emote {i + 1}"));
                }
            }
        }

        /// <summary>
        /// The stream and shop icons, edited in place on the UI Skin asset (Game Database > Skin): drop a sprite on a slot
        /// to replace its placeholder.
        /// </summary>
        void DrawUiIcons(GameDatabase db)
        {
            if (db.skin == null)
            {
                EditorGUILayout.HelpBox("No UI Skin assigned (the Skin field below). Run Deck Party > Setup > Build Everything.", MessageType.Warning);
                return;
            }
            EditorGUILayout.HelpBox(
                "The UI Skin's icons for the stream and the shop (hover a name to see where it shows). Deck Party > Select UI Skin " +
                "lists every UI Skin entry with a description and a Find button. Drop a sprite on a slot to replace the built-in " +
                "placeholder: white placeholders are tinted by the game, your own art keeps its colours.",
                MessageType.None);
            db.skin.EnsureAllSlots();
            var skin = new SerializedObject(db.skin);
            var entries = skin.FindProperty("entries");
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                foreach (var slot in s_UiIcons)
                {
                    var entry = FindSkinEntry(entries, slot);
                    if (entry == null) continue;
                    var info = SkinSlotGuide.Get(slot);
                    EditorGUILayout.PropertyField(entry.FindPropertyRelative("sprite"), new GUIContent(info.Name, info.Where));
                }
            }

            EditorGUILayout.LabelField("Frames and button backgrounds", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("The rounded frames around the menu bar's icons, and the backgrounds of Add Viewer and End the " +
                                       "Stream (at rest and held down) with where their icon sits. Tick Colour to give one its own " +
                                       "colour (it tints the built-in shape too).",
                EditorStyles.wordWrappedMiniLabel);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                foreach (var slot in s_UiFrames)
                {
                    var entry = FindSkinEntry(entries, slot);
                    if (entry == null) continue;
                    var info = SkinSlotGuide.Get(slot);
                    EditorGUILayout.PropertyField(entry.FindPropertyRelative("sprite"), new GUIContent(info.Name, info.Where));
                    var overrideColour = entry.FindPropertyRelative("overrideColor");
                    var colour = entry.FindPropertyRelative("color");
                    using (new EditorGUI.IndentLevelScope())
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.PropertyField(overrideColour, new GUIContent("Colour", "Ticked: the colour beside it. Unticked: the built-in colour."));
                        EditorGUI.BeginChangeCheck();
                        var picked = EditorGUILayout.ColorField(GUIContent.none, colour.colorValue, true, true, false);
                        if (EditorGUI.EndChangeCheck())
                        {
                            colour.colorValue = picked;
                            overrideColour.boolValue = true;
                        }
                    }
                    if (MainButtonSkin.MovesIcon(slot))
                        using (new EditorGUI.IndentLevelScope())
                            UISkinEditor.DrawIconOffset(entry, MainButtonSkin.IsPressedSlot(slot));
                }
            }
            if (skin.ApplyModifiedProperties()) db.skin.NotifyChanged();
        }

        static SerializedProperty FindSkinEntry(SerializedProperty entries, SkinSlot slot)
        {
            for (int i = 0; i < entries.arraySize; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("slot").intValue == (int)slot) return entry;
            }
            return null;
        }

        /// <summary>One icon slot per community in the game (retired communities keep their icons, hidden).</summary>
        static void DrawCommunityIcons(SerializedProperty list)
        {
            EditorGUILayout.LabelField("Community Icons", EditorStyles.boldLabel);
            for (int i = 0; i < list.arraySize; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                var community = (Community)element.FindPropertyRelative("community").intValue;
                if (Communities.IsRetired(community)) continue;
                string label = Loc.EnglishRaw($"community.{community}.name");
                EditorGUILayout.PropertyField(element.FindPropertyRelative("icon"), new GUIContent(string.IsNullOrEmpty(label) ? community.ToString() : label));
            }
        }

        /// <summary>
        /// One block per satirical platform: the placeholder colours and the animated logo's sprites, placement and timing, each
        /// labelled with what it means on that platform (unused slots are hidden).
        /// </summary>
        void DrawPlatforms(GameDatabase db)
        {
            if (db.platforms == null || db.platforms.Count == 0)
            {
                EditorGUILayout.HelpBox("No platforms yet. Run Deck Party > Setup > Build Everything to add one entry per platform.", MessageType.Warning);
                return;
            }
            EditorGUILayout.HelpBox(
                "Each streamer streams on one of these platforms (Streamers > Platform). The platform only picks the animated logo at the top-left of the " +
                "stream and shop: colours and buttons are the same on every platform. Empty sprite slots use simple built-in shapes (tinted with the " +
                "Placeholder Colours), so every logo animates before " +
                "you add art. Placement points are fractions of the logo box (0,0 bottom-left, 1,1 top-right). Changes show next game.", MessageType.None);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("noStreamerPlatform"), new GUIContent("No Streamer Platform"));

            var platforms = serializedObject.FindProperty("platforms");
            for (int i = 0; i < platforms.arraySize && i < db.platforms.Count; i++)
            {
                var art = db.platforms[i];
                if (art == null) continue;
                var element = platforms.GetArrayElementAtIndex(i);
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        var preview = art.logo != null ? AssetPreview.GetAssetPreview(art.logo) : null;
                        GUILayout.Label(preview != null ? preview : Texture2D.grayTexture, GUILayout.Width(40), GUILayout.Height(40));
                        using (new EditorGUILayout.VerticalScope())
                        {
                            int users = db.streamers.FindAll(s => s != null && s.platform == art.platform).Count;
                            EditorGUILayout.LabelField(ObjectNames.NicifyVariableName(art.platform.ToString()), $"{users} streamer{(users == 1 ? "" : "s")}", EditorStyles.boldLabel);
                            using (new EditorGUILayout.HorizontalScope())
                            {
                                EditorGUILayout.PropertyField(element.FindPropertyRelative("accent"), new GUIContent("Placeholder Colours",
                                    "Colours of the built-in placeholder logo, used only while the logo has no sprite."));
                                EditorGUILayout.PropertyField(element.FindPropertyRelative("accentContent"), GUIContent.none, GUILayout.Width(60));
                            }
                        }
                        if (GUILayout.Button(m_ExpandedPlatform == i ? "Less" : "Logo...", GUILayout.Width(90), GUILayout.Height(38)))
                            m_ExpandedPlatform = m_ExpandedPlatform == i ? -1 : i;
                    }
                    if (m_ExpandedPlatform != i) continue;

                    var slots = new[] { "logo", "partA", "partB", "partC" };
                    for (int slot = 0; slot < slots.Length; slot++)
                    {
                        string label = PlatformArt.PartLabel(art.platform, slot);
                        if (label != null) EditorGUILayout.PropertyField(element.FindPropertyRelative(slots[slot]), new GUIContent(label));
                    }
                    foreach (var field in new[] { "pointA", "pointB", "partSize", "travel" })
                    {
                        string label = PlatformArt.ValueLabel(art.platform, field);
                        if (label != null) EditorGUILayout.PropertyField(element.FindPropertyRelative(field), new GUIContent(label));
                    }
                    EditorGUILayout.PropertyField(element.FindPropertyRelative("size"), new GUIContent("Logo Box Size (px)"));
                    EditorGUILayout.PropertyField(element.FindPropertyRelative("speed"), new GUIContent("Speed"));
                    EditorGUILayout.PropertyField(element.FindPropertyRelative("rest"), new GUIContent(art.platform == StreamPlatform.Lookout ? "Hold At Centre (s)" : "Rest Between Loops (s)"));
                    if (GUILayout.Button("Reset Placement and Timing"))
                    {
                        serializedObject.ApplyModifiedProperties();
                        Undo.RecordObject(target, "Reset Platform");
                        var defaults = PlatformArt.CreateDefault(art.platform);
                        art.size = defaults.size;
                        art.pointA = defaults.pointA;
                        art.pointB = defaults.pointB;
                        art.partSize = defaults.partSize;
                        art.travel = defaults.travel;
                        art.speed = defaults.speed;
                        art.rest = defaults.rest;
                        EditorUtility.SetDirty(target);
                        serializedObject.Update();
                    }
                }
            }
        }

        void DrawStreamers(GameDatabase db)
        {
            // The Algorithm (2026-12-20): the opponent on the right of the select screen when you play alone or together.
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    var preview = db.algorithmPortrait != null ? AssetPreview.GetAssetPreview(db.algorithmPortrait) : null;
                    GUILayout.Label(preview != null ? preview : Texture2D.grayTexture, GUILayout.Width(40), GUILayout.Height(40));
                    using (new EditorGUILayout.VerticalScope())
                    {
                        EditorGUILayout.LabelField("The Algorithm", db.algorithmPortrait != null ? "[sprite]" : "[placeholder: gold \"A\"]", EditorStyles.boldLabel);
                        EditorGUILayout.PropertyField(serializedObject.FindProperty("algorithmPortrait"), new GUIContent("Picture"));
                    }
                }
                EditorGUILayout.LabelField("Shown on the right of Select Your Streamer in Puzzles, Endless, Versus the AI and Co-Op Endless.", EditorStyles.miniLabel);
            }

            if (db.streamers.Count == 0)
            {
                EditorGUILayout.HelpBox("No streamers yet. Run Deck Party > Setup > Build Everything to add one entry per streamer.", MessageType.Warning);
                return;
            }
            // New streamers (and unlock conditions, 2026-11-18) get their entries straight away, so edits here always apply.
            bool missing = false;
            foreach (var type in StreamerCatalog.WithArt)
            {
                var art = db.GetStreamerArt(type);
                if (art == null || !art.unlockSeeded) missing = true;
            }
            if (missing)
            {
                serializedObject.ApplyModifiedProperties();
                Undo.RecordObject(db, "Add streamers");
                db.EnsureAllStreamers();
                EditorUtility.SetDirty(db);
                serializedObject.Update();
            }

            EditorGUILayout.HelpBox(
                "Quotes show under the streamer on the Select Your Streamer screen: one is picked at random each time they're highlighted. " +
                "Use + to add lines; they appear exactly as typed in every language. Unlock Condition: None = playable from the start; an " +
                "achievement = locked until it's earned (Deck Party > Achievements and Unlocks Tester lets you try it).", MessageType.None);

            var streamers = serializedObject.FindProperty("streamers");
            for (int i = 0; i < streamers.arraySize && i < db.streamers.Count; i++)
            {
                var art = db.streamers[i];
                if (art == null) continue;
                DrawStreamerRow(art, streamers.GetArrayElementAtIndex(i), i);
            }
        }

        void DrawStreamerRow(StreamerArt art, SerializedProperty element, int index)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    var preview = art.portrait != null ? AssetPreview.GetAssetPreview(art.portrait) : null;
                    GUILayout.Label(preview != null ? preview : Texture2D.grayTexture, GUILayout.Width(40), GUILayout.Height(40));

                    using (new EditorGUILayout.VerticalScope())
                    {
                        var info = StreamerCatalog.Get(art.type);
                        bool tutorialOnly = StreamerCatalog.IsTutorialOnly(art.type);
                        string badge = art.IsAnimated ? "  [animated]" : art.portrait != null ? "  [sprite]" : "  [placeholder]";
                        if (tutorialOnly) badge += "  [tutorial only]";
                        else if (!string.IsNullOrEmpty(art.unlockAchievement)) badge += "  [locked]";
                        int quoteCount = art.quotes != null ? art.quotes.FindAll(q => !string.IsNullOrWhiteSpace(q)).Count : 0;
                        EditorGUILayout.LabelField(art.name + badge, $"{info.Kind} power  -  {quoteCount} quote{(quoteCount == 1 ? "" : "s")}", EditorStyles.boldLabel);
                        EditorGUILayout.PropertyField(element.FindPropertyRelative("portrait"), new GUIContent("Portrait"));
                        // The Student only plays the tutorial: it's never on the select screen, so it has no unlock condition.
                        if (tutorialOnly) EditorGUILayout.LabelField("Plays the Puzzles tutorial only (never on the select screen).", EditorStyles.miniLabel);
                        else EditorGUILayout.PropertyField(element.FindPropertyRelative("unlockAchievement"), new GUIContent("Unlock Condition"));
                        EditorGUILayout.PropertyField(element.FindPropertyRelative("platform"), new GUIContent("Platform (logo, buttons)"));
                    }
                    if (GUILayout.Button(m_ExpandedStreamer == index ? "Less" : "More...", GUILayout.Width(90), GUILayout.Height(38)))
                        m_ExpandedStreamer = m_ExpandedStreamer == index ? -1 : index;
                }

                EditorGUILayout.PropertyField(element.FindPropertyRelative("quotes"), new GUIContent("Quotes (one at random)"), true);

                if (m_ExpandedStreamer != index) return;
                EditorGUILayout.PropertyField(element.FindPropertyRelative("venue"), new GUIContent("Stream Setup (background)"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("color"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("characterPrefab"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("animatorController"));
                EditorGUILayout.LabelField("States: Idle, Select (picked), Anxious (one risk from being deplatformed), optional Hit and Celebrate (facecam).", EditorStyles.miniLabel);
            }
        }

        void DrawViewers(GameDatabase db)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                m_Search = EditorGUILayout.TextField(m_Search, EditorStyles.toolbarSearchField);
                m_Filter = (Filter)EditorGUILayout.EnumPopup(m_Filter, GUILayout.Width(110));
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("Communities: tick any number per viewer (Nothing = no community). Edits apply straight away.", EditorStyles.miniLabel);
                if (GUILayout.Button("Reset All Communities", GUILayout.Width(170)) &&
                    EditorUtility.DisplayDialog("Reset communities", "Put every viewer back on the built-in communities (the V5 card table)? Your community edits are lost.", "Reset", "Cancel"))
                {
                    serializedObject.ApplyModifiedProperties();
                    Undo.RecordObject(target, "Reset Communities");
                    db.ResetCommunitiesToDefaults();
                    EditorUtility.SetDirty(target);
                    serializedObject.Update();
                }
            }

            EditorGUILayout.LabelField("Only the current roster is listed (put-aside viewers such as Degen Dog, and the Bot token, keep their art " +
                                       "in the database, hidden). Only the communities in the game can be ticked.", EditorStyles.wordWrappedMiniLabel);

            var guests = serializedObject.FindProperty("guests");
            for (int i = 0; i < guests.arraySize && i < db.guests.Count; i++)
            {
                var art = db.guests[i];
                if (art == null || !GuestCatalog.InRoster(art.type) || !Matches(art)) continue;
                var element = guests.GetArrayElementAtIndex(i);
                DrawRow(art, element, i);
            }
        }

        /// <summary>
        /// The hidden auction (2026-11-26): its two special cards (never sold in a shop or set; art and communities like any
        /// viewer) and the pictures of its two other rewards, "+2 Risk for everyone else" and "+2 Shield for you".
        /// </summary>
        void DrawSpecialEvent(GameDatabase db)
        {
            EditorGUILayout.HelpBox(
                "Competitive multiplayer only (online Take Turns, Free For All, 2v2 and Couch Competitive), once a match, after the first Trophy viewer " +
                "has been bought: each shop has a 10% chance to open a hidden auction for one of four rewards. Everyone bids Cash in secret; the highest " +
                "bid pays and wins, the others keep their Cash. Rules: Core/SpecialEvents.cs. Two rewards are the cards below (they only come from the " +
                "auction); the other two are timed effects whose pictures you set here (square art, shown up to 220 px). Empty pictures fall back to the " +
                "Deplatform Risk and Shield icons.", MessageType.None);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("auctionRiskImage"), new GUIContent("+2 Risk For Everyone Else (picture)"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("auctionShieldImage"), new GUIContent("+2 Shield For You (picture)"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("auctionBanner"), new GUIContent("Pop-up Banner (optional)"));
            }

            var guests = serializedObject.FindProperty("guests");
            bool any = false;
            for (int i = 0; i < guests.arraySize && i < db.guests.Count; i++)
            {
                var art = db.guests[i];
                if (art == null || !GuestCatalog.IsSpecial(art.type)) continue;
                any = true;
                DrawRow(art, guests.GetArrayElementAtIndex(i), i);
            }
            if (!any)
                EditorGUILayout.HelpBox("The special cards have no entries yet: run Deck Party > Setup > Build Everything (or Rebuild) once.", MessageType.Warning);
        }

        /// <summary>
        /// A multi-select of the communities in the game only. Ticks of retired communities stay saved in the mask (hidden),
        /// so nothing is lost if they come back; the rules ignore them.
        /// </summary>
        static void CommunityMaskField(SerializedProperty property)
        {
            var active = Communities.All;
            var names = new string[active.Length];
            for (int i = 0; i < active.Length; i++) names[i] = ObjectNames.NicifyVariableName(Loc.EnglishRaw($"community.{active[i]}.name") ?? active[i].ToString());

            int stored = property.intValue;
            int shown = 0;
            for (int i = 0; i < active.Length; i++)
                if ((stored & (1 << (int)active[i])) != 0) shown |= 1 << i;

            EditorGUI.BeginChangeCheck();
            int picked = EditorGUILayout.MaskField(new GUIContent("Communities"), shown, names);
            if (!EditorGUI.EndChangeCheck()) return;

            int result = stored & ~(int)Communities.ActiveMask;
            for (int i = 0; i < active.Length; i++)
                if ((picked & (1 << i)) != 0) result |= 1 << (int)active[i];
            property.intValue = result;
        }

        bool Matches(GuestArt art)
        {
            if (!string.IsNullOrEmpty(m_Search) && (art.name ?? string.Empty).IndexOf(m_Search, System.StringComparison.OrdinalIgnoreCase) < 0) return false;
            switch (m_Filter)
            {
                case Filter.MissingArt: return art.portrait == null && !art.IsAnimated;
                case Filter.HasAction: return GuestCatalog.Get(art.type).HasAbility;
                case Filter.Animated: return art.IsAnimated;
                default: return true;
            }
        }

        void DrawRow(GuestArt art, SerializedProperty element, int index)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    var preview = art.portrait != null ? AssetPreview.GetAssetPreview(art.portrait) : null;
                    GUILayout.Label(preview != null ? preview : Texture2D.grayTexture, GUILayout.Width(40), GUILayout.Height(40));

                    using (new EditorGUILayout.VerticalScope())
                    {
                        var info = GuestCatalog.Get(art.type);
                        bool borrowsArt = GuestCatalog.TryGetVariantOf(art.type, out var original) && art.portrait == null && art.avatar == null && !art.IsAnimated;
                        string badge = art.IsAnimated ? "  [animated]" : art.portrait != null ? "  [sprite]"
                            : borrowsArt ? "  [shows " + GuestCatalog.Get(original).Name + "'s art]" : "  [placeholder]";
                        string kind = GuestCatalog.IsToken(art.type) ? "Bots token (never bought)" : GuestCatalog.IsSpecial(art.type) ? "special event card (auction only)" : info.HasAbility ? "action: " + info.AbilityName : "no action";
                        EditorGUILayout.LabelField(art.name + badge, kind, EditorStyles.boldLabel);
                        EditorGUILayout.PropertyField(element.FindPropertyRelative("portrait"), new GUIContent("Portrait (fallback)"));
                        EditorGUILayout.PropertyField(element.FindPropertyRelative("avatar"), new GUIContent("Avatar (head, chat circle)"));
                        if (!GuestCatalog.IsToken(art.type)) CommunityMaskField(element.FindPropertyRelative("communities"));
                    }
                    if (GUILayout.Button(m_Expanded == index ? "Less" : "Animation...", GUILayout.Width(90), GUILayout.Height(38)))
                        m_Expanded = m_Expanded == index ? -1 : index;
                }

                if (m_Expanded != index) return;
                if (art.avatar == null)
                {
                    EditorGUILayout.LabelField("No Avatar sprite: the chat circle shows the portrait, zoomed in on the head with these:", EditorStyles.miniLabel);
                    EditorGUILayout.PropertyField(element.FindPropertyRelative("avatarZoom"));
                    EditorGUILayout.PropertyField(element.FindPropertyRelative("avatarOffset"));
                }
                EditorGUILayout.PropertyField(element.FindPropertyRelative("characterPrefab"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("animatorController"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("framingZoom"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("framingOffset"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("tint"));

                var required = CharacterAnimationTools.RequiredStates(art.type);
                var names = new System.Text.StringBuilder("Needs: ");
                foreach (var state in required) names.Append(CharacterAnimDriver.StateName(state)).Append("  ");
                EditorGUILayout.LabelField(names.ToString(), EditorStyles.miniLabel);
                if (art.IsAnimated)
                {
                    var missing = CharacterAnimationTools.MissingStates(art);
                    EditorGUILayout.LabelField(missing.Count == 0 ? "All required states found." : "Missing: " + string.Join(", ", missing),
                        missing.Count == 0 ? EditorStyles.miniLabel : EditorStyles.miniBoldLabel);
                }

                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Create Override Controller"))
                    {
                        serializedObject.ApplyModifiedProperties();
                        Undo.RecordObject(target, "Create Override Controller");
                        var controller = CharacterAnimationTools.CreateOverride(art);
                        EditorUtility.SetDirty(target);
                        EditorGUIUtility.PingObject(controller);
                        serializedObject.Update();
                    }
                    if (GUILayout.Button("Clear Animation"))
                    {
                        element.FindPropertyRelative("characterPrefab").objectReferenceValue = null;
                        element.FindPropertyRelative("animatorController").objectReferenceValue = null;
                    }
                }
            }
        }
    }
}

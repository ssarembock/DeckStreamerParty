using System;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// UI Skin sections added 2026-12-05: the Puzzles map, the tutorial, the next stream pop-up and the Players panel alerts.
    /// Each lists its settings with their tooltips (hover a label), and has a reset button.
    /// </summary>
    internal sealed partial class UISkinEditor
    {
        const string PuzzleMapHelp =
            "Single Player > Puzzles: the level map. The levels sit on a dotted road, your streamer walks between them, and the " +
            "selected level's card shows its stars and Play. The levels themselves (order, map positions, pictures, star goals) are " +
            "in Resources/PuzzleLibrary.asset (Deck Party > Progression Tester > Select Puzzle Library). The Random Mix level's card " +
            "also shows your win streak (Random Mix win streak below). Since 2026-12-18 the map is split into areas (The Basement, " +
            "The Studio Apartment, The Big Leagues, The Afterparty): one shows at a time and the map slides to the next with a " +
            "banner. Each area's road ends at a map icon leading to the next area and starts at one leading back (2026-12-19: no " +
            "tabs). Each area's background (picture, colours, accent, gate icon) is in " +
            "Areas below; the areas themselves (names, which levels) are in the Puzzle Library. Changes show on an open map.";

        const string TutorialHelp =
            "The Puzzles tutorial's guidance in the Game scene: the panel explaining each step, the spotlight dimming everything but " +
            "what to press, the pulsing ring and arrow, and the Next / Skip buttons. Marked cards are the extra rings (with the " +
            "community icon) round every Hype Man in the shop on the Hype Men step. The words are in the strings CSV (tutorial.*).";

        const string ViewerPopUpHelp =
            "Every viewer's hover pop-up (shop cards, chat avatars, the Audience, How to Play): an action's name and an effect's " +
            "name are bold titles with the explanation underneath. Actions are the viewers with a button (the action icon in front, " +
            "UI Skin > Action button icon); effects work on their own (Safe-House, Viral Moment...). A number in brackets, like (3), " +
            "can change with the player's communities: on a viewer in chat it shows the value right now, in Changed Colour when it " +
            "isn't the card's normal value. The names and explanations are in the strings CSV (char.<viewer>.action / .effect / .desc).";

        const string ViewerFilterHelp =
            "Main menu > How to Play > Viewers: the shop's filter (All, each community, Risk, Shield, Trophies, Has Active) above the " +
            "list of every viewer. It is the same control as in the shop and takes the shop's colours (Site Colours > Shop) unless you " +
            "pick another panel here. The funnel icon is the Shop Filter entry (Shop section); Has Active uses the Action button icon " +
            "entry. Changes show the next time the tab opens.";

        const string StreamPopUpHelp =
            "The pop-up when a stream starts: the menu bar's stream icon and the count rolling over (\"9/20\" then the 9 slides up " +
            "and out as the 10 slides in). The card behind it is the game's banner (its colours follow the banner).";

        const string StreamAlertHelp =
            "Multiplayer's Players panel (left column): when another player's stream ends Deplatformed or Server Down, an alert " +
            "drops in at the top of the panel; then its words fade where they are and only its icon flies to the player's card. " +
            "The card shakes slightly while the icon is added after Cash / Influence / Trophies, and DEPLATFORMED / SERVER DOWN " +
            "shows left of it over those icons for Reason Seconds, then fades to reveal them. The icon stays until their next " +
            "stream starts. " +
            "The badge icons are the entries Deplatformed / Server Down badge icon (Players section below). " +
            "Since 2026-12-08 a streamer active works the same way: when another player uses theirs, an alert with the active's " +
            "name pops up just above their card and its icon (the Action button icon entry) flies into the card's icon row, where " +
            "it stays through that shop and their next stream. Your own uses get the icon without the alert. Alert switches " +
            "both alerts off (the badges still show).";

        const string DonationHelp =
            "In a stream, when a Hype Man brings guests in and they score on arrival: their takes fly up to the menu bar as at " +
            "the end of a stream, and the panel at the bottom of the Stream Chat (the \"one more Risk\" warning) becomes a donation " +
            "alert for a moment: the guests' faces and what they donated on top, the streamer on the left and \"Thanks for the " +
            "Donation!\" underneath. Then it fades away. While the \"one more Risk\" warning is up, the warning stays and only the " +
            "takes fly up (2026-12-08); if the warning comes up during a donation, the panel goes back to it. It doesn't shake " +
            "while it shows. The pause before each guest comes in, and before DEPLATFORMED, are in the FX Library (Pacing).";

        bool m_ShowPuzzleMap;
        bool m_ShowTutorial;
        bool m_ShowStreamPopUp;
        bool m_ShowStreamAlerts;
        bool m_ShowViewerFilter;
        bool m_ShowDonation;
        bool m_ShowViewerPopUps;

        void DrawPuzzleSections()
        {
            // The reset keeps the level icons (they're pictures, not part of the built-in look).
            DrawLook(ref m_ShowPuzzleMap, "puzzleMap", "Puzzles map", PuzzleMapHelp, skin =>
            {
                var icons = skin.puzzleMap != null ? skin.puzzleMap.setIcons : null;
                var areas = skin.puzzleMap != null ? skin.puzzleMap.areas : null;
                skin.puzzleMap = new PuzzleMapLook();
                if (icons != null) skin.puzzleMap.setIcons = icons;
                // The areas' backgrounds too (2026-12-18).
                if (areas != null) skin.puzzleMap.areas = areas;
            }, () =>
            {
                DrawAreas();
                DrawLevelIcons();
            });
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowTutorial, "tutorial", "Tutorial", TutorialHelp, skin => skin.tutorial = new TutorialLook());
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowStreamPopUp, "streamPopUp", "Next stream pop-up", StreamPopUpHelp, skin => skin.streamPopUp = new StreamPopUpLook());
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowStreamAlerts, "streamAlerts", "Players panel alerts (Deplatformed / Server Down / actives)", StreamAlertHelp,
                skin => skin.streamAlerts = new StreamAlertLook());
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowViewerFilter, "viewerFilter", "How to Play viewer filter", ViewerFilterHelp,
                skin => skin.viewerFilter = new ViewerFilterLook());
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowDonation, "donation", "Donation pop-up (Hype Men)", DonationHelp, skin => skin.donation = new DonationLook());
            EditorGUILayout.Space(6);
            DrawLook(ref m_ShowViewerPopUps, "viewerPopUps", "Viewer pop-ups (action and effect names)", ViewerPopUpHelp,
                skin => skin.viewerPopUps = new ViewerPopUpLook());
        }

        /// <summary>
        /// Puzzles map > Level icons (2026-12-05): one row per character set on the map (from the Puzzle Library), with a
        /// picture field. A set with a picture shows it on its node instead of the level number.
        /// </summary>
        void DrawLevelIcons()
        {
            var skin = (UISkin)target;
            var look = skin.puzzleMap;
            if (look == null) return;
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Level icons", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("A picture for each character set's node on the map, shown instead of the level's number (the " +
                                    "tutorial uses Tutorial Icon above). Empty = the number (a bonus level: the star). Keep colours " +
                                    "off tints the picture with Node Text (for white silhouettes).", MessageType.None);
            var library = PuzzleLibrary.Current;
            int number = 0;
            for (int i = 0; library != null && i < library.Count; i++)
            {
                var level = library.At(i);
                // The Custom Game's node uses Custom Icon above.
                if (level == null || level.tutorial || level.custom) continue;
                number++;
                var scenario = ScenarioCatalog.Get(level.scenarioId);
                var entry = FindSetIcon(look, level.scenarioId);
                string label = $"{number}. {(scenario != null ? scenario.Name : "Set " + level.scenarioId)}";

                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUI.BeginChangeCheck();
                    var icon = (Sprite)EditorGUILayout.ObjectField(new GUIContent(label, $"Character set {level.scenarioId} (level id \"{level.id}\")."),
                        entry != null ? entry.icon : null, typeof(Sprite), false);
                    bool keep = EditorGUILayout.ToggleLeft(new GUIContent("Keep colours", "Off: tinted with Node Text."),
                        entry == null || entry.keepColours, GUILayout.Width(110));
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(skin, "Puzzle level icon");
                        if (look.setIcons == null) look.setIcons = new System.Collections.Generic.List<PuzzleSetIcon>();
                        if (entry == null)
                        {
                            entry = new PuzzleSetIcon { scenarioId = level.scenarioId };
                            look.setIcons.Add(entry);
                        }
                        entry.icon = icon;
                        entry.keepColours = keep;
                        EditorUtility.SetDirty(skin);
                        serializedObject.Update();
                        skin.NotifyChanged();
                    }
                }
            }
            if (number == 0) EditorGUILayout.LabelField("No levels in the Puzzle Library.", EditorStyles.miniLabel);
        }

        /// <summary>
        /// Puzzles map > Areas (2026-12-18): one block per area in the Puzzle Library. An area without an entry uses its built-in
        /// colours; dropping a background picture (or pressing Customise) makes its entry from those colours, after which every
        /// setting shows.
        /// </summary>
        void DrawAreas()
        {
            var skin = (UISkin)target;
            var look = skin.puzzleMap;
            var library = PuzzleLibrary.Current;
            if (look == null || library == null) return;
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Areas", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Each area of the map has its own background: a picture over the whole screen (stretched to cover " +
                                    "it, drifting a little as the map slides), the colours behind it, optional art behind its part of " +
                                    "the road, its accent (banner, lit road, the map icons leading to it) and the icon on those map icons. Without a picture an area shows its " +
                                    "built-in colours.", MessageType.None);
            if (library.sections == null || library.sections.Count == 0)
            {
                EditorGUILayout.LabelField("The Puzzle Library has no areas (run Build Everything to add them).", EditorStyles.miniLabel);
                return;
            }
            for (int s = 0; s < library.sections.Count; s++)
            {
                var section = library.sections[s];
                if (section == null || string.IsNullOrEmpty(section.id)) continue;
                library.SectionRange(s, out int first, out int count);
                var names = new List<string>();
                for (int i = first; i < first + count; i++)
                {
                    var level = library.At(i);
                    if (level != null) names.Add(level.Title());
                }
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    EditorGUILayout.LabelField(new GUIContent($"{s + 1}. {section.Name()}", $"Area id \"{section.id}\"."), EditorStyles.boldLabel);
                    EditorGUILayout.LabelField(names.Count > 0 ? string.Join(", ", names) : "(no levels)", EditorStyles.wordWrappedMiniLabel);
                    int index = look.areas != null ? look.areas.FindIndex(a => a != null && a.areaId == section.id) : -1;
                    if (index < 0)
                    {
                        EditorGUI.BeginChangeCheck();
                        var picture = (Sprite)EditorGUILayout.ObjectField(new GUIContent("Background", "The picture over the whole screen while this area shows."),
                            null, typeof(Sprite), false);
                        bool customise = GUILayout.Button("Customise colours and art");
                        if (EditorGUI.EndChangeCheck() || customise)
                        {
                            Undo.RecordObject(skin, "Puzzle map area");
                            if (look.areas == null) look.areas = new List<PuzzleAreaLook>();
                            var entry = PuzzleMapLook.DefaultArea(section.id).Copy();
                            entry.areaId = section.id;
                            entry.background = picture;
                            look.areas.Add(entry);
                            EditorUtility.SetDirty(skin);
                            serializedObject.Update();
                            skin.NotifyChanged();
                        }
                        continue;
                    }

                    var property = serializedObject.FindProperty("puzzleMap").FindPropertyRelative("areas").GetArrayElementAtIndex(index);
                    EditorGUI.BeginChangeCheck();
                    var child = property.Copy();
                    var end = property.GetEndProperty();
                    bool enter = true;
                    while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
                    {
                        enter = false;
                        if (child.name == "areaId") continue;
                        EditorGUILayout.PropertyField(child, true);
                    }
                    if (EditorGUI.EndChangeCheck())
                    {
                        serializedObject.ApplyModifiedProperties();
                        skin.NotifyChanged();
                    }
                    if (GUILayout.Button("Back to the built-in look"))
                    {
                        Undo.RecordObject(skin, "Puzzle map area");
                        look.areas.RemoveAt(index);
                        EditorUtility.SetDirty(skin);
                        serializedObject.Update();
                        skin.NotifyChanged();
                        GUIUtility.ExitGUI();
                    }
                }
            }
        }

        static PuzzleSetIcon FindSetIcon(PuzzleMapLook look, int scenarioId)
        {
            if (look.setIcons == null) return null;
            foreach (var entry in look.setIcons)
                if (entry != null && entry.scenarioId == scenarioId) return entry;
            return null;
        }

        /// <summary>A foldout listing every setting of one look (headers and tooltips from the look's own attributes).</summary>
        void DrawLook(ref bool open, string propertyName, string title, string help, Action<UISkin> reset, Action extra = null)
        {
            var look = serializedObject.FindProperty(propertyName);
            if (look == null) return;
            open = EditorGUILayout.Foldout(open, title, true, EditorStyles.foldoutHeader);
            if (!open) return;
            EditorGUILayout.HelpBox(help, MessageType.None);

            EditorGUI.BeginChangeCheck();
            var child = look.Copy();
            var end = look.GetEndProperty();
            bool enter = true;
            while (child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end))
            {
                enter = false;
                EditorGUILayout.PropertyField(child, true);
            }
            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                ((UISkin)target).NotifyChanged();
                UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            }
            extra?.Invoke();

            EditorGUILayout.Space(2);
            if (GUILayout.Button($"Reset the {title} to the built-in look"))
            {
                var skin = (UISkin)target;
                Undo.RecordObject(skin, "Reset " + title);
                reset(skin);
                EditorUtility.SetDirty(skin);
                serializedObject.Update();
                skin.NotifyChanged();
            }
        }
    }
}

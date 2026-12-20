using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// UI Skin > Achievements (2026-12-18): the pop-up and the Achievements screen (UISkin.achievements,
    /// <see cref="AchievementLook"/>), and one icon row per achievement in the Achievement Library, grouped by section.
    /// </summary>
    internal sealed partial class UISkinEditor
    {
        const string AchievementsHelp =
            "Achievements: the pop-up that slides in when one unlocks (anywhere: menus, streams, the shop), and Main menu > " +
            "Achievements, the list of every achievement with its progress. Give each achievement its icon in the rows below " +
            "(Locked is optional: without it the icon shows tinted with Locked Tint until it's unlocked). An empty row uses " +
            "Default Icon, else a trophy the game draws; a secret achievement shows Hidden Icon (else a question mark) until " +
            "it's unlocked. The achievements themselves (ids, what they count, targets, store ids) are in " +
            "Resources/AchievementLibrary.asset; names and descriptions in the strings CSV (achievement.<id>.name / .desc). " +
            "The stores (Steam, Epic) use the icons uploaded to their own sites. Every colour left unticked comes from the " +
            "Site Colours panel in Colours From. To see the pop-up: Deck Party > Achievements and Unlocks Tester > Unlock.";

        bool m_ShowAchievements;
        bool m_ShowAchievementIcons = true;

        void DrawAchievements()
        {
            DrawLook(ref m_ShowAchievements, "achievements", "Achievements (icons, pop-up, screen)", AchievementsHelp, skin =>
            {
                // The reset keeps the icons (they're pictures, not part of the built-in look).
                var icons = skin.achievements != null ? skin.achievements.icons : null;
                skin.achievements = new AchievementLook();
                if (icons != null) skin.achievements.icons = icons;
            }, DrawAchievementIcons);
        }

        void DrawAchievementIcons()
        {
            var skin = (UISkin)target;
            var look = skin.achievements;
            if (look == null) return;
            var library = AchievementLibrary.Current;
            EditorGUILayout.Space(6);
            m_ShowAchievementIcons = EditorGUILayout.Foldout(m_ShowAchievementIcons,
                $"Achievement icons ({CountIcons(look, library)} of {library.achievements.Count} set)", true);
            if (!m_ShowAchievementIcons) return;
            EditorGUILayout.HelpBox("One row per achievement in the Achievement Library (hover a name for what it asks). Icon is the " +
                                    "picture once unlocked; Locked (optional) is shown before. Find by file name fills the empty rows " +
                                    "with sprites named after the id (\"stream_cash_40\", \"Achievement_stream_cash_40\"; " +
                                    "\"..._locked\" for Locked).", MessageType.None);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Find by file name", "Fills empty rows with sprites named after the achievement's id.")))
                    FindAchievementIconsByName(skin, library);
                if (GUILayout.Button(new GUIContent("Copy File Names", "Copies one line per achievement (file name to use, then its name) " +
                                                                     "to the clipboard, to name the icon art before Find by file name.")))
                    CopyAchievementFileNames(library);
                if (GUILayout.Button(new GUIContent("Select Achievement Library", "The asset with the achievements' ids, counters and targets.")))
                    Selection.activeObject = AchievementLibrary.Current;
            }

            AchievementCategory? current = null;
            foreach (var definition in library.achievements)
            {
                if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
                if (current != definition.category)
                {
                    current = definition.category;
                    EditorGUILayout.Space(4);
                    EditorGUILayout.LabelField(ObjectNames.NicifyVariableName(definition.category.ToString()), EditorStyles.boldLabel);
                }
                var entry = look.IconEntry(definition.id);
                string tip = $"{definition.fallbackDescription}\nid: {definition.id}{(definition.hidden ? " (secret)" : string.Empty)}";
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(new GUIContent(Achievements.Name(definition), tip), GUILayout.MinWidth(120));
                    EditorGUI.BeginChangeCheck();
                    var icon = (Sprite)EditorGUILayout.ObjectField(entry != null ? entry.icon : null, typeof(Sprite), false, GUILayout.Width(150));
                    var locked = (Sprite)EditorGUILayout.ObjectField(entry != null ? entry.lockedIcon : null, typeof(Sprite), false, GUILayout.Width(150));
                    if (EditorGUI.EndChangeCheck())
                    {
                        Undo.RecordObject(skin, "Achievement icon");
                        entry = EnsureIconEntry(look, definition.id);
                        entry.icon = icon;
                        entry.lockedIcon = locked;
                        EditorUtility.SetDirty(skin);
                        serializedObject.Update();
                        skin.NotifyChanged();
                    }
                }
            }
            EditorGUILayout.LabelField("Columns: Icon (unlocked), Locked (optional).", EditorStyles.miniLabel);
        }

        static int CountIcons(AchievementLook look, AchievementLibrary library)
        {
            int count = 0;
            foreach (var definition in library.achievements)
            {
                var entry = definition != null ? look.IconEntry(definition.id) : null;
                if (entry != null && entry.icon != null) count++;
            }
            return count;
        }

        static AchievementIcon EnsureIconEntry(AchievementLook look, string id)
        {
            if (look.icons == null) look.icons = new List<AchievementIcon>();
            var entry = look.IconEntry(id);
            if (entry != null) return entry;
            entry = new AchievementIcon { id = id };
            look.icons.Add(entry);
            return entry;
        }

        /// <summary>The file names Find by file name looks for, one line per achievement in library order, on the clipboard.</summary>
        static void CopyAchievementFileNames(AchievementLibrary library)
        {
            var text = new System.Text.StringBuilder();
            AchievementCategory? current = null;
            foreach (var definition in library.achievements)
            {
                if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
                if (current != definition.category)
                {
                    current = definition.category;
                    if (text.Length > 0) text.AppendLine();
                    text.AppendLine("# " + ObjectNames.NicifyVariableName(definition.category.ToString()));
                }
                text.AppendLine($"achievement_{definition.id}\t{Achievements.Name(definition)}{(definition.hidden ? " (secret)" : string.Empty)}");
            }
            text.AppendLine();
            text.AppendLine("# Optional locked pictures: the same name ending in _locked (achievement_<id>_locked).");
            EditorGUIUtility.systemCopyBuffer = text.ToString();
            Debug.Log($"[DeckParty] Copied {library.achievements.Count} achievement icon file names to the clipboard.");
        }

        void FindAchievementIconsByName(UISkin skin, AchievementLibrary library)
        {
            var sprites = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            foreach (var guid in AssetDatabase.FindAssets("t:Sprite", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (!(asset is Sprite sprite)) continue;
                    string name = sprite.name;
                    foreach (var prefix in new[] { "achievement_", "achievements_", "ach_" })
                        if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) name = name.Substring(prefix.Length);
                    if (!sprites.ContainsKey(name)) sprites[name] = sprite;
                }
            }
            Undo.RecordObject(skin, "Find achievement icons");
            int found = 0;
            foreach (var definition in library.achievements)
            {
                if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
                var entry = skin.achievements.IconEntry(definition.id);
                if ((entry == null || entry.icon == null) && sprites.TryGetValue(definition.id, out var icon))
                {
                    EnsureIconEntry(skin.achievements, definition.id).icon = icon;
                    found++;
                }
                entry = skin.achievements.IconEntry(definition.id);
                if ((entry == null || entry.lockedIcon == null) && sprites.TryGetValue(definition.id + "_locked", out var locked))
                {
                    EnsureIconEntry(skin.achievements, definition.id).lockedIcon = locked;
                    found++;
                }
            }
            EditorUtility.SetDirty(skin);
            serializedObject.Update();
            skin.NotifyChanged();
            Debug.Log($"[DeckParty] Achievement icons: {found} picture(s) found by file name.");
        }
    }
}

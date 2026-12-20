using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// Game Database inspector, Stream Art > Viewer Emojis: one box per mood with a thumbnail grid of its animated emoji
    /// prefabs (drop prefabs or a folder of them on a box; right-click a cell to move or remove it), a one-click fill from
    /// the 90 Animated Emojis 2D pack that sorts every emoji into a mood by its name, the still sprites (fallback) and timing.
    /// </summary>
    internal sealed partial class GameDatabaseEditor
    {
        const string PackEmojiFolder = "Assets/90 Animated emojis 2D/Prefabs/Emojis";
        const float EmojiCell = 80f;
        const float EmojiThumb = 54f;

        static readonly string[] s_MoodNames = { "Peaceful", "Argumentative", "Angry" };
        static readonly string[] s_MoodHints =
        {
            "Calm streams (no Deplatform Risk) send mostly these.",
            "Tense streams (some Deplatform Risk) send these, and risky viewers lean this way.",
            "One Deplatform Risk from the limit the chat gets angry and spams these.",
        };
        static readonly string[] s_AnimatedEmojiFields = { "peacefulAnimated", "argumentativeAnimated", "angryAnimated" };
        static readonly string[] s_SpriteEmojiFields = { "peaceful", "argumentative", "angry" };
        static readonly Color[] s_MoodColours =
        {
            new Color32(107, 227, 139, 255), new Color32(255, 154, 61, 255), new Color32(255, 90, 90, 255),
        };

        // Words in an emoji's name that put it in a mood (checked angry first, then argumentative; anything else is peaceful).
        static readonly string[] s_AngryWords =
        {
            "angry", "anger", "rage", "mad", "furious", "boom", "scream", "vomit", "disgust", "hot", "swear", "swearing", "cursing",
        };
        static readonly string[] s_ArgueWords =
        {
            "clown", "cold", "cry", "crying", "dead", "devil", "exhaling", "spiral", "eyes", "nausea", "nerdy", "nerd", "nose",
            "pocker", "poker", "roll", "sad", "sceptic", "skeptic", "sick", "silence", "sleep", "sleepy", "surprise", "surprised",
            "teeth", "think", "thinking", "tired", "tricky", "monocle", "zip", "confused", "worried", "meh", "facepalm", "unamused",
        };

        readonly bool[] m_ShowMood = { true, true, true };
        bool m_ShowEmojiSprites;
        static GUIStyle s_EmojiName;

        static readonly Dictionary<GameObject, EmojiCheck> s_EmojiChecks = new Dictionary<GameObject, EmojiCheck>();
        static readonly Dictionary<GameObject, string> s_EmojiIcons = new Dictionary<GameObject, string>();
        static readonly Dictionary<string, Dictionary<string, string>> s_TextureIndex = new Dictionary<string, Dictionary<string, string>>();

        struct EmojiCheck
        {
            public string Problem;
            /// <summary>True = it can't show at all; false = it shows, but something is off.</summary>
            public bool Blocking;
        }

        [InitializeOnLoadMethod]
        static void HookEmojiCaches()
        {
            EditorApplication.projectChanged += ClearEmojiCaches;
        }

        static void ClearEmojiCaches()
        {
            s_EmojiChecks.Clear();
            s_EmojiIcons.Clear();
            s_TextureIndex.Clear();
        }

        void DrawViewerEmojis(SerializedProperty set)
        {
            EditorGUILayout.Space(2);
            EditorGUILayout.LabelField("Viewer Emojis (float up from viewers in chat)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Viewers in chat send emojis by mood: Peaceful on calm streams, Argumentative with some Deplatform Risk, Angry one Risk " +
                "from the limit (risky viewers lean angrier). Animated emojis are UI prefabs with their own Animator: drag prefabs from " +
                "90 Animated emojis 2D > Prefabs > Emojis onto a mood box (select several, or drop the whole folder), or press Fill From the " +
                "Emoji Pack to sort all of them by name. Not the 'Canvas Emoji' versions. Click a cell to find the prefab, right-click to move " +
                "or remove it. Once any animated emoji is set, the still sprites aren't used.", MessageType.None);

            bool anyAnimated = false;
            for (int mood = 0; mood < 3; mood++)
                if (CountValid(set.FindPropertyRelative(s_AnimatedEmojiFields[mood])) > 0) anyAnimated = true;

            using (new EditorGUILayout.HorizontalScope())
            {
                // Dialogs open after this GUI pass (a modal window in the middle of one breaks the inspector's layout).
                if (GUILayout.Button(new GUIContent("Fill From the Emoji Pack",
                        "Finds 90 Animated emojis 2D/Prefabs/Emojis and sorts every emoji into Peaceful, Argumentative or Angry by its name. " +
                        "Replaces the three animated lists (Undo works).")))
                    EditorApplication.delayCall += () => { var folder = FindEmojiPackFolder(); EditEmojis(s => FillEmojis(s, folder)); };
                if (GUILayout.Button(new GUIContent("Fill From Folder...", "Pick any folder of UI emoji prefabs and sort them by name."), GUILayout.Width(130)))
                    EditorApplication.delayCall += () => { var folder = PickEmojiFolder(); EditEmojis(s => FillEmojis(s, folder)); };
                using (new EditorGUI.DisabledScope(!anyAnimated))
                {
                    if (GUILayout.Button(new GUIContent("Clear Animated", "Empties the three animated lists (the still sprites come back)."), GUILayout.Width(110)))
                    {
                        EditorApplication.delayCall += () =>
                        {
                            if (!EditorUtility.DisplayDialog("Clear animated emojis",
                                    "Empty all three animated emoji lists? The still sprites will be used again. Undo works.", "Clear", "Cancel")) return;
                            EditEmojis(s =>
                            {
                                for (int mood = 0; mood < 3; mood++) s.FindPropertyRelative(s_AnimatedEmojiFields[mood]).ClearArray();
                            });
                        };
                    }
                }
            }

            for (int mood = 0; mood < 3; mood++) DrawEmojiMood(set, mood);

            EditorGUILayout.PropertyField(set.FindPropertyRelative("animationSpeed"), new GUIContent("Animation Speed",
                "Playback speed of the animated emojis' own animations (1 = as made). Fast Animations in Settings doubles it, like everything else."));

            EditorGUILayout.Space(2);
            string spritesLabel = anyAnimated
                ? "Still Sprites (fallback: not used while animated emojis are set)"
                : "Still Sprites (in use: no animated emojis set)";
            m_ShowEmojiSprites = EditorGUILayout.Foldout(m_ShowEmojiSprites, spritesLabel, true);
            if (m_ShowEmojiSprites)
            {
                using (new EditorGUI.DisabledScope(anyAnimated))
                {
                    EditorGUI.indentLevel++;
                    for (int mood = 0; mood < 3; mood++)
                        EditorGUILayout.PropertyField(set.FindPropertyRelative(s_SpriteEmojiFields[mood]), new GUIContent(s_MoodNames[mood], s_MoodHints[mood]), true);
                    EditorGUI.indentLevel--;
                }
            }

            foreach (var name in new[] { "calmInterval", "tenseInterval", "heatedInterval", "size", "rise", "lifetime" })
                EditorGUILayout.PropertyField(set.FindPropertyRelative(name));
            EditorGUILayout.Space(6);

            // Thumbnails load in the background: keep repainting until they're in.
            if (AssetPreview.IsLoadingAssetPreviews()) Repaint();
        }

        void DrawEmojiMood(SerializedProperty set, int mood)
        {
            var list = set.FindPropertyRelative(s_AnimatedEmojiFields[mood]);
            int valid = CountValid(list);
            int blocked = 0;
            for (int i = 0; i < list.arraySize; i++)
                if (Check(list.GetArrayElementAtIndex(i).objectReferenceValue as GameObject).Blocking) blocked++;

            int removeAt = -1;
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                var header = EditorGUILayout.GetControlRect();
                EditorGUI.DrawRect(new Rect(header.x, header.y + 2f, 4f, header.height - 4f), s_MoodColours[mood]);
                string title = $"{s_MoodNames[mood]}  ({valid} animated{(blocked > 0 ? $", {blocked} can't show" : string.Empty)})";
                m_ShowMood[mood] = EditorGUI.Foldout(new Rect(header.x + 10f, header.y, header.width - 10f, header.height), m_ShowMood[mood],
                    new GUIContent(title, s_MoodHints[mood]), true);

                if (m_ShowMood[mood])
                {
                    if (list.arraySize == 0)
                    {
                        EditorGUILayout.LabelField("Drop emoji prefabs (or a folder of them) here.", EditorStyles.centeredGreyMiniLabel, GUILayout.Height(32));
                    }
                    else
                    {
                        float width = Mathf.Max(EmojiCell, EditorGUIUtility.currentViewWidth - 64f);
                        int columns = Mathf.Max(1, Mathf.FloorToInt(width / EmojiCell));
                        int rows = (list.arraySize + columns - 1) / columns;
                        for (int row = 0; row < rows; row++)
                        {
                            var rowRect = GUILayoutUtility.GetRect(width, EmojiCell, GUILayout.ExpandWidth(true));
                            for (int column = 0; column < columns; column++)
                            {
                                int index = row * columns + column;
                                if (index >= list.arraySize) break;
                                var cell = new Rect(rowRect.x + column * EmojiCell, rowRect.y, EmojiCell - 4f, EmojiCell - 4f);
                                if (DrawEmojiCell(cell, list, mood, index)) removeAt = index;
                            }
                        }
                    }
                }
            }
            HandleEmojiDrop(GUILayoutUtility.GetLastRect(), list);
            if (removeAt >= 0) RemoveEmojiAt(list, removeAt);
        }

        /// <returns>True when its remove button was pressed.</returns>
        bool DrawEmojiCell(Rect cell, SerializedProperty list, int mood, int index)
        {
            var prefab = list.GetArrayElementAtIndex(index).objectReferenceValue as GameObject;
            var check = Check(prefab);
            var fill = check.Problem == null ? new Color(0f, 0f, 0f, 0.14f)
                : check.Blocking ? new Color(0.85f, 0.2f, 0.2f, 0.4f) : new Color(0.95f, 0.75f, 0.2f, 0.35f);
            EditorGUI.DrawRect(cell, fill);

            var thumb = new Rect(cell.x + (cell.width - EmojiThumb) * 0.5f, cell.y + 3f, EmojiThumb, EmojiThumb);
            var texture = EmojiThumbnail(prefab);
            if (texture != null) GUI.DrawTexture(thumb, texture, ScaleMode.ScaleToFit);
            else GUI.Label(thumb, prefab == null ? "Missing" : "?", EditorStyles.centeredGreyMiniLabel);

            if (s_EmojiName == null)
            {
                s_EmojiName = new GUIStyle(EditorStyles.miniLabel)
                {
                    alignment = TextAnchor.UpperCenter,
                    clipping = TextClipping.Clip,
                    wordWrap = false,
                    fontSize = 9,
                };
            }
            string tooltip = prefab == null ? "Missing: the prefab was deleted or moved." : prefab.name;
            if (prefab != null && check.Problem != null) tooltip += "\n" + check.Problem;
            tooltip += "\nClick: find it in the Project window. Right-click: move or remove.";
            GUI.Label(new Rect(cell.x + 1f, thumb.yMax + 1f, cell.width - 2f, cell.yMax - thumb.yMax - 1f),
                new GUIContent(ShortEmojiName(prefab), tooltip), s_EmojiName);

            var remove = new Rect(cell.xMax - 15f, cell.y + 1f, 14f, 14f);
            if (GUI.Button(remove, new GUIContent("x", "Remove from " + s_MoodNames[mood]), EditorStyles.miniButton)) return true;

            var e = Event.current;
            if (e.type == EventType.MouseDown && cell.Contains(e.mousePosition))
            {
                if (e.button == 1)
                {
                    ShowEmojiMenu(mood, index, prefab);
                    e.Use();
                }
                else if (e.button == 0 && prefab != null)
                {
                    EditorGUIUtility.PingObject(prefab);
                    if (e.clickCount == 2) Selection.activeObject = prefab;
                    e.Use();
                }
            }
            GUI.Label(cell, new GUIContent(string.Empty, tooltip));
            return false;
        }

        void ShowEmojiMenu(int mood, int index, GameObject prefab)
        {
            var menu = new GenericMenu();
            for (int other = 0; other < 3; other++)
            {
                if (other == mood) continue;
                int to = other;
                menu.AddItem(new GUIContent("Move to " + s_MoodNames[to]), false, () => EditEmojis(set =>
                {
                    var from = set.FindPropertyRelative(s_AnimatedEmojiFields[mood]);
                    if (index >= from.arraySize) return;
                    var moving = from.GetArrayElementAtIndex(index).objectReferenceValue;
                    RemoveEmojiAt(from, index);
                    if (moving is GameObject go) AddEmojis(set.FindPropertyRelative(s_AnimatedEmojiFields[to]), new List<GameObject> { go });
                }));
                menu.AddItem(new GUIContent("Copy to " + s_MoodNames[to]), false, () => EditEmojis(set =>
                {
                    var from = set.FindPropertyRelative(s_AnimatedEmojiFields[mood]);
                    if (index < from.arraySize && from.GetArrayElementAtIndex(index).objectReferenceValue is GameObject go)
                        AddEmojis(set.FindPropertyRelative(s_AnimatedEmojiFields[to]), new List<GameObject> { go });
                }));
            }
            menu.AddSeparator(string.Empty);
            menu.AddItem(new GUIContent("Remove"), false, () => EditEmojis(set =>
            {
                var from = set.FindPropertyRelative(s_AnimatedEmojiFields[mood]);
                if (index < from.arraySize) RemoveEmojiAt(from, index);
            }));
            if (prefab != null) menu.AddItem(new GUIContent("Select Prefab"), false, () => Selection.activeObject = prefab);
            else menu.AddDisabledItem(new GUIContent("Select Prefab"));
            menu.ShowAsContext();
        }

        /// <summary>Runs an edit on the emoji set outside OnInspectorGUI (menu callbacks), with Undo.</summary>
        void EditEmojis(Action<SerializedProperty> edit)
        {
            if (this == null || target == null) return;
            serializedObject.Update();
            edit(serializedObject.FindProperty("viewerEmojis"));
            serializedObject.ApplyModifiedProperties();
            Repaint();
        }

        void HandleEmojiDrop(Rect area, SerializedProperty list)
        {
            var e = Event.current;
            if ((e.type != EventType.DragUpdated && e.type != EventType.DragPerform) || !area.Contains(e.mousePosition)) return;
            var prefabs = DraggedEmojiPrefabs();
            if (prefabs.Count == 0) return;
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            if (e.type == EventType.DragPerform)
            {
                DragAndDrop.AcceptDrag();
                AddEmojis(list, prefabs);
                GUI.changed = true;
            }
            e.Use();
        }

        static List<GameObject> DraggedEmojiPrefabs()
        {
            var result = new List<GameObject>();
            foreach (var dragged in DragAndDrop.objectReferences)
            {
                var path = AssetDatabase.GetAssetPath(dragged);
                if (string.IsNullOrEmpty(path)) continue;
                if (AssetDatabase.IsValidFolder(path)) result.AddRange(EmojiPrefabsIn(path));
                else if (dragged is GameObject go && go.transform.parent == null) result.Add(go);
            }
            return result;
        }

        static void AddEmojis(SerializedProperty list, List<GameObject> prefabs)
        {
            var present = new HashSet<GameObject>();
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue is GameObject go) present.Add(go);
            foreach (var prefab in prefabs)
            {
                if (prefab == null || !present.Add(prefab)) continue;
                list.arraySize++;
                list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = prefab;
            }
        }

        static void RemoveEmojiAt(SerializedProperty list, int index)
        {
            if (index < 0 || index >= list.arraySize) return;
            var element = list.GetArrayElementAtIndex(index);
            if (element.objectReferenceValue != null) element.objectReferenceValue = null;
            list.DeleteArrayElementAtIndex(index);
        }

        static int CountValid(SerializedProperty list)
        {
            int count = 0;
            if (list == null) return 0;
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue != null) count++;
            return count;
        }

        /// <summary>Sorts every usable emoji prefab in the folder into the three moods by name and replaces the animated lists.</summary>
        void FillEmojis(SerializedProperty set, string folder)
        {
            if (string.IsNullOrEmpty(folder)) return;
            var sorted = new[] { new List<GameObject>(), new List<GameObject>(), new List<GameObject>() };
            int skipped = 0;
            foreach (var prefab in EmojiPrefabsIn(folder))
            {
                if (Check(prefab).Blocking)
                {
                    skipped++;
                    continue;
                }
                sorted[GuessEmojiMood(prefab.name)].Add(prefab);
            }
            int total = sorted[0].Count + sorted[1].Count + sorted[2].Count;
            if (total == 0)
            {
                EditorUtility.DisplayDialog("No emoji prefabs found",
                    $"{folder} has no UI prefabs to use{(skipped > 0 ? $" ({skipped} skipped: not UI prefabs, or 'Canvas Emoji' versions)" : string.Empty)}.", "OK");
                return;
            }
            string message =
                $"Found {total} emoji prefabs in {folder}.\n\n" +
                $"Peaceful: {sorted[0].Count}\nArgumentative: {sorted[1].Count}\nAngry: {sorted[2].Count}\n\n" +
                (skipped > 0 ? $"Skipped {skipped} that can't show in the chat.\n\n" : string.Empty) +
                "This replaces the three animated lists (Undo works). Sorting is by name; right-click any emoji afterwards to move it. " +
                "The still sprites stay as the fallback.";
            if (!EditorUtility.DisplayDialog("Fill animated emojis", message, "Fill", "Cancel")) return;
            for (int mood = 0; mood < 3; mood++)
            {
                var list = set.FindPropertyRelative(s_AnimatedEmojiFields[mood]);
                list.ClearArray();
                AddEmojis(list, sorted[mood]);
                m_ShowMood[mood] = true;
            }
        }

        /// <summary>0 peaceful, 1 argumentative, 2 angry, from the words in the emoji's name.</summary>
        internal static int GuessEmojiMood(string name)
        {
            var words = (name ?? string.Empty).ToLowerInvariant().Replace('_', ' ').Replace('-', ' ')
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var word in words)
                if (Array.IndexOf(s_AngryWords, word) >= 0) return 2;
            foreach (var word in words)
                if (Array.IndexOf(s_ArgueWords, word) >= 0) return 1;
            return 0;
        }

        static string FindEmojiPackFolder()
        {
            if (AssetDatabase.IsValidFolder(PackEmojiFolder)) return PackEmojiFolder;
            foreach (var guid in AssetDatabase.FindAssets("Emojis"))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path) && path.EndsWith("/Prefabs/Emojis", StringComparison.OrdinalIgnoreCase)) return path;
            }
            if (EditorUtility.DisplayDialog("Emoji pack not found",
                    "Couldn't find the 90 Animated emojis 2D pack's Prefabs/Emojis folder. Pick the folder with the emoji prefabs?", "Pick Folder", "Cancel"))
                return PickEmojiFolder();
            return null;
        }

        static string PickEmojiFolder()
        {
            var chosen = EditorUtility.OpenFolderPanel("Folder with the emoji prefabs", Application.dataPath, string.Empty);
            if (string.IsNullOrEmpty(chosen)) return null;
            chosen = chosen.Replace('\\', '/');
            var data = Application.dataPath.Replace('\\', '/');
            if (!chosen.StartsWith(data, StringComparison.OrdinalIgnoreCase))
            {
                EditorUtility.DisplayDialog("Outside the project", "Pick a folder inside this project's Assets folder.", "OK");
                return null;
            }
            return "Assets" + chosen.Substring(data.Length);
        }

        static List<GameObject> EmojiPrefabsIn(string folder)
        {
            var result = new List<GameObject>();
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { folder }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab != null) result.Add(prefab);
            }
            result.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        /// <summary>Whether a prefab can float up in the chat (cached until the project changes).</summary>
        static EmojiCheck Check(GameObject prefab)
        {
            if (prefab == null) return new EmojiCheck { Problem = "Missing: the prefab was deleted or moved.", Blocking = true };
            if (s_EmojiChecks.TryGetValue(prefab, out var check)) return check;

            if (!(prefab.transform is RectTransform))
                check = new EmojiCheck { Problem = "Not a UI prefab (its root has no RectTransform), so it can't show in the chat.", Blocking = true };
            else if (prefab.GetComponentInChildren<Canvas>(true) != null)
                check = new EmojiCheck { Problem = "Has its own Canvas (a 'Canvas Emoji' version): use the plain one from Prefabs/Emojis.", Blocking = true };
            else
            {
                int missing = 0;
                foreach (var child in prefab.GetComponentsInChildren<Transform>(true))
                    missing += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject);
                if (missing > 0)
                    check = new EmojiCheck { Problem = "A script on it is missing (the pack's ParentFitter lives in its Demo/Scripts folder: keep that file if you delete the demo)." };
                else if (prefab.GetComponentInChildren<Animator>(true) == null)
                    check = new EmojiCheck { Problem = "No Animator: it shows, but doesn't move." };
            }
            s_EmojiChecks[prefab] = check;
            return check;
        }

        static string ShortEmojiName(GameObject prefab)
        {
            if (prefab == null) return "Missing";
            var name = prefab.name;
            return name.StartsWith("Emoji ", StringComparison.OrdinalIgnoreCase) ? name.Substring(6) : name;
        }

        /// <summary>
        /// A picture of the emoji: the pack keeps one per emoji under the same name (Art/Icons 512/Emoji angel.psd), looked up
        /// from the pack's root (two folders above the prefab); else Unity's preview of the prefab.
        /// </summary>
        static Texture EmojiThumbnail(GameObject prefab)
        {
            if (prefab == null) return null;
            if (!s_EmojiIcons.TryGetValue(prefab, out var path)) s_EmojiIcons[prefab] = path = FindEmojiIcon(prefab);
            if (!string.IsNullOrEmpty(path))
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (texture != null)
                {
                    var preview = AssetPreview.GetAssetPreview(texture);
                    return preview != null ? preview : texture;
                }
            }
            var prefabPreview = AssetPreview.GetAssetPreview(prefab);
            return prefabPreview != null ? (Texture)prefabPreview : AssetPreview.GetMiniThumbnail(prefab);
        }

        static string FindEmojiIcon(GameObject prefab)
        {
            var prefabPath = AssetDatabase.GetAssetPath(prefab);
            if (string.IsNullOrEmpty(prefabPath)) return string.Empty;
            var root = Path.GetDirectoryName(prefabPath)?.Replace('\\', '/');
            for (int up = 0; up < 2 && root != null && root.Contains("/"); up++) root = Path.GetDirectoryName(root)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(root) || !AssetDatabase.IsValidFolder(root)) root = "Assets";

            if (!s_TextureIndex.TryGetValue(root, out var index))
            {
                index = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { root }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    var name = Path.GetFileNameWithoutExtension(path);
                    // Prefer the pack's icon pictures over sprite parts that happen to share a name.
                    if (!index.ContainsKey(name) || path.IndexOf("/Icons", StringComparison.OrdinalIgnoreCase) >= 0) index[name] = path;
                }
                s_TextureIndex[root] = index;
            }
            return index.TryGetValue(prefab.name, out var found) ? found : string.Empty;
        }
    }
}

using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// UI Skin > Custom set pop-up (2026-11-29): the pop-up where a player picks their own character set's viewers
    /// (UISkin.customSet, <see cref="CustomSetLook"/>), and the card size on the character set screen. Unticked colours
    /// come from one Site Colours panel, so the pop-up matches the other pop-ups with nothing set.
    /// </summary>
    internal sealed partial class UISkinEditor
    {
        const string CustomSetHelp =
            "The Custom Set pop-up: the grid of every viewer card where a player clicks cards in or out of their own character " +
            "set (from Single Player's character sets, or the lobby's Character Set selector). Every colour you leave unticked " +
            "comes from the Site Colours panel picked in \"Colours from\" (Pop-ups by default). The cards themselves are the shop's " +
            "card (UI Skin > Shop > Card prefab). The last section sizes the cards on the character set screen. Changes show " +
            "straight away, also on an open pop-up.";

        bool m_ShowCustomSet;

        void DrawCustomSet()
        {
            var look = serializedObject.FindProperty("customSet");
            if (look == null) return;
            m_ShowCustomSet = EditorGUILayout.Foldout(m_ShowCustomSet, "Custom set pop-up", true, EditorStyles.foldoutHeader);
            if (!m_ShowCustomSet) return;
            EditorGUILayout.HelpBox(CustomSetHelp, MessageType.None);

            EditorGUI.BeginChangeCheck();
            Field(look, "coloursFrom", "Colours from", "The Site Colours panel the unticked colours come from (inside, border, divider, soft fill, text).");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Pop-up", EditorStyles.boldLabel);
            Field(look, "backdrop", "Backdrop", "The dimmed screen behind the pop-up.");
            Field(look, "size", "Size", "Width and height on the 1920 x 1080 design screen.");
            Field(look, "panelFill", "Inside", "Tick for the pop-up's own inside colour.");
            Field(look, "panelArt", "Inside picture", "Optional 9-sliced picture (tinted by the inside colour; tick it white for the picture's own colours).");
            Field(look, "panelBorder", "Border", "Draw the line round the pop-up.");
            Field(look, "panelBorderColour", "Border colour", "Tick for the border's own colour.");
            Field(look, "dividerColour", "Lines", "Tick for the lines under the title and above the buttons.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Texts", EditorStyles.boldLabel);
            Field(look, "titleColour", "Title", "Tick for the title's own colour (\"Custom set\").");
            Field(look, "sectionColour", "Headings", "Tick for the section headings (\"Viewers\", \"Trophy viewers\").");
            Field(look, "textColour", "Main text", "Tick for the counts at the bottom (the viewers and Trophy icons with their numbers).");
            Field(look, "secondaryTextColour", "Small text", "Tick for the line under the title and the counts beside the headings.");
            Field(look, "warningColour", "Warning", "The warning when no Trophy viewer is picked yet.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Cards", EditorStyles.boldLabel);
            Field(look, "cardWidth", "Card width", "Each card's width (its height follows the card's proportions).");
            Field(look, "cardSpacing", "Space between cards", "Room between cards (a hovered card tilts and grows into it).");
            Field(look, "selectedOutline", "Picked: outline", "Tick for the outline colour round a picked card (unticked: green).");
            Field(look, "selectedOutlineWidth", "Picked: outline width", "0 = no outline (the tick badge alone shows it).");
            Field(look, "checkIcon", "Picked: badge picture", "Optional picture on a picked card's corner (empty = a white tick on a round badge).");
            Field(look, "checkBadge", "Picked: badge colour", "Tick for the round badge's colour (unticked: the outline colour).");
            Field(look, "checkSize", "Picked: badge size", "The badge's size.");
            Field(look, "unpickedTint", "Not picked: tint", "Tick for the tint over cards that aren't picked (its alpha sets how much darker they get; they never turn see-through).");
            Field(look, "lockedTagFill", "\"Always in\" tag", "Tick for the tag's colour on Loyal Fan and Fish (unticked: the panel's soft fill).");
            Field(look, "lockedTagText", "\"Always in\" text", "Tick for the tag's text colour.");

            EditorGUILayout.Space(4);
            DrawPopUpButton(look.FindPropertyRelative("buttons"), "Buttons (Clear All, Select All, Cancel)",
                "Unticked: the panel's soft fill, border and text colours.", "if it can't be pressed");
            EditorGUILayout.Space(4);
            DrawPopUpButton(look.FindPropertyRelative("mainButton"), "Confirm button (the tick: use the set, or close)",
                "Unticked: green, the panel's border colour, and white for the built-in tick.", "no Trophy viewer picked yet");
            Field(look, "confirmIcon", "Tick picture", "Optional picture on the confirm button (empty = the UI Skin's Tick icon, or a built-in tick). Shown in its own colours.");
            Field(look, "confirmIconSize", "Tick size", "The tick's height on the confirm button.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Character set screen", EditorStyles.boldLabel);
            Field(look, "previewCardWidth", "Card width", "The width of the viewer cards shown for the selected set.");
            Field(look, "previewSpacing", "Space between cards", "Room between those cards.");

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                ((UISkin)target).NotifyChanged();
                UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            }

            EditorGUILayout.Space(2);
            if (GUILayout.Button("Reset the Custom Set pop-up to the built-in look"))
            {
                var skin = (UISkin)target;
                Undo.RecordObject(skin, "Reset Custom Set pop-up");
                skin.customSet = new CustomSetLook();
                EditorUtility.SetDirty(skin);
                serializedObject.Update();
                skin.NotifyChanged();
            }
        }
    }
}

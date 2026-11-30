using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// UI Skin > Hidden auction pop-up (2026-11-29): the auction card's colours and art (UISkin.auction, <see cref="AuctionLook"/>).
    /// Unticked colours come from one Site Colours panel, so the card follows the stream and shop with nothing set. The
    /// pictures inside the card (banner, Risk and Shield prizes) stay in Game Database > Special Event: Hidden Auction.
    /// </summary>
    internal sealed partial class UISkinEditor
    {
        const string AuctionHelp =
            "The hidden auction pop-up (special event in competitive multiplayer): the card in the middle of the screen with the " +
            "prize, the bid buttons and the result. Every colour you leave unticked comes from the Site Colours panel picked in " +
            "\"Colours from\" (Pop-ups by default), so with nothing ticked the card matches your other pop-ups. The banner and " +
            "the Risk / Shield prize pictures are in Game Database > Special Event: Hidden Auction. Changes show straight away, " +
            "also on an open auction. To see it in play: Deck Party > Testing > Hidden Auction.";

        bool m_ShowAuction;

        void DrawAuction()
        {
            var look = serializedObject.FindProperty("auction");
            if (look == null) return;
            m_ShowAuction = EditorGUILayout.Foldout(m_ShowAuction, "Hidden auction pop-up", true, EditorStyles.foldoutHeader);
            if (!m_ShowAuction) return;
            EditorGUILayout.HelpBox(AuctionHelp, MessageType.None);

            EditorGUI.BeginChangeCheck();
            Field(look, "coloursFrom", "Colours from", "The Site Colours panel the unticked colours come from (inside, border, text, soft fill).");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Card", EditorStyles.boldLabel);
            Field(look, "backdrop", "Backdrop", "The dimmed screen behind the card.");
            Field(look, "cardFill", "Inside", "Tick for the card's own inside colour.");
            Field(look, "cardArt", "Inside picture", "Optional 9-sliced picture for the card (tinted by the inside colour; tick it white for the picture's own colours).");
            Field(look, "cardBorder", "Border", "Draw the line round the card.");
            Field(look, "cardBorderColour", "Border colour", "Tick for the border's own colour.");
            Field(look, "pictureBox", "Prize picture box", "Tick for the colour of the box behind the prize's picture.");
            Field(look, "amountBox", "Bid amount box", "Tick for the colour of the box behind the bid amount.");

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Texts", EditorStyles.boldLabel);
            Field(look, "titleColour", "Title", "Tick for the title's own colour (\"Hidden auction!\", \"Auction over\").");
            Field(look, "textColour", "Main text", "Tick for the prize's name and description, the bid amount and the result.");
            Field(look, "secondaryTextColour", "Small text", "Tick for the rule under the title, your Cash and who's still bidding.");
            Field(look, "timerColour", "Time left", "The seconds left, top right.");

            EditorGUILayout.Space(4);
            DrawPopUpButton(look.FindPropertyRelative("buttons"), "Bid buttons (-5, -1, +1, +5, Max, Pass)",
                "Unticked: the panel's soft fill, border and text colours.", "Max at your limit, -1 at 0");
            EditorGUILayout.Space(4);
            DrawPopUpButton(look.FindPropertyRelative("mainButton"), "Main button (Place Bid, Close, Ready)",
                "Unticked: green with white text and the panel's border colour.", "if it can't be pressed");

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
                ((UISkin)target).NotifyChanged();
                UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            }

            EditorGUILayout.Space(2);
            if (GUILayout.Button("Reset the auction pop-up to the built-in look"))
            {
                var skin = (UISkin)target;
                Undo.RecordObject(skin, "Reset auction pop-up");
                skin.auction = new AuctionLook();
                EditorUtility.SetDirty(skin);
                serializedObject.Update();
                skin.NotifyChanged();
            }
        }

        /// <summary>One <see cref="PopUpButtonLook"/> (the auction and Custom Set pop-ups).</summary>
        /// <param name="whenDisabled">When the button can't be used, for the opacity's tooltip.</param>
        static void DrawPopUpButton(SerializedProperty button, string title, string defaults, string whenDisabled)
        {
            if (button == null) return;
            EditorGUILayout.LabelField(new GUIContent(title, defaults), EditorStyles.boldLabel);
            Field(button, "fill", "Inside", "Tick for the button's own colour. " + defaults);
            Field(button, "art", "Picture", "Optional 9-sliced picture for the button, tinted by the inside colour (tick it white for the picture's own colours).");
            Field(button, "showBorder", "Border", "Draw the line round the button.");
            Field(button, "border", "Border colour", "Tick for the border's own colour.");
            Field(button, "text", "Caption", "Tick for the caption's own colour.");
            Field(button, "hover", "Hover", "Tick for the colour while the pointer is over it (unticked: a little darker, or lighter on a dark button).");
            Field(button, "pressed", "Pressed", "Tick for the colour while it's pressed (unticked: darker, or lighter on a dark button).");
            Field(button, "disabledOpacity", "Can't use: opacity", "How see-through the button is while it can't be used (" + whenDisabled + ").");
        }
    }
}

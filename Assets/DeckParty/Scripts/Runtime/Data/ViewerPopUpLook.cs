using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Viewer pop-ups (2026-12-22, user request): how a viewer's hover pop-up (shop cards, chat avatars, the Audience,
    /// How to Play) shows what the viewer does. An action's name and an effect's name are bold titles in their own colours with
    /// the explanation underneath; an action's title has the action icon in front. A number in brackets, like (3), can change
    /// with the player's communities: on a viewer in chat it shows the value right now, in the changed colour when it isn't
    /// the card's normal value.
    /// </summary>
    [Serializable]
    public sealed class ViewerPopUpLook
    {
        [Tooltip("Colour of an action's name (the viewer has a button to use it).")]
        public Color actionColour = UIPalette.Purple;
        [Tooltip("Show the action icon (UI Skin > Action button icon) in front of an action's name.")]
        public bool actionIcon = true;
        [Tooltip("Colour of an effect's name (a power that works on its own, such as Safe-House or Viral Moment). No icon.")]
        public Color effectColour = UIPalette.Blue;
        [Tooltip("A number in brackets that isn't the card's normal value right now (a viewer in chat, boosted by its " +
                 "communities, or grown permanently) takes this colour.")]
        public Color changedColour = UIPalette.Green;
        [Tooltip("Off: a changed number in brackets keeps the text colour.")]
        public bool colourChanged = true;

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static ViewerPopUpLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.viewerPopUps : null;
            }
        }

        public static ViewerPopUpLook OrDefault => Current ?? s_Default;

        static readonly ViewerPopUpLook s_Default = new ViewerPopUpLook();
    }
}

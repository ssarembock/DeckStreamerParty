using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Next stream pop-up (2026-12-05): the callout when a stream starts. It shows the stream icon (the menu bar's)
    /// and "9/20"; the 9 slides up and out as the 10 slides up into its place. Unticked colours follow the banner's own.
    /// </summary>
    [Serializable]
    public sealed class StreamPopUpLook
    {
        [Tooltip("Show the counting pop-up (unticked: the old \"STREAM 10\" banner with the streams left).")]
        public bool enabled = true;
        [Tooltip("The stream icon's height (the icon is the menu bar's stream icon, UI Skin > Stream counter icon).")]
        [Range(40f, 220f)] public float iconSize = 110f;
        [Tooltip("Tick for the icon's own colour (unticked: as in the menu bar).")]
        public OptionalColour iconColour = new OptionalColour(Color.white);
        [Tooltip("The stream number's size (the number that rolls over).")]
        [Range(40f, 220f)] public float numberSize = 120f;
        [Tooltip("The \"/20\" size.")]
        [Range(20f, 160f)] public float totalSize = 70f;
        [Tooltip("Tick for the number's own colour (unticked: the banner's title colour).")]
        public OptionalColour numberColour = new OptionalColour(Color.black);
        [Tooltip("Tick for the \"/20\" colour (unticked: the banner's subtitle colour).")]
        public OptionalColour totalColour = new OptionalColour(new Color(0.4f, 0.4f, 0.45f));
        [Tooltip("Space between the icon and the numbers.")]
        [Range(0f, 80f)] public float gap = 26f;
        [Tooltip("Seconds the old number shows before it rolls over.")]
        [Range(0f, 1.5f)] public float rollDelay = 0.45f;
        [Tooltip("Seconds the roll takes.")]
        [Range(0.1f, 1.2f)] public float rollSeconds = 0.42f;
        [Tooltip("How much the new number overshoots and settles (0 = none).")]
        [Range(0f, 0.6f)] public float rollBounce = 0.25f;
        [Tooltip("The pop the numbers give when the new one lands (0 = none).")]
        [Range(0f, 0.5f)] public float landPunch = 0.18f;
        [Tooltip("Seconds the pop-up stays after the roll.")]
        [Range(0.2f, 3f)] public float holdSeconds = 0.9f;
        [Tooltip("Multiplayer and couch play: a small line naming whose stream it is, when it isn't yours.")]
        public bool showWhose = true;

        public static StreamPopUpLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.streamPopUp : null;
            }
        }

        public static StreamPopUpLook OrDefault => Current ?? s_Default;

        static readonly StreamPopUpLook s_Default = new StreamPopUpLook();
    }

    /// <summary>
    /// UI Skin > Players panel alerts (2026-12-05): multiplayer's left column when another player's stream ends Deplatformed
    /// or Server Down. An alert drops in at the top of the Players panel; then (2026-12-07) its words fade and only its icon
    /// flies to that player's card. There the card shakes slightly, the icon is added as the 4th icon, and the reason shows
    /// left of it over the other icons before fading to reveal them. The icon stays until their next stream starts. The
    /// icons are UI Skin entries (Deplatformed / Server Down badge icons).
    /// </summary>
    [Serializable]
    public sealed class StreamAlertLook
    {
        [Tooltip("Play the alert (the badge on the row shows either way).")]
        public bool alert = true;
        [Tooltip("Show the alert for your own stream too (you already get the big splash).")]
        public bool alertForYou = false;
        [Tooltip("Deplatformed: the alert's and the badge's colour.")]
        public Color deplatformColour = new Color(1f, 0.33f, 0.33f);
        [Tooltip("Server Down: the alert's and the badge's colour.")]
        public Color serverDownColour = new Color(1f, 0.6f, 0.2f);
        [Tooltip("The alert's and the badge's text colour.")]
        public Color textColour = Color.white;
        [Tooltip("The alert's height.")]
        [Range(40f, 140f)] public float alertHeight = 70f;
        [Tooltip("Seconds the alert stays before it flies to the row.")]
        [Range(0.5f, 6f)] public float alertSeconds = 2.2f;
        [Tooltip("The badge's height on a list-style row. The in-game player cards (since 7 December) size the badge to their row of icons instead.")]
        [Range(18f, 48f)] public float badgeHeight = 28f;
        [Tooltip("Show the words (\"Deplatformed\") on a list-style row's badge. The in-game player cards (since 7 December) show only the icon; its tooltip names it.")]
        public bool badgeWords = true;
        [Tooltip("The player's card shakes slightly and settles as the Deplatformed / Server Down icon is added (with a soft thud).")]
        [FormerlySerializedAs("rowFlash")] public bool rowShake = true;
        [Tooltip("How hard the alert and the player's card shake (0 = still). The card shakes at about half this.")]
        [Range(0f, 30f)] public float shake = 10f;
        [Tooltip("Seconds \"DEPLATFORMED\" / \"SERVER DOWN\" shows on the player's card, left of the new icon and over the Cash / Influence / Trophy icons, before it fades and they come back (0 = no words, the icon is just added).")]
        [Range(0f, 6f)] public float reasonSeconds = 2f;

        public static StreamAlertLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.streamAlerts : null;
            }
        }

        public static StreamAlertLook OrDefault => Current ?? s_Default;

        static readonly StreamAlertLook s_Default = new StreamAlertLook();
    }
}

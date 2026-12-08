using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Donation pop-up (2026-12-08): when a Hype Man's guests score on arrival, the panel at the bottom of the Stream
    /// Chat (the one that warns "one more Risk and you're deplatformed") turns into a donation alert for a moment: the guests'
    /// faces and "Loyal Fan donated +2 Cash!" on top, the streamer on the left and "Thanks for the Donation!" underneath. Then
    /// it fades away, or goes back to the warning if the stream is still one Risk from a Deplatform. Unticked colours follow
    /// the Hype Men community's colour.
    /// </summary>
    [Serializable]
    public sealed class DonationLook
    {
        [Tooltip("Show the donation pop-up (unticked: the guests' takes still fly to the menu bar, with no pop-up).")]
        public bool enabled = true;
        [Tooltip("The panel's fill.")]
        public Color fill = new Color(0.05f, 0.3f, 0.2f, 0.94f);
        [Tooltip("Tick for the panel's border colour (unticked: the Hype Men community's colour).")]
        public OptionalColour border = new OptionalColour(new Color(0.3f, 0.95f, 0.6f));
        [Tooltip("The header (\"Loyal Fan donated +2 Cash!\").")]
        public Color headerColour = Color.white;
        [Tooltip("The quote under it (\"Thanks for the Donation!\").")]
        public Color quoteColour = new Color(0.8f, 1f, 0.88f);
        [Tooltip("The size of each guest's face in the header.")]
        [Range(32f, 110f)] public float faceSize = 64f;
        [Tooltip("The most faces shown; more guests show as \"+2\" after the last face.")]
        [Range(1, 8)] public int maxFaces = 5;
        [Tooltip("Tick for the ring round each face (unticked: the Hype Men community's colour).")]
        public OptionalColour faceRing = new OptionalColour(Color.white);
        [Tooltip("Seconds the pop-up stays after the last guest's donation.")]
        [Range(0.5f, 6f)] public float holdSeconds = 2.2f;
        [Tooltip("Seconds it takes to fade away (or back to the Deplatform warning).")]
        [Range(0.1f, 2f)] public float fadeSeconds = 0.45f;
        [Tooltip("The streamer celebrates on the left (their Celebrate animation when they have one).")]
        public bool streamerCelebrates = true;

        public static DonationLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.donation : null;
            }
        }

        public static DonationLook OrDefault => Current ?? s_Default;

        static readonly DonationLook s_Default = new DonationLook();
    }
}

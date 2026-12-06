using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > How to Play viewer filter (2026-12-06): the shop's filter (All, each community, Risk, Shield, Trophies) above
    /// How to Play's list of every viewer. It is the same control as in the shop, so it takes the shop's colours by default
    /// (Site Colours > Shop); pick another Site Colours panel here, or change the sizes. Changes show straight away.
    /// </summary>
    [Serializable]
    public sealed class ViewerFilterLook
    {
        [Tooltip("Show the filter above How to Play's viewer list.")]
        public bool show = true;
        [Tooltip("The Site Colours panel the filter's button and tray take their colours from (Shop = exactly as in the shop).")]
        public SiteArea coloursFrom = SiteArea.Shop;
        [Tooltip("Height of the button and the tray.")]
        [Range(40f, 74f)] public float height = 64f;
        [Tooltip("Width of the button (icon, the filter's name and the arrow).")]
        [Range(140f, 360f)] public float buttonWidth = 210f;
        [Tooltip("Size of each filter in the tray (it shrinks when the list is too narrow for them all).")]
        [Range(28f, 56f)] public float optionSize = 46f;
        [Tooltip("Space between the filter and the viewer list under it.")]
        [Range(0f, 40f)] public float gap = 10f;

        /// <summary>The height of the band the filter sits in (the list starts under it).</summary>
        public const float BandHeight = 74f;

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static ViewerFilterLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.viewerFilter : null;
            }
        }

        public static ViewerFilterLook OrDefault => Current ?? s_Default;

        static readonly ViewerFilterLook s_Default = new ViewerFilterLook();
    }
}

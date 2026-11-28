using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Retired (2026-11-28): Server Down's last viewers in used to be a card of their own after the crash screen; they're
    /// part of the stream summary now (<see cref="ServerDownStrip"/>). This empty component stays only so game scenes built
    /// before then load without a missing-script warning; Rebuild Scenes and UI Prefabs removes it.
    /// </summary>
    [AddComponentMenu("")]
    public sealed class ServerDownView : MonoBehaviour
    {
    }
}

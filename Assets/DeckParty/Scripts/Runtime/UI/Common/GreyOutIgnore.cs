using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Put this on any part of your shop card prefab (and so its children) that must keep its colours when the card can't
    /// be bought and the rest of the card greys out (UI Skin > Shop > When It Can't Be Bought = Grey Out): a glow, a
    /// coloured stamp, an effect with its own colours. The price, copies left and sold-out stamp are skipped already.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Deck Party/Grey Out Ignore (shop card)")]
    public sealed class GreyOutIgnore : MonoBehaviour
    {
    }
}

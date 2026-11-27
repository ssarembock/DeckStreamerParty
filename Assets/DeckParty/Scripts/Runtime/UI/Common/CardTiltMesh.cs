using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Bends one picture of a card while its <see cref="CardTilt3D"/> tilts it (added at runtime; you don't add it yourself).
    /// It moves the picture's vertices through the card's perspective, so a flat card is drawn untouched.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CardTiltMesh : BaseMeshEffect
    {
        [System.NonSerialized] internal CardTilt3D owner;

        /// <summary>The card's tilt changed: rebuild this picture's mesh.</summary>
        internal void Dirty()
        {
            if (graphic != null) graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || owner == null || !owner.Tilted || vh == null) return;
            var space = transform;
            var card = owner.Card;
            var toCard = card.worldToLocalMatrix * space.localToWorldMatrix;
            var fromCard = space.worldToLocalMatrix * card.localToWorldMatrix;
            var vertex = new UIVertex();
            int count = vh.currentVertCount;
            for (int i = 0; i < count; i++)
            {
                vh.PopulateUIVertex(ref vertex, i);
                vertex.position = fromCard.MultiplyPoint3x4(owner.Project(toCard.MultiplyPoint3x4(vertex.position)));
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}

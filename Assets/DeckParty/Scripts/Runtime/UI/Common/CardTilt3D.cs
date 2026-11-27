using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Makes a card feel like a real one under the pointer (2026-11-27, the owned cards in the Audience and the viewer
    /// pickers): it tilts toward the side the pointer is on, as if pressed there, with true perspective, and grows a little;
    /// when the pointer leaves it eases back flat.
    /// <para>The game's canvases have no perspective (Screen Space Overlay), so rotating the card's transform would only
    /// squash it. Instead every picture on the card is bent through a perspective projection around the card's centre
    /// (<see cref="CardTiltMesh"/>, added to each one), and so are the texts and their inline icons. Only a card being tilted
    /// does any work; a flat card costs nothing.</para>
    /// The gamepad selector counts as the pointer (it moves <see cref="InputHelper.PointerPosition"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class CardTilt3D : MonoBehaviour
    {
        [Tooltip("Most the card tilts, in degrees (0 = no tilt). UI Skin > Shop > Owned Card Tilt sets it at runtime.")]
        [Range(0f, 25f)] public float maxTilt = 12f;
        [Tooltip("How far the viewer is from the card, in card heights: lower = stronger 3D.")]
        [Range(1f, 6f)] public float perspective = 2.4f;
        [Tooltip("How much the card grows while hovered.")]
        [Range(1f, 1.2f)] public float lift = 1.05f;
        [Tooltip("Seconds to follow the pointer (and to settle back).")]
        [Range(0.02f, 0.5f)] public float smoothing = 0.09f;
        [Tooltip("Optional: what grows (its scale). Empty: this card.")]
        public RectTransform liftTarget;

        RectTransform m_Rect;
        Vector2 m_Angles;
        Vector2 m_AngleVelocity;
        float m_Lift = 1f;
        float m_LiftVelocity;
        bool m_WasTilted;
        Quaternion m_Rotation = Quaternion.identity;
        Rect m_CardRect;
        float m_Distance;
        readonly List<CardTiltMesh> m_Meshes = new List<CardTiltMesh>();
        readonly List<TMP_Text> m_Texts = new List<TMP_Text>();
        bool m_Collected;
        Canvas m_Canvas;

        /// <summary>The card is tilted right now (its pictures are being bent).</summary>
        internal bool Tilted => m_WasTilted;

        /// <summary>The card itself (the space the tilt is worked out in).</summary>
        internal RectTransform Card => m_Rect != null ? m_Rect : m_Rect = (RectTransform)transform;

        /// <summary>Find the card's pictures and texts again (after its contents change, e.g. a new prefab).</summary>
        public void Refresh() => m_Collected = false;

        void OnDisable()
        {
            m_Canvas = null;
            m_Angles = Vector2.zero;
            m_AngleVelocity = Vector2.zero;
            m_Lift = 1f;
            m_LiftVelocity = 0f;
            var target = liftTarget != null ? liftTarget : Card;
            target.localScale = Vector3.one;
            if (m_WasTilted) Flatten();
        }

        void Collect()
        {
            m_Collected = true;
            m_Meshes.Clear();
            m_Texts.Clear();
            foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            {
                // Texts are bent through their own mesh (below); TextMeshPro's icon sub-meshes belong to their text.
                if (graphic is TMP_Text || graphic is TMP_SubMeshUI) continue;
                if (!graphic.TryGetComponent<CardTiltMesh>(out var mesh)) mesh = graphic.gameObject.AddComponent<CardTiltMesh>();
                mesh.owner = this;
                m_Meshes.Add(mesh);
            }
            GetComponentsInChildren(true, m_Texts);
        }

        void LateUpdate()
        {
            if (!m_Collected) Collect();
            var card = Card;
            float dt = Time.unscaledDeltaTime;

            Vector2 target = Vector2.zero;
            Vector2 normalised = Vector2.zero;
            bool hovered = maxTilt > 0f && Hovered(out normalised);
            if (hovered)
            {
                // The side under the pointer sinks away from the viewer: right of centre turns the right edge back (a turn
                // about Y), above centre tips the top edge back (a turn about X).
                target = new Vector2(normalised.y * maxTilt, -normalised.x * maxTilt);
            }
            m_Angles.x = Mathf.SmoothDamp(m_Angles.x, target.x, ref m_AngleVelocity.x, smoothing, Mathf.Infinity, dt);
            m_Angles.y = Mathf.SmoothDamp(m_Angles.y, target.y, ref m_AngleVelocity.y, smoothing, Mathf.Infinity, dt);
            m_Lift = Mathf.SmoothDamp(m_Lift, hovered ? lift : 1f, ref m_LiftVelocity, smoothing, Mathf.Infinity, dt);
            var scaleTarget = liftTarget != null ? liftTarget : card;
            if (Mathf.Abs(scaleTarget.localScale.x - m_Lift) > 0.0005f) scaleTarget.localScale = new Vector3(m_Lift, m_Lift, 1f);

            bool tilted = m_Angles.sqrMagnitude > 0.0004f;
            if (!tilted)
            {
                if (m_WasTilted) Flatten();
                return;
            }
            m_WasTilted = true;
            m_Rotation = Quaternion.Euler(m_Angles.x, m_Angles.y, 0f);
            m_CardRect = card.rect;
            m_Distance = Mathf.Max(1f, m_CardRect.height) * Mathf.Max(1f, perspective);
            foreach (var mesh in m_Meshes)
                if (mesh != null) mesh.Dirty();
            foreach (var text in m_Texts)
                if (text != null && text.isActiveAndEnabled) BendText(text);
        }

        /// <summary>Back to flat: every picture and text rebuilt untouched.</summary>
        void Flatten()
        {
            m_WasTilted = false;
            m_Angles = Vector2.zero;
            foreach (var mesh in m_Meshes)
                if (mesh != null) mesh.Dirty();
            foreach (var text in m_Texts)
                if (text != null && text.isActiveAndEnabled) text.ForceMeshUpdate();
        }

        /// <summary>Whether the pointer (or the gamepad selector) is on the card, and where: -1..1 from its centre.</summary>
        bool Hovered(out Vector2 normalised)
        {
            normalised = Vector2.zero;
            var card = Card;
            if (m_Canvas == null) m_Canvas = card.GetComponentInParent<Canvas>();
            var canvas = m_Canvas;
            if (canvas == null) return false;
            var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var pointer = InputHelper.PointerPosition;
            if (!RectTransformUtility.RectangleContainsScreenPoint(card, pointer, camera)) return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(card, pointer, camera, out var local)) return false;
            var rect = card.rect;
            normalised = new Vector2(
                Mathf.Clamp((local.x - rect.center.x) / Mathf.Max(1f, rect.width * 0.5f), -1f, 1f),
                Mathf.Clamp((local.y - rect.center.y) / Mathf.Max(1f, rect.height * 0.5f), -1f, 1f));
            return true;
        }

        /// <summary>A point in the card's space, turned and seen in perspective (flattened back onto the card).</summary>
        internal Vector3 Project(Vector3 point)
        {
            var centre = (Vector3)m_CardRect.center;
            var turned = m_Rotation * new Vector3(point.x - centre.x, point.y - centre.y, 0f);
            // +Z goes into the screen: what turns away gets smaller, what turns toward the viewer gets bigger.
            float scale = m_Distance / Mathf.Max(1f, m_Distance + turned.z);
            return new Vector3(centre.x + turned.x * scale, centre.y + turned.y * scale, point.z);
        }

        void BendText(TMP_Text text)
        {
            // Start from the text's flat mesh each frame, then bend every vertex (letters and inline icons).
            text.ForceMeshUpdate();
            var info = text.textInfo;
            if (info == null) return;
            var space = text.transform;
            var card = Card;
            var toCard = card.worldToLocalMatrix * space.localToWorldMatrix;
            var fromCard = space.worldToLocalMatrix * card.localToWorldMatrix;
            for (int m = 0; m < info.meshInfo.Length; m++)
            {
                var vertices = info.meshInfo[m].vertices;
                if (vertices == null) continue;
                int count = Mathf.Min(vertices.Length, info.meshInfo[m].vertexCount);
                for (int v = 0; v < count; v++)
                    vertices[v] = fromCard.MultiplyPoint3x4(Project(toCard.MultiplyPoint3x4(vertices[v])));
            }
            text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}

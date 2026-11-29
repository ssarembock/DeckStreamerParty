using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Keeps every canvas's scale usable while the window is being resized (2026-11-29). Unity's Canvas Scaler (Expand)
    /// divides the window size by the reference resolution: a window dragged down to no height or no width gives a scale
    /// of 0, every canvas rectangle becomes infinite or NaN, and layout, text and mesh generation fed those sizes can bring
    /// the game down. This runs after every Update and, while the window is degenerate, holds each canvas at the last
    /// usable scale, so the UI keeps its last good layout until the window has a size again. It costs nothing otherwise.
    /// Created automatically at start-up; nothing to set up in a scene.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    [AddComponentMenu("")]
    public sealed class CanvasScaleGuard : MonoBehaviour
    {
        static CanvasScaleGuard s_Instance;
        readonly List<CanvasScaler> m_Scalers = new List<CanvasScaler>();
        float m_LastGoodScale = 1f;
        bool m_Dirty = true;
        bool m_WasUsable = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (s_Instance != null) return;
            var go = new GameObject("[CanvasScaleGuard]");
            go.hideFlags = HideFlags.HideInHierarchy;
            DontDestroyOnLoad(go);
            s_Instance = go.AddComponent<CanvasScaleGuard>();
        }

        void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

        void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode) => m_Dirty = true;

        /// <summary>The window has a real size on both sides.</summary>
        static bool WindowUsable => Screen.width >= 2 && Screen.height >= 2;

        void LateUpdate()
        {
            bool usable = WindowUsable;
            // Entering a degenerate size: look the canvases up again (some are made at runtime, e.g. the gamepad selector's).
            if (!usable && m_WasUsable) m_Dirty = true;
            m_WasUsable = usable;
            if (usable)
            {
                // The scale Expand gives the main canvases at the 16:9 reference, for when the window collapses.
                float scale = Mathf.Min(Screen.width / DesignFrame.Width, Screen.height / DesignFrame.Height);
                if (scale > 0.0001f && !float.IsNaN(scale) && !float.IsInfinity(scale)) m_LastGoodScale = scale;
                return;
            }

            if (m_Dirty)
            {
                m_Dirty = false;
                m_Scalers.Clear();
                m_Scalers.AddRange(FindObjectsByType<CanvasScaler>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));
            }
            foreach (var scaler in m_Scalers)
            {
                if (scaler == null || !scaler.isActiveAndEnabled || !scaler.TryGetComponent<Canvas>(out var canvas)) continue;
                float current = canvas.scaleFactor;
                if (current > 0.0001f && !float.IsNaN(current) && !float.IsInfinity(current)) continue;
                canvas.scaleFactor = m_LastGoodScale;
            }
        }
    }
}

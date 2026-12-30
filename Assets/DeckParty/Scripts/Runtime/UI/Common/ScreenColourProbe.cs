using System;
using System.Collections;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Grabs the finished frame (everything drawn, the UI included) so a tool can read the exact colours the game puts on
    /// screen (2026-12-29, Deck Party > Testing > Check Button Colours). <paramref name="prepare"/> runs first and the frame
    /// after it is captured, so anything it adds (reference swatches) is in the picture; <paramref name="cleanUp"/> runs once
    /// the picture is taken. Used only by the editor tool; nothing in the game calls it.
    /// </summary>
    public sealed class ScreenColourProbe : MonoBehaviour
    {
        Action m_Prepare;
        Action<Texture2D> m_Done;
        Action m_CleanUp;

        public static void Capture(Action prepare, Action<Texture2D> done, Action cleanUp)
        {
            var go = new GameObject("ScreenColourProbe") { hideFlags = HideFlags.HideAndDontSave };
            var probe = go.AddComponent<ScreenColourProbe>();
            probe.m_Prepare = prepare;
            probe.m_Done = done;
            probe.m_CleanUp = cleanUp;
            probe.StartCoroutine(probe.Run());
        }

        IEnumerator Run()
        {
            try { m_Prepare?.Invoke(); }
            catch (Exception e) { Debug.LogException(e); }
            // One whole frame with the swatches in it, then the end of the next one (the UI is drawn by then).
            yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D shot = null;
            try { shot = ScreenCapture.CaptureScreenshotAsTexture(); }
            catch (Exception e) { Debug.LogException(e); }
            try { m_CleanUp?.Invoke(); }
            catch (Exception e) { Debug.LogException(e); }
            try { m_Done?.Invoke(shot); }
            catch (Exception e) { Debug.LogException(e); }
            if (shot != null) Destroy(shot);
            Destroy(gameObject);
        }
    }
}

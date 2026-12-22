using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.SceneManagement;

namespace DeckParty
{
    /// <summary>
    /// TextMeshPro settings for the scripts added on 2026-12-21.
    ///
    /// Hindi and Tamil: every text gets the ligature ("liga") and mark-positioning ("mark", "mkmk") features while one of
    /// them is the language, so the font's joined letters and vowel marks are used where TextMeshPro can apply them. The
    /// scenes' texts only have kerning, so texts are updated when the language changes, when a scene loads, and the first
    /// time any other text (a card, a row, a pop-up made at runtime) draws. Switching to another language takes the
    /// features off again, so the other languages look exactly as before.
    ///
    /// Korean: TextMeshPro's modern Hangul line breaking (lines break between words, as Korean is written, not between any
    /// two syllables).
    /// </summary>
    public static class ComplexScriptText
    {
        static readonly OTL_FeatureTag[] s_Features = { OTL_FeatureTag.liga, OTL_FeatureTag.mark, OTL_FeatureTag.mkmk };

        static bool s_Installed;
        static bool s_Wanted;
        /// <summary>Texts this class added features to (instance ids), so only those lose them again.</summary>
        static readonly HashSet<int> s_Added = new HashSet<int>();
        static readonly List<OTL_FeatureTag> s_AddedToDefaults = new List<OTL_FeatureTag>();
        static readonly List<TMP_Text> s_Dirty = new List<TMP_Text>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (s_Installed) return;
            s_Installed = true;
            s_Wanted = false;
            s_Added.Clear();
            s_AddedToDefaults.Clear();
            s_Dirty.Clear();

            if (TMP_Settings.instance != null && !TMP_Settings.useModernHangulLineBreakingRules)
                TMP_Settings.useModernHangulLineBreakingRules = true;

            // Removed first, so entering Play Mode without a domain reload never subscribes twice.
            Loc.Changed -= Refresh;
            Loc.Changed += Refresh;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
            Canvas.preWillRenderCanvases -= FlushDirty;
            Canvas.preWillRenderCanvases += FlushDirty;
            Application.quitting -= OnQuitting;
            Application.quitting += OnQuitting;
            Refresh();
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (s_Wanted) Sweep();
        }

        static void OnQuitting() => s_Installed = false;

        static void Refresh()
        {
            bool wanted = IndicText.NeedsShaping(Loc.LanguageCode);
            if (wanted == s_Wanted) return;
            s_Wanted = wanted;
            UpdateDefaults();
            Sweep();
        }

        /// <summary>Texts made from now on copy TextMeshPro's default feature list.</summary>
        static void UpdateDefaults()
        {
            if (TMP_Settings.instance == null) return;
            var defaults = TMP_Settings.fontFeatures;
            if (defaults == null) return;
            if (s_Wanted)
            {
                foreach (var feature in s_Features)
                    if (!defaults.Contains(feature))
                    {
                        defaults.Add(feature);
                        s_AddedToDefaults.Add(feature);
                    }
            }
            else
            {
                foreach (var feature in s_AddedToDefaults) defaults.Remove(feature);
                s_AddedToDefaults.Clear();
            }
        }

        static void Sweep()
        {
            var texts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var text in texts)
                if (Fix(text)) Redraw(text);
            if (!s_Wanted) s_Added.Clear();
        }

        /// <summary>Adds or removes the features; true when the list changed.</summary>
        static bool Fix(TMP_Text text)
        {
            if (text == null) return false;
            var features = text.fontFeatures;
            if (features == null) return false;
            bool changed = false;
            int id = text.GetInstanceID();
            if (s_Wanted)
            {
                foreach (var feature in s_Features)
                    if (!features.Contains(feature))
                    {
                        features.Add(feature);
                        changed = true;
                    }
                if (changed) s_Added.Add(id);
            }
            else if (s_Added.Contains(id))
            {
                foreach (var feature in s_Features) changed |= features.Remove(feature);
            }
            return changed;
        }

        static void Redraw(TMP_Text text)
        {
            if (text != null && text.isActiveAndEnabled) text.fontFeatures = text.fontFeatures;   // marks it for a rebuild
        }

        /// <summary>A text that drew without the features: fix it now, redraw it before the next frame's canvases render.</summary>
        static void OnTextChanged(Object changed)
        {
            if (!s_Wanted || !(changed is TMP_Text text)) return;
            if (Fix(text) && !s_Dirty.Contains(text)) s_Dirty.Add(text);
        }

        /// <summary>Outside the canvas rebuild, where marking a text dirty is allowed.</summary>
        static void FlushDirty()
        {
            if (s_Dirty.Count == 0) return;
            var pending = s_Dirty.ToArray();
            s_Dirty.Clear();
            foreach (var text in pending) Redraw(text);
        }
    }
}

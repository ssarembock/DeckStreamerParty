using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Hindi (Devanagari) and Tamil text for TextMeshPro (2026-12-21).
    ///
    /// TextMeshPro has no Indic shaping engine: it draws characters in the order they are stored and applies at most one
    /// ligature from the font per glyph. Readers expect some vowel signs to be drawn BEFORE the consonant they follow in
    /// the stored text (Hindi ि, Tamil ெ ே ை, and the first half of Tamil ொ ோ ௌ), so <see cref="ToVisualOrder"/> moves
    /// them there once, when <see cref="Loc"/> loads the language. The reph (र् at the start of a cluster, drawn as a hook
    /// above the end of the syllable) is moved after the syllable only when the font gives TextMeshPro a ligature for र + ्,
    /// otherwise it stays readable in its written order.
    ///
    /// What this can't do: conjuncts that the font only builds in several steps (half form, then a joined form) show as
    /// half forms or with a visible virama. <see cref="ComplexScriptText"/> switches on the ligature and mark features
    /// that TextMeshPro does support while one of these languages is picked.
    /// </summary>
    public static class IndicText
    {
        public static bool NeedsShaping(string code) => code == "hi" || code == "ta";

        // ------------------------------------------------------------------ Devanagari

        const char DevaNukta = '़';
        const char DevaVirama = '्';
        const char DevaSignI = 'ि';
        const char DevaRa = 'र';
        const char ZeroWidthJoiner = '‍';
        const char ZeroWidthNonJoiner = '‌';

        static bool IsDevaConsonant(char c) =>
            (c >= 'क' && c <= 'ह') || (c >= 'क़' && c <= 'य़') || (c >= 'ॸ' && c <= 'ॿ');

        /// <summary>Vowel signs and marks that belong to the syllable before them.</summary>
        static bool IsDevaDependent(char c) =>
            (c >= 'ऀ' && c <= 'ः') || c == 'ऺ' || c == 'ऻ' || (c >= 'ा' && c <= 'ौ') ||
            (c >= 'ॎ' && c <= 'ॏ') || (c >= '॑' && c <= 'ॗ') || c == 'ॢ' || c == 'ॣ';

        /// <summary>Vowel signs drawn to the right of the consonant with their own width (the reph sits above their stem).</summary>
        static bool IsDevaRightSpacing(char c) =>
            c == 'ऻ' || c == 'ा' || c == 'ी' || (c >= 'ॉ' && c <= 'ौ') || c == 'ॎ' || c == 'ॏ';

        // ------------------------------------------------------------------ Tamil

        const char TamilVirama = '்';
        const char TamilSignE = 'ெ';
        const char TamilSignEe = 'ே';
        const char TamilSignAi = 'ை';
        const char TamilSignAa = 'ா';
        const char TamilAuLength = 'ௗ';
        const char TamilKa = 'க';
        const char TamilSsa = 'ஷ';

        static bool IsTamilConsonant(char c) => c >= 'க' && c <= 'ஹ';

        // ------------------------------------------------------------------ reordering

        /// <summary>
        /// Moves the vowel signs that are drawn first in front of their consonant cluster. Only Devanagari and Tamil letters
        /// move, so ASCII placeholders ("{count}"), rich-text tags and icon sprites are never touched. Not idempotent: call it
        /// once per stored string.
        /// </summary>
        public static string ToVisualOrder(string text)
        {
            if (string.IsNullOrEmpty(text) || !HasIndic(text)) return text;

            var sb = new StringBuilder(text.Length + 8);
            int i = 0;
            while (i < text.Length)
            {
                char c = text[i];
                if (IsDevaConsonant(c)) i = Devanagari(text, i, sb);
                else if (IsTamilConsonant(c)) i = Tamil(text, i, sb);
                else sb.Append(text[i++]);
            }
            return sb.ToString();
        }

        static bool HasIndic(string text)
        {
            foreach (char c in text)
                if ((c >= 'ऀ' && c <= 'ॿ') || (c >= '஀' && c <= '௿')) return true;
            return false;
        }

        /// <summary>One Devanagari syllable starting at a consonant; returns the index after it.</summary>
        static int Devanagari(string text, int start, StringBuilder sb)
        {
            // Consonant cluster: C [nukta] (virama [ZWJ] C [nukta])* [virama]
            int i = start;
            while (true)
            {
                i++;                                                            // the consonant
                if (i < text.Length && text[i] == DevaNukta) i++;
                if (i < text.Length && text[i] == DevaVirama)
                {
                    int next = i + 1;
                    if (next < text.Length && text[next] == ZeroWidthJoiner) next++;
                    if (next < text.Length && IsDevaConsonant(text[next]))
                    {
                        i = next;
                        continue;
                    }
                    i++;                                                        // a dead consonant ends the cluster
                    if (i < text.Length && (text[i] == ZeroWidthJoiner || text[i] == ZeroWidthNonJoiner)) i++;
                }
                break;
            }
            int clusterEnd = i;

            // Vowel signs and marks that follow it.
            while (i < text.Length && IsDevaDependent(text[i])) i++;
            int end = i;

            int preBase = -1;
            for (int k = clusterEnd; k < end; k++)
                if (text[k] == DevaSignI) { preBase = k; break; }

            // Reph: र् at the start of a cluster that goes on to another consonant (not the eyelash form र्‍).
            bool reph = clusterEnd - start > 2 && text[start] == DevaRa && text[start + 1] == DevaVirama &&
                        IsDevaConsonant(text[start + 2]) && RephFormAvailable;

            if (preBase < 0 && !reph)
            {
                sb.Append(text, start, end - start);
                return end;
            }

            if (preBase >= 0) sb.Append(DevaSignI);
            int bodyStart = reph ? start + 2 : start;
            sb.Append(text, bodyStart, clusterEnd - bodyStart);
            if (!reph)
            {
                for (int k = clusterEnd; k < end; k++)
                    if (k != preBase) sb.Append(text[k]);
                return end;
            }

            // Reph goes after the right-hand vowel signs (above their stem) and before the other marks.
            for (int k = clusterEnd; k < end; k++)
                if (k != preBase && IsDevaRightSpacing(text[k])) sb.Append(text[k]);
            sb.Append(DevaRa).Append(DevaVirama);
            for (int k = clusterEnd; k < end; k++)
                if (k != preBase && !IsDevaRightSpacing(text[k])) sb.Append(text[k]);
            return end;
        }

        /// <summary>One Tamil syllable starting at a consonant; returns the index after it.</summary>
        static int Tamil(string text, int start, StringBuilder sb)
        {
            int i = start + 1;
            // க்ஷ is the one common Tamil conjunct: its vowel sign goes before the whole of it.
            if (text[start] == TamilKa && i + 1 < text.Length && text[i] == TamilVirama && text[i + 1] == TamilSsa) i += 2;
            int clusterEnd = i;
            if (i >= text.Length)
            {
                sb.Append(text, start, i - start);
                return i;
            }

            char sign = text[i];
            char before, after = '\0';
            switch (sign)
            {
                case TamilSignE: case TamilSignEe: case TamilSignAi: before = sign; break;
                case 'ொ': before = TamilSignE; after = TamilSignAa; break;     // ொ = ெ + ா
                case 'ோ': before = TamilSignEe; after = TamilSignAa; break;    // ோ = ே + ா
                case 'ௌ': before = TamilSignE; after = TamilAuLength; break;   // ௌ = ெ + ௗ
                default:
                    sb.Append(text, start, clusterEnd - start);
                    return clusterEnd;
            }

            sb.Append(before);
            sb.Append(text, start, clusterEnd - start);
            if (after != '\0') sb.Append(after);
            return clusterEnd + 1;
        }

        // ------------------------------------------------------------------ font probe

        static bool? s_RephForm;

        /// <summary>
        /// True when a Devanagari font TextMeshPro can reach turns र + ् into a reph glyph through a ligature. Checked once;
        /// with no such font the reph keeps its written order (a visible र्), which still reads correctly.
        /// </summary>
        public static bool RephFormAvailable
        {
            get
            {
                if (s_RephForm == null) s_RephForm = HasLigature(DevaRa, DevaVirama);
                return s_RephForm.Value;
            }
        }

        static bool HasLigature(char first, char second)
        {
            try
            {
                var asset = FindFontWith(first);
                if (asset == null || !asset.HasCharacter(second, false, true)) return false;
                var table = asset.characterLookupTable;
                if (table == null || !table.TryGetValue(first, out var a) || !table.TryGetValue(second, out var b)) return false;
                var records = asset.fontFeatureTable?.ligatureRecords;
                if (records == null) return false;
                foreach (var record in records)
                {
                    var parts = record.componentGlyphIDs;
                    if (parts != null && parts.Length == 2 && parts[0] == a.glyphIndex && parts[1] == b.glyphIndex) return true;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not check the Devanagari font's ligatures ({e.Message}).");
            }
            return false;
        }

        /// <summary>The first font asset in TextMeshPro's fallback chains that has this character (added to it if dynamic).</summary>
        static TMP_FontAsset FindFontWith(char c)
        {
            var seen = new HashSet<TMP_FontAsset>();
            var queue = new Queue<TMP_FontAsset>();
            void Push(TMP_FontAsset asset)
            {
                if (asset != null && seen.Add(asset)) queue.Enqueue(asset);
            }

            if (TMP_Settings.instance != null)
            {
                Push(TMP_Settings.defaultFontAsset);
                var fallbacks = TMP_Settings.fallbackFontAssets;
                if (fallbacks != null)
                    foreach (var asset in fallbacks) Push(asset);
            }
            while (queue.Count > 0)
            {
                var asset = queue.Dequeue();
                if (asset.HasCharacter(c, false, true)) return asset;
                if (asset.fallbackFontAssetTable != null)
                    foreach (var fallback in asset.fallbackFontAssetTable) Push(fallback);
            }
            return null;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Viewers in chat send emojis that float up from their cards and fade away. Which ones, and how often, follow how close
    /// the stream is to being deplatformed: calm chats send mostly peaceful emojis now and then, tense chats argue, and one
    /// Deplatform Risk from the limit they get angry and spam. Viewers who carry risk themselves lean angrier.
    /// Art and timing live in the Game Database (Viewer Emojis): animated emojis (UI prefabs with their own Animator) when
    /// any are set, else still sprites, else a little text stand-in. Purely cosmetic and local (never networked).
    /// </summary>
    public sealed class ViewerEmojiView : MonoBehaviour
    {
        public enum Mood { Peaceful = 0, Argumentative = 1, Angry = 2 }

        [SerializeField] internal HouseView house;
        [Tooltip("Where the floating emojis live (above the cards).")]
        [SerializeField] internal RectTransform layer;

        const int MaxFloating = 24;
        /// <summary>Finished animated emojis kept (inactive) for reuse, across all prefabs.</summary>
        const int MaxPooled = 24;
        /// <summary>Design size used when an animated prefab's root has no usable size.</summary>
        const float DefaultNaturalSize = 512f;

        // Chance of each mood (peaceful, argumentative, angry) by danger level, for calm viewers and for risky ones.
        static readonly int[][] s_Calm = { new[] { 80, 18, 2 }, new[] { 45, 45, 10 }, new[] { 10, 40, 50 } };
        static readonly int[][] s_Risky = { new[] { 35, 50, 15 }, new[] { 15, 55, 30 }, new[] { 0, 30, 70 } };
        static readonly string[] s_FallbackText = { ":)", "?!", "#@!" };
        static readonly Color[] s_FallbackColor = { new Color32(107, 227, 139, 255), new Color32(255, 154, 61, 255), new Color32(255, 90, 90, 255) };
        static readonly HashSet<GameObject> s_Warned = new HashSet<GameObject>();

        /// <summary>One emoji on screen: a still sprite / text (Graphic) or an animated prefab (CanvasGroup + Animators).</summary>
        sealed class Floater
        {
            public RectTransform Rect;
            public Graphic Graphic;
            public CanvasGroup Group;
            public RectTransform Fit;
            public Animator[] Animators;
            /// <summary>The animated prefab it was made from (pool key); null for sprites and text.</summary>
            public GameObject Prefab;
        }

        PlayerState m_State;
        bool m_Live;
        float m_NextAt;
        Object m_LastPick;
        int m_PooledCount;
        readonly List<Floater> m_Floating = new List<Floater>();
        readonly Dictionary<GameObject, Stack<Floater>> m_Pool = new Dictionary<GameObject, Stack<Floater>>();
        readonly Dictionary<GameObject, Vector2> m_NaturalSize = new Dictionary<GameObject, Vector2>();
        readonly List<GuestCardView> m_Candidates = new List<GuestCardView>();

        /// <summary>Danger level 0 (calm), 1 (tense) or 2 (one Deplatform Risk from the limit).</summary>
        public static int DangerLevel(PlayerState s)
        {
            if (s == null || s.Phase != GamePhase.Party) return 0;
            int net = PartyEngine.NetTrouble(s);
            if (net <= 0) return 0;
            return net >= PartyEngine.RiskLimit(s) - 1 ? 2 : 1;
        }

        /// <param name="live">False while the board isn't showing a live stream (shop, scoring sequence...).</param>
        public void Render(PlayerState s, bool live)
        {
            m_State = s;
            bool wasLive = m_Live;
            m_Live = live && s != null && s.Phase == GamePhase.Party && s.House.Count > 0;
            if (m_Live && !wasLive) m_NextAt = Time.unscaledTime + Random.Range(0.3f, 1.2f);
        }

        /// <summary>Removes every floating emoji (switching boards, stream over). Animated ones go back to the pool.</summary>
        public void Clear()
        {
            StopAllCoroutines();
            for (int i = m_Floating.Count - 1; i >= 0; i--) Recycle(m_Floating[i]);
            m_Floating.Clear();
            m_Live = false;
        }

        /// <summary>
        /// Hidden with its parent (shop, scene change): the floating emojis are destroyed rather than pooled, because Unity
        /// won't toggle children while their parent is being deactivated (and paused ones would reappear frozen).
        /// </summary>
        void OnDisable()
        {
            StopAllCoroutines();
            foreach (var floater in m_Floating)
                if (floater.Rect != null) Destroy(floater.Rect.gameObject);
            m_Floating.Clear();
            m_Live = false;
        }

        void OnDestroy()
        {
            m_Pool.Clear();
            m_PooledCount = 0;
        }

        void Update()
        {
            if (!m_Live || house == null || layer == null || !FxLibrary.Current.viewerEmojis) return;
            if (Time.unscaledTime < m_NextAt) return;

            var set = GameDatabase.Instance.viewerEmojis;
            int level = DangerLevel(m_State);
            float interval = level == 0 ? set.calmInterval : level == 1 ? set.tenseInterval : set.heatedInterval;
            // Bigger chats chatter more.
            float crowd = Mathf.Clamp(m_State.House.Count / 4f, 1f, 2.5f);
            m_NextAt = Time.unscaledTime + interval / crowd * Random.Range(0.6f, 1.4f) * AppSettings.AnimationTimeScale;
            Spawn(set, level);
        }

        void Spawn(ViewerEmojiSet set, int level)
        {
            m_Floating.RemoveAll(f => f.Rect == null);
            if (m_Floating.Count >= MaxFloating) return;

            m_Candidates.Clear();
            foreach (var card in house.Cards)
                if (card.gameObject.activeInHierarchy && !card.IsEmpty && m_State.House.Contains(card.GuestId)) m_Candidates.Add(card);
            if (m_Candidates.Count == 0) return;

            var chosen = m_Candidates[Random.Range(0, m_Candidates.Count)];
            var guest = m_State.Find(chosen.GuestId);
            bool risky = guest != null && PartyEngine.HasTroubleProperty(m_State, guest);
            var mood = PickMood(level, risky);

            float scale = house.CardScale;
            float size = set.size * Mathf.Lerp(0.8f, 1.1f, Mathf.InverseLerp(HouseView.MinCardScale, HouseView.MaxCardScale, scale));
            var floater = CreateFloater(set, mood, size);
            if (floater == null) return;
            m_Floating.Add(floater);

            // Start just above the card's head, a little off-centre.
            var cardRect = chosen.AnimRoot;
            var local = new Vector3(Random.Range(cardRect.rect.xMin, cardRect.rect.xMax) * 0.45f, cardRect.rect.yMax * 0.75f, 0f);
            var world = cardRect.TransformPoint(local);
            var rect = floater.Rect;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.localPosition = layer.InverseTransformPoint(world);
            rect.sizeDelta = Vector2.one * size;
            StartCoroutine(Rise(floater, set.rise, set.lifetime * AppSettings.AnimationTimeScale));
        }

        static Mood PickMood(int level, bool risky)
        {
            var weights = (risky ? s_Risky : s_Calm)[Mathf.Clamp(level, 0, 2)];
            int roll = Random.Range(0, weights[0] + weights[1] + weights[2]);
            if (roll < weights[0]) return Mood.Peaceful;
            if (roll < weights[0] + weights[1]) return Mood.Argumentative;
            return Mood.Angry;
        }

        Floater CreateFloater(ViewerEmojiSet set, Mood mood, float size)
        {
            // Animated emojis win as a whole: once any is set, the still sprites aren't mixed in.
            if (set.HasAnimated)
            {
                var prefab = Pick<GameObject>(set.AnimatedFor, mood);
                return prefab != null ? CreateAnimated(prefab, size, set.animationSpeed) : null;
            }

            var sprite = Pick<Sprite>(set.SpritesFor, mood);
            if (sprite != null)
            {
                var image = UiFactory.Image("Emoji", layer, Color.white, sprite);
                image.preserveAspect = true;
                return new Floater { Rect = image.rectTransform, Graphic = image };
            }
            if (set.HasArt) return null;

            // No art yet: a little text emoji so the effect is visible while the art is being made.
            int index = (int)mood;
            var label = UiFactory.Text("Emoji", layer, 30f, s_FallbackColor[index], TextAlignmentOptions.Center, true);
            label.text = s_FallbackText[index];
            label.outlineWidth = 0.25f;
            label.outlineColor = new Color32(0, 0, 0, 220);
            return new Floater { Rect = label.rectTransform, Graphic = label };
        }

        /// <summary>
        /// An animated emoji: a wrapper the size of the emoji (CanvasGroup for the fade, never blocking clicks), a Fit node at
        /// the prefab's own size scaled down to it, and the prefab inside, playing its Animator on unscaled time.
        /// </summary>
        Floater CreateAnimated(GameObject prefab, float size, float speed)
        {
            var floater = TakePooled(prefab);
            if (floater == null)
            {
                if (!(prefab.transform is RectTransform))
                {
                    if (s_Warned.Add(prefab))
                        Debug.LogWarning($"[Deck Party] Viewer emoji '{prefab.name}' is not a UI prefab (its root has no RectTransform), so it can't show in the chat. Use the prefabs in 90 Animated emojis 2D/Prefabs/Emojis.", prefab);
                    return null;
                }

                var root = new GameObject("Emoji " + prefab.name, typeof(RectTransform), typeof(CanvasGroup)).GetComponent<RectTransform>();
                root.SetParent(layer, false);
                var group = root.GetComponent<CanvasGroup>();
                group.blocksRaycasts = false;
                group.interactable = false;

                var fit = new GameObject("Fit", typeof(RectTransform)).GetComponent<RectTransform>();
                fit.SetParent(root, false);
                fit.anchorMin = fit.anchorMax = fit.pivot = new Vector2(0.5f, 0.5f);
                fit.anchoredPosition = Vector2.zero;
                fit.sizeDelta = NaturalSize(prefab);

                var instance = Instantiate(prefab, fit, false);
                instance.SetActive(true);
                var rect = (RectTransform)instance.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;
                rect.localRotation = Quaternion.identity;
                rect.localScale = Vector3.one;
                foreach (var graphic in instance.GetComponentsInChildren<Graphic>(true)) graphic.raycastTarget = false;

                var animators = instance.GetComponentsInChildren<Animator>(true);
                foreach (var animator in animators)
                {
                    animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                    animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    animator.applyRootMotion = false;
                }
                floater = new Floater { Rect = root, Group = group, Fit = fit, Animators = animators, Prefab = prefab };
            }
            else
            {
                floater.Rect.gameObject.SetActive(true);
                floater.Rect.SetAsLastSibling();
            }

            var natural = floater.Fit.sizeDelta;
            floater.Fit.localScale = Vector3.one * (size / Mathf.Max(1f, Mathf.Max(natural.x, natural.y)));
            floater.Rect.localScale = Vector3.one;
            floater.Group.alpha = 1f;
            float playback = Mathf.Max(0.05f, speed) / Mathf.Max(0.1f, AppSettings.AnimationTimeScale);
            foreach (var animator in floater.Animators)
                if (animator != null) animator.speed = playback;
            return floater;
        }

        /// <summary>The prefab root's own size (the pack's emojis are 512 x 512), cached per prefab.</summary>
        Vector2 NaturalSize(GameObject prefab)
        {
            if (m_NaturalSize.TryGetValue(prefab, out var size)) return size;
            size = Vector2.zero;
            if (prefab.transform is RectTransform rect)
                size = rect.anchorMin == rect.anchorMax ? rect.sizeDelta : rect.rect.size;
            if (size.x < 1f || size.y < 1f) size = Vector2.one * DefaultNaturalSize;
            m_NaturalSize[prefab] = size;
            return size;
        }

        Floater TakePooled(GameObject prefab)
        {
            if (!m_Pool.TryGetValue(prefab, out var stack)) return null;
            while (stack.Count > 0)
            {
                var floater = stack.Pop();
                m_PooledCount--;
                if (floater.Rect != null) return floater;
            }
            return null;
        }

        /// <summary>Finished emoji: animated ones are kept for reuse (up to MaxPooled), the rest are destroyed.</summary>
        void Recycle(Floater floater)
        {
            m_Floating.Remove(floater);
            if (floater.Rect == null) return;
            if (floater.Prefab != null && m_PooledCount < MaxPooled)
            {
                floater.Rect.gameObject.SetActive(false);
                if (!m_Pool.TryGetValue(floater.Prefab, out var stack)) m_Pool[floater.Prefab] = stack = new Stack<Floater>();
                stack.Push(floater);
                m_PooledCount++;
                return;
            }
            Destroy(floater.Rect.gameObject);
        }

        /// <summary>
        /// A random entry of the wanted mood's list, falling back to the nearest mood that has one. Avoids showing the same
        /// emoji twice in a row when the list has a choice.
        /// </summary>
        T Pick<T>(System.Func<int, List<T>> listFor, Mood mood) where T : Object
        {
            int start = (int)mood;
            for (int distance = 0; distance < 3; distance++)
            {
                for (int side = 0; side < 2; side++)
                {
                    if (distance == 0 && side == 1) continue;
                    int index = side == 0 ? start - distance : start + distance;
                    if (index < 0 || index > 2) continue;
                    var list = listFor(index);
                    int count = 0;
                    foreach (var item in list) if (item != null) count++;
                    if (count == 0) continue;

                    var pick = NthValid(list, Random.Range(0, count));
                    if (count > 1 && pick == m_LastPick) pick = NthValid(list, Random.Range(0, count));
                    m_LastPick = pick;
                    return pick;
                }
            }
            return null;
        }

        static T NthValid<T>(List<T> list, int n) where T : Object
        {
            foreach (var item in list)
            {
                if (item == null) continue;
                if (n-- == 0) return item;
            }
            return null;
        }

        IEnumerator Rise(Floater floater, float distance, float lifetime)
        {
            var rect = floater.Rect;
            var start = rect.anchoredPosition;
            float sway = Random.Range(-18f, 18f);
            float phase = Random.value * 6f;
            lifetime = Mathf.Max(0.2f, lifetime);
            for (float t = 0f; t < lifetime; t += Time.unscaledDeltaTime)
            {
                if (rect == null) yield break;
                float k = t / lifetime;
                rect.anchoredPosition = start + new Vector2(Mathf.Sin(k * 5f + phase) * 6f + sway * k, distance * UITween.EaseOutCubic(k));
                rect.localScale = Vector3.one * (k < 0.12f ? Mathf.Lerp(0.2f, 1.1f, k / 0.12f) : Mathf.Lerp(1.1f, 0.95f, (k - 0.12f) / 0.88f));
                SetAlpha(floater, k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f);
                yield return null;
            }
            Recycle(floater);
        }

        static void SetAlpha(Floater floater, float alpha)
        {
            if (floater.Group != null)
            {
                floater.Group.alpha = alpha;
                return;
            }
            if (floater.Graphic == null) return;
            var c = floater.Graphic.color;
            c.a = alpha;
            floater.Graphic.color = c;
        }
    }
}

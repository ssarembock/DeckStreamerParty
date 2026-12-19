using DeckParty.Core;
using DeckParty.Platforms;
using DeckParty.UI;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Keeps achievements running in the background for the whole session: checks them once at start-up (an achievement
    /// added later may already be earned), shows the pop-up for every achievement and a notice for every streamer or emote unlocked, saves counters every few seconds, syncs with the
    /// store when it signs in and retries anything that couldn't be sent.
    /// </summary>
    [AddComponentMenu("")]
    public sealed class AchievementRunner : MonoBehaviour
    {
        const float RetrySeconds = 30f;
        /// <summary>Counters going up are saved this often (an unlock is saved at once).</summary>
        const float SaveSeconds = 3f;

        float m_NextRetry;
        float m_NextSave;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (FindFirstObjectByType<AchievementRunner>() != null) return;
            var go = new GameObject("[Achievements]");
            go.hideFlags = HideFlags.HideInHierarchy;
            DontDestroyOnLoad(go);
            go.AddComponent<AchievementRunner>();
        }

        void Awake()
        {
            Achievements.Unlocked += OnAchievementUnlocked;
            Unlocks.StreamerUnlocked += OnStreamerUnlocked;
            Unlocks.EmoteUnlocked += OnEmoteUnlocked;
            OnlinePlatforms.StatusChanged += PlatformAchievementSync.OnPlatformStatusChanged;
        }

        void Start()
        {
            // Progress made before the full suite existed (2026-12-18) counts: Puzzles stars and areas, unlocked streamers.
            AchievementTracker.SyncExisting();
            Achievements.Evaluate();
            PlatformAchievementSync.OnPlatformStatusChanged();
        }

        void OnDestroy()
        {
            Achievements.SaveIfNeeded();
            Achievements.Unlocked -= OnAchievementUnlocked;
            Unlocks.StreamerUnlocked -= OnStreamerUnlocked;
            Unlocks.EmoteUnlocked -= OnEmoteUnlocked;
            OnlinePlatforms.StatusChanged -= PlatformAchievementSync.OnPlatformStatusChanged;
        }

        void OnApplicationQuit() => Achievements.SaveIfNeeded();

        void OnApplicationPause(bool paused)
        {
            if (paused) Achievements.SaveIfNeeded();
        }

        void Update()
        {
            if (Time.unscaledTime >= m_NextSave)
            {
                m_NextSave = Time.unscaledTime + SaveSeconds;
                Achievements.SaveIfNeeded();
            }
            if (Time.unscaledTime < m_NextRetry) return;
            m_NextRetry = Time.unscaledTime + RetrySeconds;
            if (PlatformAchievementSync.PendingCount > 0) PlatformAchievementSync.Flush();
        }

        static void OnAchievementUnlocked(AchievementDefinition definition)
        {
            // The pop-up with the UI Skin icon (2026-12-18); UI Skin > Achievements > Pop-up off = the old notice.
            if (AchievementLook.OrDefault.popUp) AchievementPopUp.Show(definition);
            else ToastView.Show(Loc.Get("achievement.unlocked", "name", Achievements.Name(definition)), ToastKind.Success);
        }

        static void OnStreamerUnlocked(StreamerType type) =>
            ToastView.Show(Loc.Get("unlock.streamer", "name", StreamerVisuals.Name(type)), ToastKind.Success);

        static void OnEmoteUnlocked(int index) =>
            ToastView.Show(Loc.Get("unlock.emote"), ToastKind.Success);
    }
}

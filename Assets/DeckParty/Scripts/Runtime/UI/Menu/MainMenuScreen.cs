using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    public sealed class MainMenuScreen : UIScreen
    {
        [SerializeField] internal TMP_Text titleLabel;
        [Tooltip("Shown instead of the title text when the UI Skin has a Logo sprite.")]
        [SerializeField] internal Image logoImage;
        [SerializeField] internal GameObject titleGroup;
        [SerializeField] internal TMP_Text taglineLabel;
        [Tooltip("Gone (2026-12-05): every game choice carries on with its own save. Scenes built before still have it, hidden.")]
        [SerializeField] internal Button continueButton;
        [SerializeField, HideInInspector] internal TMP_Text continueLabel;
        [SerializeField] internal Button singlePlayerButton;
        [SerializeField] internal Button multiplayerButton;
        [SerializeField] internal Button howToPlayButton;
        [Tooltip("Main menu > Achievements (2026-12-18). Scenes built before get a copy of How to Play under it.")]
        [SerializeField] internal Button achievementsButton;
        [SerializeField] internal Button settingsButton;
        [SerializeField] internal Button quitButton;
        [Tooltip("Gone (2026-12-05): the sets cleared and the streak line. Scenes built before still have it, hidden.")]
        [SerializeField] internal TMP_Text progressLabel;
        [SerializeField] internal TMP_Text versionLabel;

        MainMenuController m_Menu;

        public void Init(MainMenuController menu) => m_Menu = menu;

        void Awake()
        {
            Loc.Changed += () =>
            {
                if (IsVisible) OnShow();
            };
            // No Continue button any more (2026-12-05): Single Player > Puzzles / Endless carry on with their own saves.
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(false);
                var focus = continueButton.GetComponent<PadDefaultFocus>();
                if (focus != null) Destroy(focus);
            }
            singlePlayerButton.onClick.AddListener(() => m_Menu.ShowSinglePlayer());
            multiplayerButton.onClick.AddListener(() => m_Menu.ShowMultiplayer());
            howToPlayButton.onClick.AddListener(() => m_Menu.ShowHowToPlay());
            EnsureAchievementsButton();
            if (achievementsButton != null) achievementsButton.onClick.AddListener(() => m_Menu.ShowAchievements());
            settingsButton.onClick.AddListener(() => m_Menu.ShowSettings());
            quitButton.onClick.AddListener(Quit);
            // Gamepad: the selector starts on Single Player.
            PadDefaultFocus.Mark(singlePlayerButton, 1);
        }

        protected override void OnShow()
        {
            var skin = GameDatabase.Instance.skin;
            var logo = skin != null ? skin.GetSprite(SkinSlot.Logo) : null;
            if (logoImage != null)
            {
                logoImage.gameObject.SetActive(logo != null);
                logoImage.sprite = logo;
            }
            if (titleGroup != null) titleGroup.SetActive(logo == null);
            if (titleLabel != null) titleLabel.text = Loc.Get("menu.title");
            if (taglineLabel != null) taglineLabel.text = Loc.Get("menu.tagline", "count", GameRules.PuzzleTrophiesToWin);

            // The sets cleared / streak line is gone (2026-12-05; the Puzzles map shows the progress now).
            if (continueButton != null) continueButton.gameObject.SetActive(false);
            if (progressLabel != null) progressLabel.gameObject.SetActive(false);
            versionLabel.text = "v" + Application.version;
        }

        /// <summary>Scenes built before 2026-12-18: Achievements is a copy of How to Play, just under it.</summary>
        void EnsureAchievementsButton()
        {
            if (achievementsButton != null || howToPlayButton == null) return;
            var source = howToPlayButton.gameObject;
            var copy = Instantiate(source, source.transform.parent, false);
            copy.name = "Achievements";
            copy.transform.SetSiblingIndex(source.transform.GetSiblingIndex() + 1);
            foreach (var label in copy.GetComponentsInChildren<LocalizedLabel>(true)) DestroyImmediate(label);
            foreach (var shortcut in copy.GetComponentsInChildren<PadShortcut>(true)) DestroyImmediate(shortcut);
            foreach (var focus in copy.GetComponentsInChildren<PadDefaultFocus>(true)) DestroyImmediate(focus);
            achievementsButton = copy.GetComponent<Button>();
            achievementsButton.onClick = new Button.ButtonClickedEvent();
            var text = copy.GetComponentInChildren<TMP_Text>(true);
            if (text != null) text.gameObject.AddComponent<LocalizedLabel>().SetKey("menu.achievements");
            // The column of buttons grows by one button and its spacing, so the others keep their size.
            if (source.transform.parent is RectTransform column)
            {
                var layout = column.GetComponent<VerticalLayoutGroup>();
                float height = ((RectTransform)source.transform).rect.height;
                var element = source.GetComponent<LayoutElement>();
                if (element != null && element.preferredHeight > 0f) height = element.preferredHeight;
                column.sizeDelta += new Vector2(0f, height + (layout != null ? layout.spacing : 16f));
            }
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}

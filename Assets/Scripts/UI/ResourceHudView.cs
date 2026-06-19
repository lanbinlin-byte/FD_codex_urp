using FlightDreamer.Core;
using FlightDreamer.Build;
using FlightDreamer.ResourceSystem;
using TMPro;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    public class ResourceHudView : MonoBehaviour
    {
        [SerializeField] private ResourceWallet wallet;
        [SerializeField] private CanvasGroup hudCanvasGroup;
        [SerializeField] private Button avatarButton;
        [SerializeField] private TMP_Text avatarText;
        [SerializeField] private Button starsButton;
        [SerializeField] private Button coinsButton;
        [SerializeField] private Button crystalsButton;
        [SerializeField] private Button ironOreButton;
        [SerializeField] private TMP_Text starsText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text ironOreText;
        [SerializeField] private TMP_Text crystalsText;
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private TMP_Text popupTitleText;
        [SerializeField] private TMP_Text popupBodyText;
        [SerializeField] private TMP_InputField nicknameInput;
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Toggle vibrationToggle;
        [SerializeField] private TMP_InputField starsInput;
        [SerializeField] private TMP_InputField coinsInput;
        [SerializeField] private TMP_InputField crystalsInput;
        [SerializeField] private TMP_InputField ironOreInput;
        [SerializeField] private Button applyGmButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private float realtimeRefreshInterval = 0.25f;
        [Header("HUD Popup Layout")]
        [SerializeField] private bool autoLayoutPopupContent;
        [SerializeField] private Vector2 popupTitleOffset = new Vector2(0f, -44f);
        [SerializeField] private Vector2 popupBodyOffset = new Vector2(0f, -135f);
        [SerializeField] private Vector2 popupNicknameOffset = new Vector2(0f, -10f);
        [SerializeField] private float popupToggleY = -110f;
        [SerializeField] private Vector2 popupCloseOffset = new Vector2(0f, 72f);
        [SerializeField] private Vector2 popupGmApplyOffset = new Vector2(-160f, 72f);

        private bool isSubscribed;
        private bool pageEventSubscribed;
        private string nickname = "Flight Dreamer";
        private int avatarClickCount;
        private float lastAvatarClickTime;
        private float nextRealtimeRefreshTime;
        private bool pendingSingleAvatarClick;
        private bool suppressAvatarSingleUntilClickGap;
        private GameObject[] settingPopupObjects;
        private GameObject[] gmPopupObjects;
        private bool popupObjectGroupsCached;
        private const float AvatarClickWindowSeconds = 0.3f;

        private void Update()
        {
            RefreshRealtimeIfNeeded();

            if (!pendingSingleAvatarClick)
            {
                return;
            }

            if (Time.unscaledTime - lastAvatarClickTime <= AvatarClickWindowSeconds)
            {
                return;
            }

            bool shouldShowSettings = avatarClickCount == 1;
            avatarClickCount = 0;
            pendingSingleAvatarClick = false;

            if (shouldShowSettings)
            {
                ShowSettingsPopup();
            }
        }

        private void RefreshRealtimeIfNeeded()
        {
            float interval = Mathf.Max(0.05f, realtimeRefreshInterval);
            if (Time.unscaledTime < nextRealtimeRefreshTime)
            {
                return;
            }

            nextRealtimeRefreshTime = Time.unscaledTime + interval;
            if (wallet == null || wallet != ResourceWallet.Instance)
            {
                BindWallet(ResourceWallet.Instance);
            }

            RefreshAll();
        }

        private void OnEnable()
        {
            if (wallet == null)
            {
                wallet = ResourceWallet.Instance;
            }

            Subscribe();
            RefreshAll();
            SubscribePageEvent();
            ApplyPageVisibility(MainPageController.ActivePage);
        }

        private void Start()
        {
            if (wallet == null)
            {
                BindWallet(ResourceWallet.Instance);
            }

            RefreshAll();
            ApplyPageVisibility(MainPageController.ActivePage);
        }

        private void OnDisable()
        {
            Unsubscribe();
            UnsubscribePageEvent();
        }

        public void Configure(
            ResourceWallet newWallet,
            CanvasGroup newHudCanvasGroup,
            Button newAvatarButton,
            TMP_Text newAvatarText,
            Button newStarsButton,
            TMP_Text newStarsText,
            Button newCoinsButton,
            TMP_Text newCoinsText,
            Button newCrystalsButton,
            TMP_Text newCrystalsText,
            Button newIronOreButton,
            TMP_Text newIronOreText,
            GameObject newPopupPanel,
            TMP_Text newPopupTitleText,
            TMP_Text newPopupBodyText,
            TMP_InputField newNicknameInput,
            Toggle newSoundToggle,
            Toggle newMusicToggle,
            Toggle newVibrationToggle,
            TMP_InputField newStarsInput,
            TMP_InputField newCoinsInput,
            TMP_InputField newCrystalsInput,
            TMP_InputField newIronOreInput,
            Button newApplyGmButton,
            Button newCloseButton)
        {
            hudCanvasGroup = newHudCanvasGroup;
            avatarButton = newAvatarButton;
            avatarText = newAvatarText;
            starsButton = newStarsButton;
            starsText = newStarsText;
            coinsButton = newCoinsButton;
            coinsText = newCoinsText;
            crystalsButton = newCrystalsButton;
            crystalsText = newCrystalsText;
            ironOreButton = newIronOreButton;
            ironOreText = newIronOreText;
            popupPanel = newPopupPanel;
            popupTitleText = newPopupTitleText;
            popupBodyText = newPopupBodyText;
            nicknameInput = newNicknameInput;
            soundToggle = newSoundToggle;
            musicToggle = newMusicToggle;
            vibrationToggle = newVibrationToggle;
            starsInput = newStarsInput;
            coinsInput = newCoinsInput;
            crystalsInput = newCrystalsInput;
            ironOreInput = newIronOreInput;
            applyGmButton = newApplyGmButton;
            closeButton = newCloseButton;

            BindButtons();
            BindWallet(newWallet);
            RefreshAll();
            ApplyPageVisibility(MainPageController.ActivePage);
        }

        public void BindWallet(ResourceWallet newWallet)
        {
            if (wallet == newWallet)
            {
                Subscribe();
                return;
            }

            Unsubscribe();
            wallet = newWallet;
            Subscribe();
        }

        public void RefreshAll()
        {
            if (wallet == null)
            {
                return;
            }

            SetText(starsText, "Stars", wallet.GetAmount(ResourceType.Stars));
            SetText(coinsText, "Coins", wallet.GetAmount(ResourceType.Coins));
            SetText(crystalsText, "Crystals", wallet.GetAmount(ResourceType.Crystals));
            SetText(ironOreText, "Iron", wallet.GetAmount(ResourceType.IronOre));
        }

        public void ShowResourceInfoPopup(ResourceType resourceType)
        {
            ShowResourcePopup(resourceType);
        }

        private void HandleResourceChanged(ResourceType type, long amount)
        {
            switch (type)
            {
                case ResourceType.Stars:
                    SetText(starsText, "Stars", amount);
                    break;
                case ResourceType.Coins:
                    SetText(coinsText, "Coins", amount);
                    break;
                case ResourceType.IronOre:
                    SetText(ironOreText, "Iron", amount);
                    break;
                case ResourceType.Crystals:
                    SetText(crystalsText, "Crystals", amount);
                    break;
            }
        }

        private static void SetText(TMP_Text target, string label, long amount)
        {
            if (target == null)
            {
                return;
            }

            target.text = label + ": " + CompactNumberFormatter.Format(amount);
        }

        private void BindButtons()
        {
            if (avatarButton != null)
            {
                avatarButton.onClick.AddListener(HandleAvatarClicked);
            }

            if (starsButton != null)
            {
                starsButton.onClick.AddListener(() => ShowResourcePopup(ResourceType.Stars));
            }

            if (coinsButton != null)
            {
                coinsButton.onClick.AddListener(() => ShowResourcePopup(ResourceType.Coins));
            }

            if (crystalsButton != null)
            {
                crystalsButton.onClick.AddListener(() => ShowResourcePopup(ResourceType.Crystals));
            }

            if (ironOreButton != null)
            {
                ironOreButton.onClick.AddListener(() => ShowResourcePopup(ResourceType.IronOre));
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(ClosePopup);
            }

            if (nicknameInput != null)
            {
                nicknameInput.onEndEdit.AddListener(SetNickname);
            }

            if (applyGmButton != null)
            {
                applyGmButton.onClick.AddListener(ApplyGmResources);
            }
        }

        private void HandleAvatarClicked()
        {
            float now = Time.unscaledTime;
            bool clickedWithinWindow = now - lastAvatarClickTime <= AvatarClickWindowSeconds;
            if (suppressAvatarSingleUntilClickGap)
            {
                if (clickedWithinWindow)
                {
                    lastAvatarClickTime = now;
                    return;
                }

                suppressAvatarSingleUntilClickGap = false;
            }

            if (!clickedWithinWindow)
            {
                avatarClickCount = 0;
            }

            avatarClickCount++;
            lastAvatarClickTime = now;
            pendingSingleAvatarClick = true;

            if (avatarClickCount >= 3)
            {
                avatarClickCount = 0;
                pendingSingleAvatarClick = false;
                suppressAvatarSingleUntilClickGap = true;
                ShowGmPopup();
            }
        }

        private void ShowSettingsPopup()
        {
            SetPopupVisible(true);
            SetSettingsVisible(true);
            SetGmVisible(false);

            if (popupTitleText != null)
            {
                popupTitleText.text = "\u73a9\u5bb6\u8bbe\u7f6e";
            }

            if (popupBodyText != null)
            {
                popupBodyText.text = string.Empty;
                popupBodyText.gameObject.SetActive(false);
            }

            if (nicknameInput != null)
            {
                nicknameInput.text = nickname;
            }

            ApplySettingsPopupLayout();
        }

        private void ShowGmPopup()
        {
            SetPopupVisible(true);
            SetSettingsVisible(false);
            SetGmVisible(true);
            FillGmInputsFromWallet();

            if (popupTitleText != null)
            {
                popupTitleText.text = "GM\u8d44\u6e90\u9762\u677f";
            }

            if (popupBodyText != null)
            {
                popupBodyText.gameObject.SetActive(true);
                popupBodyText.text = "\u8f93\u5165\u8d44\u6e90\u6570\u91cf\u540e\u70b9\u51fb\u5e94\u7528\uff0c\u7528\u4e8e\u5f00\u53d1\u6d4b\u8bd5\u3002";
            }

            ApplyGmPopupLayout();
        }

        private void ShowResourcePopup(ResourceType resourceType)
        {
            SetPopupVisible(true);
            SetSettingsVisible(false);
            SetGmVisible(false);

            if (popupTitleText != null)
            {
                popupTitleText.text = GetResourceTitle(resourceType);
            }

            if (popupBodyText != null)
            {
                popupBodyText.gameObject.SetActive(true);
                popupBodyText.text = GetResourceDescription(resourceType);
            }

            ApplyResourcePopupLayout();
        }

        private void ClosePopup()
        {
            SetPopupVisible(false);
        }

        private void SetPopupVisible(bool visible)
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(visible);
            }
        }

        private void SetSettingsVisible(bool visible)
        {
            CachePopupObjectGroups();
            SetObjectsVisible(settingPopupObjects, visible);

            SetObjectVisible(nicknameInput == null ? null : nicknameInput.gameObject, visible);
            SetObjectVisible(soundToggle == null ? null : soundToggle.gameObject, visible);
            SetObjectVisible(musicToggle == null ? null : musicToggle.gameObject, visible);
            SetObjectVisible(vibrationToggle == null ? null : vibrationToggle.gameObject, visible);
            SetPopupObjectsVisibleByName("Vibration", visible);
        }

        private void SetGmVisible(bool visible)
        {
            CachePopupObjectGroups();
            SetObjectsVisible(gmPopupObjects, visible);

            SetObjectVisible(starsInput == null ? null : starsInput.gameObject, visible);
            SetObjectVisible(coinsInput == null ? null : coinsInput.gameObject, visible);
            SetObjectVisible(crystalsInput == null ? null : crystalsInput.gameObject, visible);
            SetObjectVisible(ironOreInput == null ? null : ironOreInput.gameObject, visible);
            SetObjectVisible(applyGmButton == null ? null : applyGmButton.gameObject, visible);
        }

        private static void SetObjectVisible(GameObject target, bool visible)
        {
            if (target != null)
            {
                target.SetActive(visible);
            }
        }

        private void SetObjectsVisible(GameObject[] targets, bool visible)
        {
            if (targets == null)
            {
                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                SetObjectVisible(targets[i], visible);
            }
        }

        private void SetPopupObjectsVisibleByName(string namePart, bool visible)
        {
            if (popupPanel == null)
            {
                return;
            }

            Transform[] children = popupPanel.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];
                if (child == popupPanel.transform || !child.name.Contains(namePart))
                {
                    continue;
                }

                child.gameObject.SetActive(visible);
            }
        }

        private void CachePopupObjectGroups()
        {
            if (popupObjectGroupsCached || popupPanel == null)
            {
                return;
            }

            List<GameObject> settings = new List<GameObject>();
            List<GameObject> gm = new List<GameObject>();
            Transform[] children = popupPanel.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];
                if (child == popupPanel.transform)
                {
                    continue;
                }

                string objectName = child.name;
                if (IsGmPopupObjectName(objectName))
                {
                    gm.Add(child.gameObject);
                    continue;
                }

                if (IsSettingsPopupObjectName(objectName))
                {
                    settings.Add(child.gameObject);
                }
            }

            settingPopupObjects = settings.ToArray();
            gmPopupObjects = gm.ToArray();
            popupObjectGroupsCached = true;
        }

        private static bool IsSettingsPopupObjectName(string objectName)
        {
            return objectName.Contains("Nickname")
                || objectName.Contains("Sound")
                || objectName.Contains("Music")
                || objectName.Contains("Vibration")
                || objectName == "Txt_Sound"
                || objectName == "Txt_Music"
                || objectName == "Txt_Vibration";
        }

        private static bool IsGmPopupObjectName(string objectName)
        {
            return objectName.Contains("GMStars")
                || objectName.Contains("GMCoins")
                || objectName.Contains("GMCrystals")
                || objectName.Contains("GMIronOre")
                || objectName.Contains("ApplyGMResources");
        }

        private void ApplySettingsPopupLayout()
        {
            if (!autoLayoutPopupContent)
            {
                return;
            }

            RectTransform panelRect = GetPopupRect();
            float halfHeight = panelRect == null ? 0f : panelRect.rect.height * 0.5f;
            ApplyPopupBaseTextLayout(halfHeight);
            SetRect(nicknameInput == null ? null : nicknameInput.GetComponent<RectTransform>(), popupNicknameOffset, new Vector2(360f, 54f));
            SetRect(soundToggle == null ? null : soundToggle.GetComponent<RectTransform>(), new Vector2(-190f, popupToggleY), new Vector2(140f, 44f));
            SetRect(musicToggle == null ? null : musicToggle.GetComponent<RectTransform>(), new Vector2(0f, popupToggleY), new Vector2(140f, 44f));
            SetRect(vibrationToggle == null ? null : vibrationToggle.GetComponent<RectTransform>(), new Vector2(190f, popupToggleY), new Vector2(140f, 44f));
            SetRect(closeButton == null ? null : closeButton.GetComponent<RectTransform>(), new Vector2(0f, -halfHeight + popupCloseOffset.y), new Vector2(280f, 96f));
        }

        private void ApplyResourcePopupLayout()
        {
            if (!autoLayoutPopupContent)
            {
                return;
            }

            RectTransform panelRect = GetPopupRect();
            float halfHeight = panelRect == null ? 0f : panelRect.rect.height * 0.5f;
            ApplyPopupBaseTextLayout(halfHeight);
            if (popupBodyText != null)
            {
                RectTransform bodyRect = popupBodyText.rectTransform;
                SetRect(bodyRect, popupBodyOffset, new Vector2(620f, 180f));
                popupBodyText.alignment = TextAlignmentOptions.Center;
            }

            SetRect(closeButton == null ? null : closeButton.GetComponent<RectTransform>(), new Vector2(0f, -halfHeight + popupCloseOffset.y), new Vector2(280f, 96f));
        }

        private void ApplyGmPopupLayout()
        {
            if (!autoLayoutPopupContent)
            {
                return;
            }

            RectTransform panelRect = GetPopupRect();
            float halfHeight = panelRect == null ? 0f : panelRect.rect.height * 0.5f;
            ApplyPopupBaseTextLayout(halfHeight);
            SetRect(starsInput == null ? null : starsInput.GetComponent<RectTransform>(), new Vector2(-120f, -25f), new Vector2(190f, 54f));
            SetRect(coinsInput == null ? null : coinsInput.GetComponent<RectTransform>(), new Vector2(180f, -25f), new Vector2(190f, 54f));
            SetRect(crystalsInput == null ? null : crystalsInput.GetComponent<RectTransform>(), new Vector2(-120f, -100f), new Vector2(190f, 54f));
            SetRect(ironOreInput == null ? null : ironOreInput.GetComponent<RectTransform>(), new Vector2(180f, -100f), new Vector2(190f, 54f));
            SetRect(applyGmButton == null ? null : applyGmButton.GetComponent<RectTransform>(), new Vector2(popupGmApplyOffset.x, -halfHeight + popupGmApplyOffset.y), new Vector2(220f, 82f));
            SetRect(closeButton == null ? null : closeButton.GetComponent<RectTransform>(), new Vector2(160f, -halfHeight + popupCloseOffset.y), new Vector2(220f, 82f));
            LayoutGmLabels();
        }

        private void ApplyPopupBaseTextLayout(float halfHeight)
        {
            if (popupTitleText != null)
            {
                SetRect(popupTitleText.rectTransform, new Vector2(popupTitleOffset.x, halfHeight + popupTitleOffset.y), new Vector2(620f, 64f));
                popupTitleText.alignment = TextAlignmentOptions.Center;
            }

            if (popupBodyText != null)
            {
                SetRect(popupBodyText.rectTransform, popupBodyOffset, new Vector2(620f, 120f));
                popupBodyText.alignment = TextAlignmentOptions.Center;
            }
        }

        private void LayoutGmLabels()
        {
            SetSiblingLabel(starsInput, new Vector2(-250f, -25f));
            SetSiblingLabel(coinsInput, new Vector2(50f, -25f));
            SetSiblingLabel(crystalsInput, new Vector2(-250f, -100f));
            SetSiblingLabel(ironOreInput, new Vector2(50f, -100f));
        }

        private void SetSiblingLabel(TMP_InputField input, Vector2 anchoredPosition)
        {
            if (input == null || popupPanel == null)
            {
                return;
            }

            Transform label = popupPanel.transform.Find("Txt_" + input.name + "Label");
            SetRect(label == null ? null : label.GetComponent<RectTransform>(), anchoredPosition, new Vector2(110f, 42f));
        }

        private RectTransform GetPopupRect()
        {
            return popupPanel == null ? null : popupPanel.GetComponent<RectTransform>();
        }

        private static void SetRect(RectTransform rectTransform, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            if (rectTransform == null)
            {
                return;
            }

            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = sizeDelta;
        }

        private void FillGmInputsFromWallet()
        {
            if (wallet == null)
            {
                return;
            }

            SetInputText(starsInput, wallet.GetAmount(ResourceType.Stars));
            SetInputText(coinsInput, wallet.GetAmount(ResourceType.Coins));
            SetInputText(crystalsInput, wallet.GetAmount(ResourceType.Crystals));
            SetInputText(ironOreInput, wallet.GetAmount(ResourceType.IronOre));
        }

        private static void SetInputText(TMP_InputField input, long amount)
        {
            if (input != null)
            {
                input.text = amount.ToString();
            }
        }

        private void ApplyGmResources()
        {
            if (wallet == null)
            {
                return;
            }

            wallet.SetAmount(ResourceType.Stars, ReadInputAmount(starsInput));
            wallet.SetAmount(ResourceType.Coins, ReadInputAmount(coinsInput));
            wallet.SetAmount(ResourceType.Crystals, ReadInputAmount(crystalsInput));
            wallet.SetAmount(ResourceType.IronOre, ReadInputAmount(ironOreInput));
            RefreshAll();

            if (popupBodyText != null)
            {
                popupBodyText.text = "\u8d44\u6e90\u6570\u503c\u5df2\u5e94\u7528\u3002";
            }
        }

        private static long ReadInputAmount(TMP_InputField input)
        {
            if (input == null || !long.TryParse(input.text, out long amount))
            {
                return 0;
            }

            return amount < 0 ? 0 : amount;
        }

        private void SetNickname(string value)
        {
            nickname = string.IsNullOrWhiteSpace(value) ? "Flight Dreamer" : value.Trim();

            if (avatarText != null)
            {
                avatarText.text = nickname.Length > 6 ? nickname.Substring(0, 6) : nickname;
            }
        }

        private static string GetResourceTitle(ResourceType resourceType)
        {
            switch (resourceType)
            {
                case ResourceType.Stars:
                    return "\u661f\u661f";
                case ResourceType.Coins:
                    return "\u91d1\u5e01";
                case ResourceType.Crystals:
                    return "\u6c34\u6676";
                case ResourceType.IronOre:
                    return "\u77ff\u77f3";
                default:
                    return "\u8d44\u6e90";
            }
        }

        private static string GetResourceDescription(ResourceType resourceType)
        {
            switch (resourceType)
            {
                case ResourceType.Stars:
                    return "\u4ea7\u51fa\u6765\u6e90\uff1a\u98de\u884c\u7ed3\u7b97\u3002\n\u7528\u9014\uff1a\u5efa\u9020\u548c\u5347\u7ea7\u5efa\u7b51\u3002\n\u5f53\u524d\u7b49\u7ea7\uff1a\u98de\u884c\u5956\u52b1\u3002";
                case ResourceType.Coins:
                    return "\u4ea7\u51fa\u6765\u6e90\uff1a\u94f6\u884c\u3002\n\u7528\u9014\uff1a\u5728\u5546\u5e97\u8d2d\u4e70\u670d\u88c5\u3002\n\u5f53\u524d\u94f6\u884c\u7b49\u7ea7\uff1a" + GetProducerLevelText(ResourceType.Coins);
                case ResourceType.Crystals:
                    return "\u4ea7\u51fa\u6765\u6e90\uff1a\u5b66\u6821\u3002\n\u7528\u9014\uff1a\u5728\u5546\u5e97\u8d2d\u4e70\u53d1\u5c04\u5668\u3002\n\u5f53\u524d\u5b66\u6821\u7b49\u7ea7\uff1a" + GetProducerLevelText(ResourceType.Crystals);
                case ResourceType.IronOre:
                    return "\u4ea7\u51fa\u6765\u6e90\uff1a\u5de5\u5382\u3002\n\u7528\u9014\uff1a\u5728\u5546\u5e97\u8d2d\u4e70\u98de\u884c\u9053\u5177\u3002\n\u5f53\u524d\u5de5\u5382\u7b49\u7ea7\uff1a" + GetProducerLevelText(ResourceType.IronOre);
                default:
                    return "\u6682\u65e0\u8d44\u6e90\u4fe1\u606f\u3002";
            }
        }

        private static string GetProducerLevelText(ResourceType resourceType)
        {
            int level = BuildPrototypeController.GetHighestProducerLevel(resourceType);
            return level <= 0 ? "\u672a\u5efa\u9020" : "\u7b49\u7ea7 " + level;
        }

        private void HandlePageChanged(GamePage page)
        {
            ApplyPageVisibility(page);
        }

        private void ApplyPageVisibility(GamePage page)
        {
            bool visible = page != GamePage.Flight;
            bool avatarVisible = page == GamePage.Home || page == GamePage.Build || page == GamePage.Shop;
            if (hudCanvasGroup != null)
            {
                hudCanvasGroup.alpha = visible ? 1f : 0f;
                hudCanvasGroup.interactable = visible;
                hudCanvasGroup.blocksRaycasts = visible;
            }

            SetAvatarVisible(visible && avatarVisible);

            if (!visible)
            {
                SetPopupVisible(false);
            }
        }

        private void SetAvatarVisible(bool visible)
        {
            if (avatarButton != null)
            {
                avatarButton.gameObject.SetActive(visible);
            }

            if (!visible)
            {
                avatarClickCount = 0;
                pendingSingleAvatarClick = false;
            }
        }

        private void Subscribe()
        {
            if (wallet == null || isSubscribed || !isActiveAndEnabled)
            {
                return;
            }

            wallet.ResourceChanged += HandleResourceChanged;
            isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (wallet == null || !isSubscribed)
            {
                return;
            }

            wallet.ResourceChanged -= HandleResourceChanged;
            isSubscribed = false;
        }

        private void SubscribePageEvent()
        {
            if (pageEventSubscribed)
            {
                return;
            }

            MainPageController.PageChanged += HandlePageChanged;
            pageEventSubscribed = true;
        }

        private void UnsubscribePageEvent()
        {
            if (!pageEventSubscribed)
            {
                return;
            }

            MainPageController.PageChanged -= HandlePageChanged;
            pageEventSubscribed = false;
        }
    }
}

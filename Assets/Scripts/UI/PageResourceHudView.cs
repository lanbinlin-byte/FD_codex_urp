using FlightDreamer.Core;
using FlightDreamer.ResourceSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    public class PageResourceHudView : MonoBehaviour
    {
        [SerializeField] private bool enablePageHud;
        [SerializeField] private GamePage visiblePage = GamePage.Build;
        [SerializeField] private ResourceWallet wallet;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private ResourceHudView popupOwner;
        [SerializeField] private Button starsButton;
        [SerializeField] private Button coinsButton;
        [SerializeField] private Button crystalsButton;
        [SerializeField] private Button ironOreButton;
        [SerializeField] private TMP_Text starsText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private TMP_Text crystalsText;
        [SerializeField] private TMP_Text ironOreText;
        [SerializeField] private float realtimeRefreshInterval = 0.25f;

        private bool isSubscribed;
        private bool pageEventSubscribed;
        private float nextRealtimeRefreshTime;

        public GamePage VisiblePage => visiblePage;

        private void OnEnable()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (!enablePageHud)
            {
                ApplyPageVisibility(false);
                return;
            }

            if (wallet == null)
            {
                wallet = ResourceWallet.Instance;
            }

            BindButtons();
            Subscribe();
            SubscribePageEvent();
            RefreshAll();
            ApplyPageVisibility(MainPageController.ActivePage);
        }

        private void Start()
        {
            if (!enablePageHud)
            {
                ApplyPageVisibility(false);
                return;
            }

            RefreshAll();
            ApplyPageVisibility(MainPageController.ActivePage);
        }

        private void Update()
        {
            if (!enablePageHud)
            {
                return;
            }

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

        private void OnDisable()
        {
            Unsubscribe();
            UnsubscribePageEvent();
        }

        public static bool HasHudForPage(GamePage page)
        {
            PageResourceHudView[] views = Object.FindObjectsByType<PageResourceHudView>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < views.Length; i++)
            {
                if (views[i] != null && views[i].enablePageHud && views[i].visiblePage == page)
                {
                    return true;
                }
            }

            return false;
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
            RefreshAll();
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

        private void BindButtons()
        {
            BindButton(starsButton, ShowStarsPopup);
            BindButton(coinsButton, ShowCoinsPopup);
            BindButton(crystalsButton, ShowCrystalsPopup);
            BindButton(ironOreButton, ShowIronOrePopup);
        }

        private static void BindButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private void ShowStarsPopup()
        {
            ShowResourcePopup(ResourceType.Stars);
        }

        private void ShowCoinsPopup()
        {
            ShowResourcePopup(ResourceType.Coins);
        }

        private void ShowCrystalsPopup()
        {
            ShowResourcePopup(ResourceType.Crystals);
        }

        private void ShowIronOrePopup()
        {
            ShowResourcePopup(ResourceType.IronOre);
        }

        private void ShowResourcePopup(ResourceType resourceType)
        {
            if (popupOwner == null)
            {
                popupOwner = Object.FindFirstObjectByType<ResourceHudView>(FindObjectsInactive.Include);
            }

            if (popupOwner != null)
            {
                popupOwner.ShowResourceInfoPopup(resourceType);
            }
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
                case ResourceType.Crystals:
                    SetText(crystalsText, "Crystals", amount);
                    break;
                case ResourceType.IronOre:
                    SetText(ironOreText, "Iron", amount);
                    break;
            }
        }

        private static void SetText(TMP_Text target, string label, long amount)
        {
            if (target != null)
            {
                target.text = label + ": " + CompactNumberFormatter.Format(amount);
            }
        }

        private void HandlePageChanged(GamePage page)
        {
            ApplyPageVisibility(page);
        }

        private void ApplyPageVisibility(GamePage page)
        {
            bool visible = page == visiblePage;
            ApplyPageVisibility(visible);
        }

        private void ApplyPageVisibility(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.interactable = visible;
                canvasGroup.blocksRaycasts = visible;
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

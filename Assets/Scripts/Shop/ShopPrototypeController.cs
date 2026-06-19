using FlightDreamer.Core;
using FlightDreamer.ResourceSystem;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FlightDreamer.Shop
{
    public class ShopPrototypeController : MonoBehaviour
    {
        [Header("Tabs")]
        [SerializeField] private Button costumeTabButton;
        [SerializeField] private Button itemTabButton;
        [SerializeField] private Button launcherTabButton;

        [Header("Item Cards")]
        [SerializeField] private Button[] itemCardButtons;
        [SerializeField] private Image[] itemCardImages;
        [SerializeField] private TMP_Text[] itemCardTexts;
        [SerializeField] private TMP_Text[] itemCardPriceTexts;
        [SerializeField] private GameObject[] itemCardCheckmarks;

        [Header("Commodity Art")]
        [SerializeField] private Sprite[] costumeItemSprites;
        [SerializeField] private Sprite[] itemItemSprites;
        [SerializeField] private Sprite[] launcherItemSprites;

        [Header("Detail")]
        [SerializeField] private Image detailImage;
        [SerializeField] private TMP_Text detailNameText;
        [SerializeField] private TMP_Text detailDescriptionText;
        [SerializeField] private TMP_Text detailPriceText;
        [SerializeField] private Button buyButton;
        [SerializeField] private TMP_Text buyButtonText;
        [SerializeField] private Button equipButton;
        [SerializeField] private TMP_Text equipButtonText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField, Range(0.1f, 1.2f)] private float detailImageFillRatio = 0.92f;

        [Header("Category Indicator")]
        [SerializeField] private Image categoryIndicator;
        [SerializeField] private Sprite categoryIndicatorSprite;
        [SerializeField] private Vector2 categoryIndicatorOffset = new Vector2(0f, 80f);
        [SerializeField] private Vector2 categoryIndicatorSize = new Vector2(88f, 48f);
        [SerializeField] private bool createCategoryIndicatorIfMissing;

        [Header("Floating Tips")]
        [SerializeField] private TMP_Text insufficientResourceTipPrefab;
        [SerializeField] private Vector2 insufficientResourceTipPosition = new Vector2(0f, -380f);
        [SerializeField] private float insufficientResourceTipFloatDistance = 90f;
        [SerializeField] private float insufficientResourceTipSeconds = 0.9f;

        private ShopItem[] items;
        private bool[] owned;
        private ShopCategory currentCategory = ShopCategory.Costume;
        private int selectedItemIndex;
        private Coroutine insufficientResourceTipRoutine;
        private TMP_Text activeInsufficientResourceTip;

        private struct ShopItem
        {
            public ProgressItemId Id;
            public string Name;
            public string Description;
            public ShopCategory Category;
            public ProgressEquipSlot EquipSlot;
            public ResourceType CostResource;
            public long CostAmount;
            public Color Color;
            public Sprite Icon;
        }

        public void Configure(
            Button newCostumeTabButton,
            Button newItemTabButton,
            Button newLauncherTabButton,
            Button[] newItemCardButtons,
            Image[] newItemCardImages,
            TMP_Text[] newItemCardTexts,
            Image newDetailImage,
            TMP_Text newDetailNameText,
            TMP_Text newDetailDescriptionText,
            TMP_Text newDetailPriceText,
            Button newBuyButton,
            TMP_Text newBuyButtonText,
            TMP_Text newFeedbackText)
        {
            Configure(
                newCostumeTabButton,
                newItemTabButton,
                newLauncherTabButton,
                newItemCardButtons,
                newItemCardImages,
                newItemCardTexts,
                null,
                null,
                newDetailImage,
                newDetailNameText,
                newDetailDescriptionText,
                newDetailPriceText,
                newBuyButton,
                newBuyButtonText,
                null,
                null,
                newFeedbackText);
        }

        public void Configure(
            Button newCostumeTabButton,
            Button newItemTabButton,
            Button newLauncherTabButton,
            Button[] newItemCardButtons,
            Image[] newItemCardImages,
            TMP_Text[] newItemCardTexts,
            TMP_Text[] newItemCardPriceTexts,
            GameObject[] newItemCardCheckmarks,
            Image newDetailImage,
            TMP_Text newDetailNameText,
            TMP_Text newDetailDescriptionText,
            TMP_Text newDetailPriceText,
            Button newBuyButton,
            TMP_Text newBuyButtonText,
            Button newEquipButton,
            TMP_Text newEquipButtonText,
            TMP_Text newFeedbackText)
        {
            costumeTabButton = newCostumeTabButton;
            itemTabButton = newItemTabButton;
            launcherTabButton = newLauncherTabButton;
            itemCardButtons = newItemCardButtons;
            itemCardImages = newItemCardImages;
            itemCardTexts = newItemCardTexts;
            itemCardPriceTexts = newItemCardPriceTexts;
            itemCardCheckmarks = newItemCardCheckmarks;
            detailImage = newDetailImage;
            detailNameText = newDetailNameText;
            detailDescriptionText = newDetailDescriptionText;
            detailPriceText = newDetailPriceText;
            buyButton = newBuyButton;
            buyButtonText = newBuyButtonText;
            equipButton = newEquipButton;
            equipButtonText = newEquipButtonText;
            feedbackText = newFeedbackText;

            CreateTestItems();
            BindButtons();
            EnsureCategoryIndicator();
            ShowCategory(ShopCategory.Costume);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (categoryIndicatorSprite == null)
            {
                categoryIndicatorSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/shop/shopbgbig_1.png")
                    ?? AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Shop/shopbgbig_1.png");
            }

            if (categoryIndicator != null && categoryIndicatorSprite != null)
            {
                categoryIndicator.sprite = categoryIndicatorSprite;
                categoryIndicator.raycastTarget = false;
            }
        }
#endif

        private void CreateTestItems()
        {
            items = new ShopItem[]
            {
                CreateItem(ProgressItemId.PilotHelmet, "新手飞行头盔", "太空头盔：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeHat, ResourceType.Coins, 300, new Color(0.95f, 0.83f, 0.42f, 1f), 0),
                CreateItem(ProgressItemId.BeachJacket, "旧式飞行夹克", "飞行夹克：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeClothes, ResourceType.Coins, 400, new Color(1f, 0.52f, 0.32f, 1f), 3),
                CreateItem(ProgressItemId.Pants1, "训练飞行裤", "飞行裤子：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumePants, ResourceType.Coins, 250, new Color(0.30f, 0.46f, 0.90f, 1f), 6),
                CreateItem(ProgressItemId.Helmet2, "星港训练头盔", "太空头盔：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeHat, ResourceType.Coins, 900, new Color(0.80f, 0.88f, 1f, 1f), 1),
                CreateItem(ProgressItemId.Coat2, "高空机师夹克", "飞行夹克：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeClothes, ResourceType.Coins, 1200, new Color(0.40f, 0.70f, 1f, 1f), 4),
                CreateItem(ProgressItemId.Pants2, "探险飞行裤", "飞行裤子：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumePants, ResourceType.Coins, 800, new Color(0.45f, 0.90f, 0.72f, 1f), 7),
                CreateItem(ProgressItemId.Helmet3, "银河先锋头盔", "太空头盔：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeHat, ResourceType.Coins, 2000, new Color(0.70f, 0.74f, 0.90f, 1f), 2),
                CreateItem(ProgressItemId.Coat3, "星际王牌夹克", "飞行夹克：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumeClothes, ResourceType.Coins, 2600, new Color(0.90f, 0.42f, 0.95f, 1f), 5),
                CreateItem(ProgressItemId.Pants3, "星际远航裤", "飞行裤子：仅装饰，同类只能装备一件。", ShopCategory.Costume, ProgressEquipSlot.CostumePants, ResourceType.Coins, 1800, new Color(0.55f, 0.42f, 0.92f, 1f), 8),
                CreateItem(ProgressItemId.RocketBoosterLv1, "小型助推火箭", "飞行助推火箭：飞行速度 +8%，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 120, new Color(1f, 0.45f, 0.12f, 1f), 0),
                CreateItem(ProgressItemId.MagnetShieldLv1, "微型磁吸护罩", "资源磁吸护罩：自动吸收半径 +1.5 米，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 150, new Color(0.52f, 0.86f, 1f, 1f), 1),
                CreateItem(ProgressItemId.ObstacleShieldLv1, "轻型防撞护盾", "护盾：每局抵消 1 次障碍物，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 180, new Color(0.74f, 1f, 0.55f, 1f), 2),
                CreateItem(ProgressItemId.RocketBoosterLv2, "双管推进火箭", "飞行助推火箭：飞行速度 +15%，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 360, new Color(1f, 0.45f, 0.12f, 1f), 3),
                CreateItem(ProgressItemId.MagnetShieldLv2, "环形磁场护罩", "资源磁吸护罩：自动吸收半径 +2.8 米，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 450, new Color(0.52f, 0.86f, 1f, 1f), 4),
                CreateItem(ProgressItemId.ObstacleShieldLv2, "强化能量护盾", "护盾：每局抵消 2 次障碍物，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 520, new Color(0.74f, 1f, 0.55f, 1f), 5),
                CreateItem(ProgressItemId.RocketBoosterLv3, "星轨冲刺火箭", "飞行助推火箭：飞行速度 +25%，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 900, new Color(1f, 0.45f, 0.12f, 1f), 6),
                CreateItem(ProgressItemId.MagnetShieldLv3, "星云引力护罩", "资源磁吸护罩：自动吸收半径 +4.5 米，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 1000, new Color(0.52f, 0.86f, 1f, 1f), 7),
                CreateItem(ProgressItemId.ObstacleShieldLv3, "星核防御护盾", "护盾：每局抵消 3 次障碍物，同类只能装备一件。", ShopCategory.Item, ProgressEquipSlot.ShopItem, ResourceType.IronOre, 1200, new Color(0.74f, 1f, 0.55f, 1f), 8),
                CreateItem(ProgressItemId.CannonLv1, "基础弹射器", "发射器：起飞加速时间 +0.3 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 20, new Color(0.42f, 0.45f, 0.50f, 1f), 0),
                CreateItem(ProgressItemId.RocketLauncher, "强化弹射器", "发射器：起飞加速时间 +0.6 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 45, new Color(0.86f, 0.24f, 0.18f, 1f), 1),
                CreateItem(ProgressItemId.MiniShuttle, "高压弹射器", "发射器：起飞加速时间 +1.0 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 80, new Color(0.55f, 0.72f, 0.94f, 1f), 2),
                CreateItem(ProgressItemId.Transmitter4, "火箭弹射器", "发射器：起飞加速时间 +1.5 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 130, new Color(0.70f, 0.60f, 1f, 1f), 3),
                CreateItem(ProgressItemId.Transmitter5, "超燃发射器", "发射器：起飞加速时间 +2.1 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 200, new Color(0.50f, 0.88f, 1f, 1f), 4),
                CreateItem(ProgressItemId.Transmitter6, "轨道发射器", "发射器：起飞加速时间 +2.8 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 300, new Color(0.80f, 0.95f, 0.45f, 1f), 5),
                CreateItem(ProgressItemId.Transmitter7, "电磁轨道炮", "发射器：起飞加速时间 +3.6 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 430, new Color(1f, 0.65f, 0.35f, 1f), 6),
                CreateItem(ProgressItemId.Transmitter8, "星门发射台", "发射器：起飞加速时间 +4.5 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 600, new Color(1f, 0.48f, 0.72f, 1f), 7),
                CreateItem(ProgressItemId.Transmitter9, "银河跃迁发射器", "发射器：起飞加速时间 +5.5 秒，同时只能装备一件。", ShopCategory.Launcher, ProgressEquipSlot.Launcher, ResourceType.Crystals, 850, new Color(0.72f, 1f, 0.84f, 1f), 8)
            };

            owned = new bool[items.Length];
        }

        private ShopItem CreateItem(
            ProgressItemId id,
            string name,
            string description,
            ShopCategory category,
            ProgressEquipSlot equipSlot,
            ResourceType costResource,
            long costAmount,
            Color color,
            int categorySpriteIndex)
        {
            return new ShopItem
            {
                Id = id,
                Name = name,
                Description = description,
                Category = category,
                EquipSlot = equipSlot,
                CostResource = costResource,
                CostAmount = costAmount,
                Color = color,
                Icon = GetCategorySprite(category, categorySpriteIndex)
            };
        }

        private Sprite GetCategorySprite(ShopCategory category, int categorySpriteIndex)
        {
            Sprite[] sprites = null;
            if (category == ShopCategory.Costume)
            {
                sprites = costumeItemSprites;
            }
            else if (category == ShopCategory.Item)
            {
                sprites = itemItemSprites;
            }
            else if (category == ShopCategory.Launcher)
            {
                sprites = launcherItemSprites;
            }

            if (sprites == null || categorySpriteIndex < 0 || categorySpriteIndex >= sprites.Length)
            {
                return null;
            }

            return sprites[categorySpriteIndex];
        }

        private void BindButtons()
        {
            if (costumeTabButton != null)
            {
                costumeTabButton.onClick.AddListener(() => ShowCategory(ShopCategory.Costume));
            }

            if (itemTabButton != null)
            {
                itemTabButton.onClick.AddListener(() => ShowCategory(ShopCategory.Item));
            }

            if (launcherTabButton != null)
            {
                launcherTabButton.onClick.AddListener(() => ShowCategory(ShopCategory.Launcher));
            }

            if (itemCardButtons != null)
            {
                for (int i = 0; i < itemCardButtons.Length; i++)
                {
                    int cardIndex = i;
                    if (itemCardButtons[i] != null)
                    {
                        itemCardButtons[i].onClick.AddListener(() => SelectVisibleItem(cardIndex));
                    }
                }
            }

            if (buyButton != null)
            {
                buyButton.onClick.AddListener(BuySelectedItem);
            }

            if (equipButton != null)
            {
                equipButton.onClick.AddListener(EquipSelectedItem);
            }
        }

        private void ShowCategory(ShopCategory category)
        {
            currentCategory = category;
            selectedItemIndex = FindFirstItemIndex(category);
            RefreshTabs();
            UpdateCategoryIndicator();
            RefreshItemCards();
            RefreshDetail();
            SetFeedback("\u9009\u62e9\u5546\u54c1\u67e5\u770b\u8be6\u60c5\u3002");
        }

        private void SelectVisibleItem(int visibleIndex)
        {
            int itemIndex = FindItemIndexByVisibleIndex(currentCategory, visibleIndex);
            if (itemIndex < 0)
            {
                return;
            }

            selectedItemIndex = itemIndex;
            RefreshItemCards();
            RefreshDetail();
            SetFeedback("\u5df2\u9009\u62e9\uff1a" + items[selectedItemIndex].Name);
        }

        private void BuySelectedItem()
        {
            if (!IsValidItem(selectedItemIndex))
            {
                SetFeedback("\u8bf7\u5148\u9009\u62e9\u5546\u54c1\u3002");
                return;
            }

            ShopItem item = items[selectedItemIndex];
            bool alreadyOwned = IsOwned(item, selectedItemIndex);
            if (alreadyOwned)
            {
                SetFeedback(item.Name + "\u5df2\u62e5\u6709\uff0c\u53ef\u5728\u53f3\u4fa7\u6309\u94ae\u88c5\u5907\u6216\u5378\u8f7d\u3002");
                return;
            }

            ResourceWallet wallet = ResourceWallet.Instance;
            if (wallet == null)
            {
                wallet = Object.FindFirstObjectByType<ResourceWallet>();
            }

            if (wallet == null || !wallet.Spend(item.CostResource, item.CostAmount))
            {
                SetFeedback("\u8d44\u6e90\u4e0d\u591f");
                ShowInsufficientResourceTip();
                return;
            }

            ApplyPurchase(item, selectedItemIndex);
            RefreshItemCards();
            RefreshDetail();
            SetFeedback("\u8d2d\u4e70\u6210\u529f\uff1a" + item.Name);
        }

        private void EquipSelectedItem()
        {
            if (!IsValidItem(selectedItemIndex))
            {
                SetFeedback("\u8bf7\u5148\u9009\u62e9\u5546\u54c1\u3002");
                return;
            }

            ShopItem item = items[selectedItemIndex];
            if (!IsOwned(item, selectedItemIndex))
            {
                SetFeedback("\u8bf7\u5148\u8d2d\u4e70\uff1a" + item.Name);
                return;
            }

            if (IsEquipped(item))
            {
                UnequipOwnedItem(item);
                RefreshItemCards();
                RefreshDetail();
                SetFeedback("\u5df2\u5378\u8f7d\uff1a" + item.Name);
                return;
            }

            if (!TryEquipOwnedItem(item))
            {
                SetFeedback("\u98de\u884c\u88c5\u5907\u6700\u591a\u540c\u65f6\u88c5\u5907 3 \u4ef6\u3002");
                return;
            }

            RefreshItemCards();
            RefreshDetail();
            SetFeedback("\u5df2\u88c5\u5907\uff1a" + item.Name);
        }

        private void RefreshTabs()
        {
            SetTabColor(costumeTabButton, currentCategory == ShopCategory.Costume);
            SetTabColor(itemTabButton, currentCategory == ShopCategory.Item);
            SetTabColor(launcherTabButton, currentCategory == ShopCategory.Launcher);
        }

        private void RefreshItemCards()
        {
            if (itemCardButtons == null)
            {
                return;
            }

            for (int cardIndex = 0; cardIndex < itemCardButtons.Length; cardIndex++)
            {
                int itemIndex = FindItemIndexByVisibleIndex(currentCategory, cardIndex);
                bool hasItem = itemIndex >= 0;

                if (itemCardButtons[cardIndex] != null)
                {
                    itemCardButtons[cardIndex].gameObject.SetActive(true);
                    itemCardButtons[cardIndex].interactable = hasItem;
                }

                if (!hasItem)
                {
                    RefreshEmptyCard(cardIndex);
                    continue;
                }

                ShopItem item = items[itemIndex];
                bool isSelected = itemIndex == selectedItemIndex;
                bool isOwned = IsOwned(item, itemIndex);
                bool isEquipped = IsEquipped(item);
                Color cardColor = isSelected ? Color.Lerp(item.Color, Color.white, 0.20f) : item.Color;

                if (itemCardImages != null && cardIndex < itemCardImages.Length && itemCardImages[cardIndex] != null)
                {
                    ApplyCardIcon(itemCardImages[cardIndex], item.Icon, isOwned, cardColor, item.Color);
                }

                SetCardCheckmark(cardIndex, isEquipped);

                if (itemCardTexts != null && cardIndex < itemCardTexts.Length && itemCardTexts[cardIndex] != null)
                {
                    itemCardTexts[cardIndex].text = itemCardPriceTexts != null && cardIndex < itemCardPriceTexts.Length && itemCardPriceTexts[cardIndex] != null
                        ? item.Name + GetStateText(item)
                        : item.Name + "\n" + GetPriceText(item) + GetStateText(item);
                }

                if (itemCardPriceTexts != null && cardIndex < itemCardPriceTexts.Length && itemCardPriceTexts[cardIndex] != null)
                {
                    itemCardPriceTexts[cardIndex].text = GetPriceText(item);
                }
            }
        }

        private void RefreshEmptyCard(int cardIndex)
        {
            if (itemCardImages != null && cardIndex < itemCardImages.Length && itemCardImages[cardIndex] != null)
            {
                itemCardImages[cardIndex].sprite = null;
                itemCardImages[cardIndex].color = new Color(1f, 1f, 1f, 0.28f);
            }

            if (itemCardTexts != null && cardIndex < itemCardTexts.Length && itemCardTexts[cardIndex] != null)
            {
                itemCardTexts[cardIndex].text = "\u5f85\u4e0a\u67b6";
            }

            if (itemCardPriceTexts != null && cardIndex < itemCardPriceTexts.Length && itemCardPriceTexts[cardIndex] != null)
            {
                itemCardPriceTexts[cardIndex].text = "\u5373\u5c06\u5f00\u653e";
            }

            SetCardCheckmark(cardIndex, false);
        }

        private static void ApplyCardIcon(Image image, Sprite icon, bool isOwned, Color ownedFallbackColor, Color itemColor)
        {
            image.sprite = icon;
            image.preserveAspect = icon != null;

            if (icon != null)
            {
                SetImageSizeToSpriteScale(image, icon, 1f);
                image.color = isOwned ? Color.white : new Color(0.45f, 0.45f, 0.45f, 0.82f);
                return;
            }

            image.color = isOwned ? ownedFallbackColor : Color.Lerp(Color.gray, itemColor, 0.18f);
        }

        private void ApplyDetailIcon(Image image, Sprite icon, Color fallbackColor)
        {
            image.sprite = icon;
            image.preserveAspect = icon != null;
            image.color = icon != null ? Color.white : fallbackColor;

            if (icon == null)
            {
                return;
            }

            RectTransform rectTransform = image.rectTransform;
            if (rectTransform == null)
            {
                return;
            }

            Vector2 boundsSize = GetDetailImageBoundsSize(rectTransform);
            if (boundsSize.x <= 0f || boundsSize.y <= 0f)
            {
                return;
            }

            Vector2 nativeSize = icon.rect.size;
            if (nativeSize.x <= 0f || nativeSize.y <= 0f)
            {
                return;
            }

            Vector2 targetBounds = boundsSize * Mathf.Clamp(detailImageFillRatio, 0.1f, 1.2f);
            float fitScale = Mathf.Min(
                targetBounds.x / nativeSize.x,
                targetBounds.y / nativeSize.y);
            Vector2 targetSize = nativeSize * fitScale;

            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetSize.x);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetSize.y);
        }

        private static Vector2 GetDetailImageBoundsSize(RectTransform imageRect)
        {
            Vector2 ownSize = GetValidRectSize(imageRect);
            RectTransform parentRect = imageRect.parent as RectTransform;
            Vector2 parentSize = GetValidRectSize(parentRect);

            if (parentSize.x * parentSize.y > ownSize.x * ownSize.y)
            {
                return parentSize;
            }

            return ownSize;
        }

        private static Vector2 GetValidRectSize(RectTransform rectTransform)
        {
            if (rectTransform == null)
            {
                return Vector2.zero;
            }

            Vector2 size = rectTransform.rect.size;
            if (size.x <= 0f || size.y <= 0f)
            {
                size = rectTransform.sizeDelta;
            }

            return size;
        }

        private static void SetImageSizeToSpriteScale(Image image, Sprite sprite, float scale)
        {
            if (image == null || sprite == null)
            {
                return;
            }

            Vector2 nativeSize = sprite.rect.size * Mathf.Max(0.01f, scale);
            RectTransform rectTransform = image.rectTransform;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, nativeSize.x);
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, nativeSize.y);
        }

        private void EnsureCategoryIndicator()
        {
            if (categoryIndicator != null)
            {
                categoryIndicator.raycastTarget = false;
                if (categoryIndicatorSprite != null)
                {
                    categoryIndicator.sprite = categoryIndicatorSprite;
                }

                return;
            }

            if (createCategoryIndicatorIfMissing)
            {
                Debug.LogWarning("[Flight Dreamer] Shop CategoryIndicator is missing. Runtime UI creation is disabled; run Tools/Flight Dreamer/Setup Shop Content UI or create CategoryIndicator in the scene and assign it.");
            }
        }

        private void UpdateCategoryIndicator()
        {
            EnsureCategoryIndicator();
            if (categoryIndicator == null)
            {
                return;
            }

            Button targetButton = GetCurrentCategoryButton();
            RectTransform targetRect = targetButton == null ? null : targetButton.transform as RectTransform;
            RectTransform indicatorRect = categoryIndicator.rectTransform;
            RectTransform parentRect = indicatorRect == null ? null : indicatorRect.parent as RectTransform;
            if (targetRect == null || indicatorRect == null || parentRect == null)
            {
                categoryIndicator.gameObject.SetActive(false);
                return;
            }

            categoryIndicator.gameObject.SetActive(true);
            categoryIndicator.transform.SetAsLastSibling();
            if (categoryIndicatorSprite != null)
            {
                categoryIndicator.sprite = categoryIndicatorSprite;
            }

            Vector3 targetTopWorld = targetRect.TransformPoint(new Vector3(0f, targetRect.rect.height * 0.5f, 0f));
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, targetTopWorld);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, null, out Vector2 localPoint))
            {
                indicatorRect.anchoredPosition = localPoint + categoryIndicatorOffset;
            }

            indicatorRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, categoryIndicatorSize.x);
            indicatorRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, categoryIndicatorSize.y);
        }

        private Button GetCurrentCategoryButton()
        {
            if (currentCategory == ShopCategory.Costume)
            {
                return costumeTabButton;
            }

            if (currentCategory == ShopCategory.Item)
            {
                return itemTabButton;
            }

            if (currentCategory == ShopCategory.Launcher)
            {
                return launcherTabButton;
            }

            return null;
        }

        private void SetCardCheckmark(int cardIndex, bool visible)
        {
            if (itemCardCheckmarks == null || cardIndex >= itemCardCheckmarks.Length || itemCardCheckmarks[cardIndex] == null)
            {
                return;
            }

            itemCardCheckmarks[cardIndex].SetActive(visible);
        }

        private void RefreshDetail()
        {
            if (!IsValidItem(selectedItemIndex))
            {
                return;
            }

            ShopItem item = items[selectedItemIndex];
            bool isOwned = IsOwned(item, selectedItemIndex);

            if (detailImage != null)
            {
                ApplyDetailIcon(detailImage, item.Icon, item.Color);
            }

            if (detailNameText != null)
            {
                detailNameText.text = item.Name;
            }

            if (detailDescriptionText != null)
            {
                detailDescriptionText.text = item.Description;
            }

            if (detailPriceText != null)
            {
                detailPriceText.text = GetDetailPriceText(item);
            }

            if (buyButtonText != null)
            {
                buyButtonText.text = equipButton == null ? GetBuyButtonText(item, isOwned) : GetPurchaseButtonText(item, isOwned);
            }

            if (buyButton != null)
            {
                buyButton.interactable = equipButton == null
                    ? !IsEquipped(item)
                    : !isOwned;
            }

            if (equipButtonText != null)
            {
                equipButtonText.text = IsEquipped(item) ? "\u5378\u8f7d" : "\u88c5\u5907";
            }

            if (equipButton != null)
            {
                bool canEquip = isOwned;
                equipButton.gameObject.SetActive(true);
                equipButton.interactable = canEquip;
            }
        }

        private void ApplyPurchase(ShopItem item, int itemIndex)
        {
            owned[itemIndex] = true;
            PlayerProgressState.MarkOwned(item.Id);
        }

        private static bool TryEquipOwnedItem(ShopItem item)
        {
            if (item.Category == ShopCategory.Costume)
            {
                PlayerProgressState.EquipCostume(item.EquipSlot, item.Id);
                return true;
            }

            if (item.Category == ShopCategory.Item)
            {
                return PlayerProgressState.TryEquipShopItem(item.Id);
            }

            if (item.Category == ShopCategory.Launcher)
            {
                PlayerProgressState.EquipLauncher(item.Id);
                return true;
            }

            return false;
        }

        private static void UnequipOwnedItem(ShopItem item)
        {
            if (item.Category == ShopCategory.Costume)
            {
                PlayerProgressState.UnequipCostume(item.EquipSlot, item.Id);
                return;
            }

            if (item.Category == ShopCategory.Item)
            {
                PlayerProgressState.UnequipShopItem(item.Id);
                return;
            }

            if (item.Category == ShopCategory.Launcher)
            {
                PlayerProgressState.UnequipLauncher(item.Id);
            }
        }

        private bool IsOwned(ShopItem item, int itemIndex)
        {
            if (item.Category == ShopCategory.Item)
            {
                return PlayerProgressState.IsOwned(item.Id);
            }

            return owned[itemIndex] || PlayerProgressState.IsOwned(item.Id);
        }

        private static bool IsEquipped(ShopItem item)
        {
            return PlayerProgressState.IsEquipped(item.EquipSlot, item.Id);
        }

        private static string GetStateText(ShopItem item)
        {
            if (IsEquipped(item))
            {
                return "\n\u5df2\u88c5\u5907";
            }

            return PlayerProgressState.IsOwned(item.Id) ? "\n\u5df2\u62e5\u6709" : string.Empty;
        }

        private static string GetDetailPriceText(ShopItem item)
        {
            if (IsEquipped(item))
            {
                return "\u5df2\u88c5\u5907";
            }

            return PlayerProgressState.IsOwned(item.Id) ? "\u5df2\u62e5\u6709" : "\u4ef7\u683c\uff1a" + GetPriceText(item);
        }

        private static string GetBuyButtonText(ShopItem item, bool isOwned)
        {
            if (IsEquipped(item))
            {
                return "\u5df2\u88c5\u5907";
            }

            return isOwned ? "\u88c5\u5907" : "\u8d2d\u4e70";
        }

        private static string GetPurchaseButtonText(ShopItem item, bool isOwned)
        {
            return isOwned ? "\u5df2\u62e5\u6709" : "\u8d2d\u4e70";
        }

        private int FindFirstItemIndex(ShopCategory category)
        {
            if (items == null)
            {
                return -1;
            }

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].Category == category)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindItemIndexByVisibleIndex(ShopCategory category, int visibleIndex)
        {
            if (items == null)
            {
                return -1;
            }

            int currentVisibleIndex = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].Category != category)
                {
                    continue;
                }

                if (currentVisibleIndex == visibleIndex)
                {
                    return i;
                }

                currentVisibleIndex++;
            }

            return -1;
        }

        private bool IsValidItem(int itemIndex)
        {
            return items != null && itemIndex >= 0 && itemIndex < items.Length;
        }

        private static void SetTabColor(Button button, bool selected)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected ? new Color(1f, 1f, 1f, 0.45f) : new Color(1f, 1f, 1f, 0.22f);
            }
        }

        private static string GetPriceText(ShopItem item)
        {
            return GetResourceName(item.CostResource) + "\uff1a" + item.CostAmount;
        }

        private static string GetResourceName(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Stars:
                    return "\u661f\u661f";
                case ResourceType.Coins:
                    return "\u91d1\u5e01";
                case ResourceType.IronOre:
                    return "\u77ff\u77f3";
                case ResourceType.Crystals:
                    return "\u6c34\u6676";
                default:
                    return "\u8d44\u6e90";
            }
        }

        private void SetFeedback(string message)
        {
            if (feedbackText != null)
            {
                feedbackText.text = message;
            }
        }

        private void ShowInsufficientResourceTip()
        {
            if (insufficientResourceTipRoutine != null)
            {
                StopCoroutine(insufficientResourceTipRoutine);
            }

            if (activeInsufficientResourceTip != null)
            {
                Destroy(activeInsufficientResourceTip.gameObject);
                activeInsufficientResourceTip = null;
            }

            insufficientResourceTipRoutine = StartCoroutine(ShowInsufficientResourceTipRoutine());
        }

        private IEnumerator ShowInsufficientResourceTipRoutine()
        {
            TMP_Text tipText = CreateInsufficientResourceTip();
            if (tipText == null)
            {
                insufficientResourceTipRoutine = null;
                yield break;
            }

            activeInsufficientResourceTip = tipText;

            RectTransform tipRect = tipText.rectTransform;
            Vector2 startPosition = insufficientResourceTipPosition;
            Vector2 endPosition = startPosition + new Vector2(0f, insufficientResourceTipFloatDistance);
            Color startColor = tipText.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
            float duration = Mathf.Max(0.1f, insufficientResourceTipSeconds);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                float eased = 1f - Mathf.Pow(1f - t, 2f);
                tipRect.anchoredPosition = Vector2.Lerp(startPosition, endPosition, eased);
                tipText.color = Color.Lerp(startColor, endColor, t);
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Destroy(tipText.gameObject);
            activeInsufficientResourceTip = null;
            insufficientResourceTipRoutine = null;
        }

        private TMP_Text CreateInsufficientResourceTip()
        {
            Transform tipRoot = GetFloatingTipRoot();
            TMP_Text tipText;
            if (insufficientResourceTipPrefab != null)
            {
                tipText = Instantiate(insufficientResourceTipPrefab, tipRoot);
                tipText.gameObject.SetActive(true);
            }
            else
            {
                GameObject tipObject = new GameObject("Runtime_InsufficientResourceTip");
                tipObject.transform.SetParent(tipRoot, false);
                tipObject.AddComponent<RectTransform>();
                tipText = tipObject.AddComponent<TextMeshProUGUI>();
                tipText.fontSize = 42f;
                tipText.alignment = TextAlignmentOptions.Center;
                tipText.color = new Color(1f, 0.92f, 0.35f, 1f);
                tipText.raycastTarget = false;

                TMP_FontAsset referenceFont = GetReferenceFont();
                if (referenceFont != null)
                {
                    tipText.font = referenceFont;
                }
            }

            tipText.text = "\u8d44\u6e90\u4e0d\u591f";
            tipText.raycastTarget = false;

            RectTransform tipRect = tipText.rectTransform;
            tipRect.anchorMin = new Vector2(0.5f, 1f);
            tipRect.anchorMax = new Vector2(0.5f, 1f);
            tipRect.pivot = new Vector2(0.5f, 0.5f);
            tipRect.anchoredPosition = insufficientResourceTipPosition;
            tipRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 520f);
            tipRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 90f);
            tipText.transform.SetAsLastSibling();

            return tipText;
        }

        private Transform GetFloatingTipRoot()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                return canvas.transform;
            }

            return transform;
        }

        private TMP_FontAsset GetReferenceFont()
        {
            if (feedbackText != null && feedbackText.font != null)
            {
                return feedbackText.font;
            }

            if (detailNameText != null && detailNameText.font != null)
            {
                return detailNameText.font;
            }

            if (detailDescriptionText != null && detailDescriptionText.font != null)
            {
                return detailDescriptionText.font;
            }

            if (detailPriceText != null && detailPriceText.font != null)
            {
                return detailPriceText.font;
            }

            return null;
        }
    }
}

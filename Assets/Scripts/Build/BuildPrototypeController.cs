using FlightDreamer.Core;
using FlightDreamer.ResourceSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlightDreamer.Build
{
    public class BuildPrototypeController : MonoBehaviour
    {
        [SerializeField] private long buildCostStars = 5;
        [SerializeField] private long baseUpgradeCostStars = 10;
        [SerializeField] private float bankCoinsPerMinute = 60f;
        [SerializeField] private float factoryIronOrePerMinute = 30f;
        [SerializeField] private float schoolCrystalsPerMinute = 20f;

        private static readonly int[] HighestProducerLevels = new int[4];
        private const string InfoBankLabel = "\u94f6\u884c";
        private const string InfoFactoryLabel = "\u5de5\u5382";
        private const string InfoSchoolLabel = "\u5b66\u6821";
        private const string InfoTowerLabel = "\u9ad8\u697c";
        private const string InfoBuildingLabel = "\u5efa\u7b51";
        private const string InfoLevelLabel = "\u7b49\u7ea7";
        private const string InfoProductionLabel = "\u4ea7\u51fa\uff1a";
        private const string InfoUpgradeCostLabel = "\u5347\u7ea7\u6d88\u8017\uff1a";
        private const string InfoMinuteLabel = "\u5206\u949f";
        private const string InfoStarsLabel = "\u661f\u661f";
        private const string InfoCoinsLabel = "\u91d1\u5e01";
        private const string InfoIronLabel = "\u77ff\u77f3";
        private const string InfoCrystalsLabel = "\u6c34\u6676";
        private const string InfoResourceLabel = "\u8d44\u6e90";
        private const string InfoDecorativeLabel = "\u88c5\u9970\u5efa\u7b51";

        [Header("Tiles")]
        [SerializeField] private Button[] tileButtons;
        [SerializeField] private Image[] tileImages;
        [SerializeField] private TMP_Text[] tileLabels;

        [Header("Tile Selection Visuals")]
        [SerializeField] private bool hideEmptyTilesUntilSelected = true;
        [SerializeField] private string addEffectChildName = "AddEffect";
        [SerializeField] private GameObject[] tileAddEffects;
        [SerializeField] private Color selectedEmptyTileTint = Color.white;

        [Header("Building Visuals")]
        [SerializeField] private Image[] buildingImages;
        [SerializeField] private Sprite bankBuildingSprite;
        [SerializeField] private Sprite factoryBuildingSprite;
        [SerializeField] private Sprite schoolBuildingSprite;
        [SerializeField] private Sprite towerBuildingSprite;
        [SerializeField] private Sprite bankBuildingSpriteLevel2;
        [SerializeField] private Sprite bankBuildingSpriteLevel3;
        [SerializeField] private Sprite factoryBuildingSpriteLevel2;
        [SerializeField] private Sprite factoryBuildingSpriteLevel3;
        [SerializeField] private Sprite schoolBuildingSpriteLevel2;
        [SerializeField] private Sprite schoolBuildingSpriteLevel3;
        [SerializeField] private Sprite towerBuildingSpriteLevel2;
        [SerializeField] private Sprite towerBuildingSpriteLevel3;
        [SerializeField, Range(0f, 1f)] private float buildingRaycastAlphaThreshold = 0.1f;
        [SerializeField] private Material buildingGlowOutlineMaterial;
        [SerializeField] private bool buildingGlowOutlineEnabled = true;
        [SerializeField] private Color buildingGlowOutlineColor = new Color(0.2f, 0.95f, 1f, 0.95f);
        [SerializeField] private Vector2 buildingGlowOutlineDistance = new Vector2(8f, 8f);
        [SerializeField, Range(0f, 4f)] private float buildingGlowOutlineStrength = 1.8f;
        [SerializeField] private bool playUpgradeVisualEffect = true;
        [SerializeField] private float upgradeEffectSeconds = 0.28f;
        [SerializeField] private float upgradeEffectScale = 1.12f;

        [Header("Building Costs")]
        [SerializeField] private long bankBuildCostStars = -1;
        [SerializeField] private long factoryBuildCostStars = -1;
        [SerializeField] private long schoolBuildCostStars = -1;
        [SerializeField] private long towerBuildCostStars = -1;
        [SerializeField] private TMP_Text bankCostText;
        [SerializeField] private TMP_Text factoryCostText;
        [SerializeField] private TMP_Text schoolCostText;
        [SerializeField] private TMP_Text towerCostText;

        [Header("Build Popup")]
        [SerializeField] private GameObject buildPopup;
        [SerializeField] private TMP_Text popupTitleText;
        [SerializeField] private TMP_Text popupDescriptionText;
        [SerializeField] private Button bankButton;
        [SerializeField] private Button factoryButton;
        [SerializeField] private Button schoolButton;
        [SerializeField] private Button towerButton;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Build Popup Rows")]
        [SerializeField] private Button bankRowButton;
        [SerializeField] private Button schoolRowButton;
        [SerializeField] private Button factoryRowButton;
        [SerializeField] private Button towerRowButton;
        [SerializeField] private Button bankBuildButton;
        [SerializeField] private Button schoolBuildButton;
        [SerializeField] private Button factoryBuildButton;
        [SerializeField] private Button towerBuildButton;

        [Header("Build Confirm Popup")]
        [SerializeField] private GameObject buildConfirmPopup;
        [SerializeField] private TMP_Text buildConfirmTitleText;
        [SerializeField] private TMP_Text buildConfirmMessageText;
        [SerializeField] private Button buildConfirmCancelButton;
        [SerializeField] private Button buildConfirmButton;

        [Header("Building Info Panel")]
        [SerializeField] private GameObject buildingInfoPanel;
        [SerializeField] private TMP_Text infoTitleText;
        [SerializeField] private TMP_Text infoTitleNameText;
        [SerializeField] private TMP_Text infoTitleLevelText;
        [SerializeField] private TMP_Text infoProductionText;
        [SerializeField] private TMP_Text infoProductionValueText;
        [SerializeField] private TMP_Text infoUpgradeCostText;
        [SerializeField] private TMP_Text infoUpgradeCostValueText;
        [SerializeField] private Image infoProductionIcon;
        [SerializeField] private Image infoUpgradeCostIcon;
        [SerializeField] private TMP_FontAsset infoChineseFontAsset;
        [SerializeField] private Color buildingInfoTextColor = new Color(0.33f, 0.95f, 1f, 1f);
        [SerializeField] private Sprite coinIconSprite;
        [SerializeField] private Sprite crystalIconSprite;
        [SerializeField] private Sprite ironIconSprite;
        [SerializeField] private Sprite starIconSprite;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Button infoCloseButton;
        [SerializeField] private bool syncInfoButtonSize = true;
        [SerializeField] private Vector2 infoButtonSize = new Vector2(240f, 86f);

        private bool[] tileOccupied;
        private BuildingType[] tileBuildings;
        private int[] tileLevels;
        private readonly double[] resourceCarry = new double[4];
        private int selectedTileIndex = -1;
        private int hoveredTileIndex = -1;
        private BuildingType selectedBuildingType = BuildingType.Bank;
        private float lastProductionTime;
        private Color[] emptyTileColors;
        private float[] upgradeEffectTimers;
        private Vector3[] buildingBaseScales;
        private bool warnedMissingBuildingSlots;
        private bool warnedInvalidInfoFontAsset;

        private void OnEnable()
        {
            ApplyProductionSinceLastTick();
            SetPopupVisible(false);
            SetBuildConfirmVisible(false);
            SetInfoPanelVisible(false);
        }

        private void OnDisable()
        {
            ApplyProductionSinceLastTick();
            ResetBuildingUpgradeEffects();
        }

        private void Update()
        {
            ApplyProductionSinceLastTick();
            UpdateBuildingUpgradeEffects();
        }

        public void TickProduction()
        {
            ApplyProductionSinceLastTick();
        }

        public void Configure(
            Button[] newTileButtons,
            Image[] newTileImages,
            TMP_Text[] newTileLabels,
            GameObject newBuildPopup,
            TMP_Text newPopupTitleText,
            TMP_Text newPopupDescriptionText,
            Button newBankButton,
            Button newFactoryButton,
            Button newSchoolButton,
            Button newTowerButton,
            Button newConfirmButton,
            Button newCloseButton,
            GameObject newBuildingInfoPanel,
            TMP_Text newInfoTitleText,
            TMP_Text newInfoProductionText,
            TMP_Text newInfoUpgradeCostText,
            Button newUpgradeButton,
            Button newInfoCloseButton,
            TMP_Text newFeedbackText)
        {
            tileButtons = newTileButtons;
            tileImages = newTileImages;
            tileLabels = newTileLabels;
            buildPopup = newBuildPopup;
            popupTitleText = newPopupTitleText;
            popupDescriptionText = newPopupDescriptionText;
            bankButton = newBankButton;
            factoryButton = newFactoryButton;
            schoolButton = newSchoolButton;
            towerButton = newTowerButton;
            confirmButton = newConfirmButton;
            closeButton = newCloseButton;
            buildingInfoPanel = newBuildingInfoPanel;
            infoTitleText = newInfoTitleText;
            infoProductionText = newInfoProductionText;
            infoUpgradeCostText = newInfoUpgradeCostText;
            upgradeButton = newUpgradeButton;
            infoCloseButton = newInfoCloseButton;
            feedbackText = newFeedbackText;

            int tileCount = tileButtons == null ? 0 : tileButtons.Length;
            tileOccupied = new bool[tileCount];
            tileBuildings = new BuildingType[tileCount];
            tileLevels = new int[tileCount];
            ResetHighestProducerLevels();
            CacheTileSelectionVisuals();
            CacheBuildingVisuals();
            CacheBuildCostTexts();

            BindTileButtons();
            BindPopupButtons();
            RefreshBuildCostTexts();
            CacheBuildingInfoReferences();
            ResetTileViews();
            SetPopupVisible(false);
            SetBuildConfirmVisible(false);
            SetInfoPanelVisible(false);
            SetFeedback("Click an empty land tile to build.");
            lastProductionTime = Time.realtimeSinceStartup;
        }

        private void BindTileButtons()
        {
            if (tileButtons == null)
            {
                return;
            }

            for (int i = 0; i < tileButtons.Length; i++)
            {
                int tileIndex = i;
                if (tileButtons[i] != null)
                {
                    tileButtons[i].onClick.AddListener(() => HandleTileClicked(tileIndex));
                    BindTileHoverEvents(tileButtons[i].gameObject, tileIndex);
                }
            }
        }

        private void BindTileHoverEvents(GameObject tileObject, int tileIndex)
        {
            EventTrigger trigger = tileObject.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = tileObject.AddComponent<EventTrigger>();
            }

            EventTrigger.Entry enterEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerEnter
            };
            enterEntry.callback.AddListener(_ => HandleTilePointerEntered(tileIndex));
            trigger.triggers.Add(enterEntry);

            EventTrigger.Entry exitEntry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerExit
            };
            exitEntry.callback.AddListener(_ => HandleTilePointerExited(tileIndex));
            trigger.triggers.Add(exitEntry);
        }

        private void HandleTilePointerEntered(int tileIndex)
        {
            if (!IsValidTile(tileIndex) || tileOccupied[tileIndex])
            {
                return;
            }

            hoveredTileIndex = tileIndex;
            RefreshTileView(tileIndex);
        }

        private void HandleTilePointerExited(int tileIndex)
        {
            if (hoveredTileIndex != tileIndex)
            {
                return;
            }

            hoveredTileIndex = -1;
            RefreshTileView(tileIndex);
        }

        private void BindPopupButtons()
        {
            if (bankButton != null)
            {
                bankButton.onClick.AddListener(() => SelectBuilding(BuildingType.Bank));
            }

            if (bankRowButton != null)
            {
                bankRowButton.onClick.AddListener(() => SelectBuilding(BuildingType.Bank));
            }

            if (factoryButton != null)
            {
                factoryButton.onClick.AddListener(() => SelectBuilding(BuildingType.Factory));
            }

            if (factoryRowButton != null)
            {
                factoryRowButton.onClick.AddListener(() => SelectBuilding(BuildingType.Factory));
            }

            if (schoolButton != null)
            {
                schoolButton.onClick.AddListener(() => SelectBuilding(BuildingType.School));
            }

            if (schoolRowButton != null)
            {
                schoolRowButton.onClick.AddListener(() => SelectBuilding(BuildingType.School));
            }

            if (towerButton != null)
            {
                towerButton.onClick.AddListener(() => SelectBuilding(BuildingType.Tower));
            }

            if (towerRowButton != null)
            {
                towerRowButton.onClick.AddListener(() => SelectBuilding(BuildingType.Tower));
            }

            if (bankBuildButton != null)
            {
                bankBuildButton.onClick.AddListener(() => RequestBuildConfirmation(BuildingType.Bank));
            }

            if (factoryBuildButton != null)
            {
                factoryBuildButton.onClick.AddListener(() => RequestBuildConfirmation(BuildingType.Factory));
            }

            if (schoolBuildButton != null)
            {
                schoolBuildButton.onClick.AddListener(() => RequestBuildConfirmation(BuildingType.School));
            }

            if (towerBuildButton != null)
            {
                towerBuildButton.onClick.AddListener(() => RequestBuildConfirmation(BuildingType.Tower));
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(RequestSelectedBuildConfirmation);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseBuildPopup);
            }

            if (buildConfirmCancelButton != null)
            {
                buildConfirmCancelButton.onClick.AddListener(() => SetBuildConfirmVisible(false));
            }

            if (buildConfirmButton != null)
            {
                buildConfirmButton.onClick.AddListener(ConfirmBuild);
            }

            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(UpgradeSelectedBuilding);
            }

            if (infoCloseButton != null)
            {
                infoCloseButton.onClick.AddListener(() => SetInfoPanelVisible(false));
            }
        }

        private void HandleTileClicked(int tileIndex)
        {
            if (!IsValidTile(tileIndex))
            {
                return;
            }

            selectedTileIndex = tileIndex;
            hoveredTileIndex = -1;
            SetBuildConfirmVisible(false);
            ResetTileViews();

            if (tileOccupied[tileIndex])
            {
                SetPopupVisible(false);
                SetInfoPanelVisible(true);
                RefreshInfoPanel();
                SetFeedback("Selected " + GetBuildingName(tileBuildings[tileIndex]) + ".");
                return;
            }

            SetInfoPanelVisible(false);
            selectedBuildingType = BuildingType.Bank;
            SetPopupVisible(true);
            RefreshPopupText();
            RefreshTileView(tileIndex);
            SetFeedback("Choose a building. Cost: " + GetBuildCost(selectedBuildingType) + " Stars.");
        }

        private void SelectBuilding(BuildingType type)
        {
            selectedBuildingType = type;
            RefreshPopupText();
            RefreshConfirmPopupText();
        }

        private void RequestSelectedBuildConfirmation()
        {
            RequestBuildConfirmation(selectedBuildingType);
        }

        private void RequestBuildConfirmation(BuildingType type)
        {
            selectedBuildingType = type;
            RefreshPopupText();

            if (buildConfirmPopup == null)
            {
                ConfirmBuild();
                return;
            }

            RefreshConfirmPopupText();
            SetBuildConfirmVisible(true);
        }

        private void ConfirmBuild()
        {
            if (!IsValidTile(selectedTileIndex))
            {
                SetFeedback("Select a land tile first.");
                return;
            }

            if (tileOccupied[selectedTileIndex])
            {
                SetFeedback("This tile already has a building.");
                SetBuildConfirmVisible(false);
                SetPopupVisible(false);
                return;
            }

            ResourceWallet wallet = ResourceWallet.Instance;
            if (wallet == null)
            {
                wallet = Object.FindFirstObjectByType<ResourceWallet>();
            }

            long buildCost = GetBuildCost(selectedBuildingType);
            if (wallet == null || !wallet.Spend(ResourceType.Stars, buildCost))
            {
                SetFeedback("Not enough Stars. Need " + buildCost + ".");
                return;
            }

            tileOccupied[selectedTileIndex] = true;
            tileBuildings[selectedTileIndex] = selectedBuildingType;
            tileLevels[selectedTileIndex] = 1;
            RefreshHighestProducerLevel(selectedBuildingType);
            RefreshTileView(selectedTileIndex);
            SetBuildConfirmVisible(false);
            SetPopupVisible(false);
            RefreshBuildCostTexts();
            SetFeedback(GetBuildingName(selectedBuildingType) + " built!");
            lastProductionTime = Time.realtimeSinceStartup;
        }

        private void UpgradeSelectedBuilding()
        {
            if (!IsValidTile(selectedTileIndex) || !tileOccupied[selectedTileIndex])
            {
                SetFeedback("Select a building first.");
                return;
            }

            long upgradeCost = GetUpgradeCost(selectedTileIndex);
            ResourceWallet wallet = ResourceWallet.Instance;
            if (wallet == null)
            {
                wallet = Object.FindFirstObjectByType<ResourceWallet>();
            }

            if (wallet == null || !wallet.Spend(ResourceType.Stars, upgradeCost))
            {
                SetFeedback("Not enough Stars. Need " + upgradeCost + ".");
                return;
            }

            tileLevels[selectedTileIndex]++;
            RefreshHighestProducerLevel(tileBuildings[selectedTileIndex]);
            RefreshTileView(selectedTileIndex);
            PlayBuildingUpgradeEffect(selectedTileIndex);
            RefreshInfoPanel();
            RefreshBuildCostTexts();
            SetFeedback(GetBuildingName(tileBuildings[selectedTileIndex]) + " upgraded to Lv." + tileLevels[selectedTileIndex] + "!");
        }

        public static int GetHighestProducerLevel(ResourceType resourceType)
        {
            return HighestProducerLevels[(int)resourceType];
        }

        private static void ResetHighestProducerLevels()
        {
            for (int i = 0; i < HighestProducerLevels.Length; i++)
            {
                HighestProducerLevels[i] = 0;
            }
        }

        private void ResetTileViews()
        {
            if (tileButtons == null)
            {
                return;
            }

            for (int i = 0; i < tileButtons.Length; i++)
            {
                RefreshTileView(i);
            }
        }

        private void CacheBuildingVisuals()
        {
            int tileCount = tileButtons == null ? 0 : tileButtons.Length;
            if (tileCount == 0)
            {
                return;
            }

            if (buildingImages == null || buildingImages.Length != tileCount)
            {
                Image[] resolvedImages = new Image[tileCount];
                if (buildingImages != null)
                {
                    int copyCount = Mathf.Min(buildingImages.Length, resolvedImages.Length);
                    for (int i = 0; i < copyCount; i++)
                    {
                        resolvedImages[i] = buildingImages[i];
                    }
                }

                buildingImages = resolvedImages;
            }

            Transform buildingRoot = FindBuildingRoot();
            for (int i = 0; i < tileCount; i++)
            {
                if (buildingImages[i] == null)
                {
                    buildingImages[i] = FindBuildingImage(buildingRoot, i);
                }
            }

            EnsureBuildingEffectState(tileCount);
        }

        private Transform FindBuildingRoot()
        {
            Transform root = transform.Find("BuildViewport/BuildMapRoot/BuildingRoot");
            if (root != null)
            {
                return root;
            }

            root = transform.Find("BuildMapRoot/BuildingRoot");
            if (root != null)
            {
                return root;
            }

            return transform.Find("BuildingRoot");
        }

        private static Image FindBuildingImage(Transform buildingRoot, int tileIndex)
        {
            if (buildingRoot == null)
            {
                return null;
            }

            Transform slot = buildingRoot.Find("BuildingSlot_" + (tileIndex + 1).ToString("00"));
            if (slot == null)
            {
                return null;
            }

            Transform imageTransform = slot.Find("BuildingImage");
            if (imageTransform != null && imageTransform.TryGetComponent(out Image childImage))
            {
                return childImage;
            }

            return slot.GetComponent<Image>();
        }

        private void CacheTileSelectionVisuals()
        {
            int tileCount = tileButtons == null ? 0 : tileButtons.Length;
            emptyTileColors = new Color[tileCount];

            if (tileAddEffects == null || tileAddEffects.Length != tileCount)
            {
                tileAddEffects = new GameObject[tileCount];
            }

            for (int i = 0; i < tileCount; i++)
            {
                if (tileImages != null && i < tileImages.Length && tileImages[i] != null)
                {
                    emptyTileColors[i] = tileImages[i].color;
                    if (emptyTileColors[i].a <= 0f)
                    {
                        emptyTileColors[i].a = 1f;
                    }
                }
                else
                {
                    emptyTileColors[i] = Color.white;
                }

                if (tileAddEffects[i] == null && tileButtons[i] != null)
                {
                    Transform addEffect = tileButtons[i].transform.Find(addEffectChildName);
                    if (addEffect != null)
                    {
                        tileAddEffects[i] = addEffect.gameObject;
                    }
                }
            }
        }

        private void RefreshTileView(int tileIndex)
        {
            if (!IsValidTile(tileIndex))
            {
                return;
            }

            bool occupied = tileOccupied[tileIndex];
            BuildingType type = tileBuildings[tileIndex];
            int level = GetBuildingLevel(tileIndex);
            bool selectedEmptyTile = !occupied && tileIndex == selectedTileIndex;
            bool hoveredEmptyTile = !occupied && tileIndex == hoveredTileIndex;
            Color tileColor = occupied ? Color.clear : GetEmptyTileColor(tileIndex, selectedEmptyTile || hoveredEmptyTile);

            if (tileImages != null && tileIndex < tileImages.Length && tileImages[tileIndex] != null)
            {
                tileImages[tileIndex].color = tileColor;
            }

            if (tileButtons != null && tileIndex < tileButtons.Length && tileButtons[tileIndex] != null)
            {
                ColorBlock colors = tileButtons[tileIndex].colors;
                colors.normalColor = tileColor;
                colors.highlightedColor = GetTileHighlightedColor(tileIndex, occupied, tileColor);
                colors.pressedColor = GetTilePressedColor(tileIndex, occupied, tileColor);
                colors.selectedColor = colors.highlightedColor;
                colors.fadeDuration = 0.08f;
                tileButtons[tileIndex].colors = colors;
            }

            if (tileLabels != null && tileIndex < tileLabels.Length && tileLabels[tileIndex] != null)
            {
                tileLabels[tileIndex].text = string.Empty;
            }

            if (tileAddEffects != null && tileIndex < tileAddEffects.Length && tileAddEffects[tileIndex] != null)
            {
                tileAddEffects[tileIndex].SetActive(selectedEmptyTile);
            }

            RefreshBuildingVisual(tileIndex, occupied, type, level);
        }

        private void RefreshBuildingVisual(int tileIndex, bool occupied, BuildingType type, int level)
        {
            if (buildingImages == null || tileIndex < 0 || tileIndex >= buildingImages.Length || buildingImages[tileIndex] == null)
            {
                if (occupied && GetBuildingSprite(type, level) == null)
                {
                    WarnMissingBuildingSpritesOnce();
                }
                return;
            }

            Image image = buildingImages[tileIndex];
            image.raycastTarget = true;
            image.gameObject.SetActive(occupied);
            BindBuildingClick(image.gameObject, tileIndex);

            if (!occupied)
            {
                return;
            }

            Sprite buildingSprite = GetBuildingSprite(type, level);
            if (buildingSprite == null)
            {
                WarnMissingBuildingSpritesOnce();
                return;
            }

            if (buildingSprite != null)
            {
                image.sprite = buildingSprite;
                image.preserveAspect = true;
                image.color = Color.white;
            }
        }

        private void EnsureBuildingEffectState(int tileCount)
        {
            if (tileCount <= 0)
            {
                return;
            }

            if (upgradeEffectTimers == null || upgradeEffectTimers.Length != tileCount)
            {
                upgradeEffectTimers = new float[tileCount];
            }

            if (buildingBaseScales == null || buildingBaseScales.Length != tileCount)
            {
                buildingBaseScales = new Vector3[tileCount];
                for (int i = 0; i < tileCount; i++)
                {
                    buildingBaseScales[i] = buildingImages != null && i < buildingImages.Length && buildingImages[i] != null
                        ? buildingImages[i].rectTransform.localScale
                        : Vector3.one;
                }
            }
        }

        private void PlayBuildingUpgradeEffect(int tileIndex)
        {
            if (!playUpgradeVisualEffect || buildingImages == null || tileIndex < 0 || tileIndex >= buildingImages.Length || buildingImages[tileIndex] == null)
            {
                return;
            }

            EnsureBuildingEffectState(buildingImages.Length);
            if (upgradeEffectTimers == null || tileIndex >= upgradeEffectTimers.Length)
            {
                return;
            }

            if (buildingBaseScales != null && tileIndex < buildingBaseScales.Length)
            {
                buildingBaseScales[tileIndex] = buildingImages[tileIndex].rectTransform.localScale;
            }

            upgradeEffectTimers[tileIndex] = Mathf.Max(0.01f, upgradeEffectSeconds);
        }

        private void UpdateBuildingUpgradeEffects()
        {
            if (upgradeEffectTimers == null || buildingImages == null)
            {
                return;
            }

            float duration = Mathf.Max(0.01f, upgradeEffectSeconds);
            float scaleAmount = Mathf.Max(1f, upgradeEffectScale);
            for (int i = 0; i < upgradeEffectTimers.Length; i++)
            {
                if (upgradeEffectTimers[i] <= 0f || i >= buildingImages.Length || buildingImages[i] == null)
                {
                    continue;
                }

                upgradeEffectTimers[i] = Mathf.Max(0f, upgradeEffectTimers[i] - Time.deltaTime);
                float elapsed = duration - upgradeEffectTimers[i];
                float progress = Mathf.Clamp01(elapsed / duration);
                float pulse = Mathf.Sin(progress * Mathf.PI);
                Vector3 baseScale = buildingBaseScales != null && i < buildingBaseScales.Length ? buildingBaseScales[i] : Vector3.one;
                buildingImages[i].rectTransform.localScale = baseScale * Mathf.Lerp(1f, scaleAmount, pulse);

                if (upgradeEffectTimers[i] <= 0f)
                {
                    buildingImages[i].rectTransform.localScale = baseScale;
                }
            }
        }

        private void ResetBuildingUpgradeEffects()
        {
            if (upgradeEffectTimers == null || buildingImages == null)
            {
                return;
            }

            for (int i = 0; i < upgradeEffectTimers.Length; i++)
            {
                upgradeEffectTimers[i] = 0f;
                if (i >= buildingImages.Length || buildingImages[i] == null)
                {
                    continue;
                }

                Vector3 baseScale = buildingBaseScales != null && i < buildingBaseScales.Length ? buildingBaseScales[i] : buildingImages[i].rectTransform.localScale;
                buildingImages[i].rectTransform.localScale = baseScale;
            }
        }

        private void BindBuildingClick(GameObject buildingObject, int tileIndex)
        {
            Button button = buildingObject.GetComponent<Button>();
            if (button == null)
            {
                button = buildingObject.AddComponent<Button>();
            }

            Image image = buildingObject.GetComponent<Image>();
            if (image != null)
            {
                button.targetGraphic = image;
                button.transition = Selectable.Transition.None;
            }

            BuildBuildingClickTarget clickTarget = buildingObject.GetComponent<BuildBuildingClickTarget>();
            if (clickTarget == null)
            {
                clickTarget = buildingObject.AddComponent<BuildBuildingClickTarget>();
            }

            clickTarget.Configure(
                this,
                tileIndex,
                image,
                buildingRaycastAlphaThreshold,
                buildingGlowOutlineMaterial,
                buildingGlowOutlineEnabled,
                buildingGlowOutlineColor,
                buildingGlowOutlineDistance,
                buildingGlowOutlineStrength);
            button.onClick.RemoveListener(clickTarget.HandleClick);
            button.onClick.AddListener(clickTarget.HandleClick);
            button.interactable = true;
        }

        public void HandleBuildingClicked(int tileIndex)
        {
            HandleTileClicked(tileIndex);
        }

        private void WarnMissingBuildingSpritesOnce()
        {
            if (warnedMissingBuildingSlots)
            {
                return;
            }

            warnedMissingBuildingSlots = true;
            Debug.LogWarning("[Flight Dreamer] Build building sprites are missing. Drag build_yinhang/build_xuexiao/build_gongchang/build_gaolou into BuildPrototypeController, or run Tools/Flight Dreamer/Setup Build Building Slots.");
        }

        private Color GetEmptyTileColor(int tileIndex, bool selectedEmptyTile)
        {
            Color color = selectedEmptyTileTint;
            if (emptyTileColors != null && tileIndex >= 0 && tileIndex < emptyTileColors.Length)
            {
                color = emptyTileColors[tileIndex];
            }

            if (selectedEmptyTile)
            {
                color = Color.Lerp(color, selectedEmptyTileTint, 0.35f);
                color.a = Mathf.Max(0.01f, color.a);
                return color;
            }

            if (hideEmptyTilesUntilSelected)
            {
                color.a = 0f;
            }

            return color;
        }

        private Color GetTileHighlightedColor(int tileIndex, bool occupied, Color normalColor)
        {
            if (occupied)
            {
                return Color.Lerp(normalColor, Color.white, 0.22f);
            }

            Color visibleColor = GetVisibleEmptyTileColor(tileIndex);
            return Color.Lerp(visibleColor, selectedEmptyTileTint, 0.45f);
        }

        private Color GetTilePressedColor(int tileIndex, bool occupied, Color normalColor)
        {
            if (occupied)
            {
                return Color.Lerp(normalColor, Color.black, 0.12f);
            }

            Color visibleColor = GetVisibleEmptyTileColor(tileIndex);
            return Color.Lerp(visibleColor, Color.white, 0.65f);
        }

        private Color GetVisibleEmptyTileColor(int tileIndex)
        {
            Color color = selectedEmptyTileTint;
            if (emptyTileColors != null && tileIndex >= 0 && tileIndex < emptyTileColors.Length)
            {
                color = emptyTileColors[tileIndex];
            }

            color.a = Mathf.Max(0.01f, color.a);
            return color;
        }

        private void RefreshInfoPanel()
        {
            if (!IsValidTile(selectedTileIndex) || !tileOccupied[selectedTileIndex])
            {
                return;
            }

            CacheBuildingInfoReferences();
            BuildingType type = tileBuildings[selectedTileIndex];
            int level = GetBuildingLevel(selectedTileIndex);
            long upgradeCost = GetUpgradeCost(selectedTileIndex);
            string buildingName = GetBuildingDisplayName(type);
            string levelText = level.ToString();
            string productionText = GetProductionText(type, level);
            string productionValueText = GetProductionValueText(type, level);
            string upgradeCostText = InfoUpgradeCostLabel + " " + upgradeCost + " " + InfoStarsLabel;
            string upgradeCostValueText = upgradeCost + " " + InfoStarsLabel;
            EnsureInfoFontContains(buildingName + InfoLevelLabel + levelText + productionText + productionValueText + upgradeCostText + upgradeCostValueText);
            ApplyBuildingInfoFont();

            if (infoTitleNameText != null)
            {
                SetInfoText(infoTitleNameText, buildingName);
            }

            if (infoTitleLevelText != null)
            {
                SetInfoText(infoTitleLevelText, levelText);
            }

            if (infoTitleText != null)
            {
                SetInfoText(infoTitleText, infoTitleNameText == null
                    ? buildingName
                    : buildingName + " " + InfoLevelLabel + " " + level);
            }

            if (infoProductionText != null)
            {
                SetInfoText(infoProductionText, productionText);
            }

            if (infoProductionValueText != null)
            {
                SetInfoText(infoProductionValueText, productionValueText);
            }

            if (infoUpgradeCostText != null)
            {
                SetInfoText(infoUpgradeCostText, upgradeCostText);
            }

            if (infoUpgradeCostValueText != null)
            {
                SetInfoText(infoUpgradeCostValueText, upgradeCostValueText);
            }

            RefreshBuildingInfoIcons(type);
            EnsureBuildingInfoTextVisible();
            SyncInfoButtonSizes();
            Canvas.ForceUpdateCanvases();
        }

        private void CacheBuildingInfoReferences()
        {
            if (buildingInfoPanel == null)
            {
                return;
            }

            Transform panelTransform = buildingInfoPanel.transform;
            if (infoTitleText == null)
            {
                infoTitleText = FindPanelText(panelTransform, "TitleText", "Txt_BuildingInfoTitle");
            }

            if (infoTitleNameText == null)
            {
                infoTitleNameText = FindPanelText(panelTransform, "TitleNameText", "NameText", "TitleGroup/TitleNameText", "TitleGroup/NameText");
            }

            if (infoTitleLevelText == null)
            {
                infoTitleLevelText = FindPanelText(panelTransform, "TitleLevelText", "LevelText", "TitleGroup/TitleLevelText", "TitleGroup/LevelText");
            }

            if (infoProductionText == null)
            {
                infoProductionText = FindPanelText(panelTransform, "ProductionRow/ProductionText", "ProductionText", "Txt_BuildingProduction");
            }

            if (infoProductionValueText == null)
            {
                infoProductionValueText = FindPanelText(panelTransform, "ProductionRow/ProductionValueText", "ProductionValueText", "ProductionRow/ValueText", "ProductionValue");
            }

            if (infoUpgradeCostText == null)
            {
                infoUpgradeCostText = FindPanelText(panelTransform, "UpgradeCostRow/UpgradeCostText", "UpgradeCostText", "Txt_BuildingUpgradeCost");
            }

            if (infoUpgradeCostValueText == null)
            {
                infoUpgradeCostValueText = FindPanelText(panelTransform, "UpgradeCostRow/UpgradeCostValueText", "UpgradeCostValueText", "UpgradeCostRow/ValueText", "UpgradeCostValue");
            }

            if (infoProductionIcon == null)
            {
                infoProductionIcon = FindPanelImage(panelTransform, "ProductionRow/ProductionIcon", "ProductionIcon");
            }

            if (infoUpgradeCostIcon == null)
            {
                infoUpgradeCostIcon = FindPanelImage(panelTransform, "UpgradeCostRow/UpgradeCostIcon", "UpgradeCostIcon");
            }
        }

        private void ApplyBuildingInfoFont()
        {
            ResolveInfoChineseFontAsset();

            if (!IsInfoFontAssetUsable())
            {
                WarnInvalidInfoFontAsset();
                return;
            }

            if (buildingInfoPanel != null)
            {
                TMP_Text[] panelTexts = buildingInfoPanel.GetComponentsInChildren<TMP_Text>(true);
                for (int i = 0; i < panelTexts.Length; i++)
                {
                    ApplyFont(panelTexts[i]);
                }
            }

            ApplyFont(infoTitleText);
            ApplyFont(infoTitleNameText);
            ApplyFont(infoTitleLevelText);
            ApplyFont(infoProductionText);
            ApplyFont(infoProductionValueText);
            ApplyFont(infoUpgradeCostText);
            ApplyFont(infoUpgradeCostValueText);
        }

        private void EnsureBuildingInfoTextVisible()
        {
            bool canForceMeshUpdate = IsInfoFontAssetUsable();
            EnsureTextVisible(infoTitleText, canForceMeshUpdate);
            EnsureTextVisible(infoTitleNameText, canForceMeshUpdate);
            EnsureTextVisible(infoTitleLevelText, canForceMeshUpdate);
            EnsureTextVisible(infoProductionText, canForceMeshUpdate);
            EnsureTextVisible(infoProductionValueText, canForceMeshUpdate);
            EnsureTextVisible(infoUpgradeCostText, canForceMeshUpdate);
            EnsureTextVisible(infoUpgradeCostValueText, canForceMeshUpdate);
        }

        private void ApplyFont(TMP_Text text)
        {
            if (text == null)
            {
                return;
            }

            ResolveInfoChineseFontAsset();

            if (!IsInfoFontAssetUsable())
            {
                WarnInvalidInfoFontAsset();
                return;
            }

            EnsureInfoFontContains(text.text);
            text.font = infoChineseFontAsset;
            text.fontSharedMaterial = infoChineseFontAsset.material;
            text.color = buildingInfoTextColor;
            text.enableAutoSizing = false;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.UpdateMeshPadding();
            CanvasRenderer canvasRenderer = text.canvasRenderer;
            if (canvasRenderer != null)
            {
                canvasRenderer.cullTransparentMesh = false;
            }

            text.SetAllDirty();
            text.ForceMeshUpdate(true, true);
        }

        private void SetInfoText(TMP_Text text, string value)
        {
            if (text == null)
            {
                return;
            }

            EnsureInfoFontContains(value);
            text.text = value;
            ApplyFont(text);
        }

        private void EnsureInfoFontContains(string value)
        {
            if (string.IsNullOrEmpty(value) || !IsInfoFontAssetUsable())
            {
                return;
            }

            try
            {
                if (infoChineseFontAsset.atlasPopulationMode != AtlasPopulationMode.Dynamic)
                {
                    infoChineseFontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                }

                infoChineseFontAsset.TryAddCharacters(value, out _);
            }
            catch (System.Exception exception)
            {
                if (!warnedInvalidInfoFontAsset)
                {
                    warnedInvalidInfoFontAsset = true;
                    Debug.LogWarning("[Flight Dreamer] Building info popup Chinese TMP font is invalid and cannot add glyphs. Rebuild it with Tools/Flight Dreamer/Setup Build Info Popup UI. " + exception.Message, this);
                }
            }
        }

        private bool IsInfoFontAssetUsable()
        {
            return IsFontAssetUsable(infoChineseFontAsset);
        }

        private static bool IsFontAssetUsable(TMP_FontAsset fontAsset)
        {
            return fontAsset != null
                && fontAsset.material != null
                && fontAsset.atlasTextures != null
                && fontAsset.atlasTextures.Length > 0
                && fontAsset.atlasTextures[0] != null;
        }

        private void ResolveInfoChineseFontAsset()
        {
            if (IsInfoFontAssetUsable())
            {
                return;
            }

            infoChineseFontAsset = GetUsableFontFromText(infoTitleText)
                ?? GetUsableFontFromText(infoTitleNameText)
                ?? GetUsableFontFromText(infoTitleLevelText)
                ?? GetUsableFontFromText(infoProductionText)
                ?? GetUsableFontFromText(infoProductionValueText)
                ?? GetUsableFontFromText(infoUpgradeCostText)
                ?? GetUsableFontFromText(infoUpgradeCostValueText);
        }

        private static TMP_FontAsset GetUsableFontFromText(TMP_Text text)
        {
            if (text == null || !IsFontAssetUsable(text.font))
            {
                return null;
            }

            return text.font.name.Contains("LiberationSans") ? null : text.font;
        }

        private void WarnInvalidInfoFontAsset()
        {
            if (warnedInvalidInfoFontAsset)
            {
                return;
            }

            warnedInvalidInfoFontAsset = true;
            Debug.LogWarning("[Flight Dreamer] Building info popup Chinese TMP font is missing material or atlas texture. Rebuild it with Tools/Flight Dreamer/Setup Build Info Popup UI.", this);
        }

        private static void EnsureTextVisible(TMP_Text text, bool forceMeshUpdate)
        {
            if (text == null)
            {
                return;
            }

            text.gameObject.SetActive(true);
            text.enabled = true;
            text.raycastTarget = false;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;

            Color color = text.color;
            if (color.a <= 0.01f)
            {
                color.a = 1f;
                text.color = color;
            }

            text.SetAllDirty();
            if (forceMeshUpdate)
            {
                text.ForceMeshUpdate(true, true);
            }
        }

        private void SyncInfoButtonSizes()
        {
            if (!syncInfoButtonSize)
            {
                return;
            }

            SetButtonSize(infoCloseButton, infoButtonSize);
            SetButtonSize(upgradeButton, infoButtonSize);
        }

        private static void SetButtonSize(Button button, Vector2 size)
        {
            if (button == null)
            {
                return;
            }

            RectTransform rectTransform = button.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.sizeDelta = size;
            }
        }

        private static TMP_Text FindPanelText(Transform root, params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                Transform target = root.Find(paths[i]);
                if (target != null && target.TryGetComponent(out TMP_Text text))
                {
                    return text;
                }
            }

            return null;
        }

        private static Image FindPanelImage(Transform root, params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                Transform target = root.Find(paths[i]);
                if (target != null && target.TryGetComponent(out Image image))
                {
                    return image;
                }
            }

            return null;
        }

        private void RefreshBuildingInfoIcons(BuildingType type)
        {
            if (infoProductionIcon != null)
            {
                Sprite productionSprite = GetProductionIcon(type);
                infoProductionIcon.sprite = productionSprite;
                infoProductionIcon.gameObject.SetActive(productionSprite != null);
            }

            if (infoUpgradeCostIcon != null)
            {
                infoUpgradeCostIcon.sprite = starIconSprite;
                infoUpgradeCostIcon.gameObject.SetActive(starIconSprite != null);
            }
        }

        private void RefreshPopupText()
        {
            if (popupTitleText != null)
            {
                popupTitleText.text = popupDescriptionText == null ? "Build" : "Build " + GetBuildingName(selectedBuildingType);
            }

            if (popupDescriptionText != null)
            {
                popupDescriptionText.text = GetBuildingDescription(selectedBuildingType) + "\nCost: " + GetBuildCost(selectedBuildingType) + " Stars";
            }

            RefreshBuildCostTexts();
            RefreshConfirmPopupText();
        }

        private void RefreshConfirmPopupText()
        {
            if (buildConfirmTitleText != null)
            {
                buildConfirmTitleText.text = "Notice";
            }

            if (buildConfirmMessageText != null)
            {
                buildConfirmMessageText.text = "Build " + GetBuildingDisplayName(selectedBuildingType) + "?\nCost: " + GetBuildCost(selectedBuildingType) + " Stars";
            }
        }

        private void CacheBuildCostTexts()
        {
            if (bankCostText == null)
            {
                bankCostText = FindTextAny("BuildPopup/OptionList/BankRow/CostText", "BuildPopup/OptionList/BankRow/costtext");
            }

            if (factoryCostText == null)
            {
                factoryCostText = FindTextAny("BuildPopup/OptionList/FactoryRow/CostText", "BuildPopup/OptionList/FactoryRow/costtext");
            }

            if (schoolCostText == null)
            {
                schoolCostText = FindTextAny("BuildPopup/OptionList/SchoolRow/CostText", "BuildPopup/OptionList/SchoolRow/costtext");
            }

            if (towerCostText == null)
            {
                towerCostText = FindTextAny("BuildPopup/OptionList/TowerRow/CostText", "BuildPopup/OptionList/TowerRow/costtext");
            }
        }

        private TMP_Text FindTextAny(params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                Transform target = transform.Find(paths[i]);
                if (target != null && target.TryGetComponent(out TMP_Text text))
                {
                    return text;
                }
            }

            return null;
        }

        private void RefreshBuildCostTexts()
        {
            SetBuildCostText(bankCostText, BuildingType.Bank);
            SetBuildCostText(factoryCostText, BuildingType.Factory);
            SetBuildCostText(schoolCostText, BuildingType.School);
            SetBuildCostText(towerCostText, BuildingType.Tower);
        }

        private void SetBuildCostText(TMP_Text text, BuildingType type)
        {
            if (text != null)
            {
                text.text = GetBuildCost(type) + " Stars";
            }
        }

        private void SetPopupVisible(bool visible)
        {
            if (buildPopup != null)
            {
                buildPopup.SetActive(visible);
            }
        }

        private void CloseBuildPopup()
        {
            SetBuildConfirmVisible(false);
            SetPopupVisible(false);
            selectedTileIndex = -1;
            hoveredTileIndex = -1;
            ResetTileViews();
        }

        private void SetBuildConfirmVisible(bool visible)
        {
            if (buildConfirmPopup != null)
            {
                buildConfirmPopup.SetActive(visible);
            }
        }

        private void SetInfoPanelVisible(bool visible)
        {
            if (buildingInfoPanel != null)
            {
                buildingInfoPanel.SetActive(visible);
            }
        }

        private void SetFeedback(string message)
        {
            if (feedbackText != null)
            {
                feedbackText.text = message;
            }
        }

        private bool IsValidTile(int tileIndex)
        {
            return tileButtons != null && tileIndex >= 0 && tileIndex < tileButtons.Length;
        }

        private int GetBuildingLevel(int tileIndex)
        {
            if (tileLevels == null || tileIndex < 0 || tileIndex >= tileLevels.Length)
            {
                return 0;
            }

            return Mathf.Max(1, tileLevels[tileIndex]);
        }

        private long GetUpgradeCost(int tileIndex)
        {
            return baseUpgradeCostStars * GetBuildingLevel(tileIndex);
        }

        private long GetBuildCost(BuildingType type)
        {
            long configuredCost = GetConfiguredBuildCost(type);
            return configuredCost > 0 ? configuredCost : buildCostStars;
        }

        private long GetConfiguredBuildCost(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return bankBuildCostStars;
                case BuildingType.Factory:
                    return factoryBuildCostStars;
                case BuildingType.School:
                    return schoolBuildCostStars;
                case BuildingType.Tower:
                    return towerBuildCostStars;
                default:
                    return -1;
            }
        }

        private void ApplyProductionSinceLastTick()
        {
            if (tileOccupied == null || tileBuildings == null || tileLevels == null)
            {
                lastProductionTime = Time.realtimeSinceStartup;
                return;
            }

            float now = Time.realtimeSinceStartup;
            float elapsedSeconds = Mathf.Max(0f, now - lastProductionTime);
            lastProductionTime = now;

            if (elapsedSeconds <= 0f)
            {
                return;
            }

            ResourceWallet wallet = ResourceWallet.Instance;
            if (wallet == null)
            {
                wallet = Object.FindFirstObjectByType<ResourceWallet>();
            }

            if (wallet == null)
            {
                return;
            }

            for (int i = 0; i < tileOccupied.Length; i++)
            {
                if (!tileOccupied[i] || !TryGetProductionResource(tileBuildings[i], out ResourceType resourceType))
                {
                    continue;
                }

                double produced = GetProductionPerMinute(tileBuildings[i]) * GetBuildingLevel(i) * elapsedSeconds / 60d;
                int resourceIndex = (int)resourceType;
                resourceCarry[resourceIndex] += produced;

                long wholeAmount = (long)resourceCarry[resourceIndex];
                if (wholeAmount > 0)
                {
                    wallet.Add(resourceType, wholeAmount);
                    resourceCarry[resourceIndex] -= wholeAmount;
                }
            }
        }

        private string GetProductionText(BuildingType type, int level)
        {
            if (!TryGetProductionResource(type, out ResourceType resourceType))
            {
                return InfoProductionLabel + " " + InfoDecorativeLabel;
            }

            return InfoProductionLabel + " " + GetProductionValueText(type, level);
        }

        private string GetProductionValueText(BuildingType type, int level)
        {
            if (!TryGetProductionResource(type, out ResourceType resourceType))
            {
                return InfoDecorativeLabel;
            }

            float perMinute = GetProductionPerMinute(type) * level;
            return "+" + perMinute.ToString("0") + "/" + InfoMinuteLabel + " " + GetResourceName(resourceType);
        }

        private Sprite GetProductionIcon(BuildingType type)
        {
            if (!TryGetProductionResource(type, out ResourceType resourceType))
            {
                return null;
            }

            switch (resourceType)
            {
                case ResourceType.Coins:
                    return coinIconSprite;
                case ResourceType.IronOre:
                    return ironIconSprite;
                case ResourceType.Crystals:
                    return crystalIconSprite;
                case ResourceType.Stars:
                    return starIconSprite;
                default:
                    return null;
            }
        }

        private bool TryGetProductionResource(BuildingType type, out ResourceType resourceType)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    resourceType = ResourceType.Coins;
                    return true;
                case BuildingType.Factory:
                    resourceType = ResourceType.IronOre;
                    return true;
                case BuildingType.School:
                    resourceType = ResourceType.Crystals;
                    return true;
                default:
                    resourceType = ResourceType.Stars;
                    return false;
            }
        }

        private void RefreshHighestProducerLevel(BuildingType buildingType)
        {
            if (!TryGetProductionResource(buildingType, out ResourceType resourceType))
            {
                return;
            }

            int highestLevel = 0;
            for (int i = 0; i < tileOccupied.Length; i++)
            {
                if (tileOccupied[i] && tileBuildings[i] == buildingType)
                {
                    highestLevel = Mathf.Max(highestLevel, GetBuildingLevel(i));
                }
            }

            HighestProducerLevels[(int)resourceType] = highestLevel;
        }

        private float GetProductionPerMinute(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return bankCoinsPerMinute;
                case BuildingType.Factory:
                    return factoryIronOrePerMinute;
                case BuildingType.School:
                    return schoolCrystalsPerMinute;
                default:
                    return 0f;
            }
        }

        private static string GetResourceName(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Coins:
                    return InfoCoinsLabel;
                case ResourceType.IronOre:
                    return InfoIronLabel;
                case ResourceType.Crystals:
                    return InfoCrystalsLabel;
                case ResourceType.Stars:
                    return InfoStarsLabel;
                default:
                    return InfoResourceLabel;
            }
        }

        private static string GetBuildingName(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return "Bank";
                case BuildingType.Factory:
                    return "Factory";
                case BuildingType.School:
                    return "School";
                case BuildingType.Tower:
                    return "Tower";
                default:
                    return "Building";
            }
        }

        private static string GetBuildingDisplayName(BuildingType type)
        {
            string safeDisplayName = GetSafeBuildingDisplayName(type);
            if (!string.IsNullOrEmpty(safeDisplayName))
            {
                return safeDisplayName;
            }

            switch (type)
            {
                case BuildingType.Bank:
                    return "银行";
                case BuildingType.Factory:
                    return "工厂";
                case BuildingType.School:
                    return "学校";
                case BuildingType.Tower:
                    return "高楼";
                default:
                    return "建筑";
            }
        }

        private static string GetSafeBuildingDisplayName(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return InfoBankLabel;
                case BuildingType.Factory:
                    return InfoFactoryLabel;
                case BuildingType.School:
                    return InfoSchoolLabel;
                case BuildingType.Tower:
                    return InfoTowerLabel;
                default:
                    return InfoBuildingLabel;
            }
        }

        private static string GetBuildingDescription(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return "Produces Coins over time.";
                case BuildingType.Factory:
                    return "Produces Iron Ore over time.";
                case BuildingType.School:
                    return "Produces Crystals over time.";
                case BuildingType.Tower:
                    return "Decorates the Miami coastline.";
                default:
                    return "A city building.";
            }
        }

        private Sprite GetBuildingSprite(BuildingType type, int level)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return GetLevelSprite(level, bankBuildingSprite, bankBuildingSpriteLevel2, bankBuildingSpriteLevel3);
                case BuildingType.Factory:
                    return GetLevelSprite(level, factoryBuildingSprite, factoryBuildingSpriteLevel2, factoryBuildingSpriteLevel3);
                case BuildingType.School:
                    return GetLevelSprite(level, schoolBuildingSprite, schoolBuildingSpriteLevel2, schoolBuildingSpriteLevel3);
                case BuildingType.Tower:
                    return GetLevelSprite(level, towerBuildingSprite, towerBuildingSpriteLevel2, towerBuildingSpriteLevel3);
                default:
                    return null;
            }
        }

        private static Sprite GetLevelSprite(int level, Sprite level1, Sprite level2, Sprite level3)
        {
            if (level >= 3)
            {
                return level3 != null ? level3 : level2 != null ? level2 : level1;
            }

            if (level == 2)
            {
                return level2 != null ? level2 : level1;
            }

            return level1;
        }

        private static Color GetBuildingColor(BuildingType type)
        {
            switch (type)
            {
                case BuildingType.Bank:
                    return new Color(1f, 0.78f, 0.22f, 1f);
                case BuildingType.Factory:
                    return new Color(0.52f, 0.56f, 0.60f, 1f);
                case BuildingType.School:
                    return new Color(0.30f, 0.78f, 0.95f, 1f);
                case BuildingType.Tower:
                    return new Color(0.72f, 0.48f, 0.98f, 1f);
                default:
                    return Color.white;
            }
        }
    }
}

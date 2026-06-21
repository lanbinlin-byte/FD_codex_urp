using System.Collections.Generic;
using FlightDreamer.Core;
using FlightDreamer.ResourceSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [RequireComponent(typeof(FlightStageManager))]
    public class FlightPrototypeController : MonoBehaviour
    {
        private const int CenterLaneIndex = 0;
        private const int MinLaneIndex = -2;
        private const int MaxLaneIndex = 2;

        [Header("Flight Tuning")]
        [SerializeField] private float horizontalSpeed = 520f;
        [SerializeField] private float tapMoveSpeed = 1200f;
        [SerializeField] private float tapMoveReferenceWidth = 1302f;
        [SerializeField] private float tapMoveWidthFraction = 0.2f;
        [SerializeField] private float consecutiveTapAnimationWindow = 0.3f;
        [SerializeField] private float backgroundScrollSpeed = 180f;
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrainPerSecond = 12f;
        [SerializeField] private float altitudeKmPerSecond = 0.7f;
        [SerializeField] private float starSpawnInterval = 0.85f;
        [SerializeField] private float flightObjectFallSpeed = 235f;
        [SerializeField] private float flightObjectSpawnSpacing = 160f;
        [SerializeField] private float flightObjectSpawnRetrySeconds = 0.15f;
        [SerializeField] private float starCollectDistance = 92f;
        [SerializeField] private Vector2 playerCollisionPadding = new Vector2(12f, 12f);
        [SerializeField] private int maxActiveStars = 12;
        [SerializeField] private float entitySpawnInterval = 1.35f;
        [SerializeField] private float entityCollectDistance = 100f;
        [SerializeField] private int maxActiveEntities = 8;
        [SerializeField] private float sidePadding = 40f;

        [Header("Obstacle and Booster Tuning")]
        [SerializeField] private float eagleStaminaDamage = 28f;
        [SerializeField] private float eagleKnockback = 120f;
        [SerializeField] private float cloudDrainMultiplier = 2f;
        [SerializeField, Range(0.1f, 1f)] private float cloudSlowSpeedMultiplier = 0.55f;
        [SerializeField] private float cloudEffectSeconds = 3f;
        [SerializeField] private float rocketBoostSeconds = 2.5f;
        [SerializeField] private float rocketSpeedMultiplier = 1.8f;
        [SerializeField] private float rocketStaminaRestore = 18f;
        [SerializeField] private float balloonStaminaRestore = 35f;
        [SerializeField] private int staminaOnlyAfterConsecutiveBoosters = 2;
        [SerializeField] private float staminaOnlyBoosterRestore = 25f;
        [SerializeField] private int maxConsecutiveEagleHits = 3;
        [SerializeField] private float itemMagnetSeconds = 5f;
        [SerializeField] private float itemMagnetExtraDistance = 90f;

        [Header("Flight Stage System")]
        [SerializeField] private FlightStageManager stageManager;
        [SerializeField] private FlightBackgroundController backgroundController;
        [SerializeField] private FlightObjectSpawner objectSpawner;
        [SerializeField] private FlightLauncherSpineController launcherSpineController;
        [SerializeField] private bool useTimedStageAltitudeProgress = true;
        [SerializeField] private float stageObstacleOverlapSeconds = 8f;

        [Header("Player Layout")]
        [SerializeField] private bool capturePreLaunchLayoutFromScene = true;
        [SerializeField] private Vector2 preLaunchPosition = new Vector2(0f, 300f);
        [SerializeField] private Vector3 preLaunchScale = Vector3.one;
        [SerializeField] private Vector3 inFlightScale = Vector3.one;

        [Header("Feel Tuning")]
        [SerializeField] private float launchBurstSeconds = 4f;
        [SerializeField] private float launchBurstMaxSpeedMultiplier = 3.2f;
        [SerializeField] private float launchBurstBackgroundMaxSpeedMultiplier = 10f;
        [SerializeField] private float launchBurstBonusDistanceKm;
        [SerializeField] private AnimationCurve launchBurstEase = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, -0.25f),
            new Keyframe(0.45f, 0.82f, -0.55f, -0.55f),
            new Keyframe(1f, 0f, -1.2f, 0f));
        [SerializeField] private float launchRiseSeconds = 0.3f;
        [SerializeField] private float stableFlightY = 1000f;
        [SerializeField] private float rocketVisualLiftHeight = 180f;
        [SerializeField] private float rocketVisualLiftInSeconds = 0.25f;
        [SerializeField] private float rocketVisualReturnSeconds = 0.35f;
        [SerializeField] private float feedbackPulseSeconds = 0.18f;
        [SerializeField] private float pickupPulseScale = 1.16f;
        [SerializeField] private float hitPulseScale = 0.84f;
        [SerializeField] private float hitShakeSeconds = 0.16f;
        [SerializeField] private float hitShakeDistance = 10f;
        [SerializeField] private float messagePulseScale = 1.10f;
        [SerializeField] private float landingDriftSpeed = 180f;
        [SerializeField] private float landingExitPadding = 260f;

        [Header("UI References")]
        [SerializeField] private RectTransform playArea;
        [SerializeField] private RectTransform character;
        [SerializeField] private Image characterImage;
        [SerializeField] private FlightSpineCharacterAnimator characterSpineAnimator;
        [SerializeField] private FlightTapFeedbackButtons tapFeedbackButtons;
        [SerializeField] private RectTransform[] scrollingBackgrounds;
        [SerializeField] private RectTransform starContainer;
        [SerializeField] private RectTransform entityContainer;
        [SerializeField] private Image staminaFill;
        [SerializeField] private TMP_Text altitudeText;
        [SerializeField] private TMP_Text runStarsText;
        [SerializeField] private TMP_Text buffText;
        [SerializeField] private TMP_Text staminaDrainText;
        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private TMP_FontAsset flightHudFontAsset;
        [SerializeField] private Color staminaFullColor = new Color(0.18f, 1f, 0.28f, 1f);
        [SerializeField] private Color staminaEmptyColor = new Color(1f, 0.16f, 0.12f, 0.9f);
        [SerializeField] private GameObject preLaunchMask;
        [SerializeField] private GameObject flyingHudRoot;
        [SerializeField] private GameObject buffIconRoot;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text resultAltitudeText;
        [SerializeField] private TMP_Text resultStarsText;
        [SerializeField] private TMP_Text resultRecordText;
        [SerializeField] private Button launchButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Image pauseButtonImage;
        [SerializeField] private Sprite pauseSprite;
        [SerializeField] private Sprite resumeSprite;
        [SerializeField] private GameObject pausePopup;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settleButton;
        [SerializeField] private Button balloonItemButton;
        [SerializeField] private Button rocketItemButton;
        [SerializeField] private Button magnetItemButton;
        [SerializeField] private TMP_Text balloonItemText;
        [SerializeField] private TMP_Text rocketItemText;
        [SerializeField] private TMP_Text magnetItemText;

        [Header("Player Item Effects")]
        [SerializeField] private Image magnetEffectImage;
        [SerializeField] private Image shieldEffectImage;
        [SerializeField] private FlightAirflowEffect airflowEffect;
        [SerializeField, Range(0f, 1f)] private float itemEffectPulseMinAlpha = 0.2f;
        [SerializeField, Range(0f, 1f)] private float itemEffectPulseMaxAlpha = 0.75f;
        [SerializeField] private float itemEffectPulseSeconds = 1.8f;

        [Header("Speed Blur Effect")]
        [SerializeField] private CanvasGroup speedBlurCanvasGroup;
        [SerializeField] private Image speedBlurImage;
        [SerializeField] private float normalSpeedLineStrength = 0.018f;
        [SerializeField, Range(0f, 1f)] private float normalSpeedLineAlpha = 0.4f;
        [SerializeField] private float speedBlurStrength = 0.014f;
        [SerializeField, Range(1, 16)] private int speedBlurSampleCount = 8;
        [SerializeField] private float speedBlurMaxAlpha = 0.32f;
        [SerializeField] private float speedBlurAttackSpeed = 14f;
        [SerializeField] private float speedBlurReleaseSpeed = 1.8f;
        [SerializeField] private RectTransform cloudDistortionTarget;
        [SerializeField] private float cloudDistortionAttackSpeed = 10f;
        [SerializeField] private float cloudDistortionReleaseSpeed = 3f;
        [SerializeField] private float cloudBackgroundOverscan = 1.08f;
        [SerializeField] private Vector2 cloudBackgroundDistortion = new Vector2(0.018f, 0.012f);
        [SerializeField] private float cloudBackgroundRotation = 0.2f;
        [SerializeField] private float cloudBackgroundDrift = 4f;
        [SerializeField] private RectTransform[] cloudGameplayDistortionTargets;
        [SerializeField] private bool disableSpeedBlurOnMobile;
        [SerializeField] private int mobileTargetFrameRate = 60;

        [Header("Collision Effects")]
        [SerializeField] private RectTransform eagleHitEffectTemplate;
        [SerializeField] private FlightCollisionBurstEffect collisionBurstEffect;
        [SerializeField] private FlightCharacterContactEffect characterContactEffect;
        [SerializeField] private float eagleHitEffectSeconds = 0.35f;
        [SerializeField] private float eagleHitEffectStartScale = 0.65f;
        [SerializeField] private float eagleHitEffectEndScale = 1.45f;

        [Header("Magnet Attraction")]
        [SerializeField] private float activeMagnetAttractSpeed = 3000f;
        [SerializeField] private float activeMagnetAttractRadiusMultiplier = 4f;

        [Header("Settlement Star Reward Effects")]
        [SerializeField] private RectTransform starRewardEffectRoot;
        [SerializeField] private RectTransform starRewardTarget;
        [SerializeField] private Image starRewardTargetImage;
        [SerializeField] private Sprite starRewardSprite;
        [SerializeField] private int maxSettlementStarEffects = 24;
        [SerializeField] private Vector2 settlementStarSize = new Vector2(42f, 42f);
        [SerializeField] private float settlementStarSpawnInterval = 0.035f;
        [SerializeField] private float settlementStarFlySeconds = 0.75f;
        [SerializeField] private Vector2 settlementStarStartRadius = new Vector2(180f, 120f);
        [SerializeField] private Vector2 settlementStarArcHeightRange = new Vector2(180f, 360f);
        [SerializeField] private float settlementIconPunchScale = 1.22f;
        [SerializeField] private float settlementIconPunchSeconds = 0.18f;
        [SerializeField] private float settlementImpactSeconds = 0.34f;
        [SerializeField] private Vector2 settlementImpactStartSize = new Vector2(54f, 54f);
        [SerializeField] private Vector2 settlementImpactEndSize = new Vector2(150f, 150f);

        private FlightState state = FlightState.PreLaunch;
        private Vector2 startPosition;
        private Vector2[] backgroundStartPositions;
        private readonly List<RectTransform> activeStars = new List<RectTransform>();
        private readonly List<FlightEntity> activeEntities = new List<FlightEntity>();
        private readonly List<RaycastResult> pointerRaycastResults = new List<RaycastResult>();
        private readonly Queue<long> queuedSettlementStarRewards = new Queue<long>();
        private readonly List<SettlementStarFlyEffect> activeSettlementStarEffects = new List<SettlementStarFlyEffect>();
        private readonly List<SettlementStarImpactEffect> activeSettlementImpactEffects = new List<SettlementStarImpactEffect>();
        private readonly List<SimpleUiEffect> activeCollisionEffects = new List<SimpleUiEffect>();
        private bool hasStartPosition;
        private float currentStamina;
        private float currentAltitudeKm;
        private float targetHorizontalPosition;
        private int currentLaneIndex;
        private float characterPulseTimer;
        private float characterPulseScale = 1f;
        private float hitShakeTimer;
        private float messagePulseTimer;
        private float starSpawnTimer;
        private float entitySpawnTimer;
        private float cloudEffectTimer;
        private float rocketBoostTimer;
        private float magnetTimer;
        private float launchBurstTimer;
        private float launchRiseTimer;
        private float messageTimer;
        private float runStars;
        private string statusMessage = string.Empty;
        private float bestAltitudeKm;
        private int consecutiveAirBoosterPickups;
        private int consecutiveEagleHits;
        private int shieldBlocksRemaining;
        private bool shieldItemUsedThisRun;
        private bool rocketItemUsedThisRun;
        private bool magnetItemUsedThisRun;
        private bool resultApplied;
        private bool isPaused;
        private bool warnedMissingStarPrefab;
        private bool warnedMissingEntityPrefab;
        private bool landingDriftActive;
        private FlightStageData previousObstacleStage;
        private FlightStageData currentObstacleStage;
        private float obstacleStageOverlapTimer;
        private bool settlementStarRewardActive;
        private float settlementStarSpawnTimer;
        private float settlementIconPunchTimer;
        private Vector3 characterBaseScale = Vector3.one;
        private Vector3 starRewardTargetBaseScale = Vector3.one;
        private bool hasStarRewardTargetBaseScale;
        private float lastTapMoveTime;
        private bool tapMoveAnimationActive;
        private float tapMoveStartX;
        private float tapMoveTargetX;
        private float tapMoveElapsed;
        private float tapMoveDuration;
        private int tapComboDirection;
        private int tapComboCount;
        private bool tapComboHeavyAnimationPlayed;
        private float rocketVisualLiftOffset;
        private Image staminaBackground;
        private UnityAction returnHomeAction;
        private Material speedBlurRuntimeMaterial;
        private float currentSpeedBlurStrength;
        private float currentBoostVisualIntensity;
        private float currentCloudVisualIntensity;
        private Vector3 speedBlurBaseScale = Vector3.one;
        private Vector2 speedBlurBaseAnchoredPosition;
        private Quaternion speedBlurBaseRotation = Quaternion.identity;
        private bool hasSpeedBlurBaseScale;
        private Vector3 cloudBackgroundBaseScale = Vector3.one;
        private Vector2 cloudBackgroundBaseAnchoredPosition;
        private Quaternion cloudBackgroundBaseRotation = Quaternion.identity;
        private bool hasCloudBackgroundBaseTransform;
        private Vector3[] cloudGameplayBaseScales;
        private Quaternion[] cloudGameplayBaseRotations;
        private int previousTargetFrameRate;
        private bool mobileFrameRateApplied;

        private static readonly int BlurStrengthShaderId = Shader.PropertyToID("_BlurStrength");
        private static readonly int SampleCountShaderId = Shader.PropertyToID("_SampleCount");
        private static readonly int BoostAmountShaderId = Shader.PropertyToID("_BoostAmount");
        private static readonly int CloudAmountShaderId = Shader.PropertyToID("_CloudAmount");

        private struct FlightEntity
        {
            public RectTransform RectTransform;
            public FlightEntityType Type;
        }

        private sealed class SettlementStarFlyEffect
        {
            public RectTransform RectTransform;
            public Image Image;
            public Vector2 Start;
            public Vector2 Control;
            public Vector2 Target;
            public float Duration;
            public float Elapsed;
            public long RewardAmount;
        }

        private sealed class SettlementStarImpactEffect
        {
            public RectTransform RectTransform;
            public Image Image;
            public float Duration;
            public float Elapsed;
        }

        private sealed class SimpleUiEffect
        {
            public RectTransform RectTransform;
            public CanvasGroup CanvasGroup;
            public float Duration;
            public float Elapsed;
            public float StartScale;
            public float EndScale;
        }

        private void OnEnable()
        {
            CaptureSpeedBlurBaseScale();
            CaptureCloudBackgroundBaseTransform();
            CaptureCloudGameplayBaseTransforms();
            ApplyMobileFlightPerformanceSettings();
            EnsureStageManager();
            ResetFlight();
        }

        private void OnDisable()
        {
            ResetSpeedBlurVisuals();
            ResetContactEffects();
            RestoreMobileFlightPerformanceSettings();
        }

        private void Update()
        {
            UpdateSettlementStarRewardEffects();
            UpdateCollisionEffects();
            UpdateLandingDrift();
            UpdateSpeedBlurEffect();
            UpdatePlayerItemEffectPulse();
            UpdateAirflowEffect();
            UpdateCharacterContactEffect();

            if (!CanUpdateFlight())
            {
                return;
            }

            Vector2 position = character.anchoredPosition;
            UpdateTapMoveTarget();
            position.x = ReadHorizontalPosition(position.x);
            position.y = GetCurrentFlightY();
            character.anchoredPosition = ClampToAirWalls(position);

            float movementMultiplier = GetCurrentSpeedMultiplier() * GetCurrentDifficultyMultiplier();
            float backgroundMovementMultiplier = GetCurrentBackgroundSpeedMultiplier() * GetCurrentDifficultyMultiplier();
            if (!TryUpdateBackgroundController(backgroundMovementMultiplier))
            {
                ScrollBackground(backgroundMovementMultiplier);
            }

            UpdateLauncherSpineScroll(movementMultiplier);

            UpdateStars(movementMultiplier);
            UpdateFlightEntities(movementMultiplier);
            UpdateTimedEffects();
            UpdateFlightStats();
            UpdateFeedbackVisuals();

            if (currentStamina <= 0f)
            {
                SetState(FlightState.End);
            }
        }

        public void Configure(
            RectTransform newPlayArea,
            RectTransform newCharacter,
            Image newCharacterImage,
            RectTransform[] newScrollingBackgrounds,
            RectTransform newStarContainer,
            RectTransform newEntityContainer,
            Image newStaminaFill,
            TMP_Text newAltitudeText,
            TMP_Text newRunStarsText,
            TMP_Text newBuffText,
            TMP_Text newStaminaDrainText,
            TMP_Text newStateText,
            TMP_Text newHintText,
            GameObject newResultPanel,
            TMP_Text newResultAltitudeText,
            TMP_Text newResultStarsText,
            TMP_Text newResultRecordText,
            Button newLaunchButton,
            Button newRetryButton,
            Button newConfirmButton,
            Button newCloseButton,
            Button newPauseButton,
            GameObject newPausePopup,
            Button newResumeButton,
            Button newSettleButton,
            Button newBalloonItemButton,
            TMP_Text newBalloonItemText,
            Button newRocketItemButton,
            TMP_Text newRocketItemText,
            Button newMagnetItemButton,
            TMP_Text newMagnetItemText,
            UnityAction newReturnHomeAction)
        {
            if (playArea != newPlayArea && playArea != null && hasSpeedBlurBaseScale)
            {
                playArea.localScale = speedBlurBaseScale;
                playArea.anchoredPosition = speedBlurBaseAnchoredPosition;
                playArea.localRotation = speedBlurBaseRotation;
                hasSpeedBlurBaseScale = false;
            }

            playArea = newPlayArea;
            CaptureSpeedBlurBaseScale();
            character = newCharacter;
            characterImage = newCharacterImage;
            characterSpineAnimator = character == null ? null : character.GetComponent<FlightSpineCharacterAnimator>();
            tapFeedbackButtons = GetComponentInChildren<FlightTapFeedbackButtons>(true);
            EnsurePreLaunchMaskReference();
            scrollingBackgrounds = newScrollingBackgrounds;
            starContainer = newStarContainer;
            entityContainer = newEntityContainer;
            staminaFill = newStaminaFill;
            staminaBackground = null;
            altitudeText = newAltitudeText;
            runStarsText = newRunStarsText;
            buffText = newBuffText;
            staminaDrainText = newStaminaDrainText;
            stateText = newStateText;
            hintText = newHintText;
            flyingHudRoot = FindAncestorGameObject(staminaFill != null ? staminaFill.transform : altitudeText != null ? altitudeText.transform : runStarsText != null ? runStarsText.transform : null, "FlyingHUD");
            resultPanel = newResultPanel;
            resultAltitudeText = newResultAltitudeText;
            resultStarsText = newResultStarsText;
            resultRecordText = newResultRecordText;
            launchButton = newLaunchButton;
            retryButton = newRetryButton;
            confirmButton = newConfirmButton;
            closeButton = newCloseButton;
            pauseButton = newPauseButton;
            pauseButtonImage = pauseButton != null ? pauseButton.GetComponent<Image>() : pauseButtonImage;
            pausePopup = newPausePopup;
            resumeButton = newResumeButton;
            settleButton = newSettleButton;
            balloonItemButton = newBalloonItemButton;
            balloonItemText = newBalloonItemText;
            rocketItemButton = newRocketItemButton;
            rocketItemText = newRocketItemText;
            magnetItemButton = newMagnetItemButton;
            magnetItemText = newMagnetItemText;
            ResolvePlayerItemEffects();
            buffIconRoot = FindAncestorGameObject(
                balloonItemButton != null ? balloonItemButton.transform : rocketItemButton != null ? rocketItemButton.transform : magnetItemButton != null ? magnetItemButton.transform : null,
                "BuffIconRoot");
            returnHomeAction = newReturnHomeAction;
            EnsureStageManager();
            EnsureBackgroundController();
            EnsureObjectSpawner();
            EnsureLauncherSpineController();

            if (launchButton != null)
            {
                launchButton.onClick.AddListener(Launch);
            }

            if (retryButton != null)
            {
                retryButton.onClick.AddListener(ResetFlight);
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(ReturnHome);
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseFlightScreen);
                closeButton.onClick.AddListener(CloseFlightScreen);
            }

            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(PauseFlight);
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(ResumeFlight);
            }

            if (settleButton != null)
            {
                settleButton.onClick.AddListener(SettleFlight);
            }

            SetButtonLabel(resumeButton, "\u7ee7\u7eed\u6e38\u620f");
            SetButtonLabel(settleButton, "\u7ed3\u7b97\u6e38\u620f");
            SetButtonLabel(retryButton, "\u91cd\u65b0\u5f00\u59cb");
            SetButtonLabel(confirmButton, "\u786e\u8ba4");

            if (balloonItemButton != null)
            {
                balloonItemButton.onClick.AddListener(UseShieldItem);
            }

            if (rocketItemButton != null)
            {
                rocketItemButton.onClick.AddListener(UseRocketBoosterItem);
            }

            if (magnetItemButton != null)
            {
                magnetItemButton.onClick.AddListener(UseMagnetItem);
            }

            CaptureStartPosition();
            CaptureBackgroundStartPositions();
            ResetFlight();
        }

        public void Launch()
        {
            if (state != FlightState.PreLaunch)
            {
                return;
            }

            StartLaunchBurst();
            StartLaunchRise();
            StartLauncherScroll();
            PlayFlightBackgroundLaunchIntro();
            shieldBlocksRemaining = 0;
            ApplyInFlightCharacterScale();
            SetState(FlightState.InFlight);
        }

        public void PauseFlight()
        {
            if (state != FlightState.InFlight)
            {
                return;
            }

            if (isPaused)
            {
                ResumeFlight();
                return;
            }

            isPaused = true;
            SetPausePopupVisible(true);
            RefreshPauseStateVisuals();
            RefreshBackgroundControllerState();
            RefreshItemButtons();

            if (hintText != null)
            {
                hintText.text = "\u98de\u884c\u5df2\u6682\u505c\u3002";
                ApplyFlightHudFont(hintText);
            }
        }

        public void ResumeFlight()
        {
            if (!isPaused)
            {
                return;
            }

            isPaused = false;
            SetPausePopupVisible(false);
            RefreshPauseStateVisuals();
            RefreshBackgroundControllerState();
            RefreshItemButtons();

            if (hintText != null)
            {
                hintText.text = GetHintText();
                ApplyFlightHudFont(hintText);
            }
        }

        public void SettleFlight()
        {
            if (state != FlightState.InFlight)
            {
                return;
            }

            isPaused = false;
            SetPausePopupVisible(false);
            RefreshPauseStateVisuals();
            RefreshBackgroundControllerState();
            SetState(FlightState.End);
        }

        public void ResetFlight()
        {
            ResetSpeedBlurVisuals();
            ResetContactEffects();
            FlushPendingSettlementStarRewards();
            CaptureStartPosition();

            if (character != null)
            {
                ApplyPreLaunchCharacterLayout();
            }

            currentLaneIndex = CenterLaneIndex;
            targetHorizontalPosition = GetLaneX(currentLaneIndex);
            lastTapMoveTime = 0f;
            tapMoveAnimationActive = false;
            tapMoveStartX = targetHorizontalPosition;
            tapMoveTargetX = targetHorizontalPosition;
            tapMoveElapsed = 0f;
            tapMoveDuration = 0f;
            tapComboDirection = 0;
            tapComboCount = 0;
            tapComboHeavyAnimationPlayed = false;
            ResetBackgroundPositions();
            ClearStars();
            ClearFlightEntities();
            ApplyProgressVisuals();
            currentStamina = GetMaxStamina();
            currentAltitudeKm = 0f;
            runStars = 0;
            consecutiveAirBoosterPickups = 0;
            consecutiveEagleHits = 0;
            shieldBlocksRemaining = 0;
            shieldItemUsedThisRun = false;
            rocketItemUsedThisRun = false;
            magnetItemUsedThisRun = false;
            starSpawnTimer = 0f;
            entitySpawnTimer = GetCurrentEntitySpawnInterval();
            cloudEffectTimer = 0f;
            rocketBoostTimer = 0f;
            rocketVisualLiftOffset = 0f;
            magnetTimer = 0f;
            launchBurstTimer = 0f;
            launchRiseTimer = 0f;
            characterPulseTimer = 0f;
            hitShakeTimer = 0f;
            messagePulseTimer = 0f;
            messageTimer = 0f;
            statusMessage = string.Empty;
            resultApplied = false;
            isPaused = false;
            warnedMissingStarPrefab = false;
            warnedMissingEntityPrefab = false;
            landingDriftActive = false;
            previousObstacleStage = null;
            currentObstacleStage = null;
            obstacleStageOverlapTimer = 0f;
            RefreshBackgroundControllerState();
            RefreshTapFeedbackButtonsVisibility();
            SetResultPanelVisible(false);
            SetPausePopupVisible(false);
            ClearSettlementStarRewardEffects();
            ClearCollisionEffects();
            ResetFeedbackVisuals();
            RefreshPlayerItemEffects();
            PlayCharacterIdleAnimation();
            ResetLauncherSpine();
            UpdateFlightStage();
            currentObstacleStage = GetCurrentStageData();
            previousObstacleStage = null;
            obstacleStageOverlapTimer = 0f;
            ResetFlightBackgroundToPreLaunch();
            RefreshFlightHud();
            SetState(FlightState.PreLaunch);
        }

        private void SetState(FlightState nextState)
        {
            FlightState previousState = state;
            state = nextState;

            if (launchButton != null)
            {
                launchButton.gameObject.SetActive(state == FlightState.PreLaunch);
            }

            if (retryButton != null)
            {
                retryButton.gameObject.SetActive(state == FlightState.End);
            }

            if (pauseButton != null)
            {
                pauseButton.gameObject.SetActive(state == FlightState.InFlight);
            }

            if (closeButton != null)
            {
                closeButton.gameObject.SetActive(state != FlightState.InFlight);
            }

            if (state == FlightState.End && previousState != FlightState.End)
            {
                PlayCharacterLandingAnimation();
                StartLandingDrift();
                CompleteRun();
            }

            if (state != FlightState.InFlight)
            {
                isPaused = false;
                SetPausePopupVisible(false);
                ResetFeedbackVisuals();
            }

            RefreshPauseStateVisuals();
            RefreshBackgroundControllerState();
            RefreshTapFeedbackButtonsVisibility();
            RefreshFlightHudVisibility();
            RefreshPreLaunchMaskVisibility();
            RefreshItemButtons();
            RefreshPlayerItemEffects();

            if (stateText != null)
            {
                stateText.text = GetStateHudText();
                ApplyFlightHudFont(stateText);
            }

            if (hintText != null)
            {
                hintText.text = GetHintText();
                ApplyFlightHudFont(hintText);
            }
        }

        private string GetHintText()
        {
            switch (state)
            {
                case FlightState.PreLaunch:
                    return "\u70b9\u51fb\u5f00\u59cb\u53d1\u5c04\u3002";
                case FlightState.InFlight:
                    return "\u6536\u96c6\u661f\u661f\u548c\u9053\u5177\uff0c\u907f\u5f00\u8001\u9e70\u548c\u4e91\u6735\u3002";
                case FlightState.End:
                    return "\u98de\u884c\u7ed3\u675f\uff0c\u786e\u8ba4\u7ed3\u7b97\u661f\u661f\u6216\u91cd\u8bd5\u3002";
                default:
                    return string.Empty;
            }
        }

        private bool CanUpdateFlight()
        {
            return state == FlightState.InFlight && !isPaused && character != null && playArea != null;
        }

        private void RefreshPauseStateVisuals()
        {
            if (pauseButton != null)
            {
                pauseButton.interactable = state == FlightState.InFlight;
            }

            RefreshPauseButtonImage();

            RefreshTapFeedbackButtonsVisibility();

            if (stateText != null)
            {
                stateText.text = GetStateHudText();
                ApplyFlightHudFont(stateText);
            }
        }

        private string GetStateHudText()
        {
            if (isPaused)
            {
                return "\u72b6\u6001\uff1a\u6682\u505c";
            }

            switch (state)
            {
                case FlightState.PreLaunch:
                    return "\u72b6\u6001\uff1a\u5f85\u53d1\u5c04";
                case FlightState.InFlight:
                    return "\u72b6\u6001\uff1a\u98de\u884c\u4e2d";
                case FlightState.End:
                    return "\u72b6\u6001\uff1a\u7ed3\u675f";
                default:
                    return string.Empty;
            }
        }

        private void RefreshFlightHudVisibility()
        {
            bool showFlyingHud = state == FlightState.InFlight
                || state == FlightState.End
                || IsSettlementStarRewardVisible();
            SetObjectVisible(flyingHudRoot, showFlyingHud);
            SetObjectVisible(buffIconRoot, state == FlightState.InFlight);
        }

        private void RefreshPreLaunchMaskVisibility()
        {
            EnsurePreLaunchMaskReference();
            SetObjectVisible(preLaunchMask, state == FlightState.PreLaunch);
        }

        private bool IsSettlementStarRewardVisible()
        {
            return settlementStarRewardActive
                || queuedSettlementStarRewards.Count > 0
                || activeSettlementStarEffects.Count > 0
                || activeSettlementImpactEffects.Count > 0;
        }

        private static void SetObjectVisible(GameObject target, bool visible)
        {
            if (target != null && target.activeSelf != visible)
            {
                target.SetActive(visible);
            }
        }

        private void RefreshPauseButtonImage()
        {
            if (pauseButtonImage == null && pauseButton != null)
            {
                pauseButtonImage = pauseButton.GetComponent<Image>();
            }

            if (pauseButtonImage == null)
            {
                return;
            }

            Sprite targetSprite = isPaused ? resumeSprite : pauseSprite;
            if (targetSprite != null)
            {
                pauseButtonImage.sprite = targetSprite;
                pauseButtonImage.preserveAspect = true;
            }
        }

        private float ReadHorizontalPosition(float currentX)
        {
            if (!tapMoveAnimationActive)
            {
                targetHorizontalPosition = ClampHorizontalPosition(targetHorizontalPosition);
                return Mathf.MoveTowards(currentX, targetHorizontalPosition, GetCurrentHorizontalMoveSpeed() * Time.deltaTime);
            }

            tapMoveElapsed = Mathf.Min(tapMoveDuration, tapMoveElapsed + Time.deltaTime);
            float progress = tapMoveDuration <= 0f ? 1f : Mathf.Clamp01(tapMoveElapsed / tapMoveDuration);
            float nextX = Mathf.Lerp(tapMoveStartX, tapMoveTargetX, Mathf.SmoothStep(0f, 1f, progress));
            if (progress >= 1f)
            {
                tapMoveAnimationActive = false;
                nextX = tapMoveTargetX;
            }

            return ClampHorizontalPosition(nextX);
        }

        private void UpdateTapMoveTarget()
        {
            int keyboardDirection = 0;
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                keyboardDirection = -1;
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                keyboardDirection = 1;
            }

            if (keyboardDirection != 0)
            {
                MoveLaneByDirection(keyboardDirection);
                return;
            }

            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }

            if (IsPointerOverInteractiveUi())
            {
                return;
            }

            int direction = Input.mousePosition.x < Screen.width * 0.5f ? -1 : 1;
            MoveLaneByDirection(direction);
        }

        private void MoveLaneByDirection(int direction)
        {
            direction = direction < 0 ? -1 : 1;
            bool isComboTap = IsContinuousTapMove(direction);
            RegisterTapCombo(direction, isComboTap);
            ApplyTapComboMove(direction);
            PlayTapButtonFeedback(direction);
            lastTapMoveTime = Time.unscaledTime;
        }

        private bool IsContinuousTapMove(int direction)
        {
            float now = Time.unscaledTime;
            return lastTapMoveTime > 0f
                && tapComboDirection == direction
                && now - lastTapMoveTime <= Mathf.Max(0.05f, consecutiveTapAnimationWindow);
        }

        private void RegisterTapCombo(int direction, bool isComboTap)
        {
            if (!isComboTap || tapComboCount >= 2)
            {
                tapComboDirection = direction;
                tapComboCount = 1;
                tapComboHeavyAnimationPlayed = false;
                return;
            }

            tapComboCount++;
        }

        private void ApplyTapComboMove(int direction)
        {
            int nextLaneIndex = Mathf.Clamp(currentLaneIndex + direction, MinLaneIndex, MaxLaneIndex);
            if (nextLaneIndex == currentLaneIndex)
            {
                PlayTapComboAnimation(direction);
                return;
            }

            currentLaneIndex = nextLaneIndex;
            targetHorizontalPosition = GetLaneX(currentLaneIndex);
            float currentX = character != null ? character.anchoredPosition.x : tapMoveTargetX;
            float duration = GetTapMoveDurationForCombo();
            StartTapMoveAnimation(currentX, targetHorizontalPosition, duration);
            PlayTapComboAnimation(direction);
        }

        private void PlayTapComboAnimation(int direction)
        {
            if (tapComboCount <= 1)
            {
                PlayCharacterMoveAnimation(direction, false);
                return;
            }

            if (tapComboHeavyAnimationPlayed)
            {
                return;
            }

            tapComboHeavyAnimationPlayed = true;
            PlayCharacterMoveAnimation(direction, true);
        }

        private float GetTapMoveDurationForCombo()
        {
            float laneSeconds = GetSingleLaneMoveSeconds();
            if (tapComboCount <= 1 || !tapMoveAnimationActive)
            {
                return Mathf.Max(0.01f, laneSeconds);
            }

            float remainingSeconds = Mathf.Max(0f, tapMoveDuration - tapMoveElapsed);
            return Mathf.Max(0.01f, remainingSeconds + laneSeconds);
        }

        private float GetSingleLaneMoveSeconds()
        {
            return GetTapMoveStepWidth() / GetCurrentHorizontalMoveSpeed();
        }

        private void StartTapMoveAnimation(float startX, float targetX, float duration)
        {
            tapMoveStartX = ClampHorizontalPosition(startX);
            tapMoveTargetX = ClampHorizontalPosition(targetX);
            tapMoveDuration = Mathf.Max(0.01f, duration);
            tapMoveElapsed = 0f;
            tapMoveAnimationActive = true;
        }

        private float GetTapMoveStepWidth()
        {
            return Mathf.Max(0f, tapMoveReferenceWidth) * Mathf.Max(0f, tapMoveWidthFraction);
        }

        private float GetRandomLaneX()
        {
            int laneIndex = Random.Range(MinLaneIndex, MaxLaneIndex + 1);
            return GetLaneX(laneIndex);
        }

        private float GetLaneX(int laneIndex)
        {
            int clampedLaneIndex = Mathf.Clamp(laneIndex, MinLaneIndex, MaxLaneIndex);
            float x = startPosition.x + clampedLaneIndex * GetTapMoveStepWidth();
            return ClampHorizontalPosition(x);
        }

        private float GetCurrentHorizontalMoveSpeed()
        {
            return Mathf.Max(1f, tapMoveSpeed);
        }

        private void PlayCharacterMoveAnimation(float direction, bool useContinuousMoveAnimation)
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayMoveDirection(direction, useContinuousMoveAnimation);
            }
        }

        private void PlayCharacterIdleAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayIdle();
            }
        }

        private void PlayCharacterLaunchFireAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayLaunchFireLoop();
            }
        }

        private void PlayCharacterRocketStartAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayRocketStartThenFireLoop();
            }
        }

        private void PlayCharacterFireEndAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayFireEndThenIdle();
            }
        }

        private void PlayCharacterHitAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayHitThenIdle();
            }
        }

        private void PlayCharacterLandingAnimation()
        {
            FlightSpineCharacterAnimator animator = GetCharacterSpineAnimator();
            if (animator != null)
            {
                animator.PlayLanding();
            }
        }

        private FlightSpineCharacterAnimator GetCharacterSpineAnimator()
        {
            if (characterSpineAnimator == null && character != null)
            {
                characterSpineAnimator = character.GetComponent<FlightSpineCharacterAnimator>();
            }

            return characterSpineAnimator;
        }

        private void PlayTapButtonFeedback(float direction)
        {
            if (tapFeedbackButtons == null)
            {
                tapFeedbackButtons = GetComponentInChildren<FlightTapFeedbackButtons>(true);
            }

            if (tapFeedbackButtons != null)
            {
                tapFeedbackButtons.PlayDirection(direction);
            }
        }

        private void RefreshTapFeedbackButtonsVisibility()
        {
            if (tapFeedbackButtons == null)
            {
                tapFeedbackButtons = GetComponentInChildren<FlightTapFeedbackButtons>(true);
            }

            if (tapFeedbackButtons != null)
            {
                tapFeedbackButtons.SetVisible(state == FlightState.InFlight && !isPaused);
            }
        }

        private bool IsPointerOverInteractiveUi()
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            PointerEventData eventData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };

            pointerRaycastResults.Clear();
            EventSystem.current.RaycastAll(eventData, pointerRaycastResults);

            for (int i = 0; i < pointerRaycastResults.Count; i++)
            {
                GameObject hitObject = pointerRaycastResults[i].gameObject;
                if (hitObject == null)
                {
                    continue;
                }

                if (hitObject.GetComponentInParent<Button>() != null
                    || hitObject.GetComponentInParent<Toggle>() != null
                    || hitObject.GetComponentInParent<Slider>() != null
                    || hitObject.GetComponentInParent<TMP_InputField>() != null)
                {
                    return true;
                }
            }

            return false;
        }

        private float ClampHorizontalPosition(float x)
        {
            if (playArea == null || character == null)
            {
                return x;
            }

            return Mathf.Clamp(x, GetLeftAirWallLimit(), GetRightAirWallLimit());
        }

        private float GetLeftAirWallLimit()
        {
            float halfWidth = playArea.rect.width * 0.5f;
            float characterHalfWidth = character.rect.width * 0.5f;
            return -halfWidth + characterHalfWidth + sidePadding;
        }

        private float GetRightAirWallLimit()
        {
            float halfWidth = playArea.rect.width * 0.5f;
            float characterHalfWidth = character.rect.width * 0.5f;
            return halfWidth - characterHalfWidth - sidePadding;
        }

        private Vector2 ClampToAirWalls(Vector2 position)
        {
            position.x = ClampHorizontalPosition(position.x);
            return position;
        }

        private void ScrollBackground(float speedMultiplier)
        {
            if (scrollingBackgrounds == null || scrollingBackgrounds.Length == 0 || playArea == null)
            {
                return;
            }

            float bottomLimit = -playArea.rect.height * 0.5f - 80f;
            float topReset = playArea.rect.height * 0.5f + 80f;

            for (int i = 0; i < scrollingBackgrounds.Length; i++)
            {
                RectTransform background = scrollingBackgrounds[i];
                if (background == null)
                {
                    continue;
                }

                Vector2 position = background.anchoredPosition;
                position.y -= backgroundScrollSpeed * speedMultiplier * Time.deltaTime;

                if (position.y < bottomLimit)
                {
                    position.y = topReset;
                }

                background.anchoredPosition = position;
            }
        }

        private void UpdateFlightStats()
        {
            float drainMultiplier = cloudEffectTimer > 0f ? GetCurrentCloudDrainMultiplier() : 1f;
            float speedMultiplier = GetCurrentSpeedMultiplier();
            currentStamina = Mathf.Max(0f, currentStamina - GetCurrentStaminaDrainPerSecond() * drainMultiplier * Time.deltaTime);
            currentAltitudeKm += GetAltitudeGainThisFrame(speedMultiplier);
            UpdateFlightStage();
            RefreshFlightHud();
        }

        private void EnsureStageManager()
        {
            if (stageManager != null)
            {
                return;
            }

            stageManager = GetComponent<FlightStageManager>();
            if (stageManager == null)
            {
                stageManager = GetComponentInChildren<FlightStageManager>(true);
            }

            if (stageManager == null)
            {
                stageManager = gameObject.AddComponent<FlightStageManager>();
            }
        }

        private void EnsureBackgroundController()
        {
            if (backgroundController == null)
            {
                backgroundController = GetComponentInChildren<FlightBackgroundController>(true);
            }

            if (backgroundController == null && playArea != null)
            {
                backgroundController = playArea.GetComponentInChildren<FlightBackgroundController>(true);
            }

            if (backgroundController != null)
            {
                EnsureStageManager();
                backgroundController.SetStageManager(stageManager);
            }
        }

        private void EnsurePreLaunchMaskReference()
        {
            if (preLaunchMask != null)
            {
                return;
            }

            Transform child = transform.Find("PreLaunchMask");
            if (child != null)
            {
                preLaunchMask = child.gameObject;
            }
        }

        private void EnsureObjectSpawner()
        {
            if (objectSpawner == null)
            {
                objectSpawner = GetComponentInChildren<FlightObjectSpawner>(true);
            }

            if (objectSpawner == null && playArea != null)
            {
                objectSpawner = playArea.GetComponentInChildren<FlightObjectSpawner>(true);
            }
        }

        private bool TryUpdateBackgroundController(float movementMultiplier)
        {
            EnsureBackgroundController();
            if (backgroundController == null)
            {
                return false;
            }

            bool landingScroll = state == FlightState.End && landingDriftActive;
            backgroundController.SetReverseScrollEnabled(landingScroll);
            backgroundController.SetScrollingEnabled((state == FlightState.InFlight && !isPaused) || landingScroll);
            backgroundController.SetFlightSpeedMultiplier(movementMultiplier);
            return true;
        }

        private void RefreshBackgroundControllerState()
        {
            EnsureBackgroundController();
            if (backgroundController != null)
            {
                bool landingScroll = state == FlightState.End && landingDriftActive;
                backgroundController.SetReverseScrollEnabled(landingScroll);
                backgroundController.SetScrollingEnabled((state == FlightState.InFlight && !isPaused) || landingScroll);
            }

            RefreshLauncherSpineState();
        }

        private void ResetFlightBackgroundToPreLaunch()
        {
            EnsureBackgroundController();
            if (backgroundController != null)
            {
                backgroundController.ResetToPreLaunchBackground();
            }
        }

        private void PlayFlightBackgroundLaunchIntro()
        {
            EnsureBackgroundController();
            if (backgroundController != null)
            {
                backgroundController.StartLaunchBurstScroll(GetEffectiveLaunchBurstSeconds(), launchBurstBackgroundMaxSpeedMultiplier, launchBurstEase);
                backgroundController.PlayLaunchIntro();
            }
        }

        private bool IsFlightBackgroundLaunchIntroActive()
        {
            return backgroundController != null && backgroundController.IsLaunchIntroActive;
        }

        private void EnsureLauncherSpineController()
        {
            if (launcherSpineController == null)
            {
                launcherSpineController = GetComponentInChildren<FlightLauncherSpineController>(true);
            }

            if (launcherSpineController == null && playArea != null)
            {
                launcherSpineController = playArea.GetComponentInChildren<FlightLauncherSpineController>(true);
            }
        }

        private void ResetLauncherSpine()
        {
            EnsureLauncherSpineController();
            if (launcherSpineController != null)
            {
                launcherSpineController.ResetLauncher();
            }
        }

        private void StartLauncherScroll()
        {
            EnsureLauncherSpineController();
            if (launcherSpineController != null)
            {
                launcherSpineController.Launch();
            }
        }

        private void UpdateLauncherSpineScroll(float movementMultiplier)
        {
            EnsureLauncherSpineController();
            if (launcherSpineController == null)
            {
                return;
            }

            launcherSpineController.SetFlightSpeedMultiplier(movementMultiplier);
            launcherSpineController.SetScrollingEnabled(state == FlightState.InFlight && !isPaused);
        }

        private void RefreshLauncherSpineState()
        {
            EnsureLauncherSpineController();
            if (launcherSpineController != null)
            {
                launcherSpineController.SetScrollingEnabled(state == FlightState.InFlight && !isPaused);
            }
        }

        private void UpdateFlightStage()
        {
            EnsureStageManager();
            if (stageManager != null)
            {
                FlightStageData previousStage = stageManager.CurrentStage;
                stageManager.SetAltitude(currentAltitudeKm);
                FlightStageData nextStage = stageManager.CurrentStage;
                if (!ReferenceEquals(previousStage, nextStage))
                {
                    previousObstacleStage = previousStage;
                    currentObstacleStage = nextStage;
                    obstacleStageOverlapTimer = previousStage != null && nextStage != null
                        ? Mathf.Max(0f, stageObstacleOverlapSeconds)
                        : 0f;
                }
            }
        }

        private float GetAltitudeGainThisFrame(float speedMultiplier)
        {
            if (!useTimedStageAltitudeProgress)
            {
                return altitudeKmPerSecond * speedMultiplier * Time.deltaTime + GetLaunchBurstBonusAltitudeThisFrame();
            }

            FlightStageData stage = GetCurrentStageData();
            if (stage == null || stage.Endless)
            {
                return altitudeKmPerSecond * Time.deltaTime;
            }

            float targetSeconds = GetStageTargetFlightSeconds(stage);
            float altitudeRange = stage.EndAltitudeKm - stage.StartAltitudeKm;
            if (targetSeconds <= 0f || altitudeRange <= 0f)
            {
                return altitudeKmPerSecond * Time.deltaTime;
            }

            return altitudeRange * Time.deltaTime / targetSeconds;
        }

        private float GetStageTargetFlightSeconds(FlightStageData stage)
        {
            if (stage == null)
            {
                return 0f;
            }

            if (stage.TargetFlightSeconds > 0f)
            {
                return stage.TargetFlightSeconds;
            }

            switch (GetAtmosphereLayerIndex(stage))
            {
                case 1:
                    return 60f;
                case 2:
                    return 120f;
                case 3:
                    return 180f;
                case 4:
                    return 240f;
                default:
                    return 0f;
            }
        }

        private FlightStageData GetCurrentStageData()
        {
            EnsureStageManager();
            return stageManager != null ? stageManager.CurrentStage : null;
        }

        private int GetRunStarsForDisplay()
        {
            return Mathf.FloorToInt(runStars);
        }

        private float GetCurrentStaminaDrainPerSecond()
        {
            FlightStageData stage = GetCurrentStageData();
            return stage != null ? stage.BaseStaminaDrainPerSecond : staminaDrainPerSecond;
        }

        private float GetCurrentCloudDrainMultiplier()
        {
            FlightStageData stage = GetCurrentStageData();
            if (stage == null)
            {
                return cloudDrainMultiplier;
            }

            return 1f + stage.CloudDrainIncreasePercent * 0.01f;
        }

        private float GetCurrentCloudEffectSeconds()
        {
            FlightStageData stage = GetCurrentStageData();
            return stage != null ? stage.CloudEffectSeconds : cloudEffectSeconds;
        }

        private float GetCurrentStarReward()
        {
            FlightStageData stage = GetCurrentStageData();
            return stage != null ? Mathf.Max(1f, stage.StarRewardMultiplier) : 1f;
        }

        private float GetCurrentDifficultyMultiplier()
        {
            FlightStageData stage = GetCurrentStageData();
            return stage != null ? Mathf.Max(0.1f, stage.DifficultyMultiplier) : 1f;
        }

        private float GetCurrentStarSpawnInterval()
        {
            FlightStageData stage = GetCurrentStageData();
            if (stage == null || stage.StarSpawnWeight <= 0f)
            {
                return starSpawnInterval;
            }

            return Mathf.Max(0.12f, starSpawnInterval * 70f / stage.StarSpawnWeight);
        }

        private float GetCurrentEntitySpawnInterval()
        {
            FlightStageData stage = GetCurrentStageData();
            if (stage == null)
            {
                return entitySpawnInterval;
            }

            float entityWeight = stage.RocketSpawnWeight + stage.BalloonSpawnWeight + stage.EagleSpawnWeight + stage.CloudSpawnWeight;
            if (entityWeight <= 0f)
            {
                return entitySpawnInterval;
            }

            return Mathf.Max(0.12f, entitySpawnInterval * 30f / entityWeight);
        }

        private void RefreshFlightHud()
        {
            if (staminaFill != null)
            {
                float effectiveMaxStamina = GetMaxStamina();
                float staminaPercent = effectiveMaxStamina <= 0f
                    ? 0f
                    : Mathf.Clamp01(currentStamina / effectiveMaxStamina);
                ApplyStaminaBarPercentage(staminaPercent);

                if (staminaBackground == null && staminaFill.transform.parent != null)
                {
                    staminaBackground = staminaFill.transform.parent.GetComponent<Image>();
                }

                if (staminaBackground != null)
                {
                    staminaBackground.color = staminaEmptyColor;
                }
            }

            if (altitudeText != null)
            {
                altitudeText.text = staminaDrainText == null
                    ? "\u9ad8\u5ea6: " + currentAltitudeKm.ToString("0.0") + " km\n" + GetStaminaDrainHudText()
                    : "\u9ad8\u5ea6: " + currentAltitudeKm.ToString("0.0") + " km";
                ApplyFlightHudFont(altitudeText);
            }

            if (runStarsText != null)
            {
                runStarsText.text = GetStarsHudText();
                ApplyFlightHudFont(runStarsText);
            }

            if (staminaDrainText != null)
            {
                staminaDrainText.text = GetStaminaDrainHudText();
                ApplyFlightHudFont(staminaDrainText);
            }

            if (buffText != null)
            {
                buffText.text = GetBuffText();
                ApplyFlightHudFont(buffText);
            }
            else if (stateText != null)
            {
                string currentBuffText = GetBuffText();
                stateText.text = string.IsNullOrEmpty(currentBuffText) ? GetItemCountsText() : currentBuffText;
                ApplyFlightHudFont(stateText);
            }

            RefreshItemButtons();
        }

        private void ApplyStaminaBarPercentage(float staminaPercent)
        {
            RectTransform fillRect = staminaFill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(Mathf.Clamp01(staminaPercent), 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            staminaFill.type = Image.Type.Simple;
            staminaFill.color = staminaFullColor;
        }

        private string GetBuffText()
        {
            if (rocketBoostTimer > 0f)
            {
                return "\u706b\u7bad\u52a0\u901f: " + rocketBoostTimer.ToString("0.0") + "s";
            }

            if (cloudEffectTimer > 0f)
            {
                return "\u4e91\u6735\u963b\u529b: " + cloudEffectTimer.ToString("0.0") + "s";
            }

            if (magnetTimer > 0f)
            {
                return "\u661f\u661f\u78c1\u94c1: " + magnetTimer.ToString("0.0") + "s";
            }

            if (messageTimer > 0f)
            {
                return statusMessage;
            }

            return string.Empty;
        }

        private string GetItemCountsText()
        {
            return "\u88c5\u5907: "
                + GetEquippedFlightItemShortText("\u706b\u7bad", PlayerProgressState.GetEquippedRocketBooster())
                + "  "
                + GetEquippedFlightItemShortText("\u78c1\u5438", PlayerProgressState.GetEquippedMagnetShield())
                + "  "
                + GetEquippedFlightItemShortText("\u62a4\u76fe", PlayerProgressState.GetEquippedObstacleShield());
        }

        private string GetStarsHudText()
        {
            if (state == FlightState.InFlight)
            {
                return "\u661f\u661f: " + GetRunStarsForDisplay();
            }

            long walletStars = 0;
            ResourceWallet wallet = GetResourceWallet();

            if (wallet != null)
            {
                walletStars = wallet.GetAmount(ResourceType.Stars);
            }

            return "\u661f\u661f: " + walletStars;
        }

        private ResourceWallet GetResourceWallet()
        {
            ResourceWallet wallet = ResourceWallet.Instance;
            if (wallet == null)
            {
                wallet = Object.FindFirstObjectByType<ResourceWallet>();
            }

            return wallet;
        }

        private string GetStaminaDrainHudText()
        {
            float drainMultiplier = cloudEffectTimer > 0f ? GetCurrentCloudDrainMultiplier() : 1f;
            float currentDrain = GetCurrentStaminaDrainPerSecond() * drainMultiplier;
            return "\u4f53\u529b: " + currentStamina.ToString("0") + "/" + GetMaxStamina().ToString("0") + "  -" + currentDrain.ToString("0.0") + "/s";
        }

        private void UpdateTimedEffects()
        {
            bool rocketWasActive = rocketBoostTimer > 0f;
            bool launchBurstWasActive = launchBurstTimer > 0f;

            if (rocketBoostTimer > 0f)
            {
                rocketBoostTimer = Mathf.Max(0f, rocketBoostTimer - Time.deltaTime);
            }

            if (cloudEffectTimer > 0f)
            {
                cloudEffectTimer = Mathf.Max(0f, cloudEffectTimer - Time.deltaTime);
            }

            if (magnetTimer > 0f)
            {
                magnetTimer = Mathf.Max(0f, magnetTimer - Time.deltaTime);
            }

            UpdateRocketVisualLiftOffset();
            RefreshPlayerItemEffects();

            if (launchBurstTimer > 0f && !IsFlightBackgroundLaunchIntroActive())
            {
                launchBurstTimer = Mathf.Max(0f, launchBurstTimer - Time.deltaTime);
            }

            if (obstacleStageOverlapTimer > 0f)
            {
                obstacleStageOverlapTimer = Mathf.Max(0f, obstacleStageOverlapTimer - Time.deltaTime);
            }

            if (rocketWasActive && rocketBoostTimer <= 0f)
            {
                PlayCharacterFireEndAnimation();
            }
            else if (launchBurstWasActive && launchBurstTimer <= 0f && rocketBoostTimer <= 0f)
            {
                PlayCharacterFireEndAnimation();
            }

            if (launchRiseTimer > 0f)
            {
                launchRiseTimer = Mathf.Max(0f, launchRiseTimer - Time.deltaTime);
            }

            if (messageTimer > 0f)
            {
                messageTimer = Mathf.Max(0f, messageTimer - Time.deltaTime);
            }
        }

        private void ShowStatusMessage(string message)
        {
            statusMessage = message;
            messageTimer = 1.4f;
            messagePulseTimer = feedbackPulseSeconds;
            RefreshFlightHud();
        }

        private void CompleteRun()
        {
            if (resultApplied)
            {
                return;
            }

            resultApplied = true;
            ClearStars();
            ClearFlightEntities();

            bool isNewRecord = currentAltitudeKm > bestAltitudeKm;
            if (isNewRecord)
            {
                bestAltitudeKm = currentAltitudeKm;
            }

            int earnedStars = GetRunStarsForDisplay();

            if (resultAltitudeText != null)
            {
                resultAltitudeText.text = "\u9ad8\u5ea6\uff1a" + currentAltitudeKm.ToString("0.0") + " km";
                ApplyFlightHudFont(resultAltitudeText);
            }

            if (resultStarsText != null)
            {
                resultStarsText.text = "\u83b7\u5f97\u661f\u661f\uff1a+" + earnedStars;
                ApplyFlightHudFont(resultStarsText);
            }

            if (resultRecordText != null)
            {
                resultRecordText.text = isNewRecord ? "\u65b0\u7eaa\u5f55\uff01" : "\u6700\u4f73\uff1a" + bestAltitudeKm.ToString("0.0") + " km";
                ApplyFlightHudFont(resultRecordText);
            }

            SetResultPanelVisible(true);
            StartSettlementStarRewardAnimation(earnedStars);
            RefreshFlightHud();
            RefreshFlightHudVisibility();
        }

        private void SpawnEagleHitEffect(Vector2 anchoredPosition)
        {
            if (eagleHitEffectTemplate == null)
            {
                return;
            }

            RectTransform effect = Instantiate(eagleHitEffectTemplate, eagleHitEffectTemplate.parent);
            effect.name = "EagleHitEffect";
            effect.anchoredPosition = anchoredPosition;
            effect.localScale = Vector3.one * Mathf.Max(0.01f, eagleHitEffectStartScale);
            effect.gameObject.SetActive(true);

            CanvasGroup canvasGroup = effect.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = effect.gameObject.AddComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
            SetImagesRaycastTarget(effect, false);

            activeCollisionEffects.Add(new SimpleUiEffect
            {
                RectTransform = effect,
                CanvasGroup = canvasGroup,
                Duration = Mathf.Max(0.01f, eagleHitEffectSeconds),
                Elapsed = 0f,
                StartScale = Mathf.Max(0.01f, eagleHitEffectStartScale),
                EndScale = Mathf.Max(eagleHitEffectStartScale, eagleHitEffectEndScale)
            });
        }

        private void UpdateCollisionEffects()
        {
            for (int i = activeCollisionEffects.Count - 1; i >= 0; i--)
            {
                SimpleUiEffect effect = activeCollisionEffects[i];
                if (effect == null || effect.RectTransform == null)
                {
                    activeCollisionEffects.RemoveAt(i);
                    continue;
                }

                effect.Elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(effect.Elapsed / Mathf.Max(0.01f, effect.Duration));
                float eased = Mathf.SmoothStep(0f, 1f, progress);
                float scale = Mathf.Lerp(effect.StartScale, effect.EndScale, eased);
                effect.RectTransform.localScale = new Vector3(scale, scale, 1f);

                if (effect.CanvasGroup != null)
                {
                    effect.CanvasGroup.alpha = 1f - eased;
                }

                if (progress >= 1f)
                {
                    Destroy(effect.RectTransform.gameObject);
                    activeCollisionEffects.RemoveAt(i);
                }
            }
        }

        private void ClearCollisionEffects()
        {
            for (int i = activeCollisionEffects.Count - 1; i >= 0; i--)
            {
                SimpleUiEffect effect = activeCollisionEffects[i];
                if (effect != null && effect.RectTransform != null)
                {
                    Destroy(effect.RectTransform.gameObject);
                }
            }

            activeCollisionEffects.Clear();
        }

        private static void SetImagesRaycastTarget(Transform root, bool raycastTarget)
        {
            if (root == null)
            {
                return;
            }

            Image[] images = root.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < images.Length; i++)
            {
                images[i].raycastTarget = raycastTarget;
            }
        }

        private void StartLandingDrift()
        {
            landingDriftActive = character != null && playArea != null;
            RefreshBackgroundControllerState();
        }

        private void UpdateLandingDrift()
        {
            if (!landingDriftActive || state != FlightState.End || character == null || playArea == null)
            {
                return;
            }

            Vector2 position = character.anchoredPosition;
            float targetY = -playArea.rect.height * 0.5f - landingExitPadding;
            position.y = Mathf.MoveTowards(position.y, targetY, Mathf.Max(0f, landingDriftSpeed) * Time.deltaTime);
            character.anchoredPosition = position;

            if (Mathf.Approximately(position.y, targetY))
            {
                landingDriftActive = false;
                RefreshBackgroundControllerState();
            }
        }

        private void ReturnHome()
        {
            FlushPendingSettlementStarRewards();
            SetResultPanelVisible(false);
            SetPausePopupVisible(false);
            isPaused = false;
            returnHomeAction?.Invoke();
        }

        public void CloseFlightScreen()
        {
            if (state == FlightState.InFlight)
            {
                if (closeButton != null)
                {
                    closeButton.gameObject.SetActive(false);
                }

                return;
            }

            ResetFlight();
            ReturnHome();
        }

        private void SetPausePopupVisible(bool visible)
        {
            if (pausePopup != null)
            {
                if (visible)
                {
                    ApplyFlightHudFontToChildren(pausePopup);
                    pausePopup.transform.SetAsLastSibling();
                }

                pausePopup.SetActive(visible);
            }
        }

        private void SetResultPanelVisible(bool visible)
        {
            if (resultPanel != null)
            {
                resultPanel.SetActive(visible);
            }
        }

        private void StartSettlementStarRewardAnimation(int earnedStars)
        {
            if (earnedStars <= 0)
            {
                RefreshFlightHud();
                return;
            }

            ResourceWallet wallet = GetResourceWallet();
            ResolveSettlementStarRewardReferences();

            if (wallet == null || starRewardEffectRoot == null || starRewardTarget == null)
            {
                if (wallet != null)
                {
                    wallet.Add(ResourceType.Stars, earnedStars);
                }

                RefreshFlightHud();
                return;
            }

            ClearSettlementStarRewardEffects();
            CaptureStarRewardTargetBaseScale();
            SetObjectVisible(flyingHudRoot, true);

            if (starRewardEffectRoot.gameObject.activeSelf == false)
            {
                starRewardEffectRoot.gameObject.SetActive(true);
            }

            if (starRewardEffectRoot != playArea)
            {
                starRewardEffectRoot.SetAsLastSibling();
            }

            settlementStarRewardActive = true;
            settlementStarSpawnTimer = 0f;

            int effectCount = Mathf.Clamp(earnedStars, 1, Mathf.Max(1, maxSettlementStarEffects));
            int baseReward = earnedStars / effectCount;
            int remainder = earnedStars % effectCount;

            queuedSettlementStarRewards.Clear();
            for (int i = 0; i < effectCount; i++)
            {
                queuedSettlementStarRewards.Enqueue(baseReward + (i < remainder ? 1 : 0));
            }
        }

        private void UpdateSettlementStarRewardEffects()
        {
            float deltaTime = Time.unscaledDeltaTime;

            if (settlementStarRewardActive)
            {
                settlementStarSpawnTimer -= deltaTime;
                int spawnCountThisFrame = 0;
                while (queuedSettlementStarRewards.Count > 0 && settlementStarSpawnTimer <= 0f && spawnCountThisFrame < 4)
                {
                    SpawnSettlementStarRewardEffect(queuedSettlementStarRewards.Dequeue());
                    settlementStarSpawnTimer += Mathf.Max(0.01f, settlementStarSpawnInterval);
                    spawnCountThisFrame++;
                }
            }

            for (int i = activeSettlementStarEffects.Count - 1; i >= 0; i--)
            {
                UpdateSettlementStarRewardEffect(i, deltaTime);
            }

            for (int i = activeSettlementImpactEffects.Count - 1; i >= 0; i--)
            {
                UpdateSettlementImpactEffect(i, deltaTime);
            }

            UpdateSettlementStarIconPunch(deltaTime);

            if (settlementStarRewardActive
                && queuedSettlementStarRewards.Count == 0
                && activeSettlementStarEffects.Count == 0)
            {
                settlementStarRewardActive = false;
                RefreshFlightHudVisibility();
            }
        }

        private void SpawnSettlementStarRewardEffect(long rewardAmount)
        {
            if (starRewardEffectRoot == null || starRewardTarget == null)
            {
                ApplySettlementStarReward(rewardAmount);
                return;
            }

            Sprite sprite = GetSettlementStarSprite();
            GameObject effectObject = new GameObject("RewardStarFly");
            effectObject.transform.SetParent(starRewardEffectRoot, false);
            RectTransform effectRect = effectObject.AddComponent<RectTransform>();
            effectRect.sizeDelta = settlementStarSize;
            effectRect.localScale = Vector3.one;
            Image effectImage = effectObject.AddComponent<Image>();
            effectImage.sprite = sprite;
            effectImage.color = new Color(1f, 0.88f, 0.22f, 1f);
            effectImage.preserveAspect = true;
            effectImage.raycastTarget = false;

            Vector2 start = GetSettlementStarStartPosition();
            Vector2 target = GetSettlementStarTargetPosition();
            Vector2 midpoint = (start + target) * 0.5f;
            float arcHeight = Random.Range(settlementStarArcHeightRange.x, settlementStarArcHeightRange.y);
            Vector2 control = midpoint + new Vector2(Random.Range(-120f, 120f), arcHeight);
            effectRect.anchoredPosition = start;

            activeSettlementStarEffects.Add(new SettlementStarFlyEffect
            {
                RectTransform = effectRect,
                Image = effectImage,
                Start = start,
                Control = control,
                Target = target,
                Duration = Mathf.Max(0.05f, settlementStarFlySeconds),
                RewardAmount = rewardAmount
            });
        }

        private void UpdateSettlementStarRewardEffect(int index, float deltaTime)
        {
            SettlementStarFlyEffect effect = activeSettlementStarEffects[index];
            if (effect.RectTransform == null)
            {
                activeSettlementStarEffects.RemoveAt(index);
                ApplySettlementStarReward(effect.RewardAmount);
                return;
            }

            effect.Elapsed += deltaTime;
            float progress = Mathf.Clamp01(effect.Elapsed / Mathf.Max(0.01f, effect.Duration));
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            Vector2 a = Vector2.Lerp(effect.Start, effect.Control, eased);
            Vector2 b = Vector2.Lerp(effect.Control, effect.Target, eased);
            effect.RectTransform.anchoredPosition = Vector2.Lerp(a, b, eased);
            effect.RectTransform.localScale = Vector3.one * Mathf.Lerp(1.18f, 0.78f, eased);

            if (effect.Image != null)
            {
                Color color = effect.Image.color;
                color.a = Mathf.Lerp(1f, 0.92f, eased);
                effect.Image.color = color;
            }

            if (progress >= 1f)
            {
                if (effect.RectTransform != null)
                {
                    Destroy(effect.RectTransform.gameObject);
                }

                activeSettlementStarEffects.RemoveAt(index);
                ApplySettlementStarReward(effect.RewardAmount);
            }
        }

        private void ApplySettlementStarReward(long rewardAmount)
        {
            if (rewardAmount <= 0)
            {
                return;
            }

            ResourceWallet wallet = GetResourceWallet();
            if (wallet != null)
            {
                wallet.Add(ResourceType.Stars, rewardAmount);
            }

            TriggerSettlementStarImpactEffect();
            RefreshFlightHud();
        }

        private void TriggerSettlementStarImpactEffect()
        {
            settlementIconPunchTimer = Mathf.Max(settlementIconPunchTimer, settlementIconPunchSeconds);

            if (starRewardEffectRoot == null || starRewardTarget == null)
            {
                return;
            }

            Sprite sprite = GetSettlementStarSprite();
            GameObject impactObject = new GameObject("RewardStarImpact");
            impactObject.transform.SetParent(starRewardEffectRoot, false);
            RectTransform impactRect = impactObject.AddComponent<RectTransform>();
            impactRect.anchoredPosition = GetSettlementStarTargetPosition();
            impactRect.sizeDelta = settlementImpactStartSize;
            impactRect.localScale = Vector3.one;
            Image impactImage = impactObject.AddComponent<Image>();
            impactImage.sprite = sprite;
            impactImage.color = new Color(0.82f, 0.96f, 1f, 0.7f);
            impactImage.preserveAspect = true;
            impactImage.raycastTarget = false;

            activeSettlementImpactEffects.Add(new SettlementStarImpactEffect
            {
                RectTransform = impactRect,
                Image = impactImage,
                Duration = Mathf.Max(0.05f, settlementImpactSeconds)
            });
        }

        private void UpdateSettlementImpactEffect(int index, float deltaTime)
        {
            SettlementStarImpactEffect effect = activeSettlementImpactEffects[index];
            if (effect.RectTransform == null)
            {
                activeSettlementImpactEffects.RemoveAt(index);
                return;
            }

            effect.Elapsed += deltaTime;
            float progress = Mathf.Clamp01(effect.Elapsed / Mathf.Max(0.01f, effect.Duration));
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            effect.RectTransform.sizeDelta = Vector2.Lerp(settlementImpactStartSize, settlementImpactEndSize, eased);
            effect.RectTransform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1.25f, eased);

            if (effect.Image != null)
            {
                Color color = effect.Image.color;
                color.a = Mathf.Lerp(0.7f, 0f, eased);
                effect.Image.color = color;
            }

            if (progress >= 1f)
            {
                if (effect.RectTransform != null)
                {
                    Destroy(effect.RectTransform.gameObject);
                }

                activeSettlementImpactEffects.RemoveAt(index);
            }
        }

        private void UpdateSettlementStarIconPunch(float deltaTime)
        {
            if (starRewardTarget == null || settlementIconPunchSeconds <= 0f)
            {
                return;
            }

            if (!hasStarRewardTargetBaseScale)
            {
                return;
            }

            if (settlementIconPunchTimer <= 0f)
            {
                return;
            }

            settlementIconPunchTimer = Mathf.Max(0f, settlementIconPunchTimer - deltaTime);
            float progress = 1f - settlementIconPunchTimer / settlementIconPunchSeconds;
            float punch = Mathf.Sin(Mathf.Clamp01(progress) * Mathf.PI);
            float scale = Mathf.Lerp(1f, Mathf.Max(1f, settlementIconPunchScale), punch);
            starRewardTarget.localScale = starRewardTargetBaseScale * scale;

            if (settlementIconPunchTimer <= 0f)
            {
                starRewardTarget.localScale = starRewardTargetBaseScale;
            }
        }

        private void FlushPendingSettlementStarRewards()
        {
            long remainingReward = 0;
            foreach (long reward in queuedSettlementStarRewards)
            {
                remainingReward += reward;
            }

            for (int i = 0; i < activeSettlementStarEffects.Count; i++)
            {
                remainingReward += activeSettlementStarEffects[i].RewardAmount;
            }

            if (remainingReward > 0)
            {
                ResourceWallet wallet = GetResourceWallet();
                if (wallet != null)
                {
                    wallet.Add(ResourceType.Stars, remainingReward);
                }
            }

            ClearSettlementStarRewardEffects();
            RefreshFlightHud();
        }

        private void ClearSettlementStarRewardEffects()
        {
            queuedSettlementStarRewards.Clear();

            for (int i = activeSettlementStarEffects.Count - 1; i >= 0; i--)
            {
                RectTransform effectRect = activeSettlementStarEffects[i].RectTransform;
                if (effectRect != null)
                {
                    Destroy(effectRect.gameObject);
                }
            }

            activeSettlementStarEffects.Clear();

            for (int i = activeSettlementImpactEffects.Count - 1; i >= 0; i--)
            {
                RectTransform effectRect = activeSettlementImpactEffects[i].RectTransform;
                if (effectRect != null)
                {
                    Destroy(effectRect.gameObject);
                }
            }

            activeSettlementImpactEffects.Clear();
            settlementStarRewardActive = false;
            settlementStarSpawnTimer = 0f;
            settlementIconPunchTimer = 0f;
            ResetStarRewardTargetScale();
            hasStarRewardTargetBaseScale = false;
        }

        private void ResolveSettlementStarRewardReferences()
        {
            if (starRewardEffectRoot == null)
            {
                starRewardEffectRoot = playArea;
            }

            if (starRewardTarget == null && starRewardTargetImage != null)
            {
                starRewardTarget = starRewardTargetImage.rectTransform;
            }

            if (starRewardTarget == null && runStarsText != null && runStarsText.transform.parent != null)
            {
                Transform iconTransform = runStarsText.transform.parent.Find("StarIcon");
                if (iconTransform != null)
                {
                    starRewardTarget = iconTransform as RectTransform;
                }
            }

            if (starRewardTargetImage == null && starRewardTarget != null)
            {
                starRewardTargetImage = starRewardTarget.GetComponent<Image>();
            }

            if (starRewardSprite == null && starRewardTargetImage != null)
            {
                starRewardSprite = starRewardTargetImage.sprite;
            }
        }

        private Sprite GetSettlementStarSprite()
        {
            ResolveSettlementStarRewardReferences();
            return starRewardSprite != null ? starRewardSprite : starRewardTargetImage != null ? starRewardTargetImage.sprite : null;
        }

        private Vector2 GetSettlementStarStartPosition()
        {
            if (starRewardEffectRoot == null)
            {
                return Vector2.zero;
            }

            Vector2 center = starRewardEffectRoot.rect.center;
            float x = Random.Range(-Mathf.Abs(settlementStarStartRadius.x), Mathf.Abs(settlementStarStartRadius.x));
            float y = Random.Range(-Mathf.Abs(settlementStarStartRadius.y), Mathf.Abs(settlementStarStartRadius.y));
            return center + new Vector2(x, y);
        }

        private Vector2 GetSettlementStarTargetPosition()
        {
            if (starRewardEffectRoot == null || starRewardTarget == null)
            {
                return Vector2.zero;
            }

            Vector3 worldPosition = starRewardTarget.TransformPoint(starRewardTarget.rect.center);
            Vector3 localPosition = starRewardEffectRoot.InverseTransformPoint(worldPosition);
            return new Vector2(localPosition.x, localPosition.y);
        }

        private void CaptureStarRewardTargetBaseScale()
        {
            if (starRewardTarget != null)
            {
                starRewardTargetBaseScale = starRewardTarget.localScale;
                hasStarRewardTargetBaseScale = true;
            }
        }

        private void ResetStarRewardTargetScale()
        {
            if (starRewardTarget != null && hasStarRewardTargetBaseScale)
            {
                starRewardTarget.localScale = starRewardTargetBaseScale;
            }
        }

        private void SetButtonLabel(Button button, string text)
        {
            if (button == null)
            {
                return;
            }

            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = text;
                ApplyFlightHudFont(label);
            }
        }

        private void UpdateStars(float speedMultiplier)
        {
            starSpawnTimer -= Time.deltaTime;
            if (starSpawnTimer <= 0f && activeStars.Count < maxActiveStars)
            {
                bool spawned = SpawnStar();
                starSpawnTimer = spawned ? GetCurrentStarSpawnInterval() : GetFlightObjectSpawnRetrySeconds();
            }

            float bottomLimit = -playArea.rect.height * 0.5f - 40f;
            float fallDistance = GetFlightObjectFallSpeed() * speedMultiplier * Time.deltaTime;
            for (int i = activeStars.Count - 1; i >= 0; i--)
            {
                RectTransform star = activeStars[i];
                if (star == null)
                {
                    activeStars.RemoveAt(i);
                    continue;
                }

                Rect previousStarRect = GetRectInPlayArea(star);
                Vector2 starPosition = star.anchoredPosition;
                starPosition.y -= fallDistance;
                star.anchoredPosition = starPosition;
                ApplyActiveMagnetAttraction(star);
                Rect currentStarRect = GetRectInPlayArea(star);

                if (HasPlayerEdgeCollision(previousStarRect, currentStarRect, GetStarCollectDistance()))
                {
                    runStars += GetCurrentStarReward();
                    if (collisionBurstEffect != null)
                    {
                        collisionBurstEffect.PlayStarBurst(GetRectCenterInPlayArea(star));
                    }
                    TriggerPickupFeedback();
                    DestroyStarAt(i);
                    RefreshFlightHud();
                    continue;
                }

                if (starPosition.y < bottomLimit)
                {
                    DestroyStarAt(i);
                }
            }
        }

        private bool SpawnStar()
        {
            if (starContainer == null || playArea == null)
            {
                return false;
            }

            if (!TryGetFlightObjectSpawnPosition(starContainer, 36f, out Vector2 spawnPosition))
            {
                return false;
            }

            EnsureObjectSpawner();
            if (objectSpawner != null)
            {
                if (objectSpawner.TrySpawnStar(starContainer, spawnPosition, out RectTransform prefabStar))
                {
                    activeStars.Add(prefabStar);
                    return true;
                }
                else if (!warnedMissingStarPrefab)
                {
                    warnedMissingStarPrefab = true;
                    Debug.LogWarning("[Flight Dreamer] Star prefab is missing on FlightObjectSpawner. Runtime dynamic star fallback is disabled while a spawner exists.");
                }

                return false;
            }

            GameObject starObject = new GameObject("Collectible_Star");
            starObject.transform.SetParent(starContainer, false);

            RectTransform starRect = starObject.AddComponent<RectTransform>();
            starRect.anchorMin = new Vector2(0.5f, 0.5f);
            starRect.anchorMax = new Vector2(0.5f, 0.5f);
            starRect.pivot = new Vector2(0.5f, 0.5f);
            starRect.sizeDelta = new Vector2(34f, 34f);

            Image starImage = starObject.AddComponent<Image>();
            starImage.color = new Color(1f, 0.92f, 0.18f, 1f);
            starImage.raycastTarget = false;

            starRect.anchoredPosition = spawnPosition;
            activeStars.Add(starRect);
            return true;
        }

        private bool TryGetFlightObjectSpawnPosition(RectTransform spawnParent, float topOffset, out Vector2 spawnPosition)
        {
            spawnPosition = Vector2.zero;
            if (spawnParent == null || playArea == null)
            {
                return false;
            }

            int laneCount = MaxLaneIndex - MinLaneIndex + 1;
            int firstLaneIndex = Random.Range(MinLaneIndex, MaxLaneIndex + 1);
            float y = playArea.rect.height * 0.5f + topOffset;

            for (int i = 0; i < laneCount; i++)
            {
                int laneIndex = MinLaneIndex + (firstLaneIndex - MinLaneIndex + i) % laneCount;
                Vector2 candidate = new Vector2(GetLaneX(laneIndex), y);
                Vector2 playAreaCandidate = ConvertSpawnPositionToPlayArea(spawnParent, candidate);
                if (IsFlightObjectSpawnPositionClear(playAreaCandidate))
                {
                    spawnPosition = candidate;
                    return true;
                }
            }

            return false;
        }

        private Vector2 ConvertSpawnPositionToPlayArea(RectTransform spawnParent, Vector2 anchoredPosition)
        {
            if (spawnParent == null || playArea == null)
            {
                return anchoredPosition;
            }

            Vector3 worldPosition = spawnParent.TransformPoint(new Vector3(anchoredPosition.x, anchoredPosition.y, 0f));
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(playArea, screenPosition, null, out Vector2 playAreaPosition);
            return playAreaPosition;
        }

        private bool IsFlightObjectSpawnPositionClear(Vector2 playAreaPosition)
        {
            float minimumSpacing = GetFlightObjectSpawnSpacing();
            if (minimumSpacing <= 0f)
            {
                return true;
            }

            float minimumSpacingSqr = minimumSpacing * minimumSpacing;
            for (int i = 0; i < activeStars.Count; i++)
            {
                RectTransform star = activeStars[i];
                if (star == null)
                {
                    continue;
                }

                if ((GetRectCenterInPlayArea(star) - playAreaPosition).sqrMagnitude < minimumSpacingSqr)
                {
                    return false;
                }
            }

            for (int i = 0; i < activeEntities.Count; i++)
            {
                RectTransform entity = activeEntities[i].RectTransform;
                if (entity == null)
                {
                    continue;
                }

                if ((GetRectCenterInPlayArea(entity) - playAreaPosition).sqrMagnitude < minimumSpacingSqr)
                {
                    return false;
                }
            }

            return true;
        }

        private float GetFlightObjectSpawnSpacing()
        {
            float spacing = Mathf.Max(0f, flightObjectSpawnSpacing);
            if (character != null && playArea != null)
            {
                Rect characterRect = GetRectInPlayArea(character);
                spacing = Mathf.Max(spacing, Mathf.Max(characterRect.width, characterRect.height));
            }

            return spacing;
        }

        private float GetFlightObjectFallSpeed()
        {
            return Mathf.Max(0f, flightObjectFallSpeed);
        }

        private float GetFlightObjectSpawnRetrySeconds()
        {
            return Mathf.Max(0.02f, flightObjectSpawnRetrySeconds);
        }

        private float GetDistanceToCharacter(RectTransform target)
        {
            if (target == null || character == null || playArea == null)
            {
                return float.MaxValue;
            }

            Vector2 targetPosition = GetRectCenterInPlayArea(target);
            Vector2 characterPosition = GetRectCenterInPlayArea(character);
            return Vector2.Distance(targetPosition, characterPosition);
        }

        private bool HasPlayerEdgeCollision(Rect previousTargetRect, Rect currentTargetRect, float targetPadding)
        {
            if (character == null || playArea == null)
            {
                return false;
            }

            Rect playerRect = GetExpandedPlayerCollisionRect();
            Rect sweptTargetRect = GetSweptRect(previousTargetRect, currentTargetRect);
            sweptTargetRect = ExpandRect(sweptTargetRect, Mathf.Max(0f, targetPadding));
            return playerRect.Overlaps(sweptTargetRect);
        }

        private Rect GetExpandedPlayerCollisionRect()
        {
            Rect playerRect = GetRectInPlayArea(character);
            Vector2 padding = new Vector2(Mathf.Max(0f, playerCollisionPadding.x), Mathf.Max(0f, playerCollisionPadding.y));
            playerRect.xMin -= padding.x;
            playerRect.xMax += padding.x;
            playerRect.yMin -= padding.y;
            playerRect.yMax += padding.y;
            return playerRect;
        }

        private static Rect GetSweptRect(Rect previousRect, Rect currentRect)
        {
            float xMin = Mathf.Min(previousRect.xMin, currentRect.xMin);
            float yMin = Mathf.Min(previousRect.yMin, currentRect.yMin);
            float xMax = Mathf.Max(previousRect.xMax, currentRect.xMax);
            float yMax = Mathf.Max(previousRect.yMax, currentRect.yMax);
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        private Vector2 GetRectCenterInPlayArea(RectTransform rectTransform)
        {
            Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, rectTransform.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(playArea, screenPosition, null, out Vector2 localPosition);
            return localPosition;
        }

        private Rect GetRectInPlayArea(RectTransform rectTransform)
        {
            Vector3[] worldCorners = new Vector3[4];
            rectTransform.GetWorldCorners(worldCorners);

            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < worldCorners.Length; i++)
            {
                Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(null, worldCorners[i]);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(playArea, screenPosition, null, out Vector2 localCorner);
                min = Vector2.Min(min, localCorner);
                max = Vector2.Max(max, localCorner);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        private static Rect ExpandRect(Rect rect, float amount)
        {
            rect.xMin -= amount;
            rect.xMax += amount;
            rect.yMin -= amount;
            rect.yMax += amount;
            return rect;
        }

        private void UpdateFlightEntities(float speedMultiplier)
        {
            entitySpawnTimer -= Time.deltaTime;
            if (entitySpawnTimer <= 0f && activeEntities.Count < maxActiveEntities)
            {
                bool spawned = SpawnFlightEntity();
                entitySpawnTimer = spawned ? GetCurrentEntitySpawnInterval() : GetFlightObjectSpawnRetrySeconds();
            }

            float bottomLimit = -playArea.rect.height * 0.5f - 60f;
            float fallDistance = GetFlightObjectFallSpeed() * speedMultiplier * Time.deltaTime;
            for (int i = activeEntities.Count - 1; i >= 0; i--)
            {
                FlightEntity entity = activeEntities[i];
                if (entity.RectTransform == null)
                {
                    activeEntities.RemoveAt(i);
                    continue;
                }

                Rect previousEntityRect = GetRectInPlayArea(entity.RectTransform);
                Vector2 entityPosition = entity.RectTransform.anchoredPosition;
                entityPosition.y -= fallDistance;
                entity.RectTransform.anchoredPosition = entityPosition;
                Rect currentEntityRect = GetRectInPlayArea(entity.RectTransform);

                if (HasPlayerEdgeCollision(previousEntityRect, currentEntityRect, entityCollectDistance))
                {
                    Vector2 contactPosition = GetRectCenterInPlayArea(entity.RectTransform);
                    if (entity.Type != FlightEntityType.Balloon && characterContactEffect != null)
                    {
                        characterContactEffect.CancelBalloonGlow();
                    }

                    if (entity.Type == FlightEntityType.Eagle)
                    {
                        SpawnEagleHitEffect(contactPosition);
                    }

                    if (entity.Type == FlightEntityType.Cloud && collisionBurstEffect != null)
                    {
                        collisionBurstEffect.PlayCloudBurst(contactPosition);
                    }

                    HandleFlightEntityCollision(entity.Type);
                    if (i < activeEntities.Count && activeEntities[i].RectTransform == entity.RectTransform)
                    {
                        DestroyFlightEntityAt(i);
                    }
                    continue;
                }

                if (entityPosition.y < bottomLimit)
                {
                    DestroyFlightEntityAt(i);
                }
            }
        }

        private bool SpawnFlightEntity()
        {
            if (entityContainer == null || playArea == null)
            {
                return false;
            }

            FlightEntityType type = PickRandomEntityType();
            if (!TryGetFlightObjectSpawnPosition(entityContainer, 54f, out Vector2 spawnPosition))
            {
                return false;
            }

            EnsureObjectSpawner();
            if (objectSpawner != null)
            {
                if (objectSpawner.TrySpawnEntity(type, entityContainer, spawnPosition, out RectTransform prefabEntity))
                {
                    activeEntities.Add(new FlightEntity { RectTransform = prefabEntity, Type = type });
                    return true;
                }
                else if (!warnedMissingEntityPrefab)
                {
                    warnedMissingEntityPrefab = true;
                    Debug.LogWarning("[Flight Dreamer] Entity prefab is missing on FlightObjectSpawner. Runtime dynamic entity fallback is disabled while a spawner exists.");
                }

                return false;
            }

            if (!warnedMissingEntityPrefab)
            {
                warnedMissingEntityPrefab = true;
                Debug.LogWarning("[Flight Dreamer] FlightObjectSpawner is missing. Flight entities must be spawned from editable prefabs.");
            }

            return false;
        }

        private FlightEntityType PickRandomEntityType()
        {
            FlightStageData stage = GetCurrentStageData();
            if (stage == null)
            {
                float fallbackRoll = Random.value;
                if (fallbackRoll < 0.35f)
                {
                    return FlightEntityType.Eagle;
                }

                if (fallbackRoll < 0.60f)
                {
                    return FlightEntityType.Cloud;
                }

                if (fallbackRoll < 0.80f)
                {
                    return FlightEntityType.Rocket;
                }

                return FlightEntityType.Balloon;
            }

            float rocketWeight = stage.RocketSpawnWeight;
            float balloonWeight = stage.BalloonSpawnWeight;
            float eagleWeight = stage.EagleSpawnWeight;
            float cloudWeight = stage.CloudSpawnWeight;
            float totalWeight = rocketWeight + balloonWeight + eagleWeight + cloudWeight;
            if (totalWeight <= 0f)
            {
                return FlightEntityType.Balloon;
            }

            float roll = Random.Range(0f, totalWeight);
            if (roll < rocketWeight)
            {
                return FlightEntityType.Rocket;
            }

            roll -= rocketWeight;
            if (roll < balloonWeight)
            {
                return FlightEntityType.Balloon;
            }

            roll -= balloonWeight;
            if (roll < eagleWeight)
            {
                return PickDamagingObstacleType();
            }

            return FlightEntityType.Cloud;
        }

        private FlightEntityType PickDamagingObstacleType()
        {
            FlightStageData stage = GetObstacleStageForSelection();
            int layerIndex = GetAtmosphereLayerIndex(stage);
            switch (layerIndex)
            {
                case 3:
                    return FlightEntityType.HotAirBalloonObstacle;
                case 4:
                    return FlightEntityType.SatelliteObstacle;
                case 5:
                    return Random.value < 0.5f ? FlightEntityType.SatelliteObstacle : FlightEntityType.MeteorObstacle;
                default:
                    return FlightEntityType.Eagle;
            }
        }

        private FlightStageData GetObstacleStageForSelection()
        {
            FlightStageData stage = currentObstacleStage != null ? currentObstacleStage : GetCurrentStageData();
            if (obstacleStageOverlapTimer > 0f && previousObstacleStage != null && stage != null && Random.value < 0.5f)
            {
                return previousObstacleStage;
            }

            return stage;
        }

        private int GetAtmosphereLayerIndex(FlightStageData stage)
        {
            if (stage == null)
            {
                return 0;
            }

            string stageName = stage.StageName;
            if (!string.IsNullOrEmpty(stageName))
            {
                if (stageName.Contains("\u5BF9\u6D41\u5C42"))
                {
                    return 1;
                }

                if (stageName.Contains("\u5E73\u6D41\u5C42"))
                {
                    return 2;
                }

                if (stageName.Contains("\u4E2D\u95F4\u5C42"))
                {
                    return 3;
                }

                if (stageName.Contains("\u70ED\u5C42"))
                {
                    return 4;
                }

                if (stageName.Contains("\u6563\u9038\u5C42"))
                {
                    return 5;
                }
            }

            int buildingLevelLimit = stage.BuildingLevelLimit;
            if (buildingLevelLimit <= 3)
            {
                return 1;
            }

            if (buildingLevelLimit == 4)
            {
                return 2;
            }

            if (buildingLevelLimit == 5)
            {
                return 3;
            }

            if (buildingLevelLimit == 6)
            {
                return 4;
            }

            return 5;
        }

        private void HandleFlightEntityCollision(FlightEntityType type)
        {
            switch (type)
            {
                case FlightEntityType.Eagle:
                    HandleEagleCollision();
                    break;
                case FlightEntityType.Cloud:
                    HandleCloudCollision();
                    break;
                case FlightEntityType.Rocket:
                    HandleRocketPickup();
                    break;
                case FlightEntityType.Balloon:
                    HandleBalloonPickup();
                    break;
                case FlightEntityType.HotAirBalloonObstacle:
                case FlightEntityType.SatelliteObstacle:
                case FlightEntityType.MeteorObstacle:
                    HandleDamagingObstacleCollision(GetDamagingObstacleDisplayName(type));
                    break;
            }

            RefreshFlightHud();
        }

        private void HandleEagleCollision()
        {
            HandleDamagingObstacleCollision("\u8001\u9e70");
        }

        private void HandleDamagingObstacleCollision(string obstacleName)
        {
            if (rocketBoostTimer > 0f)
            {
                ShowStatusMessage("\u706b\u7bad\u51b2\u7834" + obstacleName + "\uff01");
                return;
            }

            if (TryBlockObstacleWithShield(obstacleName))
            {
                return;
            }

            consecutiveAirBoosterPickups = 0;
            consecutiveEagleHits++;

            int eagleFailureThreshold = Mathf.Max(1, maxConsecutiveEagleHits);
            if (consecutiveEagleHits >= eagleFailureThreshold)
            {
                currentStamina = 0f;
                PlayCharacterHitAnimation();
                TriggerHitFeedback();
                ShowStatusMessage("\u8fde\u7eed\u649e\u5230\u969c\u788d\u7269\uff0c\u98de\u884c\u5931\u8d25\uff01");
                SetState(FlightState.End);
                return;
            }

            float damage = GetCurrentEagleStaminaDamage();
            currentStamina = Mathf.Max(0f, currentStamina - damage);
            Vector2 position = character.anchoredPosition;
            position.x += Random.value < 0.5f ? -eagleKnockback : eagleKnockback;
            character.anchoredPosition = ClampToAirWalls(position);
            PlayCharacterHitAnimation();
            TriggerHitFeedback();
            ShowStatusMessage("\u649e\u5230" + obstacleName + "\uff01-" + damage.ToString("0") + " \u4f53\u529b (" + consecutiveEagleHits + "/" + eagleFailureThreshold + ")");
        }

        private static string GetDamagingObstacleDisplayName(FlightEntityType type)
        {
            switch (type)
            {
                case FlightEntityType.HotAirBalloonObstacle:
                    return "\u70ed\u6c14\u7403";
                case FlightEntityType.SatelliteObstacle:
                    return "\u536b\u661f";
                case FlightEntityType.MeteorObstacle:
                    return "\u9668\u77f3";
                default:
                    return "\u8001\u9e70";
            }
        }

        private float GetCurrentEagleStaminaDamage()
        {
            FlightStageData stage = GetCurrentStageData();
            if (stage == null)
            {
                return eagleStaminaDamage;
            }

            return currentStamina * stage.EagleCurrentStaminaDamagePercent * 0.01f;
        }

        private void HandleCloudCollision()
        {
            if (rocketBoostTimer > 0f)
            {
                ShowStatusMessage("\u706b\u7bad\u65e0\u89c6\u4e91\u6735\u963b\u529b\uff01");
                return;
            }

            if (TryBlockObstacleWithShield("\u4e91\u6735"))
            {
                return;
            }

            consecutiveAirBoosterPickups = 0;
            consecutiveEagleHits = 0;
            cloudEffectTimer = GetCurrentCloudEffectSeconds();
            ShowStatusMessage("\u4e91\u6735\u963b\u529b\uff1a\u901f\u5ea6\u4e0b\u964d\uff0c\u4f53\u529b\u6d88\u8017\u52a0\u5feb");
        }

        private bool TryBlockObstacleWithShield(string obstacleName)
        {
            if (shieldBlocksRemaining <= 0)
            {
                return false;
            }

            shieldBlocksRemaining--;
            consecutiveAirBoosterPickups = 0;
            consecutiveEagleHits = 0;
            TriggerPickupFeedback();
            ShowStatusMessage("\u62a4\u76fe\u62b5\u6d88" + obstacleName + "\uff01\u5269\u4f59 " + shieldBlocksRemaining);
            RefreshPlayerItemEffects();
            return true;
        }

        private void HandleRocketPickup()
        {
            consecutiveEagleHits = 0;
            consecutiveAirBoosterPickups = 0;
            bool wasRocketActive = AddRocketBoostTime(rocketBoostSeconds, true);
            cloudEffectTimer = 0f;
            ClearCloudDistortionImmediate();
            currentStamina = Mathf.Min(GetMaxStamina(), currentStamina + rocketStaminaRestore);
            if (characterContactEffect != null)
            {
                characterContactEffect.SetRocketGlow(true);
            }
            if (!wasRocketActive)
            {
                TriggerPickupFeedback();
            }
            ShowStatusMessage("\u706b\u7bad\u52a0\u901f\uff01");
        }

        private bool AddRocketBoostTime(float seconds, bool playStartAnimationWhenInactive)
        {
            float addSeconds = Mathf.Max(0f, seconds);
            if (addSeconds <= 0f)
            {
                return rocketBoostTimer > 0f;
            }

            bool wasActive = rocketBoostTimer > 0f;
            rocketBoostTimer = Mathf.Max(0f, rocketBoostTimer) + addSeconds;
            if (!wasActive && playStartAnimationWhenInactive)
            {
                PlayCharacterRocketStartAnimation();
            }

            return wasActive;
        }

        private void HandleBalloonPickup()
        {
            consecutiveEagleHits = 0;
            if (characterContactEffect != null)
            {
                characterContactEffect.FlashBalloonGlow();
            }
            if (TryApplyStaminaOnlyBoosterRule("\u6c14\u7403"))
            {
                return;
            }

            currentStamina = Mathf.Min(GetMaxStamina(), currentStamina + balloonStaminaRestore);
            TriggerPickupFeedback();
            ShowStatusMessage("\u6c14\u7403\u6062\u590d\u4f53\u529b\uff01");
        }

        private bool TryApplyStaminaOnlyBoosterRule(string boosterName)
        {
            consecutiveAirBoosterPickups++;
            int threshold = Mathf.Max(1, staminaOnlyAfterConsecutiveBoosters);
            if (consecutiveAirBoosterPickups <= threshold)
            {
                return false;
            }

            currentStamina = Mathf.Min(GetMaxStamina(), currentStamina + staminaOnlyBoosterRestore);
            consecutiveAirBoosterPickups = 0;
            TriggerPickupFeedback();
            ShowStatusMessage(boosterName + " \u8fde\u7eed\u62fe\u53d6\uff1a\u53ea\u6062\u590d\u4f53\u529b\uff01");
            return true;
        }

        private void UseShieldItem()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedObstacleShield();
            if (!CanUseEquippedFlightItem(itemId, "\u62a4\u76fe", shieldItemUsedThisRun))
            {
                return;
            }

            shieldItemUsedThisRun = true;
            shieldBlocksRemaining = Mathf.Max(shieldBlocksRemaining, PlayerProgressState.GetShieldBlocksPerRun());
            TriggerPickupFeedback();
            ShowStatusMessage("\u62a4\u76fe\u5df2\u751f\u6548\uff1a\u672c\u5c40\u5269\u4f59 " + shieldBlocksRemaining + " \u6b21");
            RefreshPlayerItemEffects();
            RefreshFlightHud();
        }

        private void UseRocketBoosterItem()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedRocketBooster();
            if (!CanUseEquippedFlightItem(itemId, "\u98de\u884c\u52a9\u63a8\u706b\u7bad", rocketItemUsedThisRun))
            {
                return;
            }

            rocketItemUsedThisRun = true;
            bool wasRocketActive = AddRocketBoostTime(rocketBoostSeconds, true);
            cloudEffectTimer = 0f;
            ClearCloudDistortionImmediate();
            if (!wasRocketActive)
            {
                TriggerPickupFeedback();
            }
            ShowStatusMessage("\u52a9\u63a8\u706b\u7bad\u5df2\u751f\u6548\uff1a\u901f\u5ea6 +" + PlayerProgressState.GetRocketBoosterSpeedPercent().ToString("0") + "%");
            RefreshFlightHud();
        }

        private void UseMagnetItem()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedMagnetShield();
            if (!CanUseEquippedFlightItem(itemId, "\u8d44\u6e90\u78c1\u5438\u62a4\u7f69", magnetItemUsedThisRun))
            {
                return;
            }

            magnetItemUsedThisRun = true;
            magnetTimer = Mathf.Max(magnetTimer, itemMagnetSeconds);
            TriggerPickupFeedback();
            ShowStatusMessage("\u78c1\u5438\u62a4\u7f69\u5df2\u751f\u6548\uff1a\u5438\u9644 +" + PlayerProgressState.GetMagnetExtraMeters().ToString("0.0") + "\u7c73");
            RefreshPlayerItemEffects();
            RefreshFlightHud();
        }

        private void TriggerPickupFeedback()
        {
            characterPulseScale = pickupPulseScale;
            characterPulseTimer = feedbackPulseSeconds;
        }

        private void TriggerHitFeedback()
        {
            characterPulseScale = hitPulseScale;
            characterPulseTimer = feedbackPulseSeconds;
            hitShakeTimer = hitShakeSeconds;
        }

        private void UpdateFeedbackVisuals()
        {
            UpdateCharacterPulse();
            UpdateMessagePulse();
        }

        private void UpdateCharacterPulse()
        {
            if (character == null)
            {
                return;
            }

            float pulseProgress = 0f;
            if (characterPulseTimer > 0f && feedbackPulseSeconds > 0f)
            {
                characterPulseTimer = Mathf.Max(0f, characterPulseTimer - Time.deltaTime);
                pulseProgress = characterPulseTimer / feedbackPulseSeconds;
            }

            float scale = Mathf.Lerp(1f, characterPulseScale, pulseProgress);
            character.localScale = new Vector3(
                characterBaseScale.x * scale,
                characterBaseScale.y * scale,
                characterBaseScale.z);

            if (hitShakeTimer > 0f && hitShakeSeconds > 0f)
            {
                hitShakeTimer = Mathf.Max(0f, hitShakeTimer - Time.deltaTime);
                float shakeProgress = hitShakeTimer / hitShakeSeconds;
                Vector2 shakenPosition = character.anchoredPosition;
                shakenPosition.x += Mathf.Sin(Time.time * 95f) * hitShakeDistance * shakeProgress;
                character.anchoredPosition = ClampToAirWalls(shakenPosition);
            }
        }

        private void UpdateMessagePulse()
        {
            if (buffText == null)
            {
                return;
            }

            float pulseProgress = 0f;
            if (messagePulseTimer > 0f && feedbackPulseSeconds > 0f)
            {
                messagePulseTimer = Mathf.Max(0f, messagePulseTimer - Time.deltaTime);
                pulseProgress = messagePulseTimer / feedbackPulseSeconds;
            }

            float scale = Mathf.Lerp(1f, messagePulseScale, pulseProgress);
            buffText.rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        private void ResetFeedbackVisuals()
        {
            if (character != null)
            {
                character.localScale = characterBaseScale;
            }

            if (buffText != null)
            {
                buffText.rectTransform.localScale = Vector3.one;
            }
        }

        private bool CanUseEquippedFlightItem(ProgressItemId itemId, string itemName, bool usedThisRun)
        {
            if (state != FlightState.InFlight || isPaused)
            {
                ShowStatusMessage("\u98de\u884c\u4e2d\u624d\u80fd\u67e5\u770b\u88c5\u5907\u6548\u679c\u3002");
                return false;
            }

            if (itemId == ProgressItemId.None || !PlayerProgressState.IsEquipped(ProgressEquipSlot.ShopItem, itemId))
            {
                ShowStatusMessage("\u672a\u88c5\u5907\uff1a" + itemName);
                RefreshItemButtons();
                return false;
            }

            if (usedThisRun)
            {
                ShowStatusMessage(itemName + "\u672c\u5c40\u5df2\u4f7f\u7528");
                RefreshItemButtons();
                return false;
            }

            return true;
        }

        private void ApplyProgressVisuals()
        {
            if (characterImage != null)
            {
                characterImage.color = PlayerProgressState.GetEquippedCostumeColor();
            }
        }

        private float GetMaxStamina()
        {
            return maxStamina + PlayerProgressState.GetLauncherStaminaBonus();
        }

        private float GetCurrentSpeedMultiplier()
        {
            float speedMultiplier = PlayerProgressState.GetLauncherSpeedMultiplier();
            speedMultiplier *= PlayerProgressState.GetRocketBoosterSpeedMultiplier();
            speedMultiplier *= GetLaunchBurstMultiplier();
            speedMultiplier *= GetCurrentCloudSlowMultiplier();

            if (rocketBoostTimer > 0f)
            {
                speedMultiplier *= rocketSpeedMultiplier;
            }

            return speedMultiplier;
        }

        private float GetCurrentBackgroundSpeedMultiplier()
        {
            float speedMultiplier = PlayerProgressState.GetLauncherSpeedMultiplier();
            speedMultiplier *= PlayerProgressState.GetRocketBoosterSpeedMultiplier();
            speedMultiplier *= GetCurrentCloudSlowMultiplier();
            if (rocketBoostTimer > 0f)
            {
                speedMultiplier *= rocketSpeedMultiplier;
            }

            return speedMultiplier;
        }

        private float GetCurrentCloudSlowMultiplier()
        {
            return cloudEffectTimer > 0f ? Mathf.Clamp(cloudSlowSpeedMultiplier, 0.1f, 1f) : 1f;
        }

        private void StartLaunchBurst()
        {
            launchBurstTimer = Mathf.Max(0f, GetEffectiveLaunchBurstSeconds());
            if (launchBurstTimer > 0f)
            {
                PlayCharacterLaunchFireAnimation();
                ShowStatusMessage("\u5927\u70ae\u53d1\u5c04\uff01");
                return;
            }

            PlayCharacterIdleAnimation();
        }

        private void StartLaunchRise()
        {
            launchRiseTimer = Mathf.Max(0f, launchRiseSeconds);
            if (character != null)
            {
                Vector2 position = character.anchoredPosition;
                position.y = GetLaunchStartY();
                character.anchoredPosition = position;
            }
        }

        private float GetCurrentFlightY()
        {
            float baseFlightY;
            if (launchRiseTimer <= 0f || launchRiseSeconds <= 0f)
            {
                baseFlightY = stableFlightY;
            }
            else
            {
                float progress = 1f - Mathf.Clamp01(launchRiseTimer / launchRiseSeconds);
                progress = Mathf.SmoothStep(0f, 1f, progress);
                baseFlightY = Mathf.Lerp(GetLaunchStartY(), stableFlightY, progress);
            }

            return baseFlightY + GetRocketVisualLiftOffset();
        }

        private float GetLaunchStartY()
        {
            return preLaunchPosition.y;
        }

        private float GetRocketVisualLiftOffset()
        {
            return rocketVisualLiftOffset;
        }

        private float GetLaunchBurstMultiplier()
        {
            float effectiveLaunchBurstSeconds = GetEffectiveLaunchBurstSeconds();
            if (launchBurstTimer <= 0f || effectiveLaunchBurstSeconds <= 0f)
            {
                return 1f;
            }

            return Mathf.Lerp(1f, Mathf.Max(1f, launchBurstMaxSpeedMultiplier), GetLaunchBurstIntensity());
        }

        private float GetLaunchBurstBonusAltitudeThisFrame()
        {
            float effectiveLaunchBurstSeconds = GetEffectiveLaunchBurstSeconds();
            if (launchBurstTimer <= 0f || effectiveLaunchBurstSeconds <= 0f || launchBurstBonusDistanceKm <= 0f)
            {
                return 0f;
            }

            float duration = Mathf.Max(0.01f, effectiveLaunchBurstSeconds);
            float averageIntensity = Mathf.Max(0.01f, GetLaunchBurstAverageIntensity());
            return launchBurstBonusDistanceKm * GetLaunchBurstIntensity() * Time.deltaTime / duration / averageIntensity;
        }

        private float GetLaunchBurstIntensity()
        {
            float effectiveLaunchBurstSeconds = Mathf.Max(0.01f, GetEffectiveLaunchBurstSeconds());
            float normalizedElapsed = 1f - Mathf.Clamp01(launchBurstTimer / effectiveLaunchBurstSeconds);
            float rawIntensity = launchBurstEase != null ? Mathf.Clamp01(launchBurstEase.Evaluate(normalizedElapsed)) : 1f - normalizedElapsed;
            return Mathf.SmoothStep(0f, 1f, rawIntensity);
        }

        private float GetEffectiveLaunchBurstSeconds()
        {
            return Mathf.Max(0f, launchBurstSeconds + PlayerProgressState.GetLauncherLaunchBurstBonusSeconds());
        }

        private float GetLaunchBurstAverageIntensity()
        {
            const int SampleCount = 12;
            float total = 0f;
            for (int i = 0; i <= SampleCount; i++)
            {
                float normalizedTime = i / (float)SampleCount;
                float rawIntensity = launchBurstEase != null ? Mathf.Clamp01(launchBurstEase.Evaluate(normalizedTime)) : 1f - normalizedTime;
                total += Mathf.SmoothStep(0f, 1f, rawIntensity);
            }

            return total / (SampleCount + 1);
        }

        private float GetStarCollectDistance()
        {
            float passiveMagnetDistance = itemMagnetExtraDistance * Mathf.Clamp01(PlayerProgressState.GetMagnetExtraMeters() / 4.5f);
            float activeMagnetDistance = magnetTimer > 0f ? itemMagnetExtraDistance : 0f;
            return starCollectDistance + passiveMagnetDistance + activeMagnetDistance;
        }

        private void ApplyActiveMagnetAttraction(RectTransform star)
        {
            if (magnetTimer <= 0f || star == null || character == null)
            {
                return;
            }

            RectTransform starParent = star.parent as RectTransform;
            if (starParent == null)
            {
                return;
            }

            float attractRadius = GetStarCollectDistance() * Mathf.Max(1f, activeMagnetAttractRadiusMultiplier);
            if (!TryGetAnchoredPositionInParent(starParent, character.TransformPoint(character.rect.center), out Vector2 characterPosition))
            {
                return;
            }

            float distance = Vector2.Distance(star.anchoredPosition, characterPosition);
            if (distance > attractRadius)
            {
                return;
            }

            float speedScale = 1f - Mathf.Clamp01(distance / Mathf.Max(1f, attractRadius));
            float speed = Mathf.Max(0f, activeMagnetAttractSpeed) * Mathf.Lerp(0.55f, 1.35f, speedScale);
            star.anchoredPosition = Vector2.MoveTowards(star.anchoredPosition, characterPosition, speed * Time.deltaTime);
        }

        private static bool TryGetAnchoredPositionInParent(RectTransform parent, Vector3 worldPosition, out Vector2 anchoredPosition)
        {
            anchoredPosition = Vector2.zero;
            if (parent == null)
            {
                return false;
            }

            Vector3 localPosition = parent.InverseTransformPoint(worldPosition);
            anchoredPosition = new Vector2(localPosition.x, localPosition.y);
            return true;
        }

        private void RefreshItemButtons()
        {
            RefreshItemButton(balloonItemButton, balloonItemText, "\u62a4\u76fe", PlayerProgressState.GetEquippedObstacleShield(), GetShieldButtonEffectText(), shieldItemUsedThisRun);
            RefreshItemButton(rocketItemButton, rocketItemText, "\u706b\u7bad", PlayerProgressState.GetEquippedRocketBooster(), GetRocketBoosterButtonEffectText(), rocketItemUsedThisRun);
            RefreshItemButton(magnetItemButton, magnetItemText, "\u78c1\u5438", PlayerProgressState.GetEquippedMagnetShield(), GetMagnetButtonEffectText(), magnetItemUsedThisRun);
        }

        private void ResolvePlayerItemEffects()
        {
            if (character == null)
            {
                return;
            }

            if (magnetEffectImage == null)
            {
                Transform magnetEffect = character.Find("Effect_MagnetShield");
                magnetEffectImage = magnetEffect != null ? magnetEffect.GetComponent<Image>() : null;
            }

            if (shieldEffectImage == null)
            {
                Transform shieldEffect = character.Find("Effect_ObstacleShield");
                shieldEffectImage = shieldEffect != null ? shieldEffect.GetComponent<Image>() : null;
            }

            SetEffectRaycastTarget(magnetEffectImage);
            SetEffectRaycastTarget(shieldEffectImage);
        }

        private void RefreshPlayerItemEffects()
        {
            ResolvePlayerItemEffects();
            SetEffectVisible(magnetEffectImage, state == FlightState.InFlight && magnetTimer > 0f);
            SetEffectVisible(shieldEffectImage, state == FlightState.InFlight && shieldBlocksRemaining > 0);
        }

        private void UpdatePlayerItemEffectPulse()
        {
            float duration = Mathf.Max(0.1f, itemEffectPulseSeconds);
            float pulse = (Mathf.Sin(Time.time * Mathf.PI * 2f / duration) + 1f) * 0.5f;
            float minAlpha = Mathf.Clamp01(Mathf.Min(itemEffectPulseMinAlpha, itemEffectPulseMaxAlpha));
            float maxAlpha = Mathf.Clamp01(Mathf.Max(itemEffectPulseMinAlpha, itemEffectPulseMaxAlpha));
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, Mathf.SmoothStep(0f, 1f, pulse));

            SetEffectAlpha(magnetEffectImage, alpha);
            SetEffectAlpha(shieldEffectImage, alpha);
        }

        private void UpdateAirflowEffect()
        {
            if (airflowEffect == null)
            {
                return;
            }

            bool visible = state == FlightState.InFlight && !isPaused;
            float boostAmount = rocketBoostTimer > 0f ? 1f : GetLaunchBurstIntensity();
            airflowEffect.SetFlightState(visible, boostAmount);
        }

        private void UpdateCharacterContactEffect()
        {
            if (characterContactEffect == null && character != null)
            {
                characterContactEffect = character.GetComponentInChildren<FlightCharacterContactEffect>(true);
            }

            if (characterContactEffect == null)
            {
                return;
            }

            bool flying = state == FlightState.InFlight && !isPaused;
            characterContactEffect.SetRocketGlow(flying && rocketBoostTimer > 0f);
            characterContactEffect.SetCloudOverlay(flying && cloudEffectTimer > 0f && rocketBoostTimer <= 0f);
        }

        private void ResetContactEffects()
        {
            if (collisionBurstEffect != null)
            {
                collisionBurstEffect.Clear();
            }

            if (characterContactEffect != null)
            {
                characterContactEffect.ResetEffect();
            }
        }

        private void UpdateSpeedBlurEffect()
        {
            if (speedBlurCanvasGroup == null)
            {
                return;
            }

            bool speedBlurDisabled = disableSpeedBlurOnMobile && Application.isMobilePlatform;
            if (speedBlurDisabled)
            {
                currentSpeedBlurStrength = 0f;
                currentBoostVisualIntensity = 0f;
            }

            if (!speedBlurDisabled)
            {
                ResolveSpeedBlurMaterial();
            }

            bool flying = state == FlightState.InFlight && !isPaused;
            float cloudTarget = flying && cloudEffectTimer > 0f && rocketBoostTimer <= 0f ? 1f : 0f;
            float cloudChangeSpeed = cloudTarget > currentCloudVisualIntensity
                ? Mathf.Max(0.01f, cloudDistortionAttackSpeed)
                : Mathf.Max(0.01f, cloudDistortionReleaseSpeed);
            currentCloudVisualIntensity = Mathf.MoveTowards(
                currentCloudVisualIntensity,
                cloudTarget,
                cloudChangeSpeed * Time.unscaledDeltaTime);

            float boostTarget = rocketBoostTimer > 0f ? 1f : GetLaunchBurstIntensity();
            if (cloudTarget > 0f)
            {
                boostTarget = 0f;
            }

            boostTarget = flying ? Mathf.SmoothStep(0f, 1f, boostTarget) : 0f;
            float boostChangeSpeed = boostTarget > currentBoostVisualIntensity
                ? Mathf.Max(0.01f, speedBlurAttackSpeed)
                : Mathf.Max(0.01f, speedBlurReleaseSpeed);
            currentBoostVisualIntensity = Mathf.MoveTowards(
                currentBoostVisualIntensity,
                boostTarget,
                boostChangeSpeed * Time.unscaledDeltaTime);

            float normalStrength = flying && !speedBlurDisabled ? Mathf.Max(0f, normalSpeedLineStrength) : 0f;
            float normalAlpha = flying && !speedBlurDisabled ? Mathf.Clamp01(normalSpeedLineAlpha) : 0f;
            float speedLineVisibility = cloudTarget > 0f ? 0f : 1f - currentCloudVisualIntensity;
            float speedTargetStrength = Mathf.Lerp(normalStrength, Mathf.Max(normalStrength, speedBlurStrength), currentBoostVisualIntensity);
            float speedTargetAlpha = Mathf.Lerp(normalAlpha, Mathf.Max(normalAlpha, Mathf.Clamp01(speedBlurMaxAlpha)), currentBoostVisualIntensity);
            float targetStrength = speedTargetStrength * speedLineVisibility;
            float targetAlpha = speedTargetAlpha * speedLineVisibility;
            float visualChangeSpeed = targetStrength > currentSpeedBlurStrength
                ? Mathf.Max(0.01f, speedBlurAttackSpeed)
                : Mathf.Max(0.01f, speedBlurReleaseSpeed);
            currentSpeedBlurStrength = Mathf.MoveTowards(
                currentSpeedBlurStrength,
                targetStrength,
                Mathf.Max(0.0001f, speedBlurStrength) * visualChangeSpeed * Time.unscaledDeltaTime);

            if (speedBlurRuntimeMaterial != null)
            {
                speedBlurRuntimeMaterial.SetFloat(BlurStrengthShaderId, currentSpeedBlurStrength);
                speedBlurRuntimeMaterial.SetFloat(SampleCountShaderId, Mathf.Clamp(speedBlurSampleCount, 1, 16));
                speedBlurRuntimeMaterial.SetFloat(BoostAmountShaderId, currentBoostVisualIntensity);
                speedBlurRuntimeMaterial.SetFloat(CloudAmountShaderId, currentCloudVisualIntensity);
            }

            float alphaChangeSpeed = targetAlpha > speedBlurCanvasGroup.alpha
                ? Mathf.Max(0.01f, speedBlurAttackSpeed)
                : Mathf.Max(0.01f, speedBlurReleaseSpeed);
            speedBlurCanvasGroup.alpha = Mathf.MoveTowards(
                speedBlurCanvasGroup.alpha,
                targetAlpha,
                alphaChangeSpeed * Time.unscaledDeltaTime);
            if (cloudTarget > 0f)
            {
                speedBlurCanvasGroup.alpha = 0f;
            }

            UpdateFlightVisualTransforms();

            bool visible = !speedBlurDisabled && speedBlurCanvasGroup.alpha > 0.001f;
            if (speedBlurCanvasGroup.gameObject.activeSelf != visible)
            {
                speedBlurCanvasGroup.gameObject.SetActive(visible);
            }

            speedBlurCanvasGroup.blocksRaycasts = false;
            speedBlurCanvasGroup.interactable = false;
        }

        private void CaptureSpeedBlurBaseScale()
        {
            if (playArea == null || hasSpeedBlurBaseScale)
            {
                return;
            }

            speedBlurBaseScale = playArea.localScale;
            speedBlurBaseAnchoredPosition = playArea.anchoredPosition;
            speedBlurBaseRotation = playArea.localRotation;
            hasSpeedBlurBaseScale = true;
        }

        private void CaptureCloudBackgroundBaseTransform()
        {
            if (cloudDistortionTarget == null && backgroundController != null)
            {
                cloudDistortionTarget = backgroundController.transform as RectTransform;
            }

            if (cloudDistortionTarget == null || hasCloudBackgroundBaseTransform)
            {
                return;
            }

            cloudBackgroundBaseScale = cloudDistortionTarget.localScale;
            cloudBackgroundBaseAnchoredPosition = cloudDistortionTarget.anchoredPosition;
            cloudBackgroundBaseRotation = cloudDistortionTarget.localRotation;
            hasCloudBackgroundBaseTransform = true;
        }

        private void CaptureCloudGameplayBaseTransforms()
        {
            if (cloudGameplayDistortionTargets == null || cloudGameplayDistortionTargets.Length == 0)
            {
                return;
            }

            if (cloudGameplayBaseScales != null && cloudGameplayBaseScales.Length == cloudGameplayDistortionTargets.Length)
            {
                return;
            }

            int targetCount = cloudGameplayDistortionTargets.Length;
            cloudGameplayBaseScales = new Vector3[targetCount];
            cloudGameplayBaseRotations = new Quaternion[targetCount];

            for (int i = 0; i < targetCount; i++)
            {
                RectTransform target = cloudGameplayDistortionTargets[i];
                if (target == null)
                {
                    continue;
                }

                cloudGameplayBaseScales[i] = target.localScale;
                cloudGameplayBaseRotations[i] = target.localRotation;
            }
        }

        private void UpdateFlightVisualTransforms()
        {
            CaptureSpeedBlurBaseScale();
            CaptureCloudBackgroundBaseTransform();
            CaptureCloudGameplayBaseTransforms();

            if (playArea != null && hasSpeedBlurBaseScale)
            {
                playArea.localScale = speedBlurBaseScale;
                playArea.anchoredPosition = speedBlurBaseAnchoredPosition;
                playArea.localRotation = speedBlurBaseRotation;
            }

            if (cloudDistortionTarget == null || !hasCloudBackgroundBaseTransform)
            {
                return;
            }

            float cloudWave = Mathf.Sin(Time.unscaledTime * 7.2f);
            float cloudWaveSecondary = Mathf.Sin(Time.unscaledTime * 4.9f + 1.4f);
            float safeOverscan = Mathf.Max(1f, cloudBackgroundOverscan);
            float cloudXScale = Mathf.Max(0f, cloudBackgroundDistortion.x) * cloudWave * currentCloudVisualIntensity;
            float cloudYScale = Mathf.Max(0f, cloudBackgroundDistortion.y) * cloudWaveSecondary * currentCloudVisualIntensity;
            float overscan = Mathf.Lerp(1f, safeOverscan, currentCloudVisualIntensity);

            cloudDistortionTarget.localScale = new Vector3(
                cloudBackgroundBaseScale.x * overscan * (1f + cloudXScale),
                cloudBackgroundBaseScale.y * overscan * (1f - cloudYScale),
                cloudBackgroundBaseScale.z);
            cloudDistortionTarget.anchoredPosition = cloudBackgroundBaseAnchoredPosition + new Vector2(
                cloudWaveSecondary * Mathf.Max(0f, cloudBackgroundDrift) * currentCloudVisualIntensity,
                cloudWave * Mathf.Max(0f, cloudBackgroundDrift) * 0.35f * currentCloudVisualIntensity);
            cloudDistortionTarget.localRotation = cloudBackgroundBaseRotation * Quaternion.Euler(
                0f,
                0f,
                cloudWave * Mathf.Max(0f, cloudBackgroundRotation) * currentCloudVisualIntensity);

            if (cloudGameplayDistortionTargets == null || cloudGameplayBaseScales == null)
            {
                return;
            }

            float gameplayScaleX = 1f + cloudXScale * 0.55f;
            float gameplayScaleY = 1f - cloudYScale * 0.55f;
            float gameplayRotation = cloudWave * Mathf.Max(0f, cloudBackgroundRotation) * currentCloudVisualIntensity;
            for (int i = 0; i < cloudGameplayDistortionTargets.Length; i++)
            {
                RectTransform target = cloudGameplayDistortionTargets[i];
                if (target == null)
                {
                    continue;
                }

                Vector3 baseScale = cloudGameplayBaseScales[i];
                target.localScale = new Vector3(
                    baseScale.x * gameplayScaleX,
                    baseScale.y * gameplayScaleY,
                    baseScale.z);
                target.localRotation = cloudGameplayBaseRotations[i] * Quaternion.Euler(0f, 0f, gameplayRotation);
            }
        }

        private void ClearCloudDistortionImmediate()
        {
            currentCloudVisualIntensity = 0f;
            if (speedBlurRuntimeMaterial != null)
            {
                speedBlurRuntimeMaterial.SetFloat(CloudAmountShaderId, 0f);
            }

            UpdateFlightVisualTransforms();
        }

        private void ResetSpeedBlurVisuals()
        {
            currentSpeedBlurStrength = 0f;
            currentBoostVisualIntensity = 0f;
            currentCloudVisualIntensity = 0f;

            if (speedBlurCanvasGroup != null)
            {
                speedBlurCanvasGroup.alpha = 0f;
                speedBlurCanvasGroup.blocksRaycasts = false;
                speedBlurCanvasGroup.interactable = false;
            }

            if (speedBlurRuntimeMaterial != null)
            {
                speedBlurRuntimeMaterial.SetFloat(BlurStrengthShaderId, 0f);
                speedBlurRuntimeMaterial.SetFloat(BoostAmountShaderId, 0f);
                speedBlurRuntimeMaterial.SetFloat(CloudAmountShaderId, 0f);
            }

            if (playArea != null && hasSpeedBlurBaseScale)
            {
                playArea.localScale = speedBlurBaseScale;
                playArea.anchoredPosition = speedBlurBaseAnchoredPosition;
                playArea.localRotation = speedBlurBaseRotation;
            }

            if (cloudDistortionTarget != null && hasCloudBackgroundBaseTransform)
            {
                cloudDistortionTarget.localScale = cloudBackgroundBaseScale;
                cloudDistortionTarget.anchoredPosition = cloudBackgroundBaseAnchoredPosition;
                cloudDistortionTarget.localRotation = cloudBackgroundBaseRotation;
            }

            if (cloudGameplayDistortionTargets != null && cloudGameplayBaseScales != null)
            {
                for (int i = 0; i < cloudGameplayDistortionTargets.Length; i++)
                {
                    RectTransform target = cloudGameplayDistortionTargets[i];
                    if (target == null)
                    {
                        continue;
                    }

                    target.localScale = cloudGameplayBaseScales[i];
                    target.localRotation = cloudGameplayBaseRotations[i];
                }
            }
        }

        private void ApplyMobileFlightPerformanceSettings()
        {
            if (!Application.isMobilePlatform || mobileFrameRateApplied)
            {
                return;
            }

            previousTargetFrameRate = Application.targetFrameRate;
            Application.targetFrameRate = Mathf.Max(30, mobileTargetFrameRate);
            mobileFrameRateApplied = true;
        }

        private void RestoreMobileFlightPerformanceSettings()
        {
            if (!mobileFrameRateApplied)
            {
                return;
            }

            Application.targetFrameRate = previousTargetFrameRate;
            mobileFrameRateApplied = false;
        }

        private void ResolveSpeedBlurMaterial()
        {
            if (speedBlurImage == null && speedBlurCanvasGroup != null)
            {
                speedBlurImage = speedBlurCanvasGroup.GetComponent<Image>();
            }

            if (speedBlurRuntimeMaterial != null || speedBlurImage == null || speedBlurImage.material == null)
            {
                return;
            }

            speedBlurRuntimeMaterial = Instantiate(speedBlurImage.material);
            speedBlurImage.material = speedBlurRuntimeMaterial;
        }

        private static void SetEffectVisible(Image image, bool visible)
        {
            if (image != null && image.gameObject.activeSelf != visible)
            {
                image.gameObject.SetActive(visible);
            }
        }

        private static void SetEffectAlpha(Image image, float alpha)
        {
            if (image == null || !image.gameObject.activeSelf)
            {
                return;
            }

            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }

        private static void SetEffectRaycastTarget(Image image)
        {
            if (image != null)
            {
                image.raycastTarget = false;
            }
        }

        private void RefreshItemButton(Button button, TMP_Text label, string itemName, ProgressItemId itemId, string effectText, bool usedThisRun)
        {
            bool equipped = itemId != ProgressItemId.None && PlayerProgressState.IsEquipped(ProgressEquipSlot.ShopItem, itemId);
            bool visible = state == FlightState.InFlight && !isPaused && equipped && !usedThisRun;

            if (label != null)
            {
                label.text = itemName + "\n" + effectText;
                ApplyFlightHudFont(label);
            }

            if (button != null)
            {
                button.gameObject.SetActive(visible);
                button.interactable = visible;
            }
        }

        private void UpdateRocketVisualLiftOffset()
        {
            float height = Mathf.Max(0f, rocketVisualLiftHeight);
            if (height <= 0f)
            {
                rocketVisualLiftOffset = 0f;
                return;
            }

            float returnSeconds = Mathf.Max(0.01f, rocketVisualReturnSeconds);
            bool returning = rocketBoostTimer > 0f && rocketBoostTimer < returnSeconds;
            float targetOffset = rocketBoostTimer > 0f && !returning ? height : 0f;
            float seconds = targetOffset > rocketVisualLiftOffset
                ? Mathf.Max(0.01f, rocketVisualLiftInSeconds)
                : returnSeconds;
            float speed = height / seconds;
            rocketVisualLiftOffset = Mathf.MoveTowards(rocketVisualLiftOffset, targetOffset, speed * Time.deltaTime);
        }

        private static string GetEquippedFlightItemShortText(string label, ProgressItemId itemId)
        {
            int level = PlayerProgressState.GetItemLevel(itemId);
            return level > 0 ? label + "Lv." + level : label + "\u672a\u88c5";
        }

        private static string GetRocketBoosterButtonEffectText()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedRocketBooster();
            int level = PlayerProgressState.GetItemLevel(itemId);
            return level > 0 ? "Lv." + level + " +" + PlayerProgressState.GetRocketBoosterSpeedPercent().ToString("0") + "%" : "\u672a\u88c5\u5907";
        }

        private static string GetMagnetButtonEffectText()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedMagnetShield();
            int level = PlayerProgressState.GetItemLevel(itemId);
            return level > 0 ? "Lv." + level + " +" + PlayerProgressState.GetMagnetExtraMeters().ToString("0.0") + "m" : "\u672a\u88c5\u5907";
        }

        private string GetShieldButtonEffectText()
        {
            ProgressItemId itemId = PlayerProgressState.GetEquippedObstacleShield();
            int level = PlayerProgressState.GetItemLevel(itemId);
            int maxBlocks = PlayerProgressState.GetShieldBlocksPerRun();
            return level > 0 ? "Lv." + level + " " + shieldBlocksRemaining + "/" + maxBlocks : "\u672a\u88c5\u5907";
        }

        private static GameObject FindAncestorGameObject(Transform start, string objectName)
        {
            Transform current = start;
            while (current != null)
            {
                if (current.name == objectName)
                {
                    return current.gameObject;
                }

                current = current.parent;
            }

            return null;
        }

        private void ApplyFlightHudFont(TMP_Text text)
        {
            if (text == null || !IsFlightHudFontUsable())
            {
                return;
            }

            try
            {
                if (flightHudFontAsset.atlasPopulationMode == AtlasPopulationMode.Dynamic && !string.IsNullOrEmpty(text.text))
                {
                    flightHudFontAsset.TryAddCharacters(text.text, out _);
                }
            }
            catch (System.Exception)
            {
                return;
            }

            text.font = flightHudFontAsset;
            text.fontSharedMaterial = flightHudFontAsset.material;
            text.characterSpacing = 0f;
            text.wordSpacing = 0f;
            text.lineSpacing = 0f;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.SetAllDirty();
            text.ForceMeshUpdate(true, true);
        }

        private void ApplyFlightHudFontToChildren(GameObject root)
        {
            if (root == null || !IsFlightHudFontUsable())
            {
                return;
            }

            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                ApplyFlightHudFont(texts[i]);
            }
        }

        private bool IsFlightHudFontUsable()
        {
            return flightHudFontAsset != null
                && flightHudFontAsset.material != null
                && flightHudFontAsset.atlasTextures != null
                && flightHudFontAsset.atlasTextures.Length > 0
                && flightHudFontAsset.atlasTextures[0] != null;
        }

        private void DestroyStarAt(int index)
        {
            RectTransform star = activeStars[index];
            activeStars.RemoveAt(index);

            if (star != null)
            {
                Destroy(star.gameObject);
            }
        }

        private void ClearStars()
        {
            for (int i = activeStars.Count - 1; i >= 0; i--)
            {
                RectTransform star = activeStars[i];
                if (star != null)
                {
                    Destroy(star.gameObject);
                }
            }

            activeStars.Clear();
        }

        private void DestroyFlightEntityAt(int index)
        {
            FlightEntity entity = activeEntities[index];
            activeEntities.RemoveAt(index);

            if (entity.RectTransform != null)
            {
                Destroy(entity.RectTransform.gameObject);
            }
        }

        private void ClearFlightEntities()
        {
            for (int i = activeEntities.Count - 1; i >= 0; i--)
            {
                FlightEntity entity = activeEntities[i];
                if (entity.RectTransform != null)
                {
                    Destroy(entity.RectTransform.gameObject);
                }
            }

            activeEntities.Clear();
        }

        private void CaptureStartPosition()
        {
            if (hasStartPosition || character == null)
            {
                return;
            }

            if (capturePreLaunchLayoutFromScene)
            {
                preLaunchPosition = character.anchoredPosition;
                preLaunchScale = character.localScale;
            }

            startPosition = preLaunchPosition;
            characterBaseScale = preLaunchScale;
            hasStartPosition = true;
        }

        private void ApplyPreLaunchCharacterLayout()
        {
            if (character == null)
            {
                return;
            }

            character.anchoredPosition = preLaunchPosition;
            characterBaseScale = preLaunchScale;
            character.localScale = preLaunchScale;
        }

        private void ApplyInFlightCharacterScale()
        {
            if (character == null)
            {
                return;
            }

            characterBaseScale = inFlightScale;
            character.localScale = inFlightScale;
        }

        private void CaptureBackgroundStartPositions()
        {
            if (scrollingBackgrounds == null)
            {
                backgroundStartPositions = null;
                return;
            }

            backgroundStartPositions = new Vector2[scrollingBackgrounds.Length];
            for (int i = 0; i < scrollingBackgrounds.Length; i++)
            {
                backgroundStartPositions[i] = scrollingBackgrounds[i] == null
                    ? Vector2.zero
                    : scrollingBackgrounds[i].anchoredPosition;
            }
        }

        private void ResetBackgroundPositions()
        {
            if (scrollingBackgrounds == null || backgroundStartPositions == null)
            {
                return;
            }

            int count = Mathf.Min(scrollingBackgrounds.Length, backgroundStartPositions.Length);
            for (int i = 0; i < count; i++)
            {
                if (scrollingBackgrounds[i] != null)
                {
                    scrollingBackgrounds[i].anchoredPosition = backgroundStartPositions[i];
                }
            }
        }
    }
}

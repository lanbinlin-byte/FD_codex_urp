using System;
using UnityEngine;

namespace FlightDreamer.Flight
{
    [Serializable]
    public class FlightBackgroundOverlayRule
    {
        [SerializeField] private string ruleName;
        [SerializeField] private FlightBackgroundLayer layer;
        [SerializeField] private Sprite sprite;
        [SerializeField] private string[] stageNameKeywords;
        [SerializeField] private float scrollSpeedMultiplier = 2.2f;
        [SerializeField] private float appearDelaySeconds;

        public FlightBackgroundLayer Layer => layer;
        public Sprite Sprite => sprite;
        public float ScrollSpeedMultiplier => Mathf.Max(0f, scrollSpeedMultiplier);
        public float AppearDelaySeconds => Mathf.Max(0f, appearDelaySeconds);

        public bool MatchesStage(FlightStageData stage)
        {
            if (stage == null || stageNameKeywords == null || stageNameKeywords.Length == 0)
            {
                return false;
            }

            string stageName = stage.StageName;
            if (string.IsNullOrEmpty(stageName))
            {
                return false;
            }

            for (int i = 0; i < stageNameKeywords.Length; i++)
            {
                string keyword = stageNameKeywords[i];
                if (!string.IsNullOrEmpty(keyword) && stageName.Contains(keyword))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public class FlightBackgroundController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FlightStageManager stageManager;
        [SerializeField] private FlightBackgroundLayer currentBackground;
        [SerializeField] private FlightBackgroundLayer nextBackground;
        [SerializeField] private FlightIntroBackgroundController introBackground;
        [SerializeField] private FlightBackgroundOverlayRule[] overlayRules;

        [Header("Intro Background")]
        [SerializeField] private bool useIntroBackground = true;

        [Header("Scroll")]
        [SerializeField] private float baseScrollSpeed = 45f;
        [SerializeField] private bool useFlightSpeedMultiplier = true;

        [Header("Transition")]
        [SerializeField] private float transitionSeconds = 2.4f;
        [SerializeField] private float landingReverseScrollMultiplier = 0.5f;
        [SerializeField] private bool prewarmStageBackgroundDuringIntro = true;
        [SerializeField] private float introFadeOutSeconds = 0.35f;
        [SerializeField, Range(0f, 1f)] private float introStageBackgroundFadeStartProgress = 0.5f;
        [SerializeField, Range(0f, 1f)] private float introStageBackgroundFadeEndProgress = 1f;

        [Header("Launch Burst Scroll")]
        [SerializeField] private bool overrideLaunchBurstScroll = true;
        [SerializeField] private float launchBurstScrollSecondsOverride = 8f;
        [SerializeField] private float launchBurstScrollMaxMultiplierOverride = 15f;
        [SerializeField] private AnimationCurve launchBurstScrollEaseOverride = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f),
            new Keyframe(0.65f, 1f, 0f, 0f),
            new Keyframe(1f, 0f, -2f, 0f));

        [Header("Runtime Debug")]
        [SerializeField] private float debugCurrentScrollMultiplier = 1f;
        [SerializeField] private float debugLaunchBurstRemainingSeconds;

        private FlightStageData activeStage;
        private float flightSpeedMultiplier = 1f;
        private float launchBurstScrollTimer;
        private float launchBurstScrollSeconds;
        private float launchBurstScrollMaxMultiplier = 1f;
        private AnimationCurve launchBurstScrollEase;
        private bool hasPendingLaunchBurstScroll;
        private float transitionTimer;
        private float stageRevealTimer;
        private float overlayStageTimer;
        private bool isTransitioning;
        private bool isRevealingStage;
        private bool scrollingEnabled;
        private bool reverseScrollEnabled;
        private bool waitingForIntroFire;
        private bool stageBackgroundSuppressed;

        public bool IsLaunchIntroActive => waitingForIntroFire;

        private void Awake()
        {
            ResolveReferences();
            ApplyInitialStage();
        }

        private void OnEnable()
        {
            ResolveReferences();
            SubscribeToStageManager();
            ApplyInitialStage();
        }

        private void OnDisable()
        {
            if (stageManager != null)
            {
                stageManager.OnStageChanged -= HandleStageChanged;
            }
        }

        private void Update()
        {
            UpdateIntroBackground();
            UpdateIntroStageBackgroundReveal();
            UpdateOverlayStageTimer();
            UpdateStageReveal();
            UpdateTransition();
            UpdateScroll();
        }

        public void SetStageManager(FlightStageManager manager)
        {
            if (stageManager == manager)
            {
                return;
            }

            if (stageManager != null)
            {
                stageManager.OnStageChanged -= HandleStageChanged;
            }

            stageManager = manager;
            SubscribeToStageManager();
            ApplyInitialStage();
        }

        public void SetScrollingEnabled(bool enabled)
        {
            scrollingEnabled = enabled;
        }

        public void SetReverseScrollEnabled(bool enabled)
        {
            reverseScrollEnabled = enabled;
        }

        public void SetFlightSpeedMultiplier(float multiplier)
        {
            flightSpeedMultiplier = Mathf.Max(0f, multiplier);
        }

        public void StartLaunchBurstScroll(float seconds, float maxMultiplier, AnimationCurve ease)
        {
            float configuredSeconds = overrideLaunchBurstScroll && launchBurstScrollSecondsOverride > 0f ? launchBurstScrollSecondsOverride : seconds;
            float configuredMultiplier = overrideLaunchBurstScroll ? launchBurstScrollMaxMultiplierOverride : maxMultiplier;
            AnimationCurve configuredEase = overrideLaunchBurstScroll && launchBurstScrollEaseOverride != null ? launchBurstScrollEaseOverride : ease;

            launchBurstScrollSeconds = Mathf.Max(0f, configuredSeconds);
            launchBurstScrollTimer = 0f;
            launchBurstScrollMaxMultiplier = Mathf.Max(1f, configuredMultiplier);
            launchBurstScrollEase = configuredEase;
            hasPendingLaunchBurstScroll = launchBurstScrollSeconds > 0f;
            debugLaunchBurstRemainingSeconds = launchBurstScrollTimer;
        }

        public void ResetToPreLaunchBackground()
        {
            ResolveReferences();
            waitingForIntroFire = false;
            isTransitioning = false;
            isRevealingStage = false;
            reverseScrollEnabled = false;
            launchBurstScrollTimer = 0f;
            hasPendingLaunchBurstScroll = false;
            overlayStageTimer = 0f;
            EnsureActiveStageSprite();

            if (useIntroBackground && introBackground != null)
            {
                stageBackgroundSuppressed = true;
                SetStageBackgroundVisible(false);
                HideOverlayLayers();
                introBackground.ShowIdle();
                return;
            }

            stageBackgroundSuppressed = false;
            SetStageBackgroundVisible(true);
            RefreshOverlayLayers(activeStage, true);
        }

        public void PlayLaunchIntro()
        {
            ResolveReferences();
            EnsureActiveStageSprite();
            overlayStageTimer = 0f;

            if (useIntroBackground && introBackground != null)
            {
                stageBackgroundSuppressed = true;
                waitingForIntroFire = true;
                SetStageBackgroundVisible(false);
                HideOverlayLayers();
                introBackground.PlayFire();
                return;
            }

            stageBackgroundSuppressed = false;
            BeginPendingLaunchBurstScroll();
            ShowStageBackgroundImmediately();
        }

        private void ResolveReferences()
        {
            if (stageManager == null)
            {
                stageManager = GetComponentInParent<FlightStageManager>();
            }

            if (currentBackground == null)
            {
                Transform child = transform.Find("CurrentBackground");
                currentBackground = child != null ? child.GetComponent<FlightBackgroundLayer>() : null;
            }

            if (nextBackground == null)
            {
                Transform child = transform.Find("NextBackground");
                nextBackground = child != null ? child.GetComponent<FlightBackgroundLayer>() : null;
            }

            if (introBackground == null)
            {
                introBackground = GetComponentInChildren<FlightIntroBackgroundController>(true);
            }
        }

        private void SubscribeToStageManager()
        {
            if (stageManager != null)
            {
                stageManager.OnStageChanged -= HandleStageChanged;
                stageManager.OnStageChanged += HandleStageChanged;
            }
        }

        private void ApplyInitialStage()
        {
            if (stageManager == null)
            {
                return;
            }

            if (activeStage != null)
            {
                return;
            }

            activeStage = stageManager.CurrentStage;
            Sprite sprite = activeStage != null ? activeStage.BackgroundSprite : null;
            if (currentBackground != null)
            {
                currentBackground.SetSprite(sprite);
                currentBackground.SetAlpha(1f);
                currentBackground.ResetLoop();
            }

            if (nextBackground != null)
            {
                nextBackground.SetSprite(null);
                nextBackground.SetAlpha(0f);
                nextBackground.ResetLoop();
            }
        }

        private void EnsureActiveStageSprite()
        {
            if (stageManager == null)
            {
                return;
            }

            FlightStageData stage = stageManager.CurrentStage;
            if (stage == null)
            {
                return;
            }

            activeStage = stage;
            Sprite sprite = activeStage.BackgroundSprite;
            if (currentBackground != null && currentBackground.CurrentSprite != sprite)
            {
                currentBackground.SetSprite(sprite);
                currentBackground.ResetLoop();
            }

            if (nextBackground != null)
            {
                nextBackground.SetAlpha(0f);
            }
        }

        private void HandleStageChanged(FlightStageData nextStage)
        {
            if (nextStage == null || ReferenceEquals(nextStage, activeStage))
            {
                return;
            }

            Sprite nextSprite = nextStage.BackgroundSprite;
            if (stageBackgroundSuppressed)
            {
                activeStage = nextStage;
                isTransitioning = false;
                overlayStageTimer = 0f;
                HideOverlayLayers();
                if (currentBackground != null)
                {
                    currentBackground.SetSprite(nextSprite);
                    currentBackground.SetAlpha(0f);
                    currentBackground.ResetLoop();
                }

                if (nextBackground != null)
                {
                    nextBackground.SetAlpha(0f);
                }

                return;
            }

            if (currentBackground == null || nextBackground == null || nextSprite == currentBackground.CurrentSprite)
            {
                activeStage = nextStage;
                if (currentBackground != null)
                {
                    currentBackground.SetSprite(nextSprite);
                    currentBackground.SetAlpha(1f);
                    currentBackground.ResetLoop();
                }

                RefreshOverlayLayers(activeStage, true);
                return;
            }

            activeStage = nextStage;
            overlayStageTimer = 0f;
            RefreshOverlayLayers(activeStage, true);
            nextBackground.SetSprite(nextSprite);
            nextBackground.SetAlpha(0f);
            nextBackground.ResetLoop();
            transitionTimer = 0f;
            isTransitioning = true;
        }

        private void UpdateTransition()
        {
            if (stageBackgroundSuppressed)
            {
                return;
            }

            if (!isTransitioning || currentBackground == null || nextBackground == null)
            {
                return;
            }

            transitionTimer += Time.deltaTime;
            float duration = Mathf.Max(0.01f, transitionSeconds);
            float progress = Mathf.Clamp01(transitionTimer / duration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
            currentBackground.SetAlpha(1f - easedProgress);
            nextBackground.SetAlpha(easedProgress);

            if (progress < 1f)
            {
                return;
            }

            currentBackground.SetSprite(nextBackground.CurrentSprite);
            currentBackground.CopyLoopOffsetFrom(nextBackground);
            currentBackground.SetAlpha(1f);
            nextBackground.SetAlpha(0f);
            isTransitioning = false;
        }

        private void UpdateScroll()
        {
            if (!scrollingEnabled)
            {
                return;
            }

            bool prewarmingIntro = waitingForIntroFire && prewarmStageBackgroundDuringIntro;
            if (stageBackgroundSuppressed && !prewarmingIntro)
            {
                return;
            }

            if (waitingForIntroFire && !prewarmingIntro)
            {
                return;
            }

            if (!waitingForIntroFire)
            {
                UpdateLaunchBurstScrollTimer();
            }

            float multiplier = useFlightSpeedMultiplier ? flightSpeedMultiplier : 1f;
            multiplier *= GetLaunchBurstScrollMultiplier();
            debugCurrentScrollMultiplier = multiplier;
            debugLaunchBurstRemainingSeconds = launchBurstScrollTimer;
            float direction = reverseScrollEnabled ? -1f : 1f;
            float reverseMultiplier = reverseScrollEnabled ? Mathf.Max(0f, landingReverseScrollMultiplier) : 1f;
            float distance = baseScrollSpeed * multiplier * reverseMultiplier * direction * Time.deltaTime;
            if (currentBackground != null)
            {
                currentBackground.Scroll(distance);
            }

            if (nextBackground != null)
            {
                nextBackground.Scroll(distance);
            }

            ScrollOverlayLayers(distance);
        }

        private void UpdateLaunchBurstScrollTimer()
        {
            if (launchBurstScrollTimer > 0f)
            {
                launchBurstScrollTimer = Mathf.Max(0f, launchBurstScrollTimer - Time.deltaTime);
            }
        }

        private void BeginPendingLaunchBurstScroll()
        {
            if (!hasPendingLaunchBurstScroll)
            {
                return;
            }

            launchBurstScrollTimer = launchBurstScrollSeconds;
            hasPendingLaunchBurstScroll = false;
        }

        private float GetLaunchBurstScrollMultiplier()
        {
            if (waitingForIntroFire && hasPendingLaunchBurstScroll)
            {
                return launchBurstScrollMaxMultiplier;
            }

            if (launchBurstScrollTimer <= 0f || launchBurstScrollSeconds <= 0f)
            {
                return 1f;
            }

            float normalizedElapsed = 1f - Mathf.Clamp01(launchBurstScrollTimer / launchBurstScrollSeconds);
            float rawIntensity = launchBurstScrollEase != null ? Mathf.Clamp01(launchBurstScrollEase.Evaluate(normalizedElapsed)) : 1f - normalizedElapsed;
            float intensity = Mathf.SmoothStep(0f, 1f, rawIntensity);
            return Mathf.Lerp(1f, launchBurstScrollMaxMultiplier, intensity);
        }

        private void UpdateIntroBackground()
        {
            if (!waitingForIntroFire)
            {
                return;
            }

            if (introBackground != null && introBackground.IsPlayingFire)
            {
                return;
            }

            waitingForIntroFire = false;
            stageBackgroundSuppressed = false;
            BeginPendingLaunchBurstScroll();
            EnsureActiveStageSprite();
            ShowStageBackgroundImmediately(false);
            if (introBackground != null)
            {
                introBackground.FadeOutAndHide(introFadeOutSeconds);
            }
        }

        private void UpdateIntroStageBackgroundReveal()
        {
            if (!waitingForIntroFire || !prewarmStageBackgroundDuringIntro || currentBackground == null)
            {
                return;
            }

            float fireProgress = introBackground != null ? introBackground.FireProgress : 1f;
            float fadeStart = Mathf.Clamp01(introStageBackgroundFadeStartProgress);
            float fadeEnd = Mathf.Clamp01(introStageBackgroundFadeEndProgress);
            if (fadeEnd <= fadeStart)
            {
                fadeEnd = Mathf.Min(1f, fadeStart + 0.01f);
            }

            float alpha = Mathf.Clamp01((fireProgress - fadeStart) / (fadeEnd - fadeStart));
            currentBackground.SetAlpha(alpha);
            if (nextBackground != null)
            {
                nextBackground.SetAlpha(0f);
            }
        }

        private void SetStageBackgroundVisible(bool visible, bool resetLoopWhenVisible = true)
        {
            if (currentBackground != null)
            {
                currentBackground.SetAlpha(visible ? 1f : 0f);
                if (visible && resetLoopWhenVisible)
                {
                    currentBackground.ResetLoop();
                }
            }

            if (nextBackground != null)
            {
                nextBackground.SetAlpha(0f);
            }
        }

        private void RefreshOverlayLayers(FlightStageData stage, bool visible)
        {
            RefreshOverlayLayers(stage, visible, visible ? 1f : 0f);
        }

        private void RefreshOverlayLayers(FlightStageData stage, bool visible, float alpha)
        {
            if (overlayRules == null)
            {
                return;
            }

            for (int i = 0; i < overlayRules.Length; i++)
            {
                FlightBackgroundOverlayRule rule = overlayRules[i];
                FlightBackgroundLayer layer = rule != null ? rule.Layer : null;
                if (layer == null)
                {
                    continue;
                }

                bool matchesStage = visible && rule.MatchesStage(stage);
                Sprite targetSprite = matchesStage ? rule.Sprite : null;
                bool spriteChanged = layer.CurrentSprite != targetSprite;
                if (spriteChanged)
                {
                    layer.SetSprite(targetSprite);
                    layer.ResetLoop();
                }

                float layerAlpha = 0f;
                if (matchesStage)
                {
                    float fadeSeconds = Mathf.Max(0.01f, transitionSeconds);
                    float fadeProgress = Mathf.Clamp01((overlayStageTimer - rule.AppearDelaySeconds) / fadeSeconds);
                    fadeProgress = Mathf.SmoothStep(0f, 1f, fadeProgress);
                    layerAlpha = alpha * fadeProgress;
                    if (!spriteChanged && layer.CurrentAlpha > layerAlpha)
                    {
                        layerAlpha = Mathf.Min(alpha, layer.CurrentAlpha);
                    }
                }

                layer.SetAlpha(layerAlpha);
            }
        }

        private void HideOverlayLayers()
        {
            RefreshOverlayLayers(activeStage, false);
        }

        private void ScrollOverlayLayers(float baseDistance)
        {
            if (overlayRules == null)
            {
                return;
            }

            for (int i = 0; i < overlayRules.Length; i++)
            {
                FlightBackgroundOverlayRule rule = overlayRules[i];
                FlightBackgroundLayer layer = rule != null ? rule.Layer : null;
                if (layer == null || layer.CurrentSprite == null)
                {
                    continue;
                }

                layer.Scroll(baseDistance * rule.ScrollSpeedMultiplier);
            }
        }

        private void UpdateOverlayStageTimer()
        {
            if (scrollingEnabled)
            {
                overlayStageTimer += Time.deltaTime;
                if (!stageBackgroundSuppressed && !waitingForIntroFire)
                {
                    RefreshOverlayLayers(activeStage, true);
                }
            }
        }

        private void ShowStageBackgroundImmediately(bool resetLoopWhenVisible = true)
        {
            EnsureActiveStageSprite();
            isTransitioning = false;
            isRevealingStage = false;
            stageBackgroundSuppressed = false;
            SetStageBackgroundVisible(true, resetLoopWhenVisible);
            RefreshOverlayLayers(activeStage, true);
        }

        private void RevealStageBackground()
        {
            EnsureActiveStageSprite();
            isTransitioning = false;
            isRevealingStage = true;
            stageRevealTimer = 0f;
            SetStageBackgroundVisible(false);
            RefreshOverlayLayers(activeStage, false);
        }

        private void UpdateStageReveal()
        {
            if (!isRevealingStage || currentBackground == null)
            {
                return;
            }

            stageRevealTimer += Time.deltaTime;
            float duration = Mathf.Max(0.01f, transitionSeconds);
            float progress = Mathf.Clamp01(stageRevealTimer / duration);
            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
            currentBackground.SetAlpha(easedProgress);

            if (nextBackground != null)
            {
                nextBackground.SetAlpha(0f);
            }

            RefreshOverlayLayers(activeStage, true, easedProgress);

            if (progress >= 1f)
            {
                isRevealingStage = false;
            }
        }
    }
}

using System.IO;
using FlightDreamer.Flight;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class FlightEditableSceneTools
    {
        private const string SetupMenuPath = "Tools/Flight Dreamer/Setup Editable Scene Objects";
        private const string FixDuplicatesMenuPath = "Tools/Flight Dreamer/Fix Duplicate Editable UI";
        private const string ValidateMenuPath = "Tools/Flight Dreamer/Validate Scene References";
        private const string FlightHudFontAssetPath = "Assets/Fonts/FlightHud_TMP.asset";
        private const string RequiredChineseGlyphs = "\u9ad8\u5ea6\u661f\u661f\u4f53\u529b\u9053\u5177\u5c31\u7eea\u72b6\u6001\u5f85\u53d1\u5c04\u98de\u884c\u4e2d\u6682\u505c\u7ed3\u675f\u70b9\u51fb\u5f00\u59cb\u6c14\u7403\u706b\u7bad\u78c1\u94c1\u5173\u95ed\u786e\u8ba4\u7ed3\u7b97\u91cd\u8bd5\u4e91\u6735\u963b\u529b\u52a0\u901f\u8001\u9e70\u6536\u96c6";
        private const string RequiredAsciiGlyphs = "0123456789:.-/+() xX/skm";

        [MenuItem(SetupMenuPath)]
        public static void SetupEditableSceneObjects()
        {
            GameObject canvas = EnsureCanvas();
            CreatePrefabTemplates();

            GameObject mainScreen = EnsureScreen(canvas.transform, "MainScreen");
            GameObject flightScreen = EnsureScreen(canvas.transform, "FlightScreen");
            GameObject buildScreen = EnsureScreen(canvas.transform, "BuildScreen");
            GameObject shopScreen = EnsureScreen(canvas.transform, "ShopScreen");

            CleanupDuplicateUiObjects();
            EnsureExistingBackgroundDoesNotBlock(mainScreen.transform);
            SetupFlightScreen(flightScreen.transform);
            EnsureExistingBackgroundDoesNotBlock(buildScreen.transform);
            EnsureExistingBackgroundDoesNotBlock(shopScreen.transform);

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Editable scene objects setup completed.");
        }

        [MenuItem(FixDuplicatesMenuPath)]
        public static void FixDuplicateEditableUi()
        {
            CreatePrefabTemplates();
            CleanupDuplicateUiObjects();
            RelinkFlightScreenReferences();
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Duplicate editable UI cleanup completed.");
        }

        [MenuItem(ValidateMenuPath)]
        public static void ValidateSceneReferences()
        {
            int missing = 0;
            missing += RequirePath("Canvas/MainScreen");
            missing += RequirePath("Canvas/FlightScreen");
            missing += RequirePath("Canvas/BuildScreen");
            missing += RequirePath("Canvas/ShopScreen");
            missing += RequirePath("Canvas/FlightScreen/BackgroundLoop");
            missing += RequirePath("Canvas/FlightScreen/BackgroundLoop/CurrentBackground/SegmentA");
            missing += RequirePath("Canvas/FlightScreen/BackgroundLoop/CurrentBackground/SegmentB");
            missing += RequirePath("Canvas/FlightScreen/BackgroundLoop/NextBackground/SegmentA");
            missing += RequirePath("Canvas/FlightScreen/BackgroundLoop/NextBackground/SegmentB");
            missing += RequirePath("Canvas/FlightScreen/PreLaunchMask");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD/AltitudeText");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD/StarIcon");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD/StarText");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD/StaminaDrainText");
            missing += RequirePath("Canvas/FlightScreen/FlyingHUD/BuffText");
            missing += RequirePath("Canvas/FlightScreen/RewardStarEffectRoot");
            missing += RequirePath("Canvas/FlightScreen/BuffIconRoot/ShieldButton");
            missing += RequirePath("Canvas/FlightScreen/BuffIconRoot/RocketButton");
            missing += RequirePath("Canvas/FlightScreen/BuffIconRoot/MagnetButton");
            missing += RequirePath("Canvas/FlightScreen/PauseButton");
            missing += RequirePath("Canvas/FlightScreen/CloseButton");
            missing += RequirePath("Canvas/FlightScreen/SpawnRoot/StarContainer");
            missing += RequirePath("Canvas/FlightScreen/SpawnRoot/EntityContainer");
            missing += RequirePath("Canvas/FlightScreen/Player");

            FlightBackgroundController backgroundController = Object.FindFirstObjectByType<FlightBackgroundController>(FindObjectsInactive.Include);
            missing += RequireObject(backgroundController, "FlightBackgroundController component");
            FlightStageManager stageManager = Object.FindFirstObjectByType<FlightStageManager>(FindObjectsInactive.Include);
            missing += RequireObject(stageManager, "FlightStageManager component");
            FlightPrototypeController flightController = Object.FindFirstObjectByType<FlightPrototypeController>(FindObjectsInactive.Include);
            missing += RequireObject(flightController, "FlightPrototypeController component");
            FlightObjectSpawner spawner = Object.FindFirstObjectByType<FlightObjectSpawner>(FindObjectsInactive.Include);
            missing += RequireObject(spawner, "FlightObjectSpawner component");

            if (missing == 0)
            {
                Debug.Log("[Flight Dreamer] Scene reference validation passed.");
            }
            else
            {
                Debug.LogWarning("[Flight Dreamer] Scene reference validation found " + missing + " missing item(s).");
            }
        }

        private static void SetupFlightScreen(Transform flightScreen)
        {
            Image background = EnsureImage(flightScreen, "Background", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, new Color(0.13f, 0.36f, 0.72f, 1f));
            background.raycastTarget = false;

            GameObject stageManagerObject = EnsureChild(flightScreen, "FlightStageManager");
            FlightStageManager stageManager = EnsureComponent<FlightStageManager>(stageManagerObject);
            AssignDefaultStageBackgrounds(stageManager);

            GameObject backgroundLoop = EnsureRect(flightScreen, "BackgroundLoop", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            backgroundLoop.transform.SetAsFirstSibling();
            FlightBackgroundController backgroundController = EnsureComponent<FlightBackgroundController>(backgroundLoop);
            background.gameObject.SetActive(false);

            FlightBackgroundLayer currentLayer = SetupBackgroundLayer(backgroundLoop.transform, "CurrentBackground");
            FlightBackgroundLayer nextLayer = SetupBackgroundLayer(backgroundLoop.transform, "NextBackground");
            SetSerializedObject(backgroundController, "stageManager", stageManager);
            SetSerializedObject(backgroundController, "currentBackground", currentLayer);
            SetSerializedObject(backgroundController, "nextBackground", nextLayer);
            SetSerializedFloatIfAbove(backgroundController, "baseScrollSpeed", 200f, 45f);
            SetSerializedFloatIfBelow(backgroundController, "transitionSeconds", 1.8f, 2.4f);

            GameObject hud = EnsureRect(flightScreen, "FlyingHUD", AnchorPreset.TopStretch, new Vector2(0f, -72f), new Vector2(0f, 190f));
            EnsureExistingBackgroundDoesNotBlock(hud.transform);
            TMP_FontAsset hudFont = FindOrCreateChineseFontAsset();
            Outline hudGlow = EnsureComponent<Outline>(hud);
            hudGlow.effectColor = new Color(0.78f, 0.94f, 1f, 0.42f);
            hudGlow.effectDistance = new Vector2(3f, -3f);
            hudGlow.useGraphicAlpha = false;

            Image staminaFill = FindImage(flightScreen, "FlyingHUD/StaminaBar/Fill");
            if (staminaFill == null)
            {
                staminaFill = SetupStaminaBar(hud.transform);
            }

            TMP_Text altitudeText = FindText(flightScreen, "FlyingHUD/AltitudeText");
            if (altitudeText == null)
            {
                altitudeText = EnsureText(hud.transform, "AltitudeText", "高度: 0.0 km", AnchorPreset.TopLeft, new Vector2(48f, -28f), new Vector2(420f, 92f), 28f, TextAlignmentOptions.Left);
            }

            Image starIcon = FindImage(flightScreen, "FlyingHUD/StarIcon");
            if (starIcon == null)
            {
                starIcon = EnsureImage(hud.transform, "StarIcon", AnchorPreset.TopRight, new Vector2(-412f, -32f), new Vector2(44f, 44f), Color.white);
            }

            starIcon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/HUD/hud_Star.png");
            starIcon.preserveAspect = true;
            starIcon.raycastTarget = false;

            TMP_Text starText = FindText(flightScreen, "FlyingHUD/StarText");
            if (starText == null)
            {
                starText = EnsureText(hud.transform, "StarText", "星星: 0", AnchorPreset.TopRight, new Vector2(-48f, -28f), new Vector2(360f, 62f), 28f, TextAlignmentOptions.Right);
            }

            TMP_Text staminaDrainText = FindText(flightScreen, "FlyingHUD/StaminaDrainText");
            if (staminaDrainText == null)
            {
                staminaDrainText = EnsureText(hud.transform, "StaminaDrainText", "体力: 100/100  -0.0/s", AnchorPreset.TopMiddle, new Vector2(0f, -28f), new Vector2(520f, 62f), 26f, TextAlignmentOptions.Center);
            }

            TMP_Text buffText = FindText(flightScreen, "FlyingHUD/BuffText");
            if (buffText == null)
            {
                buffText = EnsureText(hud.transform, "BuffText", "道具就绪", AnchorPreset.TopMiddle, new Vector2(0f, -104f), new Vector2(760f, 56f), 24f, TextAlignmentOptions.Center);
            }

            TMP_Text stageText = FindText(flightScreen, "FlyingHUD/StageText");
            if (stageText == null)
            {
                stageText = EnsureText(hud.transform, "StageText", "状态：待发射", AnchorPreset.TopMiddle, new Vector2(0f, -156f), new Vector2(760f, 46f), 22f, TextAlignmentOptions.Center);
            }

            GameObject buffIconRoot = EnsureRect(flightScreen, "BuffIconRoot", AnchorPreset.RightMiddle, new Vector2(-48f, 0f), new Vector2(180f, 430f));
            Button balloonItemButton = EnsureButton(buffIconRoot.transform, "ShieldButton", "\u62a4\u76fe\nLv.1", AnchorPreset.Center, new Vector2(0f, 138f), new Vector2(160f, 112f), new Color(1f, 0.48f, 0.74f, 0.92f));
            Button rocketItemButton = EnsureButton(buffIconRoot.transform, "RocketButton", "火箭\nx0", AnchorPreset.Center, new Vector2(0f, 0f), new Vector2(160f, 112f), new Color(1f, 0.45f, 0.12f, 0.92f));
            Button magnetItemButton = EnsureButton(buffIconRoot.transform, "MagnetButton", "磁铁\nx0", AnchorPreset.Center, new Vector2(0f, -138f), new Vector2(160f, 112f), new Color(1f, 0.92f, 0.18f, 0.92f));

            Sprite pauseSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fly/zanting.png");
            Sprite resumeSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fly/qidong.png");

            Button pauseButton = FindButton(flightScreen, "PauseButton");
            if (pauseButton == null)
            {
                pauseButton = EnsureButton(flightScreen, "PauseButton", "暂停", AnchorPreset.TopRight, new Vector2(-52f, -178f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));
            }

            Image pauseButtonImage = pauseButton.GetComponent<Image>();
            if (pauseButtonImage != null && pauseSprite != null)
            {
                pauseButtonImage.sprite = pauseSprite;
                pauseButtonImage.preserveAspect = true;
                TMP_Text pauseLabel = pauseButton.GetComponentInChildren<TMP_Text>(true);
                if (pauseLabel != null)
                {
                    pauseLabel.text = string.Empty;
                }
            }

            Button closeButton = FindButton(flightScreen, "CloseButton");
            if (closeButton == null)
            {
                closeButton = EnsureButton(flightScreen, "CloseButton", "关闭", AnchorPreset.TopLeft, new Vector2(52f, -78f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));
            }

            GameObject spawnRoot = EnsureRect(flightScreen, "SpawnRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            RectTransform starContainer = EnsureRect(spawnRoot.transform, "StarContainer", AnchorPreset.Stretch, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            RectTransform entityContainer = EnsureRect(spawnRoot.transform, "EntityContainer", AnchorPreset.Stretch, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            FlightObjectSpawner spawner = EnsureComponent<FlightObjectSpawner>(spawnRoot);
            AssignSpawnerPrefabs(spawner);

            GameObject player = EnsurePanel(flightScreen, "Player", AnchorPreset.BottomMiddle, new Vector2(0f, 620f), new Vector2(116f, 116f), new Color(1f, 0.92f, 0.38f, 1f));
            Image playerImage = player.GetComponent<Image>();
            playerImage.raycastTarget = false;
            EnsureText(player.transform, "Label", "Pilot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 18f, TextAlignmentOptions.Center);

            GameObject preLaunchPanel = EnsurePanel(flightScreen, "PreLaunchPanel", AnchorPreset.Center, new Vector2(0f, 520f), new Vector2(820f, 280f), new Color(0f, 0f, 0f, 0.28f));
            TMP_Text hintText = EnsureText(preLaunchPanel.transform, "HintText", "点击开始发射。", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 30f, TextAlignmentOptions.Center);
            GameObject preLaunchMask = EnsurePreLaunchMask(flightScreen);
            Button startButton = EnsureButton(flightScreen, "StartButton", "开始", AnchorPreset.BottomMiddle, new Vector2(0f, 220f), new Vector2(360f, 120f), new Color(1f, 0.76f, 0.28f, 1f));
            GameObject pausePopup = SetupPausePopup(flightScreen);
            ApplyFont(hudFont, pausePopup.GetComponentsInChildren<TMP_Text>(true));
            ApplyFont(hudFont, altitudeText, starText, staminaDrainText, buffText, stageText, hintText,
                balloonItemButton.GetComponentInChildren<TMP_Text>(true),
                rocketItemButton.GetComponentInChildren<TMP_Text>(true),
                magnetItemButton.GetComponentInChildren<TMP_Text>(true),
                startButton.GetComponentInChildren<TMP_Text>(true),
                closeButton.GetComponentInChildren<TMP_Text>(true));
            SetupResultPanel(flightScreen, out GameObject resultPanel, out TMP_Text resultAltitudeText, out TMP_Text resultStarsText, out TMP_Text resultRecordText, out Button retryButton, out Button confirmButton);
            RectTransform rewardStarEffectRoot = EnsureRect(flightScreen, "RewardStarEffectRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero).GetComponent<RectTransform>();
            CanvasGroup rewardStarEffectCanvasGroup = EnsureComponent<CanvasGroup>(rewardStarEffectRoot.gameObject);
            rewardStarEffectCanvasGroup.blocksRaycasts = false;
            rewardStarEffectCanvasGroup.interactable = false;
            rewardStarEffectRoot.SetAsLastSibling();

            FlightPrototypeController flightController = EnsureComponent<FlightPrototypeController>(flightScreen.gameObject);
            SetSerializedObject(flightController, "stageManager", stageManager);
            SetSerializedObject(flightController, "backgroundController", backgroundController);
            SetSerializedObject(flightController, "objectSpawner", spawner);
            SetSerializedObject(flightController, "playArea", flightScreen.GetComponent<RectTransform>());
            SetSerializedObject(flightController, "character", player.GetComponent<RectTransform>());
            SetSerializedObject(flightController, "characterImage", playerImage);
            SetSerializedObject(flightController, "starContainer", starContainer);
            SetSerializedObject(flightController, "entityContainer", entityContainer);
            SetSerializedObjectIfNotNull(flightController, "staminaFill", staminaFill);
            SetSerializedObjectIfNotNull(flightController, "altitudeText", altitudeText);
            SetSerializedObjectIfNotNull(flightController, "runStarsText", starText);
            SetSerializedObjectIfNotNull(flightController, "staminaDrainText", staminaDrainText);
            SetSerializedObjectIfNotNull(flightController, "buffText", buffText);
            SetSerializedObjectIfNotNull(flightController, "stateText", stageText);
            SetSerializedObjectIfNotNull(flightController, "hintText", hintText);
            SetSerializedObjectIfNotNull(flightController, "flightHudFontAsset", hudFont);
            SetSerializedObject(flightController, "preLaunchMask", preLaunchMask);
            SetSerializedObject(flightController, "flyingHudRoot", hud);
            SetSerializedObject(flightController, "buffIconRoot", buffIconRoot);
            SetSerializedObject(flightController, "resultPanel", resultPanel);
            SetSerializedObject(flightController, "resultAltitudeText", resultAltitudeText);
            SetSerializedObject(flightController, "resultStarsText", resultStarsText);
            SetSerializedObject(flightController, "resultRecordText", resultRecordText);
            SetSerializedObject(flightController, "launchButton", startButton);
            SetSerializedObject(flightController, "retryButton", retryButton);
            SetSerializedObject(flightController, "confirmButton", confirmButton);
            SetSerializedObject(flightController, "closeButton", closeButton);
            SetSerializedObject(flightController, "pauseButton", pauseButton);
            SetSerializedObject(flightController, "pauseButtonImage", pauseButtonImage);
            SetSerializedObject(flightController, "pauseSprite", pauseSprite);
            SetSerializedObject(flightController, "resumeSprite", resumeSprite);
            SetSerializedObject(flightController, "pausePopup", pausePopup);
            SetSerializedObject(flightController, "resumeButton", FindButton(pausePopup.transform, "Panel/ResumeButton"));
            SetSerializedObject(flightController, "settleButton", FindButton(pausePopup.transform, "Panel/SettleButton"));
            SetSerializedObject(flightController, "balloonItemButton", balloonItemButton);
            SetSerializedObject(flightController, "balloonItemText", balloonItemButton.GetComponentInChildren<TMP_Text>(true));
            SetSerializedObject(flightController, "rocketItemButton", rocketItemButton);
            SetSerializedObject(flightController, "rocketItemText", rocketItemButton.GetComponentInChildren<TMP_Text>(true));
            SetSerializedObject(flightController, "magnetItemButton", magnetItemButton);
            SetSerializedObject(flightController, "magnetItemText", magnetItemButton.GetComponentInChildren<TMP_Text>(true));
            SetSerializedObject(flightController, "starRewardEffectRoot", rewardStarEffectRoot);
            SetSerializedObject(flightController, "starRewardTarget", starIcon.rectTransform);
            SetSerializedObject(flightController, "starRewardTargetImage", starIcon);
            SetSerializedObject(flightController, "starRewardSprite", starIcon.sprite);
        }

        private static FlightBackgroundLayer SetupBackgroundLayer(Transform parent, string objectName)
        {
            GameObject layerObject = EnsureRect(parent, objectName, AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            CanvasGroup canvasGroup = EnsureComponent<CanvasGroup>(layerObject);
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
            FlightBackgroundLayer layer = EnsureComponent<FlightBackgroundLayer>(layerObject);
            Image segmentA = EnsureImage(layerObject.transform, "SegmentA", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, Color.white);
            Image segmentB = EnsureImage(layerObject.transform, "SegmentB", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, Color.white);
            if (segmentB.rectTransform.anchoredPosition == Vector2.zero)
            {
                segmentB.rectTransform.anchoredPosition = new Vector2(0f, 2821f);
            }

            segmentA.raycastTarget = false;
            segmentB.raycastTarget = false;
            segmentA.preserveAspect = true;
            segmentB.preserveAspect = true;
            SetSerializedObject(layer, "canvasGroup", canvasGroup);
            SetSerializedObject(layer, "segmentA", segmentA);
            SetSerializedObject(layer, "segmentB", segmentB);
            SetSerializedObject(layer, "viewport", parent.GetComponent<RectTransform>());
            return layer;
        }

        private static GameObject EnsurePreLaunchMask(Transform flightScreen)
        {
            bool existed = flightScreen != null && flightScreen.Find("PreLaunchMask") != null;
            GameObject mask = EnsureRect(flightScreen, "PreLaunchMask", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image image = EnsureComponent<Image>(mask);
            image.raycastTarget = true;

            if (!existed)
            {
                image.color = new Color(0.02f, 0.05f, 0.17f, 0.72f);
                mask.SetActive(true);
            }

            return mask;
        }

        private static Image SetupStaminaBar(Transform parent)
        {
            GameObject bar = EnsurePanel(parent, "StaminaBar", AnchorPreset.TopMiddle, new Vector2(0f, -92f), new Vector2(520f, 34f), new Color(1f, 1f, 1f, 0.22f));
            Image fill = EnsureImage(bar.transform, "Fill", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, new Color(0.28f, 1f, 0.38f, 1f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 1f;
            return fill;
        }

        private static void ApplySprite(Image image, Sprite sprite)
        {
            if (image == null || sprite == null)
            {
                return;
            }

            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            EditorUtility.SetDirty(image);
        }

        private static GameObject SetupPausePopup(Transform parent)
        {
            GameObject popup = EnsureRect(parent, "PausePopup", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image dim = EnsureComponent<Image>(popup);
            dim.color = new Color(0f, 0f, 0f, 0.46f);
            dim.raycastTarget = true;
            Sprite popupSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Buttons/pop_up.png");
            Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Buttons/pop_up_button.png");
            GameObject panel = EnsurePanel(popup.transform, "Panel", AnchorPreset.Center, Vector2.zero, new Vector2(820f, 560f), new Color(0.06f, 0.08f, 0.12f, 0.92f));
            ApplySprite(panel.GetComponent<Image>(), popupSprite);
            EnsureText(panel.transform, "MessageText", "\u98de\u884c\u5df2\u6682\u505c\n\u662f\u5426\u7ee7\u7eed\uff1f", AnchorPreset.TopMiddle, new Vector2(0f, -120f), new Vector2(640f, 120f), 38f, TextAlignmentOptions.Center);
            Button resumeButton = EnsureButton(panel.transform, "ResumeButton", "\u7ee7\u7eed\u6e38\u620f", AnchorPreset.BottomMiddle, new Vector2(0f, 190f), new Vector2(320f, 96f), new Color(0.35f, 0.82f, 0.54f, 1f));
            Button settleButton = EnsureButton(panel.transform, "SettleButton", "\u7ed3\u7b97\u6e38\u620f", AnchorPreset.BottomMiddle, new Vector2(0f, 70f), new Vector2(320f, 86f), new Color(1f, 1f, 1f, 0.28f));
            ApplySprite(resumeButton.GetComponent<Image>(), buttonSprite);
            ApplySprite(settleButton.GetComponent<Image>(), buttonSprite);
            popup.SetActive(false);
            return popup;
        }

        private static void SetupResultPanel(Transform parent, out GameObject resultPanel, out TMP_Text altitudeText, out TMP_Text starsText, out TMP_Text recordText, out Button retryButton, out Button confirmButton)
        {
            resultPanel = EnsurePanel(parent, "ResultPanel", AnchorPreset.Center, Vector2.zero, new Vector2(900f, 720f), new Color(0.06f, 0.08f, 0.12f, 0.90f));
            Sprite popupSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Buttons/pop_up.png");
            Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Buttons/pop_up_button.png");
            ApplySprite(resultPanel.GetComponent<Image>(), popupSprite);
            EnsureText(resultPanel.transform, "TitleText", "\u98de\u884c\u7ed3\u7b97", AnchorPreset.TopMiddle, new Vector2(0f, -80f), new Vector2(720f, 72f), 42f, TextAlignmentOptions.Center);
            altitudeText = EnsureText(resultPanel.transform, "AltitudeText", "\u9ad8\u5ea6\uff1a0.0 km", AnchorPreset.Center, new Vector2(0f, 90f), new Vector2(680f, 60f), 30f, TextAlignmentOptions.Center);
            starsText = EnsureText(resultPanel.transform, "StarsText", "\u83b7\u5f97\u661f\u661f\uff1a+0", AnchorPreset.Center, new Vector2(0f, 10f), new Vector2(680f, 60f), 30f, TextAlignmentOptions.Center);
            recordText = EnsureText(resultPanel.transform, "RecordText", "\u6700\u4f73\uff1a0.0 km", AnchorPreset.Center, new Vector2(0f, -70f), new Vector2(680f, 60f), 30f, TextAlignmentOptions.Center);
            retryButton = EnsureButton(resultPanel.transform, "RetryButton", "\u91cd\u65b0\u5f00\u59cb", AnchorPreset.BottomMiddle, new Vector2(-160f, 92f), new Vector2(260f, 86f), new Color(1f, 0.76f, 0.28f, 1f));
            confirmButton = EnsureButton(resultPanel.transform, "ConfirmButton", "\u786e\u8ba4", AnchorPreset.BottomMiddle, new Vector2(160f, 92f), new Vector2(260f, 86f), new Color(0.35f, 0.82f, 0.54f, 1f));
            ApplySprite(retryButton.GetComponent<Image>(), buttonSprite);
            ApplySprite(confirmButton.GetComponent<Image>(), buttonSprite);
            resultPanel.SetActive(false);
        }

        private static void AssignDefaultStageBackgrounds(FlightStageManager manager)
        {
            SerializedObject serializedObject = new SerializedObject(manager);
            SerializedProperty localStages = serializedObject.FindProperty("localStages");
            string[] backgroundPaths =
            {
                "Assets/Art/Backgrounds/flybg1.png",
                "Assets/Art/Backgrounds/flybg2.png",
                "Assets/Art/Backgrounds/flybg3.png",
                "Assets/Art/Backgrounds/flybg4.png",
                "Assets/Art/Backgrounds/flybg5.png",
                "Assets/Art/Backgrounds/flybg6.png",
                "Assets/Art/Backgrounds/flybg7.png"
            };

            for (int i = 0; i < localStages.arraySize && i < backgroundPaths.Length; i++)
            {
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(backgroundPaths[i]);
                localStages.GetArrayElementAtIndex(i).FindPropertyRelative("backgroundSprite").objectReferenceValue = sprite;
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignSpawnerPrefabs(FlightObjectSpawner spawner)
        {
            SetSerializedObject(spawner, "starPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/Collectible_Star.prefab"));
            SetSerializedObject(spawner, "rocketPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/RocketPickup.prefab"));
            SetSerializedObject(spawner, "balloonPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/BalloonPickup.prefab"));
            SetSerializedObject(spawner, "magnetPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/MagnetPickup.prefab"));
            SetSerializedObject(spawner, "eaglePrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/EagleObstacle.prefab"));
            SetSerializedObject(spawner, "cloudPrefab", AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Flight/CloudObstacle.prefab"));
        }

        private static void CleanupDuplicateUiObjects()
        {
            Transform canvas = GameObject.Find("Canvas") != null ? GameObject.Find("Canvas").transform : null;
            if (canvas == null)
            {
                return;
            }

            CleanupGenericChildren(canvas.Find("MainScreen"));
            CleanupGenericChildren(canvas.Find("BuildScreen"));
            CleanupGenericChildren(canvas.Find("ShopScreen"));

            Transform flightScreen = canvas.Find("FlightScreen");
            if (flightScreen != null)
            {
                MergeFlightHudBeforeCleanup(flightScreen);
                DestroyDirectChild(flightScreen, "FlightHUD");
                Image flightBackground = GetDirectChildComponent<Image>(flightScreen, "Background");
                if (flightBackground != null)
                {
                    flightBackground.raycastTarget = false;
                    if (flightScreen.Find("BackgroundLoop") != null)
                    {
                        flightBackground.gameObject.SetActive(false);
                    }
                }

                Transform backgroundLoop = flightScreen.Find("BackgroundLoop");
                if (backgroundLoop != null)
                {
                    backgroundLoop.SetAsFirstSibling();
                }

                MoveDirectChildToTop(flightScreen, "Player");
                MoveDirectChildToTop(flightScreen, "SpawnRoot");
                MoveDirectChildToTop(flightScreen, "FlyingHUD");
                MoveDirectChildToTop(flightScreen, "PreLaunchPanel");
                MoveDirectChildToTop(flightScreen, "CloseButton");
                MoveDirectChildToTop(flightScreen, "PauseButton");
                MoveDirectChildToTop(flightScreen, "PreLaunchMask");
                MoveDirectChildToTop(flightScreen, "StartButton");
                MoveDirectChildToTop(flightScreen, "ResultPanel");
                MoveDirectChildToTop(flightScreen, "PausePopup");
                MoveDirectChildToTop(flightScreen, "RewardStarEffectRoot");
            }

            EnsureExistingBackgroundDoesNotBlock(canvas.Find("MainScreen"));
            EnsureExistingBackgroundDoesNotBlock(canvas.Find("BuildScreen"));
            EnsureExistingBackgroundDoesNotBlock(canvas.Find("ShopScreen"));
        }

        private static void RelinkFlightScreenReferences()
        {
            Transform flightScreen = FindSceneTransform("Canvas/FlightScreen");
            if (flightScreen == null)
            {
                return;
            }

            FlightPrototypeController flightController = flightScreen.GetComponent<FlightPrototypeController>();
            if (flightController == null)
            {
                return;
            }

            SetSerializedObjectIfNotNull(flightController, "stageManager", Object.FindFirstObjectByType<FlightStageManager>(FindObjectsInactive.Include));
            SetSerializedObjectIfNotNull(flightController, "backgroundController", Object.FindFirstObjectByType<FlightBackgroundController>(FindObjectsInactive.Include));
            FlightObjectSpawner spawner = Object.FindFirstObjectByType<FlightObjectSpawner>(FindObjectsInactive.Include);
            if (spawner != null)
            {
                AssignSpawnerPrefabs(spawner);
            }

            SetSerializedObjectIfNotNull(flightController, "objectSpawner", spawner);
            SetSerializedObjectIfNotNull(flightController, "closeButton", FindButton(flightScreen, "CloseButton"));
            SetSerializedObjectIfNotNull(flightController, "pauseButton", FindButton(flightScreen, "PauseButton"));
            SetSerializedObjectIfNotNull(flightController, "launchButton", FindButton(flightScreen, "StartButton"));
            SetSerializedObjectIfNotNull(flightController, "pausePopup", FindDirectChild(flightScreen, "PausePopup"));
            SetSerializedObjectIfNotNull(flightController, "resultPanel", FindDirectChild(flightScreen, "ResultPanel"));
            SetSerializedObjectIfNotNull(flightController, "character", GetDirectChildComponent<RectTransform>(flightScreen, "Player"));
            SetSerializedObjectIfNotNull(flightController, "characterImage", GetDirectChildComponent<Image>(flightScreen, "Player"));
            SetSerializedObjectIfNotNull(flightController, "starContainer", FindRect(flightScreen, "SpawnRoot/StarContainer"));
            SetSerializedObjectIfNotNull(flightController, "entityContainer", FindRect(flightScreen, "SpawnRoot/EntityContainer"));
            SetSerializedObjectIfNotNull(flightController, "staminaFill", FindImage(flightScreen, "FlyingHUD/StaminaBar/Fill"));
            SetSerializedObjectIfNotNull(flightController, "altitudeText", FindText(flightScreen, "FlyingHUD/AltitudeText"));
            SetSerializedObjectIfNotNull(flightController, "runStarsText", FindText(flightScreen, "FlyingHUD/StarText"));
            SetSerializedObjectIfNotNull(flightController, "staminaDrainText", FindText(flightScreen, "FlyingHUD/StaminaDrainText"));
            SetSerializedObjectIfNotNull(flightController, "buffText", FindText(flightScreen, "FlyingHUD/BuffText"));
            SetSerializedObjectIfNotNull(flightController, "stateText", FindText(flightScreen, "FlyingHUD/StageText"));
            SetSerializedObjectIfNotNull(flightController, "flightHudFontAsset", FindOrCreateChineseFontAsset());
            SetSerializedObjectIfNotNull(flightController, "preLaunchMask", FindDirectChild(flightScreen, "PreLaunchMask"));
            SetSerializedObjectIfNotNull(flightController, "flyingHudRoot", FindDirectChild(flightScreen, "FlyingHUD"));
            SetSerializedObjectIfNotNull(flightController, "buffIconRoot", FindDirectChild(flightScreen, "BuffIconRoot"));
            SetSerializedObjectIfNotNull(flightController, "pauseButtonImage", FindImage(flightScreen, "PauseButton"));
            SetSerializedObjectIfNotNull(flightController, "pauseSprite", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fly/zanting.png"));
            SetSerializedObjectIfNotNull(flightController, "resumeSprite", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/fly/qidong.png"));
            Image starIcon = FindImage(flightScreen, "FlyingHUD/StarIcon");
            SetSerializedObjectIfNotNull(flightController, "starRewardEffectRoot", FindRect(flightScreen, "RewardStarEffectRoot"));
            SetSerializedObjectIfNotNull(flightController, "starRewardTarget", starIcon != null ? starIcon.rectTransform : null);
            SetSerializedObjectIfNotNull(flightController, "starRewardTargetImage", starIcon);
            SetSerializedObjectIfNotNull(flightController, "starRewardSprite", starIcon != null ? starIcon.sprite : null);

            Button balloonButton = FindButton(flightScreen, "BuffIconRoot/ShieldButton");
            if (balloonButton == null)
            {
                balloonButton = FindButton(flightScreen, "BuffIconRoot/BalloonButton");
            }
            Button rocketButton = FindButton(flightScreen, "BuffIconRoot/RocketButton");
            Button magnetButton = FindButton(flightScreen, "BuffIconRoot/MagnetButton");
            SetSerializedObjectIfNotNull(flightController, "balloonItemButton", balloonButton);
            SetSerializedObjectIfNotNull(flightController, "balloonItemText", balloonButton != null ? balloonButton.GetComponentInChildren<TMP_Text>(true) : null);
            SetSerializedObjectIfNotNull(flightController, "rocketItemButton", rocketButton);
            SetSerializedObjectIfNotNull(flightController, "rocketItemText", rocketButton != null ? rocketButton.GetComponentInChildren<TMP_Text>(true) : null);
            SetSerializedObjectIfNotNull(flightController, "magnetItemButton", magnetButton);
            SetSerializedObjectIfNotNull(flightController, "magnetItemText", magnetButton != null ? magnetButton.GetComponentInChildren<TMP_Text>(true) : null);
        }

        private static void CleanupGenericChildren(Transform screen)
        {
            if (screen == null)
            {
                return;
            }

            DestroyDirectChild(screen, "HUD");
            DestroyDirectChild(screen, "ContentRoot");
            DestroyDirectChild(screen, "PopupRoot");
        }

        private static void EnsureExistingBackgroundDoesNotBlock(Transform screen)
        {
            if (screen == null)
            {
                return;
            }

            Image background = GetDirectChildComponent<Image>(screen, "Background");
            if (background != null)
            {
                background.raycastTarget = false;
                background.transform.SetAsFirstSibling();
            }
        }

        private static void MergeFlightHudBeforeCleanup(Transform flightScreen)
        {
            Transform duplicateHud = flightScreen.Find("FlightHUD");
            if (duplicateHud == null)
            {
                return;
            }

            Transform flyingHud = flightScreen.Find("FlyingHUD");
            if (flyingHud == null)
            {
                Debug.LogWarning("[Flight Dreamer] Cannot merge FlightHUD because FlightScreen/FlyingHUD is missing.");
                return;
            }

            MoveIfMissing(duplicateHud, flyingHud, "TopBar/StaminaBar", "StaminaBar");
            MoveIfMissing(duplicateHud, flyingHud, "TopBar/AltitudeText", "AltitudeText");
            MoveIfMissing(duplicateHud, flyingHud, "TopBar/StarText", "StarText");
            MoveIfMissing(duplicateHud, flyingHud, "TopBar/StageText", "StageText");
            MoveIfMissing(duplicateHud, flyingHud, "StageToast", "StageToast");
            MoveIfMissing(duplicateHud, flyingHud, "BuffIconRoot", "BuffIconRoot");
            MoveIfMissing(duplicateHud, flightScreen, "PauseButton", "PauseButton");
            MoveIfMissing(duplicateHud, flightScreen, "CloseButton", "CloseButton");
        }

        private static void MoveIfMissing(Transform sourceRoot, Transform targetRoot, string sourcePath, string targetName)
        {
            if (sourceRoot == null || targetRoot == null || targetRoot.Find(targetName) != null)
            {
                return;
            }

            Transform source = sourceRoot.Find(sourcePath);
            if (source == null)
            {
                return;
            }

            source.name = targetName;
            source.SetParent(targetRoot, false);
            Debug.Log("[Flight Dreamer] Reused duplicate UI child as scene object: " + GetPath(targetRoot) + "/" + targetName);
        }

        private static void DestroyDirectChild(Transform parent, string childName)
        {
            Transform child = parent != null ? parent.Find(childName) : null;
            if (child == null)
            {
                return;
            }

            Undo.DestroyObjectImmediate(child.gameObject);
            Debug.Log("[Flight Dreamer] Removed duplicate UI object: " + GetPath(parent) + "/" + childName);
        }

        private static void MoveDirectChildToTop(Transform parent, string childName)
        {
            Transform child = parent != null ? parent.Find(childName) : null;
            if (child != null)
            {
                child.SetAsLastSibling();
            }
        }

        private static GameObject FindDirectChild(Transform parent, string childName)
        {
            Transform child = parent != null ? parent.Find(childName) : null;
            return child != null ? child.gameObject : null;
        }

        private static T GetDirectChildComponent<T>(Transform parent, string childName) where T : Component
        {
            Transform child = parent != null ? parent.Find(childName) : null;
            return child != null ? child.GetComponent<T>() : null;
        }

        private static void CreatePrefabTemplates()
        {
            EnsureFolder("Assets/Prefabs");
            EnsureFolder("Assets/Prefabs/Flight");
            EnsureFolder("Assets/Prefabs/UI");
            EnsureFolder("Assets/Prefabs/Build");
            EnsureFolder("Assets/Prefabs/Shop");

            EnsureUiPrefab("Assets/Prefabs/Flight/Collectible_Star.prefab", "Collectible_Star", new Vector2(40f, 40f), new Color(1f, 0.92f, 0.18f, 1f), "Star");
            EnsureUiPrefab("Assets/Prefabs/Flight/RocketPickup.prefab", "RocketPickup", new Vector2(64f, 90f), new Color(1f, 0.45f, 0.12f, 1f), "Rocket");
            EnsureUiPrefab("Assets/Prefabs/Flight/BalloonPickup.prefab", "BalloonPickup", new Vector2(72f, 92f), new Color(1f, 0.48f, 0.74f, 1f), "Balloon");
            EnsureUiPrefab("Assets/Prefabs/Flight/MagnetPickup.prefab", "MagnetPickup", new Vector2(72f, 72f), new Color(1f, 0.92f, 0.18f, 1f), "Magnet");
            EnsureUiPrefab("Assets/Prefabs/Flight/EagleObstacle.prefab", "EagleObstacle", new Vector2(110f, 58f), new Color(0.78f, 0.20f, 0.16f, 1f), "Eagle");
            EnsureUiPrefab("Assets/Prefabs/Flight/CloudObstacle.prefab", "CloudObstacle", new Vector2(130f, 64f), new Color(0.82f, 0.84f, 0.86f, 0.92f), "Cloud");
            EnsureUiPrefab("Assets/Prefabs/UI/StageToast.prefab", "StageToast", new Vector2(620f, 80f), new Color(0f, 0f, 0f, 0.45f), "Stage");
            EnsureUiPrefab("Assets/Prefabs/UI/FloatingText.prefab", "FloatingText", new Vector2(300f, 80f), new Color(0f, 0f, 0f, 0f), "+1");
            EnsureUiPrefab("Assets/Prefabs/UI/CommonPopup.prefab", "CommonPopup", new Vector2(820f, 560f), new Color(0.06f, 0.08f, 0.12f, 0.92f), "Popup");
            EnsureUiPrefab("Assets/Prefabs/UI/ResourceHudUnit.prefab", "ResourceHudUnit", new Vector2(230f, 70f), new Color(1f, 1f, 1f, 0.16f), "Resource");
            EnsureUiPrefab("Assets/Prefabs/Shop/ShopItemCard.prefab", "ShopItemCard", new Vector2(760f, 180f), new Color(1f, 1f, 1f, 0.22f), "Item");
            EnsureUiPrefab("Assets/Prefabs/Build/Building.prefab", "Building", new Vector2(220f, 220f), new Color(0.36f, 0.68f, 0.49f, 1f), "Building");
        }

        private static void EnsureUiPrefab(string path, string objectName, Vector2 size, Color color, string label)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                return;
            }

            GameObject root = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rectTransform = root.GetComponent<RectTransform>();
            rectTransform.sizeDelta = size;
            Image image = root.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;

            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(root.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 18f;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        private static GameObject EnsureCanvas()
        {
            GameObject canvasObject = GameObject.Find("Canvas");
            if (canvasObject == null)
            {
                canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                Undo.RegisterCreatedObjectUndo(canvasObject, "Create Canvas");
            }

            Canvas canvas = EnsureComponent<Canvas>(canvasObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = EnsureComponent<CanvasScaler>(canvasObject);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1302f, 2821f);
            scaler.matchWidthOrHeight = 0.5f;
            EnsureComponent<GraphicRaycaster>(canvasObject);
            return canvasObject;
        }

        private static GameObject EnsureScreen(Transform canvas, string objectName)
        {
            return EnsureRect(canvas, objectName, AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
        }

        private static GameObject EnsureRect(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size)
        {
            bool existed = parent != null && parent.Find(objectName) != null;
            GameObject target = EnsureChild(parent, objectName);
            RectTransform rectTransform = EnsureComponent<RectTransform>(target);
            if (existed)
            {
                return target;
            }

            target.transform.localScale = Vector3.one;
            ApplyAnchor(rectTransform, preset);
            if (preset == AnchorPreset.Stretch)
            {
                rectTransform.offsetMin = position;
                rectTransform.offsetMax = size;
            }
            else
            {
                rectTransform.anchoredPosition = position;
                rectTransform.sizeDelta = size;
            }

            return target;
        }

        private static GameObject EnsurePanel(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(panel);
            image.color = color;
            image.type = Image.Type.Sliced;
            return panel;
        }

        private static Image EnsureImage(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject imageObject = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(imageObject);
            image.color = color;
            return image;
        }

        private static Button EnsureButton(Transform parent, string objectName, string label, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject buttonObject = EnsurePanel(parent, objectName, preset, position, size, color);
            Button button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = buttonObject.GetComponent<Image>();
            EnsureComponent<FlightDreamer.UI.UIButtonFeedback>(buttonObject);
            EnsureText(buttonObject.transform, "Text", label, AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 26f, TextAlignmentOptions.Center);
            return button;
        }

        private static TMP_Text EnsureText(Transform parent, string objectName, string text, AnchorPreset preset, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObject = EnsureRect(parent, objectName, preset, position, size);
            TextMeshProUGUI textComponent = EnsureComponent<TextMeshProUGUI>(textObject);
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.color = Color.white;
            textComponent.alignment = alignment;
            textComponent.raycastTarget = false;
            return textComponent;
        }

        private static void ApplyFont(TMP_FontAsset fontAsset, params TMP_Text[] texts)
        {
            if (!IsFontAssetUsable(fontAsset))
            {
                return;
            }

            AddCharactersIfNotEmpty(fontAsset, RequiredChineseGlyphs + RequiredAsciiGlyphs);

            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] == null)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(texts[i].text))
                {
                    fontAsset.TryAddCharacters(texts[i].text, out _);
                }

                texts[i].font = fontAsset;
                texts[i].fontSharedMaterial = fontAsset.material;
                texts[i].SetAllDirty();
            }
        }

        private static TMP_FontAsset FindOrCreateChineseFontAsset()
        {
            TMP_FontAsset existingFontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FlightHudFontAssetPath);
            if (existingFontAsset != null)
            {
                if (IsFontAssetUsable(existingFontAsset))
                {
                    existingFontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                    AddCharactersIfNotEmpty(existingFontAsset, RequiredChineseGlyphs + RequiredAsciiGlyphs);
                    return existingFontAsset;
                }

                AssetDatabase.DeleteAsset(FlightHudFontAssetPath);
                AssetDatabase.Refresh();
            }

            EnsureFolder("Assets/Fonts");
            string fontPath = "Assets/Fonts/SimHei.ttf";
            if (!File.Exists(fontPath))
            {
                string sourceFontPath = FindSystemChineseFontPath();
                if (string.IsNullOrEmpty(sourceFontPath))
                {
                    return null;
                }

                FileUtil.CopyFileOrDirectory(sourceFontPath, fontPath);
                AssetDatabase.ImportAsset(fontPath);
            }

            Font font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font == null)
            {
                return null;
            }

            TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(
                font,
                90,
                9,
                UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);
            if (fontAsset == null)
            {
                return null;
            }

            fontAsset.name = "FlightHud_TMP";
            PersistFontAsset(fontAsset, FlightHudFontAssetPath);
            AddCharactersIfNotEmpty(fontAsset, RequiredChineseGlyphs + RequiredAsciiGlyphs);
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        private static void PersistFontAsset(TMP_FontAsset fontAsset, string assetPath)
        {
            Material material = fontAsset.material;
            Texture2D atlasTexture = fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0
                ? fontAsset.atlasTextures[0]
                : null;

            if (atlasTexture != null)
            {
                atlasTexture.name = fontAsset.name + " Atlas";
            }

            if (material != null)
            {
                material.name = fontAsset.name + " Material";
            }

            AssetDatabase.CreateAsset(fontAsset, assetPath);
            if (atlasTexture != null)
            {
                AssetDatabase.AddObjectToAsset(atlasTexture, fontAsset);
            }

            if (material != null)
            {
                AssetDatabase.AddObjectToAsset(material, fontAsset);
            }
        }

        private static void AddCharactersIfNotEmpty(TMP_FontAsset fontAsset, string characters)
        {
            if (fontAsset != null && !string.IsNullOrEmpty(characters))
            {
                fontAsset.TryAddCharacters(characters, out _);
            }
        }

        private static bool IsFontAssetUsable(TMP_FontAsset fontAsset)
        {
            return fontAsset != null
                && fontAsset.material != null
                && fontAsset.atlasTextures != null
                && fontAsset.atlasTextures.Length > 0
                && fontAsset.atlasTextures[0] != null;
        }

        private static string FindSystemChineseFontPath()
        {
            string[] candidates =
            {
                "C:/Windows/Fonts/simhei.ttf",
                "C:/Windows/Fonts/msyh.ttc",
                "C:/Windows/Fonts/Deng.ttf",
                "C:/Windows/Fonts/simsun.ttc"
            };

            for (int i = 0; i < candidates.Length; i++)
            {
                if (File.Exists(candidates[i]))
                {
                    return candidates[i];
                }
            }

            return null;
        }

        private static Button FindButton(Transform parent, string path)
        {
            Transform child = parent.Find(path);
            return child != null ? child.GetComponent<Button>() : null;
        }

        private static Image FindImage(Transform parent, string path)
        {
            Transform child = parent != null ? parent.Find(path) : null;
            return child != null ? child.GetComponent<Image>() : null;
        }

        private static TMP_Text FindText(Transform parent, string path)
        {
            Transform child = parent != null ? parent.Find(path) : null;
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }

        private static RectTransform FindRect(Transform parent, string path)
        {
            Transform child = parent != null ? parent.Find(path) : null;
            return child != null ? child.GetComponent<RectTransform>() : null;
        }

        private static void SetSerializedObject(Object target, string propertyName, Object value)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.objectReferenceValue = value;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetSerializedObjectIfNotNull(Object target, string propertyName, Object value)
        {
            if (value != null)
            {
                SetSerializedObject(target, propertyName, value);
            }
        }

        private static void SetSerializedFloatIfAbove(Object target, string propertyName, float maxAllowedValue, float replacementValue)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null && property.floatValue > maxAllowedValue)
            {
                property.floatValue = replacementValue;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetSerializedFloatIfBelow(Object target, string propertyName, float minAllowedValue, float replacementValue)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null && property.floatValue < minAllowedValue)
            {
                property.floatValue = replacementValue;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component == null ? target.AddComponent<T>() : component;
        }

        private static GameObject EnsureChild(Transform parent, string objectName)
        {
            Transform existing = parent != null ? parent.Find(objectName) : null;
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject child = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(child, "Create " + objectName);
            if (parent != null)
            {
                child.transform.SetParent(parent, false);
            }

            return child;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string folder = System.IO.Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, folder);
        }

        private static int RequirePath(string path)
        {
            if (FindSceneObjectByPath(path) != null)
            {
                return 0;
            }

            Debug.LogError("[Flight Dreamer] Missing object: " + path);
            return 1;
        }

        private static GameObject FindSceneObjectByPath(string path)
        {
            string[] parts = path.Split('/');
            if (parts.Length == 0)
            {
                return null;
            }

            GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            Transform current = null;
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].name == parts[0])
                {
                    current = roots[i].transform;
                    break;
                }
            }

            for (int i = 1; current != null && i < parts.Length; i++)
            {
                current = current.Find(parts[i]);
            }

            return current != null ? current.gameObject : null;
        }

        private static int RequireObject(Object target, string label)
        {
            if (target != null)
            {
                return 0;
            }

            Debug.LogError("[Flight Dreamer] Missing component: " + label);
            return 1;
        }

        private static Transform FindSceneTransform(string path)
        {
            GameObject target = FindSceneObjectByPath(path);
            return target != null ? target.transform : null;
        }

        private static string GetPath(Transform target)
        {
            if (target == null)
            {
                return string.Empty;
            }

            string path = target.name;
            Transform current = target.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }

            return path;
        }

        private static void ApplyAnchor(RectTransform rectTransform, AnchorPreset preset)
        {
            switch (preset)
            {
                case AnchorPreset.Stretch:
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    break;
                case AnchorPreset.TopStretch:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = new Vector2(1f, 1f);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    break;
                case AnchorPreset.TopMiddle:
                    rectTransform.anchorMin = new Vector2(0.5f, 1f);
                    rectTransform.anchorMax = new Vector2(0.5f, 1f);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    break;
                case AnchorPreset.TopLeft:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = new Vector2(0f, 1f);
                    rectTransform.pivot = new Vector2(0f, 1f);
                    break;
                case AnchorPreset.TopRight:
                    rectTransform.anchorMin = new Vector2(1f, 1f);
                    rectTransform.anchorMax = new Vector2(1f, 1f);
                    rectTransform.pivot = new Vector2(1f, 1f);
                    break;
                case AnchorPreset.LeftMiddle:
                    rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    rectTransform.pivot = new Vector2(0f, 0.5f);
                    break;
                case AnchorPreset.RightMiddle:
                    rectTransform.anchorMin = new Vector2(1f, 0.5f);
                    rectTransform.anchorMax = new Vector2(1f, 0.5f);
                    rectTransform.pivot = new Vector2(1f, 0.5f);
                    break;
                case AnchorPreset.BottomMiddle:
                    rectTransform.anchorMin = new Vector2(0.5f, 0f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0f);
                    rectTransform.pivot = new Vector2(0.5f, 0f);
                    break;
                default:
                    rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    break;
            }
        }

        private enum AnchorPreset
        {
            Stretch,
            TopStretch,
            Center,
            TopMiddle,
            TopLeft,
            TopRight,
            LeftMiddle,
            RightMiddle,
            BottomMiddle
        }
    }
}

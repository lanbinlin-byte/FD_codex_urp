using System.Collections.Generic;
using TMPro;
using FlightDreamer.Build;
using FlightDreamer.Flight;
using FlightDreamer.Shop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    public static class MainPageBootstrap
    {
        private static readonly Color HomeColor = new Color(0.93f, 0.51f, 0.36f, 1f);
        private static readonly Color FlightColor = new Color(0.31f, 0.62f, 0.92f, 1f);
        private static readonly Color BuildColor = new Color(0.36f, 0.68f, 0.49f, 1f);
        private static readonly Color ShopColor = new Color(0.89f, 0.67f, 0.31f, 1f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateMainPagesIfMissing()
        {
            EnsureEventSystem();
            CreateMainPages();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static void CreateMainPages()
        {
            GameObject canvasObject = FindOrCreateCanvas();
            ConfigureCanvas(canvasObject, 0);

            MainPageController controller = FindOrCreateMainPageController(canvasObject);

            bool usingSceneScreens = TryGetSceneScreens(
                canvasObject.transform,
                out _,
                out _,
                out _,
                out _);

            GameObject homePage = CreateHomePage(canvasObject.transform, controller);
            GameObject flightPage = CreateFlightPage(canvasObject.transform, controller);
            GameObject buildPage = CreateBuildPage(canvasObject.transform, controller);
            GameObject shopPage = CreateShopPage(canvasObject.transform, controller);

            if (usingSceneScreens)
            {
                BindSceneNavigationButtons(controller, homePage, flightPage, buildPage, shopPage);
                HideSceneRuntimePlaceholders(flightPage, buildPage, shopPage);
            }

            controller.Configure(homePage, flightPage, buildPage, shopPage);
        }

        private static MainPageController FindOrCreateMainPageController(GameObject canvasObject)
        {
            MainPageController controller = Object.FindFirstObjectByType<MainPageController>();
            if (controller != null)
            {
                return controller;
            }

            controller = canvasObject.GetComponent<MainPageController>();
            return controller != null ? controller : canvasObject.AddComponent<MainPageController>();
        }

        private static GameObject FindOrCreateCanvas()
        {
            GameObject canvasObject = GameObject.Find("Canvas");
            if (canvasObject != null)
            {
                return canvasObject;
            }

            canvasObject = GameObject.Find("Canvas_MainPages");
            if (canvasObject != null)
            {
                return canvasObject;
            }

            return new GameObject("Canvas_MainPages");
        }

        private static void ConfigureCanvas(GameObject canvasObject, int sortingOrder)
        {
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = canvasObject.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = canvasObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1302f, 2821f);
            scaler.matchWidthOrHeight = 0.5f;

            if (canvasObject.GetComponent<GraphicRaycaster>() == null)
            {
                canvasObject.AddComponent<GraphicRaycaster>();
            }
        }

        private static bool TryGetSceneScreens(
            Transform canvas,
            out GameObject homePage,
            out GameObject flightPage,
            out GameObject buildPage,
            out GameObject shopPage)
        {
            homePage = FindDirectChild(canvas, "MainScreen");
            flightPage = FindDirectChild(canvas, "FlightScreen");
            buildPage = FindDirectChild(canvas, "BuildScreen");
            shopPage = FindDirectChild(canvas, "ShopScreen");
            return homePage != null && flightPage != null && buildPage != null && shopPage != null;
        }

        private static void BindSceneNavigationButtons(
            MainPageController controller,
            GameObject homePage,
            GameObject flightPage,
            GameObject buildPage,
            GameObject shopPage)
        {
            BindButton(homePage.transform, "BottomMenu/ShopButton", controller.ShowShop);
            BindButton(homePage.transform, "BottomMenu/FlightButton", controller.ShowFlight);
            BindButton(homePage.transform, "BottomMenu/BuildButton", controller.ShowBuild);
            // Flight Close is owned by FlightPrototypeController so it can reset flight safely.
            BindCloseButton(buildPage.transform, "CloseButton", controller.ShowHome);
            BindCloseButton(shopPage.transform, "CloseButton", controller.ShowHome);
        }

        private static void HideSceneRuntimePlaceholders(GameObject flightPage, GameObject buildPage, GameObject shopPage)
        {
            SetChildActive(flightPage.transform, "ResultPanel", false);

            SetChildActive(buildPage.transform, "BuildPopup", false);

            SetChildActive(shopPage.transform, "ItemListRoot", false);
            HideLegacyShopMiddleContent(shopPage.transform);
        }

        private static void SetChildActive(Transform root, string path, bool active)
        {
            Transform target = root.Find(path);
            if (target != null)
            {
                target.gameObject.SetActive(active);
            }
        }

        private static void BindButton(Transform root, string path, UnityEngine.Events.UnityAction action)
        {
            Transform target = root.Find(path);
            if (target == null)
            {
                return;
            }

            Button button = target.GetComponent<Button>();
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }

        private static void BindCloseButton(Transform root, string path, UnityEngine.Events.UnityAction action)
        {
            Button button = FindButton(root, path);
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
            EnsureCloseButtonPriority(button);
        }

        private static Button FindButton(Transform root, string path)
        {
            Transform target = root.Find(path);
            return target == null ? null : target.GetComponent<Button>();
        }

        private static GameObject FindDirectChild(Transform parent, string childName)
        {
            Transform child = parent.Find(childName);
            return child == null ? null : child.gameObject;
        }

        private static RectTransform FindRect(Transform root, string path)
        {
            Transform target = root.Find(path);
            return target == null ? null : target.GetComponent<RectTransform>();
        }

        private static Image FindImage(Transform root, string path)
        {
            Transform target = root.Find(path);
            return target == null ? null : target.GetComponent<Image>();
        }

        private static TMP_Text FindText(Transform root, string path)
        {
            Transform target = root.Find(path);
            return target == null ? null : target.GetComponent<TMP_Text>();
        }

        private static Button FindButtonAny(Transform root, params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                Button button = FindButton(root, paths[i]);
                if (button != null)
                {
                    return button;
                }
            }

            return null;
        }

        private static TMP_Text FindTextAny(Transform root, params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                TMP_Text text = FindText(root, paths[i]);
                if (text != null)
                {
                    return text;
                }
            }

            return null;
        }

        private static Transform FindChildRecursive(Transform root, string childName)
        {
            if (root == null)
            {
                return null;
            }

            Transform direct = root.Find(childName);
            if (direct != null)
            {
                return direct;
            }

            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindChildRecursive(root.GetChild(i), childName);
                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }

        private static Image FindImageAny(Transform root, params string[] paths)
        {
            for (int i = 0; i < paths.Length; i++)
            {
                Image image = FindImage(root, paths[i]);
                if (image != null)
                {
                    return image;
                }
            }

            return null;
        }

        private static void WarnIfMissing(Object target, string path)
        {
            if (target == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing editable flight reference: " + path);
            }
        }

        private static GameObject CreateHomePage(Transform parent, MainPageController controller)
        {
            GameObject page = CreatePageRoot(parent, "Page_Home", HomeColor);
            if (HasSceneHomeMenu(page))
            {
                return page;
            }

            CreateText(
                page.transform,
                "Txt_HomeTitle",
                "Flight Dreamer",
                54f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.66f),
                new Vector2(760f, 80f));

            CreateText(
                page.transform,
                "Txt_HomeSubtitle",
                "Miami coast idle flight prototype",
                26f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.57f),
                new Vector2(760f, 48f));

            GameObject characterCard = CreatePanel(page.transform, "Panel_HomeCharacter", new Color(1f, 1f, 1f, 0.22f));
            RectTransform characterRect = characterCard.GetComponent<RectTransform>();
            characterRect.anchorMin = new Vector2(0.5f, 0.5f);
            characterRect.anchorMax = new Vector2(0.5f, 0.5f);
            characterRect.pivot = new Vector2(0.5f, 0.5f);
            characterRect.anchoredPosition = new Vector2(0f, -30f);
            characterRect.sizeDelta = new Vector2(360f, 180f);

            CreateText(
                characterCard.transform,
                "Txt_CharacterPlaceholder",
                "Character Idle Area",
                28f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(320f, 72f));

            GameObject bottomBar = new GameObject("Bottom_NavBar");
            bottomBar.transform.SetParent(page.transform, false);
            RectTransform bottomRect = bottomBar.AddComponent<RectTransform>();
            bottomRect.anchorMin = new Vector2(0f, 0f);
            bottomRect.anchorMax = new Vector2(1f, 0f);
            bottomRect.pivot = new Vector2(0.5f, 0f);
            bottomRect.anchoredPosition = new Vector2(0f, 34f);
            bottomRect.sizeDelta = new Vector2(0f, 96f);

            HorizontalLayoutGroup layout = bottomBar.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(180, 180, 10, 10);
            layout.spacing = 28f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateButton(bottomBar.transform, "Btn_Shop", "Shop", controller.ShowShop, ShopColor);
            CreateButton(bottomBar.transform, "Btn_Flight", "Flight", controller.ShowFlight, FlightColor);
            CreateButton(bottomBar.transform, "Btn_Build", "Build", controller.ShowBuild, BuildColor);

            return page;
        }

        private static bool HasSceneHomeMenu(GameObject page)
        {
            if (page == null)
            {
                return false;
            }

            return page.transform.Find("BottomMenu/ShopButton") != null
                && page.transform.Find("BottomMenu/FlightButton") != null
                && page.transform.Find("BottomMenu/BuildButton") != null;
        }

        private static GameObject CreateFlightPage(Transform parent, MainPageController controller)
        {
            GameObject page = CreatePageRoot(parent, "Page_Flight", FlightColor);

            FlightPrototypeController flightController = page.GetComponent<FlightPrototypeController>();
            if (flightController == null)
            {
                flightController = page.GetComponentInChildren<FlightPrototypeController>(true);
            }

            if (flightController == null)
            {
                flightController = page.AddComponent<FlightPrototypeController>();
            }

            if (page.name == "FlightScreen")
            {
                TryConfigureEditableFlightPage(page, flightController, controller);
                return page;
            }

            TMP_Text titleText = CreateText(
                page.transform,
                "Txt_FlightTitle",
                "Flight Prototype",
                42f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.90f),
                new Vector2(760f, 64f));

            TMP_Text stateText = CreateText(
                page.transform,
                "Txt_FlightState",
                "State: PreLaunch",
                24f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.84f),
                new Vector2(760f, 44f));

            TMP_Text hintText = CreateText(
                page.transform,
                "Txt_FlightHint",
                "Click Launch to start.",
                22f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.70f),
                new Vector2(860f, 52f));

            TMP_Text altitudeText = CreateText(
                page.transform,
                "Txt_Altitude",
                "Altitude: 0.0 km",
                22f,
                TextAlignmentOptions.Left,
                new Vector2(0.18f, 0.78f),
                new Vector2(260f, 42f));

            TMP_Text runStarsText = CreateText(
                page.transform,
                "Txt_RunStars",
                "Stars: 0",
                22f,
                TextAlignmentOptions.Right,
                new Vector2(0.82f, 0.78f),
                new Vector2(260f, 42f));

            TMP_Text buffText = CreateText(
                page.transform,
                "Txt_FlightBuff",
                string.Empty,
                20f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.73f),
                new Vector2(620f, 36f));

            Image staminaFill = CreateStaminaBar(page.transform);

            GameObject playAreaObject = CreatePanel(page.transform, "Panel_FlightPlayArea", new Color(1f, 1f, 1f, 0.14f));
            RectTransform playAreaRect = playAreaObject.GetComponent<RectTransform>();
            playAreaRect.anchorMin = new Vector2(0.08f, 0.18f);
            playAreaRect.anchorMax = new Vector2(0.92f, 0.68f);
            playAreaRect.offsetMin = Vector2.zero;
            playAreaRect.offsetMax = Vector2.zero;

            CreateText(
                playAreaObject.transform,
                "Txt_AirWalls",
                "Air Wall      Scrolling Sky      Air Wall",
                20f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.93f),
                new Vector2(760f, 36f));

            RectTransform[] scrollingBackgrounds = new RectTransform[]
            {
                CreateScrollingCloud(playAreaObject.transform, "Img_CloudA", new Vector2(-300f, 120f), new Vector2(220f, 44f), 0.42f),
                CreateScrollingCloud(playAreaObject.transform, "Img_CloudB", new Vector2(210f, 20f), new Vector2(180f, 38f), 0.34f),
                CreateScrollingCloud(playAreaObject.transform, "Img_CloudC", new Vector2(-80f, -90f), new Vector2(260f, 48f), 0.28f),
                CreateScrollingCloud(playAreaObject.transform, "Img_CloudD", new Vector2(340f, -210f), new Vector2(210f, 42f), 0.36f)
            };

            RectTransform starContainer = CreateRectContainer(playAreaObject.transform, "StarContainer");
            RectTransform entityContainer = CreateRectContainer(playAreaObject.transform, "EntityContainer");

            GameObject launcherObject = CreatePanel(playAreaObject.transform, "Img_Launcher", new Color(0.15f, 0.22f, 0.30f, 1f));
            RectTransform launcherRect = launcherObject.GetComponent<RectTransform>();
            launcherRect.anchorMin = new Vector2(0.5f, 0f);
            launcherRect.anchorMax = new Vector2(0.5f, 0f);
            launcherRect.pivot = new Vector2(0.5f, 0f);
            launcherRect.anchoredPosition = new Vector2(0f, 18f);
            launcherRect.sizeDelta = new Vector2(140f, 44f);

            GameObject characterObject = CreatePanel(playAreaObject.transform, "Img_PlayerCharacter", new Color(1f, 0.92f, 0.38f, 1f));
            RectTransform characterRect = characterObject.GetComponent<RectTransform>();
            Image characterImage = characterObject.GetComponent<Image>();
            characterRect.anchorMin = new Vector2(0.5f, 0.5f);
            characterRect.anchorMax = new Vector2(0.5f, 0.5f);
            characterRect.pivot = new Vector2(0.5f, 0.5f);
            characterRect.anchoredPosition = new Vector2(0f, -125f);
            characterRect.sizeDelta = new Vector2(76f, 76f);

            CreateText(
                characterObject.transform,
                "Txt_PlayerIcon",
                "Pilot",
                18f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(74f, 40f));

            Button balloonItemButton = CreateFlightItemButton(
                playAreaObject.transform,
                "Btn_ItemBalloon",
                "\u62a4\u76fe",
                new Vector2(0.93f, 0.68f),
                new Color(1f, 0.48f, 0.74f, 0.92f),
                out TMP_Text balloonItemText);

            Button rocketItemButton = CreateFlightItemButton(
                playAreaObject.transform,
                "Btn_ItemRocket",
                "Rocket",
                new Vector2(0.93f, 0.50f),
                new Color(1f, 0.45f, 0.12f, 0.92f),
                out TMP_Text rocketItemText);

            Button magnetItemButton = CreateFlightItemButton(
                playAreaObject.transform,
                "Btn_ItemMagnet",
                "\u78c1\u5438",
                new Vector2(0.93f, 0.32f),
                new Color(1f, 0.92f, 0.18f, 0.92f),
                out TMP_Text magnetItemText);

            Button launchButton = CreateButton(page.transform, "Btn_Launch", "Launch", null, new Color(1f, 0.76f, 0.28f, 1f));
            Button sceneStartButton = FindButton(page.transform, "StartButton");
            if (sceneStartButton != null)
            {
                launchButton.gameObject.SetActive(false);
                launchButton = sceneStartButton;
            }
            else
            {
                RectTransform launchRect = launchButton.GetComponent<RectTransform>();
                launchRect.anchorMin = new Vector2(0.5f, 0f);
                launchRect.anchorMax = new Vector2(0.5f, 0f);
                launchRect.pivot = new Vector2(0.5f, 0f);
                launchRect.anchoredPosition = new Vector2(0f, 44f);
                launchRect.sizeDelta = new Vector2(260f, 70f);
            }

            Button backButton = CreateButton(page.transform, "Btn_BackHome", "Close", controller.ShowHome, new Color(1f, 1f, 1f, 0.28f));
            Button sceneCloseButton = FindButton(page.transform, "CloseButton");
            if (sceneCloseButton != null)
            {
                backButton.gameObject.SetActive(false);
                sceneCloseButton.onClick.RemoveListener(controller.ShowHome);
                sceneCloseButton.onClick.AddListener(controller.ShowHome);
                EnsureCloseButtonPriority(sceneCloseButton);
            }
            else
            {
                PlaceFallbackCloseButton(backButton);
            }

            Button scenePauseButton = FindButton(page.transform, "PauseButton");
            if (scenePauseButton != null)
            {
                scenePauseButton.onClick.RemoveListener(controller.ShowHome);
            }

            GameObject pausePopup = FindDirectChild(page.transform, "PausePopup");
            Button resumeButton = FindButton(page.transform, "PausePopup/Panel/ResumeButton");
            Button pauseSettleButton = FindButton(page.transform, "PausePopup/Panel/SettleButton");
            if (pauseSettleButton == null)
            {
                pauseSettleButton = FindButton(page.transform, "PausePopup/Panel/ReturnHomeButton");
            }

            GameObject resultPanel = CreateResultPanel(
                page.transform,
                out TMP_Text resultAltitudeText,
                out TMP_Text resultStarsText,
                out TMP_Text resultRecordText,
                out Button retryButton,
                out Button confirmButton);
            GameObject sceneResultPanel = FindDirectChild(page.transform, "ResultPanel");
            if (sceneResultPanel != null)
            {
                sceneResultPanel.SetActive(false);
            }

            titleText.raycastTarget = false;
            flightController.Configure(
                playAreaRect,
                characterRect,
                characterImage,
                scrollingBackgrounds,
                starContainer,
                entityContainer,
                staminaFill,
                altitudeText,
                runStarsText,
                buffText,
                null,
                stateText,
                hintText,
                resultPanel,
                resultAltitudeText,
                resultStarsText,
                resultRecordText,
                launchButton,
                retryButton,
                confirmButton,
                sceneCloseButton,
                scenePauseButton,
                pausePopup,
                resumeButton,
                pauseSettleButton,
                balloonItemButton,
                balloonItemText,
                rocketItemButton,
                rocketItemText,
                magnetItemButton,
                magnetItemText,
                controller.ShowHome);
            return page;
        }

        private static bool TryConfigureEditableFlightPage(
            GameObject page,
            FlightPrototypeController flightController,
            MainPageController controller)
        {
            Transform root = page.transform;
            RectTransform playArea = page.GetComponent<RectTransform>();
            RectTransform player = FindRect(root, "Player");
            Image playerImage = player == null ? null : player.GetComponent<Image>();
            RectTransform starContainer = FindRect(root, "SpawnRoot/StarContainer");
            RectTransform entityContainer = FindRect(root, "SpawnRoot/EntityContainer");
            Image staminaFill = FindImage(root, "FlyingHUD/StaminaBar/Fill");
            TMP_Text altitudeText = FindText(root, "FlyingHUD/AltitudeText");
            TMP_Text runStarsText = FindText(root, "FlyingHUD/StarText");
            TMP_Text staminaDrainText = FindTextAny(root, "FlyingHUD/StaminaDrainText", "FlyingHUD/StaminaText", "FlyingHUD/TopBar/StaminaDrainText");
            TMP_Text buffText = FindTextAny(root, "FlyingHUD/BuffText", "FlyingHUD/StageToast", "FlyingHUD/TopBar/BuffText");
            TMP_Text stateText = FindText(root, "FlyingHUD/StageText");
            TMP_Text hintText = FindText(root, "PreLaunchPanel/HintText");
            GameObject resultPanel = FindDirectChild(root, "ResultPanel");
            TMP_Text resultAltitudeText = FindText(root, "ResultPanel/AltitudeText");
            TMP_Text resultStarsText = FindText(root, "ResultPanel/StarsText");
            TMP_Text resultRecordText = FindText(root, "ResultPanel/RecordText");
            Button launchButton = FindButton(root, "StartButton");
            Button retryButton = FindButton(root, "ResultPanel/RetryButton");
            Button confirmButton = FindButton(root, "ResultPanel/ConfirmButton");
            Button closeButton = FindButton(root, "CloseButton");
            Button pauseButton = FindButton(root, "PauseButton");
            GameObject pausePopup = FindDirectChild(root, "PausePopup");
            Button resumeButton = FindButton(root, "PausePopup/Panel/ResumeButton");
            Button settleButton = FindButton(root, "PausePopup/Panel/SettleButton");
            Button balloonItemButton = FindButtonAny(root, "BuffIconRoot/ShieldButton", "BuffIconRoot/BalloonButton", "FlyingHUD/BuffIconRoot/ShieldButton", "FlyingHUD/BuffIconRoot/BalloonButton", "FlyingHUD/BuffIconRoot/BalloonItemButton", "FlyingHUD/BuffIconRoot/Btn_ItemBalloon");
            Button rocketItemButton = FindButtonAny(root, "BuffIconRoot/RocketButton", "FlyingHUD/BuffIconRoot/RocketButton", "FlyingHUD/BuffIconRoot/RocketItemButton", "FlyingHUD/BuffIconRoot/Btn_ItemRocket");
            Button magnetItemButton = FindButtonAny(root, "BuffIconRoot/MagnetButton", "FlyingHUD/BuffIconRoot/MagnetButton", "FlyingHUD/BuffIconRoot/MagnetItemButton", "FlyingHUD/BuffIconRoot/Btn_ItemMagnet");
            TMP_Text balloonItemText = FindTextAny(root, "BuffIconRoot/ShieldButton/Text", "BuffIconRoot/ShieldButton/Label", "BuffIconRoot/BalloonButton/Text", "BuffIconRoot/BalloonButton/Label", "FlyingHUD/BuffIconRoot/ShieldButton/Text", "FlyingHUD/BuffIconRoot/ShieldButton/Label", "FlyingHUD/BuffIconRoot/BalloonButton/Text", "FlyingHUD/BuffIconRoot/BalloonButton/Label", "FlyingHUD/BuffIconRoot/BalloonItemButton/Label", "FlyingHUD/BuffIconRoot/Btn_ItemBalloon/Label");
            TMP_Text rocketItemText = FindTextAny(root, "BuffIconRoot/RocketButton/Text", "BuffIconRoot/RocketButton/Label", "FlyingHUD/BuffIconRoot/RocketButton/Text", "FlyingHUD/BuffIconRoot/RocketButton/Label", "FlyingHUD/BuffIconRoot/RocketItemButton/Label", "FlyingHUD/BuffIconRoot/Btn_ItemRocket/Label");
            TMP_Text magnetItemText = FindTextAny(root, "BuffIconRoot/MagnetButton/Text", "BuffIconRoot/MagnetButton/Label", "FlyingHUD/BuffIconRoot/MagnetButton/Text", "FlyingHUD/BuffIconRoot/MagnetButton/Label", "FlyingHUD/BuffIconRoot/MagnetItemButton/Label", "FlyingHUD/BuffIconRoot/Btn_ItemMagnet/Label");
            balloonItemText = balloonItemText != null || balloonItemButton == null ? balloonItemText : balloonItemButton.GetComponentInChildren<TMP_Text>(true);
            rocketItemText = rocketItemText != null || rocketItemButton == null ? rocketItemText : rocketItemButton.GetComponentInChildren<TMP_Text>(true);
            magnetItemText = magnetItemText != null || magnetItemButton == null ? magnetItemText : magnetItemButton.GetComponentInChildren<TMP_Text>(true);

            bool hasCriticalReferences = playArea != null
                && player != null
                && playerImage != null
                && starContainer != null
                && entityContainer != null
                && launchButton != null
                && closeButton != null
                && pauseButton != null
                && resultPanel != null
                && pausePopup != null;

            WarnIfMissing(player, "FlightScreen/Player");
            WarnIfMissing(playerImage, "FlightScreen/Player Image");
            WarnIfMissing(starContainer, "FlightScreen/SpawnRoot/StarContainer");
            WarnIfMissing(entityContainer, "FlightScreen/SpawnRoot/EntityContainer");
            WarnIfMissing(staminaFill, "FlightScreen/FlyingHUD/StaminaBar/Fill");
            WarnIfMissing(altitudeText, "FlightScreen/FlyingHUD/AltitudeText");
            WarnIfMissing(runStarsText, "FlightScreen/FlyingHUD/StarText");
            WarnIfMissing(staminaDrainText, "FlightScreen/FlyingHUD/StaminaDrainText");
            WarnIfMissing(buffText, "FlightScreen/FlyingHUD/BuffText");
            WarnIfMissing(stateText, "FlightScreen/FlyingHUD/StageText");
            WarnIfMissing(launchButton, "FlightScreen/StartButton");
            WarnIfMissing(closeButton, "FlightScreen/CloseButton");
            WarnIfMissing(pauseButton, "FlightScreen/PauseButton");
            WarnIfMissing(resultPanel, "FlightScreen/ResultPanel");
            WarnIfMissing(pausePopup, "FlightScreen/PausePopup");

            if (!hasCriticalReferences)
            {
                Debug.LogWarning("[Flight Dreamer] FlightScreen scene references are incomplete. Runtime UI fallback is disabled, so Panel_FlightPlayArea will not be created.");
                return false;
            }

            SetChildActive(root, "Player", true);
            SetChildActive(root, "SpawnRoot", true);
            SetChildActive(root, "FlyingHUD", true);
            SetChildActive(root, "BackgroundLoop", true);
            SetChildActive(root, "PausePopup", false);
            SetChildActive(root, "ResultPanel", false);

            FlightObjectSpawner objectSpawner = page.GetComponentInChildren<FlightObjectSpawner>(true);
            if (objectSpawner == null)
            {
                Debug.LogWarning("[Flight Dreamer] FlightScreen/SpawnRoot is missing FlightObjectSpawner. Prefab spawning will fall back to simple runtime objects.");
            }

            closeButton.onClick.RemoveListener(controller.ShowHome);
            EnsureCloseButtonPriority(closeButton);
            pauseButton.onClick.RemoveListener(controller.ShowHome);

            flightController.Configure(
                playArea,
                player,
                playerImage,
                new RectTransform[0],
                starContainer,
                entityContainer,
                staminaFill,
                altitudeText,
                runStarsText,
                buffText,
                staminaDrainText,
                stateText,
                hintText,
                resultPanel,
                resultAltitudeText,
                resultStarsText,
                resultRecordText,
                launchButton,
                retryButton,
                confirmButton,
                closeButton,
                pauseButton,
                pausePopup,
                resumeButton,
                settleButton,
                balloonItemButton,
                balloonItemText,
                rocketItemButton,
                rocketItemText,
                magnetItemButton,
                magnetItemText,
                controller.ShowHome);

            return true;
        }

        private static GameObject CreateResultPanel(
            Transform parent,
            out TMP_Text altitudeText,
            out TMP_Text starsText,
            out TMP_Text recordText,
            out Button retryButton,
            out Button confirmButton)
        {
            GameObject panel = CreatePanel(parent, "Panel_Result", new Color(0.06f, 0.08f, 0.12f, 0.88f));
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(520f, 390f);

            CreateText(
                panel.transform,
                "Txt_ResultTitle",
                "Flight Result",
                36f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.82f),
                new Vector2(460f, 54f));

            altitudeText = CreateText(
                panel.transform,
                "Txt_ResultHeight",
                "Height: 0.0 km",
                26f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.64f),
                new Vector2(440f, 42f));

            starsText = CreateText(
                panel.transform,
                "Txt_ResultStars",
                "Stars Earned: +0",
                26f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.50f),
                new Vector2(440f, 42f));

            recordText = CreateText(
                panel.transform,
                "Txt_ResultRecord",
                "Best: 0.0 km",
                24f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.37f),
                new Vector2(440f, 42f));

            retryButton = CreateButton(panel.transform, "Btn_ResultRetry", "Retry", null, new Color(1f, 0.76f, 0.28f, 1f));
            RectTransform retryRect = retryButton.GetComponent<RectTransform>();
            retryRect.anchorMin = new Vector2(0.30f, 0.12f);
            retryRect.anchorMax = new Vector2(0.30f, 0.12f);
            retryRect.pivot = new Vector2(0.5f, 0.5f);
            retryRect.anchoredPosition = Vector2.zero;
            retryRect.sizeDelta = new Vector2(180f, 58f);

            confirmButton = CreateButton(panel.transform, "Btn_ResultConfirm", "Confirm", null, new Color(0.35f, 0.82f, 0.54f, 1f));
            RectTransform confirmRect = confirmButton.GetComponent<RectTransform>();
            confirmRect.anchorMin = new Vector2(0.70f, 0.12f);
            confirmRect.anchorMax = new Vector2(0.70f, 0.12f);
            confirmRect.pivot = new Vector2(0.5f, 0.5f);
            confirmRect.anchoredPosition = Vector2.zero;
            confirmRect.sizeDelta = new Vector2(180f, 58f);

            panel.SetActive(false);
            return panel;
        }

        private static Image CreateStaminaBar(Transform parent)
        {
            GameObject frame = CreatePanel(parent, "Bar_StaminaFrame", new Color(0f, 0f, 0f, 0.28f));
            RectTransform frameRect = frame.GetComponent<RectTransform>();
            frameRect.anchorMin = new Vector2(0.5f, 0.78f);
            frameRect.anchorMax = new Vector2(0.5f, 0.78f);
            frameRect.pivot = new Vector2(0.5f, 0.5f);
            frameRect.anchoredPosition = Vector2.zero;
            frameRect.sizeDelta = new Vector2(360f, 28f);

            GameObject fillObject = new GameObject("Bar_StaminaFill");
            fillObject.transform.SetParent(frame.transform, false);

            RectTransform fillRect = fillObject.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(4f, 4f);
            fillRect.offsetMax = new Vector2(-4f, -4f);

            Image fill = fillObject.AddComponent<Image>();
            fill.color = new Color(0.28f, 1f, 0.38f, 1f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 1f;
            fill.raycastTarget = false;

            CreateText(
                frame.transform,
                "Txt_StaminaLabel",
                "Stamina",
                18f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(330f, 24f));

            return fill;
        }

        private static RectTransform CreateRectContainer(Transform parent, string objectName)
        {
            GameObject container = new GameObject(objectName);
            container.transform.SetParent(parent, false);

            RectTransform rectTransform = container.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);

            return rectTransform;
        }

        private static RectTransform CreateScrollingCloud(
            Transform parent,
            string objectName,
            Vector2 anchoredPosition,
            Vector2 size,
            float alpha)
        {
            GameObject cloud = CreatePanel(parent, objectName, new Color(1f, 1f, 1f, alpha));
            RectTransform rectTransform = cloud.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;
            return rectTransform;
        }

        private static Button CreateFlightItemButton(
            Transform parent,
            string objectName,
            string label,
            Vector2 anchor,
            Color color,
            out TMP_Text buttonText)
        {
            Button button = CreateButton(parent, objectName, label, null, color);
            RectTransform rectTransform = button.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = new Vector2(112f, 58f);

            buttonText = button.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                buttonText.text = label + "\nx0";
                buttonText.fontSize = 18f;
            }

            return button;
        }

        private static void PlaceFallbackCloseButton(Button button)
        {
            if (button == null)
            {
                return;
            }

            RectTransform rectTransform = button.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchoredPosition = new Vector2(52f, -78f);
            rectTransform.sizeDelta = new Vector2(168f, 76f);
            EnsureCloseButtonPriority(button);
        }

        private static void EnsureCloseButtonPriority(Button button)
        {
            if (button == null)
            {
                return;
            }

            Canvas canvas = button.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = button.gameObject.AddComponent<Canvas>();
            }

            canvas.overrideSorting = true;
            canvas.sortingOrder = 50;

            if (button.GetComponent<GraphicRaycaster>() == null)
            {
                button.gameObject.AddComponent<GraphicRaycaster>();
            }
        }

        private static GameObject CreateBuildPage(Transform parent, MainPageController controller)
        {
            GameObject page = CreatePageRoot(parent, "Page_Build", BuildColor);
            BuildPrototypeController buildController = page.GetComponent<BuildPrototypeController>();
            if (buildController == null)
            {
                buildController = page.GetComponentInChildren<BuildPrototypeController>(true);
            }

            if (buildController == null)
            {
                buildController = page.AddComponent<BuildPrototypeController>();
            }
            Transform buildMapRoot = FindOrCreateBuildMapRoot(page.transform);
            Transform decorationRoot = FindOrCreateBuildMapChildRoot(buildMapRoot, "DecorationRoot");
            Transform gridRoot = FindOrCreateBuildMapChildRoot(buildMapRoot, "GridRoot");
            FindOrCreateBuildMapChildRoot(buildMapRoot, "BuildingRoot");

            SetChildActive(page.transform, "Txt_BuildTitle", false);
            SetChildActive(page.transform, "Txt_BuildFeedback", false);
            TMP_Text feedbackText = null;

            GameObject oceanPanel = CreatePanel(decorationRoot, "Panel_OceanArea", new Color(0.25f, 0.72f, 0.92f, 0.55f));
            RectTransform oceanRect = oceanPanel.GetComponent<RectTransform>();
            oceanRect.anchorMin = new Vector2(0.08f, 0.52f);
            oceanRect.anchorMax = new Vector2(0.92f, 0.76f);
            oceanRect.offsetMin = Vector2.zero;
            oceanRect.offsetMax = Vector2.zero;
            oceanPanel.GetComponent<Image>().raycastTarget = false;

            CreateText(
                oceanPanel.transform,
                "Txt_OceanLabel",
                "Ocean Area - not buildable",
                24f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(520f, 48f));

            GameObject landPanel = CreatePanel(decorationRoot, "Panel_LandArea", new Color(0.38f, 0.78f, 0.42f, 0.45f));
            RectTransform landRect = landPanel.GetComponent<RectTransform>();
            landRect.anchorMin = new Vector2(0.08f, 0.18f);
            landRect.anchorMax = new Vector2(0.92f, 0.52f);
            landRect.offsetMin = Vector2.zero;
            landRect.offsetMax = Vector2.zero;
            landPanel.GetComponent<Image>().raycastTarget = false;

            CreateText(
                landPanel.transform,
                "Txt_LandLabel",
                "Land Area - buildable tiles",
                22f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.90f),
                new Vector2(520f, 42f));

            if (!TryGetSceneBuildTiles(gridRoot, out Button[] tileButtons, out Image[] tileImages, out TMP_Text[] tileLabels))
            {
                tileButtons = new Button[8];
                tileImages = new Image[8];
                tileLabels = new TMP_Text[8];
                Vector2[] tilePositions =
                {
                    new Vector2(-260f, 260f),
                    new Vector2(260f, 260f),
                    new Vector2(-260f, 0f),
                    new Vector2(260f, 0f),
                    new Vector2(-260f, -260f),
                    new Vector2(260f, -260f),
                    new Vector2(-260f, -520f),
                    new Vector2(260f, -520f)
                };

                for (int i = 0; i < tileButtons.Length; i++)
                {
                    CreateBuildTile(gridRoot, i, tilePositions[i], out tileButtons[i], out tileImages[i], out tileLabels[i]);
                }
            }

            if (!TryGetSceneBuildPopup(
                page.transform,
                out GameObject buildPopup,
                out TMP_Text popupTitleText,
                out TMP_Text popupDescriptionText,
                out Button bankButton,
                out Button factoryButton,
                out Button schoolButton,
                out Button towerButton,
                out Button confirmButton,
                out Button closeButton))
            {
                buildPopup = CreateBuildPopup(
                    page.transform,
                    out popupTitleText,
                    out popupDescriptionText,
                    out bankButton,
                    out factoryButton,
                    out schoolButton,
                    out towerButton,
                    out confirmButton,
                    out closeButton);
            }

            if (!TryGetSceneBuildingInfoPanel(
                page.transform,
                out GameObject buildingInfoPanel,
                out TMP_Text infoTitleText,
                out TMP_Text infoProductionText,
                out TMP_Text infoUpgradeCostText,
                out Button upgradeButton,
                out Button infoCloseButton))
            {
                buildingInfoPanel = CreateBuildingInfoPanel(
                    page.transform,
                    out infoTitleText,
                    out infoProductionText,
                    out infoUpgradeCostText,
                    out upgradeButton,
                    out infoCloseButton);
            }

            Button backButton = CreateButton(page.transform, "Btn_BackHome", "Close", controller.ShowHome, new Color(1f, 1f, 1f, 0.35f));
            Button sceneCloseButton = FindButton(page.transform, "CloseButton");
            if (sceneCloseButton != null)
            {
                backButton.gameObject.SetActive(false);
                sceneCloseButton.onClick.RemoveListener(controller.ShowHome);
                sceneCloseButton.onClick.AddListener(controller.ShowHome);
                EnsureCloseButtonPriority(sceneCloseButton);
            }
            else
            {
                PlaceFallbackCloseButton(backButton);
            }

            buildController.Configure(
                tileButtons,
                tileImages,
                tileLabels,
                buildPopup,
                popupTitleText,
                popupDescriptionText,
                bankButton,
                factoryButton,
                schoolButton,
                towerButton,
                confirmButton,
                closeButton,
                buildingInfoPanel,
                infoTitleText,
                infoProductionText,
                infoUpgradeCostText,
                upgradeButton,
                infoCloseButton,
                feedbackText);

            return page;
        }

        private static Transform FindOrCreateBuildMapRoot(Transform buildScreen)
        {
            Transform viewport = buildScreen.Find("BuildViewport");
            bool createdViewport = false;
            if (viewport == null)
            {
                GameObject viewportObject = new GameObject("BuildViewport");
                viewportObject.transform.SetParent(buildScreen, false);
                viewport = viewportObject.transform;
                createdViewport = true;
            }

            RectTransform viewportRect = EnsureRectTransform(viewport.gameObject);
            if (createdViewport)
            {
                viewportRect.anchorMin = new Vector2(0f, 0f);
                viewportRect.anchorMax = new Vector2(1f, 1f);
                viewportRect.pivot = new Vector2(0.5f, 0.5f);
                viewportRect.offsetMin = new Vector2(0f, 300f);
                viewportRect.offsetMax = new Vector2(0f, -260f);
            }

            if (viewport.GetComponent<RectMask2D>() == null)
            {
                viewport.gameObject.AddComponent<RectMask2D>();
            }

            Transform mapRoot = viewport.Find("BuildMapRoot");
            bool createdMapRoot = false;
            if (mapRoot == null)
            {
                GameObject mapObject = new GameObject("BuildMapRoot");
                mapRoot = mapObject.transform;
                mapRoot.SetParent(viewport, false);
                createdMapRoot = true;
            }

            RectTransform mapRect = EnsureRectTransform(mapRoot.gameObject);
            if (createdMapRoot)
            {
                mapRect.anchorMin = new Vector2(0.5f, 0.5f);
                mapRect.anchorMax = new Vector2(0.5f, 0.5f);
                mapRect.pivot = new Vector2(0.5f, 0.5f);
                mapRect.anchoredPosition = Vector2.zero;
                mapRect.sizeDelta = new Vector2(1500f, 2100f);
            }

            Image mapImage = mapRoot.GetComponent<Image>();
            if (mapImage == null)
            {
                mapImage = mapRoot.gameObject.AddComponent<Image>();
                mapImage.color = new Color(1f, 1f, 1f, 0f);
                mapImage.raycastTarget = true;
            }

            if (mapRoot.GetComponent<DraggableBuildMap>() == null)
            {
                mapRoot.gameObject.AddComponent<DraggableBuildMap>();
            }

            return mapRoot;
        }

        private static Transform FindOrCreateBuildMapChildRoot(Transform buildMapRoot, string childName)
        {
            Transform child = buildMapRoot.Find(childName);
            bool createdChild = false;
            if (child == null)
            {
                GameObject childObject = new GameObject(childName);
                child = childObject.transform;
                child.SetParent(buildMapRoot, false);
                createdChild = true;
            }

            RectTransform rectTransform = EnsureRectTransform(child.gameObject);
            if (createdChild)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }
            return child;
        }

        private static bool TryGetSceneBuildTiles(Transform gridRoot, out Button[] tileButtons, out Image[] tileImages, out TMP_Text[] tileLabels)
        {
            List<Button> buttons = new List<Button>();
            List<Image> images = new List<Image>();
            List<TMP_Text> labels = new List<TMP_Text>();

            for (int i = 1; i <= 32; i++)
            {
                Transform tile = gridRoot.Find("BuildTile_" + i.ToString("00"));
                if (tile == null)
                {
                    break;
                }

                Button button = tile.GetComponent<Button>();
                Image image = tile.GetComponent<Image>();
                TMP_Text label = tile.GetComponentInChildren<TMP_Text>(true);

                if (image == null)
                {
                    image = tile.gameObject.AddComponent<Image>();
                    image.color = new Color(1f, 1f, 1f, 0f);
                }

                if (button == null)
                {
                    button = tile.gameObject.AddComponent<Button>();
                }

                button.targetGraphic = image;
                buttons.Add(button);
                images.Add(image);
                labels.Add(label);
            }

            tileButtons = buttons.ToArray();
            tileImages = images.ToArray();
            tileLabels = labels.ToArray();
            return tileButtons.Length > 0;
        }

        private static RectTransform EnsureRectTransform(GameObject target)
        {
            RectTransform rectTransform = target.GetComponent<RectTransform>();
            return rectTransform != null ? rectTransform : target.AddComponent<RectTransform>();
        }

        private static void CreateBuildTile(
            Transform parent,
            int tileIndex,
            Vector2 anchoredPosition,
            out Button button,
            out Image image,
            out TMP_Text label)
        {
            GameObject tileObject = new GameObject("BuildTile_" + (tileIndex + 1).ToString("00"));
            tileObject.transform.SetParent(parent, false);

            RectTransform tileRect = tileObject.AddComponent<RectTransform>();
            tileRect.anchorMin = new Vector2(0.5f, 0.5f);
            tileRect.anchorMax = new Vector2(0.5f, 0.5f);
            tileRect.pivot = new Vector2(0.5f, 0.5f);
            tileRect.anchoredPosition = anchoredPosition;
            tileRect.sizeDelta = new Vector2(170f, 86f);

            image = tileObject.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.22f);

            button = tileObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = image.color;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.38f);
            colors.pressedColor = new Color(0.82f, 0.92f, 0.82f, 0.60f);
            button.colors = colors;

            label = CreateText(
                tileObject.transform,
                "Txt_TileLabel",
                "Empty",
                22f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(150f, 44f));
        }

        private static bool TryGetSceneBuildPopup(
            Transform page,
            out GameObject buildPopup,
            out TMP_Text titleText,
            out TMP_Text descriptionText,
            out Button bankButton,
            out Button factoryButton,
            out Button schoolButton,
            out Button towerButton,
            out Button confirmButton,
            out Button closeButton)
        {
            Transform popup = page.Find("BuildPopup");
            buildPopup = popup != null ? popup.gameObject : null;
            titleText = popup != null ? FindTextAny(popup, "TitleText", "Txt_BuildPopupTitle") : null;
            descriptionText = popup != null ? FindTextAny(popup, "DescriptionText", "Txt_BuildPopupDescription") : null;
            bankButton = popup != null ? FindButtonAny(popup, "BankButton", "OptionList/BankRow") : null;
            factoryButton = popup != null ? FindButtonAny(popup, "FactoryButton", "OptionList/FactoryRow") : null;
            schoolButton = popup != null ? FindButtonAny(popup, "SchoolButton", "OptionList/SchoolRow") : null;
            towerButton = popup != null ? FindButtonAny(popup, "TowerButton", "OptionList/TowerRow") : null;
            confirmButton = popup != null ? FindButtonAny(popup, "ConfirmButton", "Btn_BuildConfirm") : null;
            closeButton = popup != null ? FindButtonAny(popup, "CloseButton", "Btn_BuildClose") : null;
            return buildPopup != null && (popup.Find("OptionList") != null || confirmButton != null);
        }

        private static bool TryGetSceneBuildingInfoPanel(
            Transform page,
            out GameObject buildingInfoPanel,
            out TMP_Text titleText,
            out TMP_Text productionText,
            out TMP_Text upgradeCostText,
            out Button upgradeButton,
            out Button closeButton)
        {
            buildingInfoPanel = FindDirectChild(page, "BuildingInfoPanel");
            if (buildingInfoPanel == null)
            {
                buildingInfoPanel = FindDirectChild(page, "Panel_BuildingInfo");
            }

            Transform panel = buildingInfoPanel == null ? null : buildingInfoPanel.transform;
            TMP_Text titleNameText = panel != null ? FindTextAny(panel, "TitleNameText", "NameText", "TitleGroup/TitleNameText", "TitleGroup/NameText") : null;
            TMP_Text titleLevelText = panel != null ? FindTextAny(panel, "TitleLevelText", "LevelText", "TitleGroup/TitleLevelText", "TitleGroup/LevelText") : null;
            TMP_Text productionValueText = panel != null ? FindTextAny(panel, "ProductionRow/ProductionValueText", "ProductionValueText", "ProductionRow/ValueText", "ProductionValue") : null;
            TMP_Text upgradeCostValueText = panel != null ? FindTextAny(panel, "UpgradeCostRow/UpgradeCostValueText", "UpgradeCostValueText", "UpgradeCostRow/ValueText", "UpgradeCostValue") : null;
            titleText = panel != null ? FindTextAny(panel, "TitleText", "Txt_BuildingInfoTitle") : null;
            productionText = panel != null ? FindTextAny(panel, "ProductionRow/ProductionText", "Txt_BuildingProduction") : null;
            upgradeCostText = panel != null ? FindTextAny(panel, "UpgradeCostRow/UpgradeCostText", "Txt_BuildingUpgradeCost") : null;
            upgradeButton = panel != null ? FindButtonAny(panel, "UpgradeButton", "Btn_BuildingUpgrade") : null;
            closeButton = panel != null ? FindButtonAny(panel, "CancelButton", "CloseButton", "Btn_BuildingInfoClose") : null;

            if (buildingInfoPanel != null)
            {
                buildingInfoPanel.SetActive(false);
            }

            bool hasTitle = titleText != null || (titleNameText != null && titleLevelText != null);
            bool hasProduction = productionText != null || productionValueText != null;
            bool hasUpgradeCost = upgradeCostText != null || upgradeCostValueText != null;
            return buildingInfoPanel != null
                && hasTitle
                && hasProduction
                && hasUpgradeCost
                && upgradeButton != null
                && closeButton != null;
        }

        private static GameObject CreateBuildPopup(
            Transform parent,
            out TMP_Text titleText,
            out TMP_Text descriptionText,
            out Button bankButton,
            out Button factoryButton,
            out Button schoolButton,
            out Button towerButton,
            out Button confirmButton,
            out Button closeButton)
        {
            GameObject popup = CreatePanel(parent, "Panel_BuildPopup", new Color(0.06f, 0.08f, 0.12f, 0.90f));
            RectTransform popupRect = popup.GetComponent<RectTransform>();
            popupRect.anchorMin = new Vector2(0.5f, 0.5f);
            popupRect.anchorMax = new Vector2(0.5f, 0.5f);
            popupRect.pivot = new Vector2(0.5f, 0.5f);
            popupRect.anchoredPosition = Vector2.zero;
            popupRect.sizeDelta = new Vector2(580f, 430f);

            titleText = CreateText(
                popup.transform,
                "Txt_BuildPopupTitle",
                "Build Bank",
                34f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.84f),
                new Vector2(500f, 54f));

            descriptionText = CreateText(
                popup.transform,
                "Txt_BuildPopupDescription",
                "Produces Coins in Phase 8.\nCost: 5 Stars",
                22f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.66f),
                new Vector2(500f, 82f));

            bankButton = CreatePopupButton(popup.transform, "Btn_BuildBank", "Bank", new Vector2(-190f, 28f), new Color(1f, 0.78f, 0.22f, 1f));
            factoryButton = CreatePopupButton(popup.transform, "Btn_BuildFactory", "Factory", new Vector2(-62f, 28f), new Color(0.52f, 0.56f, 0.60f, 1f));
            schoolButton = CreatePopupButton(popup.transform, "Btn_BuildSchool", "School", new Vector2(66f, 28f), new Color(0.30f, 0.78f, 0.95f, 1f));
            towerButton = CreatePopupButton(popup.transform, "Btn_BuildTower", "Tower", new Vector2(194f, 28f), new Color(0.72f, 0.48f, 0.98f, 1f));

            confirmButton = CreateButton(popup.transform, "Btn_BuildConfirm", "Confirm", null, new Color(0.35f, 0.82f, 0.54f, 1f));
            RectTransform confirmRect = confirmButton.GetComponent<RectTransform>();
            confirmRect.anchorMin = new Vector2(0.68f, 0.14f);
            confirmRect.anchorMax = new Vector2(0.68f, 0.14f);
            confirmRect.pivot = new Vector2(0.5f, 0.5f);
            confirmRect.anchoredPosition = Vector2.zero;
            confirmRect.sizeDelta = new Vector2(180f, 58f);

            closeButton = CreateButton(popup.transform, "Btn_BuildClose", "Close", null, new Color(1f, 1f, 1f, 0.28f));
            RectTransform closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.32f, 0.14f);
            closeRect.anchorMax = new Vector2(0.32f, 0.14f);
            closeRect.pivot = new Vector2(0.5f, 0.5f);
            closeRect.anchoredPosition = Vector2.zero;
            closeRect.sizeDelta = new Vector2(180f, 58f);

            popup.SetActive(false);
            return popup;
        }

        private static GameObject CreateBuildingInfoPanel(
            Transform parent,
            out TMP_Text titleText,
            out TMP_Text productionText,
            out TMP_Text upgradeCostText,
            out Button upgradeButton,
            out Button closeButton)
        {
            GameObject panel = CreatePanel(parent, "BuildingInfoPanel", new Color(0.06f, 0.08f, 0.12f, 0.90f));
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(720f, 520f);

            GameObject titleGroup = new GameObject("TitleGroup");
            titleGroup.transform.SetParent(panel.transform, false);
            RectTransform titleGroupRect = titleGroup.AddComponent<RectTransform>();
            titleGroupRect.anchorMin = new Vector2(0.5f, 0.78f);
            titleGroupRect.anchorMax = new Vector2(0.5f, 0.78f);
            titleGroupRect.pivot = new Vector2(0.5f, 0.5f);
            titleGroupRect.sizeDelta = new Vector2(620f, 70f);

            titleText = CreateText(
                titleGroup.transform,
                "TitleNameText",
                "\u94f6\u884c",
                34f,
                TextAlignmentOptions.Right,
                new Vector2(0.38f, 0.5f),
                new Vector2(220f, 62f));

            CreateText(
                titleGroup.transform,
                "TitleLevelLabelText",
                "\u7b49\u7ea7",
                34f,
                TextAlignmentOptions.Center,
                new Vector2(0.57f, 0.5f),
                new Vector2(110f, 62f));

            CreateText(
                titleGroup.transform,
                "TitleLevelText",
                "1",
                34f,
                TextAlignmentOptions.Left,
                new Vector2(0.70f, 0.5f),
                new Vector2(70f, 62f));

            GameObject productionRow = new GameObject("ProductionRow");
            productionRow.transform.SetParent(panel.transform, false);
            RectTransform productionRect = productionRow.AddComponent<RectTransform>();
            productionRect.anchorMin = new Vector2(0.5f, 0.58f);
            productionRect.anchorMax = new Vector2(0.5f, 0.58f);
            productionRect.pivot = new Vector2(0.5f, 0.5f);
            productionRect.sizeDelta = new Vector2(560f, 62f);

            productionText = CreateText(
                productionRow.transform,
                "ProductionText",
                "\u4ea7\u51fa\uff1a +60/\u5206\u949f \u91d1\u5e01",
                28f,
                TextAlignmentOptions.Right,
                new Vector2(0.46f, 0.5f),
                new Vector2(440f, 52f));

            GameObject productionIconObject = CreatePanel(productionRow.transform, "ProductionIcon", new Color(1f, 0.76f, 0.24f, 1f));
            RectTransform productionIconRect = productionIconObject.GetComponent<RectTransform>();
            productionIconRect.anchorMin = new Vector2(0.9f, 0.5f);
            productionIconRect.anchorMax = new Vector2(0.9f, 0.5f);
            productionIconRect.pivot = new Vector2(0.5f, 0.5f);
            productionIconRect.sizeDelta = new Vector2(48f, 48f);
            Image productionIconImage = productionIconObject.GetComponent<Image>();
            productionIconImage.type = Image.Type.Simple;
            productionIconImage.raycastTarget = false;

            GameObject upgradeCostRow = new GameObject("UpgradeCostRow");
            upgradeCostRow.transform.SetParent(panel.transform, false);
            RectTransform upgradeCostRect = upgradeCostRow.AddComponent<RectTransform>();
            upgradeCostRect.anchorMin = new Vector2(0.5f, 0.43f);
            upgradeCostRect.anchorMax = new Vector2(0.5f, 0.43f);
            upgradeCostRect.pivot = new Vector2(0.5f, 0.5f);
            upgradeCostRect.sizeDelta = new Vector2(560f, 62f);

            upgradeCostText = CreateText(
                upgradeCostRow.transform,
                "UpgradeCostText",
                "\u5347\u7ea7\u6d88\u8017\uff1a 10 \u661f\u661f",
                28f,
                TextAlignmentOptions.Right,
                new Vector2(0.46f, 0.5f),
                new Vector2(440f, 52f));

            GameObject upgradeCostIconObject = CreatePanel(upgradeCostRow.transform, "UpgradeCostIcon", new Color(1f, 0.74f, 0.22f, 1f));
            RectTransform upgradeCostIconRect = upgradeCostIconObject.GetComponent<RectTransform>();
            upgradeCostIconRect.anchorMin = new Vector2(0.9f, 0.5f);
            upgradeCostIconRect.anchorMax = new Vector2(0.9f, 0.5f);
            upgradeCostIconRect.pivot = new Vector2(0.5f, 0.5f);
            upgradeCostIconRect.sizeDelta = new Vector2(48f, 48f);
            Image upgradeCostIconImage = upgradeCostIconObject.GetComponent<Image>();
            upgradeCostIconImage.type = Image.Type.Simple;
            upgradeCostIconImage.raycastTarget = false;

            closeButton = CreateButton(panel.transform, "CancelButton", "\u53d6\u6d88", null, new Color(0.10f, 0.45f, 0.56f, 0.82f));
            RectTransform closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.32f, 0.16f);
            closeRect.anchorMax = new Vector2(0.32f, 0.16f);
            closeRect.pivot = new Vector2(0.5f, 0.5f);
            closeRect.anchoredPosition = Vector2.zero;
            closeRect.sizeDelta = new Vector2(210f, 78f);

            upgradeButton = CreateButton(panel.transform, "UpgradeButton", "\u5347\u7ea7", null, new Color(0.58f, 0.18f, 0.68f, 0.88f));
            RectTransform upgradeRect = upgradeButton.GetComponent<RectTransform>();
            upgradeRect.anchorMin = new Vector2(0.68f, 0.16f);
            upgradeRect.anchorMax = new Vector2(0.68f, 0.16f);
            upgradeRect.pivot = new Vector2(0.5f, 0.5f);
            upgradeRect.anchoredPosition = Vector2.zero;
            upgradeRect.sizeDelta = new Vector2(210f, 78f);

            panel.SetActive(false);
            return panel;
        }

        private static Button CreatePopupButton(Transform parent, string objectName, string label, Vector2 anchoredPosition, Color color)
        {
            Button button = CreateButton(parent, objectName, label, null, color);
            RectTransform rectTransform = button.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = new Vector2(118f, 60f);
            return button;
        }

        private static GameObject CreateShopPage(Transform parent, MainPageController controller)
        {
            GameObject page = CreatePageRoot(parent, "Page_Shop", ShopColor);
            ShopPrototypeController shopController = page.GetComponent<ShopPrototypeController>();
            if (shopController == null)
            {
                shopController = page.GetComponentInChildren<ShopPrototypeController>(true);
            }

            if (shopController == null)
            {
                shopController = page.AddComponent<ShopPrototypeController>();
            }

            Button sceneCostumeTab = FindButton(page.transform, "CategoryTabs/CostumeTab");
            Button sceneItemTab = FindButton(page.transform, "CategoryTabs/ItemTab");
            Button sceneLauncherTab = FindButton(page.transform, "CategoryTabs/LauncherTab");
            Button costumeTab = sceneCostumeTab;
            Button itemTab = sceneItemTab;
            Button launcherTab = sceneLauncherTab;
            if (costumeTab == null || itemTab == null || launcherTab == null)
            {
                Debug.LogWarning("[Flight Dreamer] Shop CategoryTabs are missing. Runtime UI creation is disabled; create CategoryTabs/CostumeTab, ItemTab, and LauncherTab in the scene.");
            }

            Button[] cardButtons;
            Image[] cardImages;
            TMP_Text[] cardTexts;
            TMP_Text[] cardPriceTexts;
            GameObject[] cardCheckmarks;
            Image detailImage;
            TMP_Text detailNameText;
            TMP_Text detailDescriptionText;
            TMP_Text detailPriceText;
            Button buyButton;
            TMP_Text buyButtonText;
            Button equipButton;
            TMP_Text equipButtonText;
            TMP_Text feedbackText;

            if (!TryBindSceneShopContent(
                page.transform,
                out cardButtons,
                out cardImages,
                out cardTexts,
                out cardPriceTexts,
                out cardCheckmarks,
                out detailImage,
                out detailNameText,
                out detailDescriptionText,
                out detailPriceText,
                out buyButton,
                out buyButtonText,
                out equipButton,
                out equipButtonText,
                out feedbackText))
            {
                Debug.LogWarning("[Flight Dreamer] ShopContentRoot is incomplete. Runtime fallback UI creation is disabled; run Tools/Flight Dreamer/Setup Shop Content UI to create editable scene UI.");
                cardButtons = new Button[0];
                cardImages = new Image[0];
                cardTexts = new TMP_Text[0];
                cardPriceTexts = new TMP_Text[0];
                cardCheckmarks = new GameObject[0];
                detailImage = null;
                detailNameText = null;
                detailDescriptionText = null;
                detailPriceText = null;
                buyButton = null;
                buyButtonText = null;
                equipButton = null;
                equipButtonText = null;
                feedbackText = null;
            }
            else
            {
                HideLegacyShopMiddleContent(page.transform);
            }

            Button sceneCloseButton = FindButton(page.transform, "CloseButton");
            if (sceneCloseButton != null)
            {
                sceneCloseButton.onClick.RemoveListener(controller.ShowHome);
                sceneCloseButton.onClick.AddListener(controller.ShowHome);
                EnsureCloseButtonPriority(sceneCloseButton);
            }
            else
            {
                Debug.LogWarning("[Flight Dreamer] Shop CloseButton is missing. Runtime fallback Btn_BackHome creation is disabled; create CloseButton in the scene.");
            }

            shopController.Configure(
                costumeTab,
                itemTab,
                launcherTab,
                cardButtons,
                cardImages,
                cardTexts,
                cardPriceTexts,
                cardCheckmarks,
                detailImage,
                detailNameText,
                detailDescriptionText,
                detailPriceText,
                buyButton,
                buyButtonText,
                equipButton,
                equipButtonText,
                feedbackText);

            return page;
        }

        private static bool TryBindSceneShopContent(
            Transform page,
            out Button[] cardButtons,
            out Image[] cardImages,
            out TMP_Text[] cardTexts,
            out TMP_Text[] cardPriceTexts,
            out GameObject[] cardCheckmarks,
            out Image detailImage,
            out TMP_Text detailNameText,
            out TMP_Text detailDescriptionText,
            out TMP_Text detailPriceText,
            out Button buyButton,
            out TMP_Text buyButtonText,
            out Button equipButton,
            out TMP_Text equipButtonText,
            out TMP_Text feedbackText)
        {
            cardButtons = null;
            cardImages = null;
            cardTexts = null;
            cardPriceTexts = null;
            cardCheckmarks = null;
            detailImage = null;
            detailNameText = null;
            detailDescriptionText = null;
            detailPriceText = null;
            buyButton = null;
            buyButtonText = null;
            equipButton = null;
            equipButtonText = null;
            feedbackText = null;

            Transform contentRoot = page.Find("ShopContentRoot");
            if (contentRoot == null)
            {
                return false;
            }

            Transform detailRoot = contentRoot.Find("ContentPanel/FeaturedPanel")
                ?? contentRoot.Find("FeaturedPanel")
                ?? FindChildRecursive(contentRoot, "FeaturedPanel")
                ?? FindChildRecursive(contentRoot, "DetailPanel")
                ?? FindChildRecursive(contentRoot, "Panel_ShopDetail");
            Transform itemRoot = contentRoot.Find("ContentPanel/ItemListRoot")
                ?? contentRoot.Find("ItemListRoot")
                ?? FindChildRecursive(contentRoot, "ItemListRoot")
                ?? FindChildRecursive(contentRoot, "ItemGrid");
            if (detailRoot == null || itemRoot == null)
            {
                return false;
            }

            detailImage = FindImageAny(detailRoot, "PreviewImage", "DisplayImage", "ItemImage", "Img_ShopDetail");
            detailNameText = FindTextAny(detailRoot, "NameText", "DetailNameText", "Txt_ShopDetailName");
            detailDescriptionText = FindTextAny(detailRoot, "DescriptionText", "AbilityText", "DetailDescriptionText", "Txt_ShopDetailDescription");
            detailPriceText = FindTextAny(detailRoot, "PriceText", "CostText", "DetailPriceText", "Txt_ShopDetailPrice");
            buyButton = FindButtonAny(detailRoot, "BuyButton", "Btn_BuyItem");
            buyButtonText = buyButton == null ? null : buyButton.GetComponentInChildren<TMP_Text>(true);
            equipButton = FindButtonAny(detailRoot, "EquipButton");
            equipButtonText = equipButton == null ? null : equipButton.GetComponentInChildren<TMP_Text>(true);
            feedbackText = FindTextAny(contentRoot, "FeedbackText", "Txt_ShopFeedback") ?? FindText(page, "Txt_ShopFeedback");

            List<Button> buttons = new List<Button>();
            List<Image> images = new List<Image>();
            List<TMP_Text> names = new List<TMP_Text>();
            List<TMP_Text> prices = new List<TMP_Text>();
            List<GameObject> checkmarks = new List<GameObject>();
            for (int i = 0; i < 9; i++)
            {
                string slotName = "ShopItemSlot_" + (i + 1).ToString("00");
                Transform slot = itemRoot.Find(slotName) ?? itemRoot.Find("Card_ShopItem_" + (i + 1));
                if (slot == null)
                {
                    continue;
                }

                Button button = slot.GetComponent<Button>() ?? slot.GetComponentInChildren<Button>(true);
                if (button == null)
                {
                    continue;
                }

                buttons.Add(button);
                Image image = FindImageAny(slot, "ItemImage", "Icon", "PreviewImage", "Background") ?? button.targetGraphic as Image;
                images.Add(image);
                names.Add(FindTextAny(slot, "NameText", "ItemNameText", "Txt_ShopCard", "Text"));
                prices.Add(FindTextAny(slot, "PriceText", "CostText"));
                Transform checkmark = slot.Find("Checkmark") ?? slot.Find("EquippedCheckmark");
                checkmarks.Add(checkmark == null ? null : checkmark.gameObject);
            }

            if (buttons.Count == 0 || detailImage == null || detailNameText == null || detailDescriptionText == null || buyButton == null)
            {
                return false;
            }

            cardButtons = buttons.ToArray();
            cardImages = images.ToArray();
            cardTexts = names.ToArray();
            cardPriceTexts = prices.ToArray();
            cardCheckmarks = checkmarks.ToArray();
            return true;
        }

        private static void HideLegacyShopMiddleContent(Transform shopPage)
        {
            SetChildActive(shopPage, "Panel_ShopDetail", false);
            SetChildActive(shopPage, "Panel_ShopGrid", false);
            SetChildActive(shopPage, "Txt_ShopTitle", false);
            SetChildActive(shopPage, "Txt_ShopFeedback", false);
        }

        private static GameObject CreatePlaceholderPage(
            Transform parent,
            string pageName,
            string title,
            string description,
            Color backgroundColor,
            MainPageController controller)
        {
            GameObject page = CreatePageRoot(parent, pageName, backgroundColor);

            CreateText(
                page.transform,
                "Txt_" + title + "Title",
                title,
                52f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.58f),
                new Vector2(760f, 80f));

            CreateText(
                page.transform,
                "Txt_" + title + "Description",
                description,
                24f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.47f),
                new Vector2(820f, 80f));

            Button backButton = CreateButton(page.transform, "Btn_BackHome", "Back Home", controller.ShowHome, new Color(1f, 1f, 1f, 0.35f));
            RectTransform buttonRect = backButton.GetComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0f);
            buttonRect.anchorMax = new Vector2(0.5f, 0f);
            buttonRect.pivot = new Vector2(0.5f, 0f);
            buttonRect.anchoredPosition = new Vector2(0f, 48f);
            buttonRect.sizeDelta = new Vector2(260f, 64f);

            return page;
        }

        private static GameObject CreatePageRoot(Transform parent, string objectName, Color color)
        {
            GameObject page = FindExistingScenePage(parent, objectName);
            bool createdPage = false;
            if (page == null)
            {
                page = CreatePanel(parent, objectName, color);
                createdPage = true;
            }

            if (createdPage)
            {
                RectTransform rectTransform = page.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }

            return page;
        }

        private static GameObject FindExistingScenePage(Transform parent, string legacyPageName)
        {
            string scenePageName = GetScenePageName(legacyPageName);
            Transform existing = parent.Find(scenePageName);
            if (existing != null)
            {
                return existing.gameObject;
            }

            existing = parent.Find(legacyPageName);
            return existing == null ? null : existing.gameObject;
        }

        private static string GetScenePageName(string legacyPageName)
        {
            switch (legacyPageName)
            {
                case "Page_Home":
                    return "MainScreen";
                case "Page_Flight":
                    return "FlightScreen";
                case "Page_Build":
                    return "BuildScreen";
                case "Page_Shop":
                    return "ShopScreen";
                default:
                    return legacyPageName;
            }
        }

        private static GameObject CreatePanel(Transform parent, string objectName, Color color)
        {
            GameObject panel = new GameObject(objectName);
            panel.transform.SetParent(parent, false);

            RectTransform rectTransform = panel.AddComponent<RectTransform>();
            rectTransform.sizeDelta = Vector2.zero;

            Image image = panel.AddComponent<Image>();
            image.color = color;

            return panel;
        }

        private static TMP_Text CreateText(
            Transform parent,
            string objectName,
            string value,
            float fontSize,
            TextAlignmentOptions alignment,
            Vector2 anchor,
            Vector2 size)
        {
            GameObject textObject = new GameObject(objectName);
            textObject.transform.SetParent(parent, false);

            RectTransform rectTransform = textObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = size;

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;

            return text;
        }

        private static Button CreateButton(
            Transform parent,
            string objectName,
            string label,
            UnityEngine.Events.UnityAction onClick,
            Color color)
        {
            GameObject buttonObject = new GameObject(objectName);
            buttonObject.transform.SetParent(parent, false);

            RectTransform rectTransform = buttonObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(220f, 64f);

            Image image = buttonObject.AddComponent<Image>();
            image.color = color;

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            buttonObject.AddComponent<UIButtonFeedback>();
            if (onClick != null)
            {
                button.onClick.AddListener(onClick);
            }

            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            button.colors = colors;

            CreateText(
                buttonObject.transform,
                "Txt_" + label,
                label,
                26f,
                TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f),
                new Vector2(200f, 54f));

            return button;
        }
    }
}

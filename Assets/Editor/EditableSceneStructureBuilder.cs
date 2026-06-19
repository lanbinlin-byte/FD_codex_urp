using FlightDreamer.Build;
using FlightDreamer.ResourceSystem;
using FlightDreamer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class EditableSceneStructureBuilder
    {
        private const string SceneName = "SampleScene";
        private static readonly Vector2 ReferenceResolution = new Vector2(1302f, 2821f);

        [InitializeOnLoadMethod]
        private static void AutoBuildWhenEditorLoads()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isPlaying)
                {
                    return;
                }

                Scene activeScene = SceneManager.GetActiveScene();
                if (!activeScene.IsValid() || activeScene.name != SceneName)
                {
                    return;
                }

                if (GameObject.Find("Canvas") != null && GameObject.Find("WorldRoot") != null)
                {
                    return;
                }

                BuildEditableSceneStructure();
            };
        }

        [MenuItem("Flight Dreamer/Build Editable Scene Structure")]
        public static void BuildEditableSceneStructure()
        {
            EnsureEventSystem();
            EnsureGameManager();

            GameObject canvasObject = EnsureCanvas();
            Transform canvas = canvasObject.transform;

            GameObject mainScreen = EnsureScreen(canvas, "MainScreen", new Color(0.93f, 0.51f, 0.36f, 1f));
            BuildMainScreen(mainScreen.transform);

            GameObject flightScreen = EnsureScreen(canvas, "FlightScreen", new Color(0.31f, 0.62f, 0.92f, 1f));
            BuildFlightScreen(flightScreen.transform);

            GameObject buildScreen = EnsureScreen(canvas, "BuildScreen", new Color(0.36f, 0.68f, 0.49f, 1f));
            BuildBuildScreen(buildScreen.transform);

            GameObject shopScreen = EnsureScreen(canvas, "ShopScreen", new Color(0.89f, 0.67f, 0.31f, 1f));
            BuildShopScreen(shopScreen.transform);

            GameObject topHud = EnsurePanel(canvas, "TopHUD", AnchorPreset.TopStretch, new Vector2(0f, -58f), new Vector2(0f, 176f), new Color(0.06f, 0.08f, 0.12f, 0.45f));
            Image topHudImage = topHud.GetComponent<Image>();
            if (topHudImage != null)
            {
                topHudImage.raycastTarget = false;
            }

            BuildTopHud(topHud.transform);

            EnsureRect(canvas, "PopupRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            BuildWorldRoot();

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystem = new GameObject("EventSystem");
            Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        private static void EnsureGameManager()
        {
            GameObject gameManager = GameObject.Find("GameManager");
            if (gameManager == null)
            {
                gameManager = new GameObject("GameManager");
                Undo.RegisterCreatedObjectUndo(gameManager, "Create GameManager");
            }

            if (gameManager.GetComponent<ResourceWallet>() == null)
            {
                gameManager.AddComponent<ResourceWallet>();
            }
        }

        private static GameObject EnsureCanvas()
        {
            GameObject canvasObject = GameObject.Find("Canvas");
            if (canvasObject == null)
            {
                canvasObject = new GameObject("Canvas");
                Undo.RegisterCreatedObjectUndo(canvasObject, "Create Canvas");
            }

            Canvas canvas = EnsureComponent<Canvas>(canvasObject);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = EnsureComponent<CanvasScaler>(canvasObject);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = ReferenceResolution;
            scaler.matchWidthOrHeight = 0.5f;

            EnsureComponent<GraphicRaycaster>(canvasObject);
            EnsureComponent<RectTransform>(canvasObject);
            return canvasObject;
        }

        private static void BuildTopHud(Transform parent)
        {
            Button avatarButton = EnsureButton(parent, "AvatarButton", "Avatar", AnchorPreset.LeftMiddle, new Vector2(36f, 0f), new Vector2(110f, 86f), new Color(1f, 0.92f, 0.38f, 1f));
            EnsureSlot(avatarButton.transform, "SpineSlot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);

            BuildResourceGroup(parent, "StarGroup", "StarIcon", "StarText", "Stars: 0", new Vector2(164f, 0f), new Color(1f, 0.86f, 0.24f, 1f));
            BuildResourceGroup(parent, "CoinGroup", "CoinIcon", "CoinText", "Coins: 0", new Vector2(414f, 0f), new Color(1f, 0.68f, 0.22f, 1f));
            BuildResourceGroup(parent, "CrystalGroup", "CrystalIcon", "CrystalText", "Crystals: 0", new Vector2(664f, 0f), new Color(0.30f, 0.78f, 0.95f, 1f));
            BuildResourceGroup(parent, "IronGroup", "IronIcon", "IronText", "Iron: 0", new Vector2(914f, 0f), new Color(0.52f, 0.56f, 0.60f, 1f));
        }

        private static void BuildResourceGroup(Transform parent, string groupName, string iconName, string textName, string textValue, Vector2 position, Color iconColor)
        {
            GameObject group = EnsurePanel(parent, groupName, AnchorPreset.LeftMiddle, position, new Vector2(230f, 70f), new Color(1f, 1f, 1f, 0.16f));
            EnsureImage(group.transform, iconName, AnchorPreset.LeftMiddle, new Vector2(30f, 0f), new Vector2(42f, 42f), iconColor);
            EnsureText(group.transform, textName, textValue, AnchorPreset.Stretch, new Vector2(62f, 0f), new Vector2(-14f, 0f), 22f, TextAlignmentOptions.MidlineLeft);
        }

        private static void BuildMainScreen(Transform parent)
        {
            EnsureFullscreenBackground(parent, "Background", new Color(0.93f, 0.51f, 0.36f, 1f), true);
            GameObject characterSlot = EnsurePanel(parent, "CharacterSlot", AnchorPreset.Center, new Vector2(0f, 260f), new Vector2(620f, 720f), new Color(1f, 1f, 1f, 0.18f));
            EnsureSlot(characterSlot.transform, "SpineSlot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            EnsureText(characterSlot.transform, "PlaceholderText", "CharacterSlot / SpineSlot", AnchorPreset.Center, Vector2.zero, new Vector2(520f, 92f), 32f, TextAlignmentOptions.Center);

            GameObject bottomMenu = EnsureRect(parent, "BottomMenu", AnchorPreset.BottomStretch, new Vector2(0f, 72f), new Vector2(0f, 300f));
            EnsureButton(bottomMenu.transform, "ShopButton", "Shop", AnchorPreset.BottomLeft, new Vector2(96f, 60f), new Vector2(260f, 104f), new Color(0.89f, 0.67f, 0.31f, 1f));
            EnsureButton(bottomMenu.transform, "FlightButton", "Flight", AnchorPreset.BottomMiddle, new Vector2(0f, 72f), new Vector2(340f, 132f), new Color(0.31f, 0.62f, 0.92f, 1f));
            EnsureButton(bottomMenu.transform, "BuildButton", "Build", AnchorPreset.BottomRight, new Vector2(-96f, 60f), new Vector2(260f, 104f), new Color(0.36f, 0.68f, 0.49f, 1f));
        }

        private static void BuildFlightScreen(Transform parent)
        {
            EnsureFullscreenBackground(parent, "Background", new Color(0.31f, 0.62f, 0.92f, 1f), true);
            EnsurePanel(parent, "PreLaunchPanel", AnchorPreset.TopMiddle, new Vector2(0f, -420f), new Vector2(900f, 260f), new Color(1f, 1f, 1f, 0.18f));
            EnsurePanel(parent, "FlyingHUD", AnchorPreset.TopStretch, new Vector2(0f, -72f), new Vector2(0f, 190f), new Color(0f, 0f, 0f, 0.18f));
            EnsureButton(parent, "StartButton", "Start", AnchorPreset.BottomMiddle, new Vector2(0f, 150f), new Vector2(360f, 120f), new Color(1f, 0.76f, 0.28f, 1f));
            Button closeButton = EnsureButton(parent, "CloseButton", "Close", AnchorPreset.TopLeft, new Vector2(52f, -78f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));
            EnsureCloseButtonPriority(closeButton);
            EnsureButton(parent, "PauseButton", "Pause", AnchorPreset.TopRight, new Vector2(-52f, -178f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));

            BuildFlightPausePopup(parent);

            GameObject resultPanel = EnsurePanel(parent, "ResultPanel", AnchorPreset.Center, Vector2.zero, new Vector2(900f, 720f), new Color(0.06f, 0.08f, 0.12f, 0.88f));
            EnsureText(resultPanel.transform, "TitleText", "Flight Result", AnchorPreset.TopMiddle, new Vector2(0f, -86f), new Vector2(720f, 84f), 42f, TextAlignmentOptions.Center);
            EnsureButton(resultPanel.transform, "RetryButton", "Retry", AnchorPreset.BottomMiddle, new Vector2(-150f, 96f), new Vector2(240f, 82f), new Color(1f, 0.76f, 0.28f, 1f));
            EnsureButton(resultPanel.transform, "ConfirmButton", "Confirm", AnchorPreset.BottomMiddle, new Vector2(150f, 96f), new Vector2(240f, 82f), new Color(0.35f, 0.82f, 0.54f, 1f));
        }

        private static void BuildFlightPausePopup(Transform parent)
        {
            bool existed = parent.Find("PausePopup") != null;
            GameObject pausePopup = EnsureRect(parent, "PausePopup", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image dimImage = EnsureComponent<Image>(pausePopup);
            dimImage.color = new Color(0f, 0f, 0f, 0.45f);
            dimImage.raycastTarget = true;

            GameObject panel = EnsurePanel(pausePopup.transform, "Panel", AnchorPreset.Center, Vector2.zero, new Vector2(820f, 560f), new Color(0.06f, 0.08f, 0.12f, 0.92f));
            EnsureText(panel.transform, "MessageText", "Flight paused.\nContinue or settle?", AnchorPreset.TopMiddle, new Vector2(0f, -120f), new Vector2(640f, 140f), 38f, TextAlignmentOptions.Center);
            EnsureButton(panel.transform, "ResumeButton", "Continue", AnchorPreset.BottomMiddle, new Vector2(0f, 190f), new Vector2(320f, 96f), new Color(0.35f, 0.82f, 0.54f, 1f));
            EnsureButton(panel.transform, "ReturnHomeButton", "Settle", AnchorPreset.BottomMiddle, new Vector2(0f, 70f), new Vector2(320f, 86f), new Color(1f, 1f, 1f, 0.28f));

            if (!existed)
            {
                pausePopup.SetActive(false);
            }
        }

        private static void BuildBuildScreen(Transform parent)
        {
            EnsureFullscreenBackground(parent, "Background", new Color(0.36f, 0.68f, 0.49f, 1f), true);

            GameObject buildViewport = EnsureRect(parent, "BuildViewport", AnchorPreset.Stretch, new Vector2(0f, 300f), new Vector2(0f, -260f));
            Image viewportImage = EnsureComponent<Image>(buildViewport);
            viewportImage.color = new Color(1f, 1f, 1f, 0f);
            viewportImage.raycastTarget = false;
            EnsureComponent<RectMask2D>(buildViewport);

            MoveDirectChild(parent, buildViewport.transform, "BuildMapRoot");
            GameObject buildMapRoot = EnsureRect(buildViewport.transform, "BuildMapRoot", AnchorPreset.Center, Vector2.zero, new Vector2(1500f, 2100f));
            Image mapRaycastImage = EnsureComponent<Image>(buildMapRoot);
            mapRaycastImage.color = new Color(1f, 1f, 1f, 0f);
            mapRaycastImage.raycastTarget = true;
            EnsureComponent<DraggableBuildMap>(buildMapRoot);

            MoveDirectChild(parent, buildMapRoot.transform, "GridRoot");
            MoveDirectChild(parent, buildMapRoot.transform, "BuildingRoot");
            MoveDirectChild(parent, buildMapRoot.transform, "DecorationRoot");
            EnsureRect(buildMapRoot.transform, "DecorationRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            GameObject gridRoot = EnsureRect(buildMapRoot.transform, "GridRoot", AnchorPreset.Center, new Vector2(0f, -80f), new Vector2(980f, 920f));
            EnsureRect(buildMapRoot.transform, "BuildingRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);

            for (int i = 0; i < 6; i++)
            {
                float x = -260f + i % 2 * 520f;
                float y = 260f - i / 2 * 260f;
                EnsureButton(gridRoot.transform, "BuildTile_" + (i + 1).ToString("00"), "Empty", AnchorPreset.Center, new Vector2(x, y), new Vector2(320f, 180f), new Color(1f, 1f, 1f, 0.22f));
            }

            GameObject buildPopup = EnsurePanel(parent, "BuildPopup", AnchorPreset.Center, Vector2.zero, new Vector2(900f, 760f), new Color(0.06f, 0.08f, 0.12f, 0.90f));
            EnsureButton(buildPopup.transform, "TowerButton", "Tower", AnchorPreset.Center, new Vector2(-220f, 120f), new Vector2(220f, 92f), new Color(0.72f, 0.48f, 0.98f, 1f));
            EnsureButton(buildPopup.transform, "BankButton", "Bank", AnchorPreset.Center, new Vector2(220f, 120f), new Vector2(220f, 92f), new Color(1f, 0.78f, 0.22f, 1f));
            EnsureButton(buildPopup.transform, "FactoryButton", "Factory", AnchorPreset.Center, new Vector2(-220f, -20f), new Vector2(220f, 92f), new Color(0.52f, 0.56f, 0.60f, 1f));
            EnsureButton(buildPopup.transform, "SchoolButton", "School", AnchorPreset.Center, new Vector2(220f, -20f), new Vector2(220f, 92f), new Color(0.30f, 0.78f, 0.95f, 1f));
            EnsureButton(buildPopup.transform, "EnergyButton", "Energy", AnchorPreset.Center, new Vector2(0f, -160f), new Vector2(260f, 88f), new Color(0.35f, 0.82f, 0.54f, 1f));
            EnsureButton(buildPopup.transform, "CloseButton", "Close", AnchorPreset.BottomMiddle, new Vector2(0f, 92f), new Vector2(240f, 82f), new Color(1f, 1f, 1f, 0.28f));

            Button closeButton = EnsureButton(parent, "CloseButton", "Close", AnchorPreset.TopLeft, new Vector2(52f, -78f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));
            EnsureCloseButtonPriority(closeButton);
        }

        private static void BuildShopScreen(Transform parent)
        {
            EnsureFullscreenBackground(parent, "Background", new Color(0.89f, 0.67f, 0.31f, 1f), true);
            EnsureRect(parent, "ShopContentRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            GameObject categoryTabs = EnsureRect(parent, "CategoryTabs", AnchorPreset.BottomStretch, new Vector2(0f, 72f), new Vector2(0f, 126f));
            EnsureButton(categoryTabs.transform, "CostumeTab", "Costume", AnchorPreset.Center, new Vector2(-340f, 0f), new Vector2(300f, 82f), new Color(1f, 1f, 1f, 0.25f));
            EnsureButton(categoryTabs.transform, "ItemTab", "Item", AnchorPreset.Center, Vector2.zero, new Vector2(300f, 82f), new Color(1f, 1f, 1f, 0.25f));
            EnsureButton(categoryTabs.transform, "LauncherTab", "Launcher", AnchorPreset.Center, new Vector2(340f, 0f), new Vector2(300f, 82f), new Color(1f, 1f, 1f, 0.25f));

            GameObject itemListRoot = EnsureRect(parent, "ItemListRoot", AnchorPreset.Center, new Vector2(0f, -120f), new Vector2(980f, 880f));
            for (int i = 0; i < 3; i++)
            {
                EnsureButton(itemListRoot.transform, "ShopItemSlot_" + (i + 1).ToString("00"), "Item", AnchorPreset.Center, new Vector2(0f, 260f - i * 260f), new Vector2(760f, 180f), new Color(1f, 1f, 1f, 0.22f));
            }

            Button closeButton = EnsureButton(parent, "CloseButton", "Close", AnchorPreset.TopLeft, new Vector2(52f, -78f), new Vector2(168f, 76f), new Color(1f, 1f, 1f, 0.28f));
            EnsureCloseButtonPriority(closeButton);
        }

        private static void BuildWorldRoot()
        {
            GameObject worldRoot = GameObject.Find("WorldRoot");
            if (worldRoot == null)
            {
                worldRoot = new GameObject("WorldRoot");
                Undo.RegisterCreatedObjectUndo(worldRoot, "Create WorldRoot");
            }

            BuildWorldSection(worldRoot.transform, "FlightRoot");
            BuildWorldSection(worldRoot.transform, "BuildRoot");
            BuildWorldSection(worldRoot.transform, "ShopRoot");
        }

        private static void BuildWorldSection(Transform parent, string sectionName)
        {
            GameObject section = EnsureChild(parent, sectionName);
            EnsureChild(section.transform, "CharacterSlot");
            EnsureChild(section.transform, "SpineSlot");
            EnsureChild(section.transform, "EffectSlot");
        }

        private static GameObject EnsureScreen(Transform parent, string objectName, Color backgroundColor)
        {
            return EnsurePanel(parent, objectName, AnchorPreset.Stretch, Vector2.zero, Vector2.zero, backgroundColor);
        }

        private static GameObject EnsurePanel(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(panel);
            image.color = color;
            image.type = Image.Type.Sliced;
            return panel;
        }

        private static Button EnsureButton(Transform parent, string objectName, string label, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject buttonObject = EnsurePanel(parent, objectName, preset, position, size, color);
            Button button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = buttonObject.GetComponent<Image>();
            EnsureComponent<UIButtonFeedback>(buttonObject);
            EnsureText(buttonObject.transform, "Text", label, AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 26f, TextAlignmentOptions.Center);
            return button;
        }

        private static void EnsureCloseButtonPriority(Button button)
        {
            if (button == null)
            {
                return;
            }

            Canvas canvas = EnsureComponent<Canvas>(button.gameObject);
            canvas.overrideSorting = true;
            canvas.sortingOrder = 50;
            EnsureComponent<GraphicRaycaster>(button.gameObject);
        }

        private static Image EnsureImage(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject imageObject = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(imageObject);
            image.color = color;
            image.type = Image.Type.Sliced;
            return image;
        }

        private static Image EnsureFullscreenBackground(Transform parent, string objectName, Color color, bool preserveAspect)
        {
            GameObject backgroundObject = EnsureRect(parent, objectName, AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image image = EnsureComponent<Image>(backgroundObject);
            image.color = color;
            image.type = Image.Type.Simple;
            image.preserveAspect = preserveAspect;
            return image;
        }

        private static TextMeshProUGUI EnsureText(Transform parent, string objectName, string text, AnchorPreset preset, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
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

        private static GameObject EnsureSlot(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size)
        {
            GameObject slot = EnsureRect(parent, objectName, preset, position, size);
            GameObject imageSlot = EnsureChild(slot.transform, "ImageSlot");
            GameObject spineSlot = EnsureChild(slot.transform, "SpineSlot");
            GameObject effectSlot = EnsureChild(slot.transform, "EffectSlot");
            SpineSlotPlaceholder placeholder = EnsureComponent<SpineSlotPlaceholder>(slot);
            placeholder.Configure(imageSlot.transform, spineSlot.transform, effectSlot.transform);
            return slot;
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
            ApplyAnchorPreset(rectTransform, preset);

            if (preset == AnchorPreset.Stretch)
            {
                rectTransform.offsetMin = position;
                rectTransform.offsetMax = size;
            }
            else if (preset == AnchorPreset.TopStretch || preset == AnchorPreset.BottomStretch)
            {
                rectTransform.anchoredPosition = position;
                rectTransform.sizeDelta = size;
            }
            else
            {
                rectTransform.anchoredPosition = position;
                rectTransform.sizeDelta = size;
            }

            return target;
        }

        private static GameObject EnsureChild(Transform parent, string objectName)
        {
            Transform existing = parent == null ? null : parent.Find(objectName);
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

        private static void MoveDirectChild(Transform oldParent, Transform newParent, string childName)
        {
            if (oldParent == null || newParent == null)
            {
                return;
            }

            Transform child = oldParent.Find(childName);
            if (child != null && child.parent != newParent)
            {
                child.SetParent(newParent, false);
            }
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component == null ? target.AddComponent<T>() : component;
        }

        private static void ApplyAnchorPreset(RectTransform rectTransform, AnchorPreset preset)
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
                case AnchorPreset.BottomStretch:
                    rectTransform.anchorMin = new Vector2(0f, 0f);
                    rectTransform.anchorMax = new Vector2(1f, 0f);
                    rectTransform.pivot = new Vector2(0.5f, 0f);
                    break;
                case AnchorPreset.LeftMiddle:
                    rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    rectTransform.pivot = new Vector2(0f, 0.5f);
                    break;
                case AnchorPreset.TopMiddle:
                    rectTransform.anchorMin = new Vector2(0.5f, 1f);
                    rectTransform.anchorMax = new Vector2(0.5f, 1f);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    break;
                case AnchorPreset.TopRight:
                    rectTransform.anchorMin = new Vector2(1f, 1f);
                    rectTransform.anchorMax = new Vector2(1f, 1f);
                    rectTransform.pivot = new Vector2(1f, 1f);
                    break;
                case AnchorPreset.TopLeft:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = new Vector2(0f, 1f);
                    rectTransform.pivot = new Vector2(0f, 1f);
                    break;
                case AnchorPreset.BottomLeft:
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.zero;
                    rectTransform.pivot = Vector2.zero;
                    break;
                case AnchorPreset.BottomMiddle:
                    rectTransform.anchorMin = new Vector2(0.5f, 0f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0f);
                    rectTransform.pivot = new Vector2(0.5f, 0f);
                    break;
                case AnchorPreset.BottomRight:
                    rectTransform.anchorMin = new Vector2(1f, 0f);
                    rectTransform.anchorMax = new Vector2(1f, 0f);
                    rectTransform.pivot = new Vector2(1f, 0f);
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
            BottomStretch,
            LeftMiddle,
            Center,
            TopMiddle,
            TopRight,
            TopLeft,
            BottomLeft,
            BottomMiddle,
            BottomRight
        }
    }
}

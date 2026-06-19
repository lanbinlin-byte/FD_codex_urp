using FlightDreamer.ResourceSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    public static class ResourceHudBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateHudIfMissing()
        {
            ResourceWallet wallet = Object.FindFirstObjectByType<ResourceWallet>();
            if (wallet == null)
            {
                GameObject walletObject = new GameObject("ResourceSystem");
                wallet = walletObject.AddComponent<ResourceWallet>();
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (wallet.GetComponent<ResourceDebugHotkeys>() == null)
            {
                wallet.gameObject.AddComponent<ResourceDebugHotkeys>();
            }
#endif

            if (TryConfigureSceneHud(wallet))
            {
                return;
            }

            if (Object.FindFirstObjectByType<ResourceHudView>() != null)
            {
                return;
            }

            CreateHud(wallet);
        }

        private static bool TryConfigureSceneHud(ResourceWallet wallet)
        {
            GameObject topHud = GameObject.Find("TopHUD");
            if (topHud == null)
            {
                return false;
            }

            Image topHudImage = topHud.GetComponent<Image>();
            if (topHudImage != null)
            {
                topHudImage.raycastTarget = false;
            }

            CanvasGroup hudCanvasGroup = topHud.GetComponent<CanvasGroup>();
            if (hudCanvasGroup == null)
            {
                hudCanvasGroup = topHud.AddComponent<CanvasGroup>();
            }

            ResourceHudView hudView = topHud.GetComponent<ResourceHudView>();
            if (hudView == null)
            {
                hudView = topHud.AddComponent<ResourceHudView>();
            }

            Button avatarButton = FindOrCreateButton(topHud.transform, "AvatarButton");
            TMP_Text avatarText = FindText(avatarButton.transform, "Text");

            Button starsButton = FindOrCreateButton(topHud.transform, "StarGroup");
            TMP_Text starsText = FindText(topHud.transform, "StarGroup/StarText");

            Button coinsButton = FindOrCreateButton(topHud.transform, "CoinGroup");
            TMP_Text coinsText = FindText(topHud.transform, "CoinGroup/CoinText");

            Button crystalsButton = FindOrCreateButton(topHud.transform, "CrystalGroup");
            TMP_Text crystalsText = FindText(topHud.transform, "CrystalGroup/CrystalText");

            Button ironOreButton = FindOrCreateButton(topHud.transform, "IronGroup");
            TMP_Text ironOreText = FindText(topHud.transform, "IronGroup/IronText");

            GameObject popupRootObject = GameObject.Find("PopupRoot");
            Transform popupRoot = popupRootObject == null ? topHud.transform.root : popupRootObject.transform;

            if (!TryBindSceneInfoPopup(
                popupRoot,
                out GameObject popup,
                out TMP_Text popupTitleText,
                out TMP_Text popupBodyText,
                out TMP_InputField nicknameInput,
                out Toggle soundToggle,
                out Toggle musicToggle,
                out Toggle vibrationToggle,
                out TMP_InputField starsInput,
                out TMP_InputField coinsInput,
                out TMP_InputField crystalsInput,
                out TMP_InputField ironOreInput,
                out Button applyGmButton,
                out Button closeButton))
            {
                popup = CreateInfoPopup(
                    popupRoot,
                    out popupTitleText,
                    out popupBodyText,
                    out nicknameInput,
                    out soundToggle,
                    out musicToggle,
                    out vibrationToggle,
                    out starsInput,
                    out coinsInput,
                    out crystalsInput,
                    out ironOreInput,
                    out applyGmButton,
                    out closeButton);
            }

            hudView.Configure(
                wallet,
                hudCanvasGroup,
                avatarButton,
                avatarText,
                starsButton,
                starsText,
                coinsButton,
                coinsText,
                crystalsButton,
                crystalsText,
                ironOreButton,
                ironOreText,
                popup,
                popupTitleText,
                popupBodyText,
                nicknameInput,
                soundToggle,
                musicToggle,
                vibrationToggle,
                starsInput,
                coinsInput,
                crystalsInput,
                ironOreInput,
                applyGmButton,
                closeButton);

            return true;
        }

        private static bool TryBindSceneInfoPopup(
            Transform popupRoot,
            out GameObject popup,
            out TMP_Text titleText,
            out TMP_Text bodyText,
            out TMP_InputField nicknameInput,
            out Toggle soundToggle,
            out Toggle musicToggle,
            out Toggle vibrationToggle,
            out TMP_InputField starsInput,
            out TMP_InputField coinsInput,
            out TMP_InputField crystalsInput,
            out TMP_InputField ironOreInput,
            out Button applyGmButton,
            out Button closeButton)
        {
            popup = null;
            titleText = null;
            bodyText = null;
            nicknameInput = null;
            soundToggle = null;
            musicToggle = null;
            vibrationToggle = null;
            starsInput = null;
            coinsInput = null;
            crystalsInput = null;
            ironOreInput = null;
            applyGmButton = null;
            closeButton = null;

            Transform panel = popupRoot == null ? null : popupRoot.Find("Panel_HudInfoPopup");
            if (panel == null)
            {
                return false;
            }

            popup = panel.gameObject;
            titleText = FindText(panel, "Txt_HudPopupTitle");
            bodyText = FindText(panel, "Txt_HudPopupBody");
            nicknameInput = FindComponent<TMP_InputField>(panel, "Input_Nickname");
            soundToggle = FindComponent<Toggle>(panel, "Toggle_Sound");
            musicToggle = FindComponent<Toggle>(panel, "Toggle_Music");
            vibrationToggle = FindComponent<Toggle>(panel, "Toggle_Vibration");
            starsInput = FindComponent<TMP_InputField>(panel, "Input_GMStars");
            coinsInput = FindComponent<TMP_InputField>(panel, "Input_GMCoins");
            crystalsInput = FindComponent<TMP_InputField>(panel, "Input_GMCrystals");
            ironOreInput = FindComponent<TMP_InputField>(panel, "Input_GMIronOre");
            applyGmButton = FindComponent<Button>(panel, "Btn_ApplyGMResources");
            closeButton = FindComponent<Button>(panel, "Btn_HudPopupClose");
            ApplyChineseFont(panel);
            popup.SetActive(false);

            return titleText != null
                && bodyText != null
                && closeButton != null;
        }

        private static void CreateHud(ResourceWallet wallet)
        {
            GameObject canvasObject = new GameObject("Canvas_ResourceHUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1302f, 2821f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObject.AddComponent<GraphicRaycaster>();

            GameObject topBarObject = new GameObject("HUD_TopBar");
            topBarObject.transform.SetParent(canvasObject.transform, false);

            RectTransform topBarRect = topBarObject.AddComponent<RectTransform>();
            topBarRect.anchorMin = new Vector2(0f, 1f);
            topBarRect.anchorMax = new Vector2(1f, 1f);
            topBarRect.pivot = new Vector2(0.5f, 1f);
            topBarRect.anchoredPosition = Vector2.zero;
            topBarRect.sizeDelta = new Vector2(0f, 72f);

            CanvasGroup hudCanvasGroup = topBarObject.AddComponent<CanvasGroup>();

            HorizontalLayoutGroup layout = topBarObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 16, 0);
            layout.spacing = 16f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            ResourceHudView hudView = topBarObject.AddComponent<ResourceHudView>();
            Button avatarButton = CreateHudButton(topBarObject.transform, "Btn_Avatar", "Pilot", 96f, new Color(1f, 0.92f, 0.38f, 1f), out TMP_Text avatarText);
            Button starsButton = CreateHudButton(topBarObject.transform, "Btn_Stars", "Stars: 0", 170f, new Color(1f, 0.86f, 0.24f, 0.92f), out TMP_Text starsText);
            Button coinsButton = CreateHudButton(topBarObject.transform, "Btn_Coins", "Coins: 0", 170f, new Color(1f, 0.68f, 0.22f, 0.92f), out TMP_Text coinsText);
            Button crystalsButton = CreateHudButton(topBarObject.transform, "Btn_Crystals", "Crystals: 0", 190f, new Color(0.30f, 0.78f, 0.95f, 0.92f), out TMP_Text crystalsText);
            Button ironOreButton = CreateHudButton(topBarObject.transform, "Btn_IronOre", "Iron: 0", 170f, new Color(0.52f, 0.56f, 0.60f, 0.92f), out TMP_Text ironOreText);

            GameObject popup = CreateInfoPopup(
                canvasObject.transform,
                out TMP_Text popupTitleText,
                out TMP_Text popupBodyText,
                out TMP_InputField nicknameInput,
                out Toggle soundToggle,
                out Toggle musicToggle,
                out Toggle vibrationToggle,
                out TMP_InputField starsInput,
                out TMP_InputField coinsInput,
                out TMP_InputField crystalsInput,
                out TMP_InputField ironOreInput,
                out Button applyGmButton,
                out Button closeButton);

            hudView.Configure(
                wallet,
                hudCanvasGroup,
                avatarButton,
                avatarText,
                starsButton,
                starsText,
                coinsButton,
                coinsText,
                crystalsButton,
                crystalsText,
                ironOreButton,
                ironOreText,
                popup,
                popupTitleText,
                popupBodyText,
                nicknameInput,
                soundToggle,
                musicToggle,
                vibrationToggle,
                starsInput,
                coinsInput,
                crystalsInput,
                ironOreInput,
                applyGmButton,
                closeButton);
        }

        private static Button FindOrCreateButton(Transform root, string path)
        {
            Transform target = root.Find(path);
            if (target == null)
            {
                target = new GameObject(path).transform;
                target.SetParent(root, false);
                RectTransform rectTransform = target.gameObject.AddComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(180f, 54f);
                Image image = target.gameObject.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0.18f);
            }

            Button button = target.GetComponent<Button>();
            if (button == null)
            {
                button = target.gameObject.AddComponent<Button>();
            }

            if (button.targetGraphic == null)
            {
                button.targetGraphic = target.GetComponent<Graphic>();
            }

            if (target.GetComponent<UIButtonFeedback>() == null)
            {
                target.gameObject.AddComponent<UIButtonFeedback>();
            }

            return button;
        }

        private static TMP_Text FindText(Transform root, string path)
        {
            Transform target = root.Find(path);
            return target == null ? null : target.GetComponent<TMP_Text>();
        }

        private static T FindComponent<T>(Transform root, string path) where T : Component
        {
            Transform target = root == null ? null : root.Find(path);
            return target == null ? null : target.GetComponent<T>();
        }

        private static Button CreateHudButton(
            Transform parent,
            string objectName,
            string textValue,
            float width,
            Color color,
            out TMP_Text label)
        {
            GameObject buttonObject = new GameObject(objectName);
            buttonObject.transform.SetParent(parent, false);

            RectTransform rectTransform = buttonObject.AddComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(width, 44f);

            Image image = buttonObject.AddComponent<Image>();
            image.color = color;

            Button button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            buttonObject.AddComponent<UIButtonFeedback>();

            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
            button.colors = colors;

            label = CreateText(buttonObject.transform, "Txt_" + objectName, textValue, 24f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));

            LayoutElement layoutElement = buttonObject.AddComponent<LayoutElement>();
            layoutElement.minWidth = width;
            layoutElement.preferredWidth = width;
            layoutElement.preferredHeight = 44f;

            return button;
        }

        private static GameObject CreateInfoPopup(
            Transform parent,
            out TMP_Text titleText,
            out TMP_Text bodyText,
            out TMP_InputField nicknameInput,
            out Toggle soundToggle,
            out Toggle musicToggle,
            out Toggle vibrationToggle,
            out TMP_InputField starsInput,
            out TMP_InputField coinsInput,
            out TMP_InputField crystalsInput,
            out TMP_InputField ironOreInput,
            out Button applyGmButton,
            out Button closeButton)
        {
            GameObject panel = new GameObject("Panel_HudInfoPopup");
            panel.transform.SetParent(parent, false);

            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = new Vector2(560f, 430f);

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.06f, 0.08f, 0.12f, 0.92f);

            titleText = CreateText(panel.transform, "Txt_HudPopupTitle", "\u4fe1\u606f", 34f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.84f));
            bodyText = CreateText(panel.transform, "Txt_HudPopupBody", "\u8bf4\u660e", 22f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.66f));
            bodyText.rectTransform.sizeDelta = new Vector2(470f, 120f);

            nicknameInput = CreateNicknameInput(panel.transform);
            soundToggle = CreateSettingToggle(panel.transform, "Toggle_Sound", "\u97f3\u6548", new Vector2(0.26f, 0.40f));
            musicToggle = CreateSettingToggle(panel.transform, "Toggle_Music", "\u97f3\u4e50", new Vector2(0.50f, 0.40f));
            vibrationToggle = CreateSettingToggle(panel.transform, "Toggle_Vibration", "\u9707\u52a8", new Vector2(0.74f, 0.40f));

            starsInput = CreateGmInput(panel.transform, "Input_GMStars", "\u661f\u661f", new Vector2(-150f, -8f));
            coinsInput = CreateGmInput(panel.transform, "Input_GMCoins", "\u91d1\u5e01", new Vector2(150f, -8f));
            crystalsInput = CreateGmInput(panel.transform, "Input_GMCrystals", "\u6c34\u6676", new Vector2(-150f, -82f));
            ironOreInput = CreateGmInput(panel.transform, "Input_GMIronOre", "\u77ff\u77f3", new Vector2(150f, -82f));
            applyGmButton = CreateSimpleButton(panel.transform, "Btn_ApplyGMResources", "\u5e94\u7528", new Vector2(0.32f, 0.15f), new Color(0.35f, 0.82f, 0.54f, 1f));

            closeButton = CreateSimpleButton(panel.transform, "Btn_HudPopupClose", "\u5173\u95ed", new Vector2(0.68f, 0.15f), new Color(1f, 1f, 1f, 0.28f));

            ApplyChineseFont(panel.transform);
            panel.SetActive(false);
            return panel;
        }

        private static TMP_InputField CreateGmInput(Transform parent, string objectName, string placeholderText, Vector2 anchoredPosition)
        {
            TextMeshProUGUI labelText = CreateText(parent, "Txt_" + objectName + "Label", placeholderText, 21f, TextAlignmentOptions.Right, new Vector2(0.5f, 0.5f));
            labelText.rectTransform.anchoredPosition = anchoredPosition + new Vector2(-150f, 0f);
            labelText.rectTransform.sizeDelta = new Vector2(90f, 42f);

            GameObject inputObject = new GameObject(objectName);
            inputObject.transform.SetParent(parent, false);

            RectTransform inputRect = inputObject.AddComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.5f, 0.5f);
            inputRect.anchorMax = new Vector2(0.5f, 0.5f);
            inputRect.pivot = new Vector2(0.5f, 0.5f);
            inputRect.anchoredPosition = anchoredPosition + new Vector2(30f, 0f);
            inputRect.sizeDelta = new Vector2(180f, 54f);

            Image inputImage = inputObject.AddComponent<Image>();
            inputImage.color = new Color(1f, 1f, 1f, 0.18f);

            TMP_InputField input = inputObject.AddComponent<TMP_InputField>();
            input.contentType = TMP_InputField.ContentType.IntegerNumber;
            TextMeshProUGUI text = CreateText(inputObject.transform, "Txt_" + objectName + "Value", "0", 22f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            TextMeshProUGUI placeholder = CreateText(inputObject.transform, "Txt_" + objectName + "Placeholder", "0", 22f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            placeholder.color = new Color(1f, 1f, 1f, 0.45f);
            input.textComponent = text;
            input.placeholder = placeholder;
            return input;
        }

        private static TMP_InputField CreateNicknameInput(Transform parent)
        {
            GameObject inputObject = new GameObject("Input_Nickname");
            inputObject.transform.SetParent(parent, false);

            RectTransform inputRect = inputObject.AddComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.5f, 0.52f);
            inputRect.anchorMax = new Vector2(0.5f, 0.52f);
            inputRect.pivot = new Vector2(0.5f, 0.5f);
            inputRect.anchoredPosition = Vector2.zero;
            inputRect.sizeDelta = new Vector2(360f, 54f);

            Image inputImage = inputObject.AddComponent<Image>();
            inputImage.color = new Color(1f, 1f, 1f, 0.18f);

            TMP_InputField input = inputObject.AddComponent<TMP_InputField>();
            TextMeshProUGUI text = CreateText(inputObject.transform, "Txt_NicknameValue", "\u98de\u884c\u68a6\u60f3\u5bb6", 24f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            TextMeshProUGUI placeholder = CreateText(inputObject.transform, "Txt_NicknamePlaceholder", "\u6635\u79f0", 24f, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f));
            placeholder.color = new Color(1f, 1f, 1f, 0.45f);
            input.textComponent = text;
            input.placeholder = placeholder;
            input.text = "\u98de\u884c\u68a6\u60f3\u5bb6";
            return input;
        }

        private static Toggle CreateSettingToggle(Transform parent, string objectName, string label, Vector2 anchor)
        {
            GameObject toggleObject = new GameObject(objectName);
            toggleObject.transform.SetParent(parent, false);

            RectTransform toggleRect = toggleObject.AddComponent<RectTransform>();
            toggleRect.anchorMin = anchor;
            toggleRect.anchorMax = anchor;
            toggleRect.pivot = new Vector2(0.5f, 0.5f);
            toggleRect.anchoredPosition = Vector2.zero;
            toggleRect.sizeDelta = new Vector2(130f, 44f);

            Toggle toggle = toggleObject.AddComponent<Toggle>();
            GameObject background = new GameObject("Img_Checkbox");
            background.transform.SetParent(toggleObject.transform, false);
            RectTransform backgroundRect = background.AddComponent<RectTransform>();
            backgroundRect.anchorMin = new Vector2(0f, 0.5f);
            backgroundRect.anchorMax = new Vector2(0f, 0.5f);
            backgroundRect.pivot = new Vector2(0f, 0.5f);
            backgroundRect.anchoredPosition = Vector2.zero;
            backgroundRect.sizeDelta = new Vector2(34f, 34f);

            Image backgroundImage = background.AddComponent<Image>();
            backgroundImage.color = new Color(1f, 1f, 1f, 0.22f);
            toggle.targetGraphic = backgroundImage;

            GameObject checkmark = new GameObject("Img_Checkmark");
            checkmark.transform.SetParent(background.transform, false);
            RectTransform checkmarkRect = checkmark.AddComponent<RectTransform>();
            checkmarkRect.anchorMin = Vector2.zero;
            checkmarkRect.anchorMax = Vector2.one;
            checkmarkRect.offsetMin = new Vector2(7f, 7f);
            checkmarkRect.offsetMax = new Vector2(-7f, -7f);

            Image checkmarkImage = checkmark.AddComponent<Image>();
            checkmarkImage.color = new Color(0.35f, 0.82f, 0.54f, 1f);
            toggle.graphic = checkmarkImage;
            toggle.isOn = true;

            TMP_Text labelText = CreateText(toggleObject.transform, "Txt_" + label, label, 20f, TextAlignmentOptions.Left, new Vector2(0.64f, 0.5f));
            labelText.rectTransform.sizeDelta = new Vector2(92f, 34f);
            return toggle;
        }

        private static Button CreateSimpleButton(Transform parent, string objectName, string label, Vector2 anchor, Color color)
        {
            Button button = CreateHudButton(parent, objectName, label, 170f, color, out TMP_Text buttonText);
            RectTransform rectTransform = button.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            buttonText.fontSize = 24f;
            ApplyEditorPopupButtonSprite(button);
            return button;
        }

        private static void ApplyEditorPopupButtonSprite(Button button)
        {
            if (button == null)
            {
                return;
            }

#if UNITY_EDITOR
            Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/Buttons/pop_up_button.png");
            Image image = button.GetComponent<Image>();
            if (sprite != null && image != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
                image.type = HasSpriteBorder(sprite) ? Image.Type.Sliced : Image.Type.Simple;
            }
#endif
        }

        private static bool HasSpriteBorder(Sprite sprite)
        {
            if (sprite == null)
            {
                return false;
            }

            Vector4 border = sprite.border;
            return border.x > 0f || border.y > 0f || border.z > 0f || border.w > 0f;
        }

        private static TextMeshProUGUI CreateText(
            Transform parent,
            string objectName,
            string textValue,
            float fontSize,
            TextAlignmentOptions alignment,
            Vector2 anchor)
        {
            GameObject textObject = new GameObject(objectName);
            textObject.transform.SetParent(parent, false);

            RectTransform rectTransform = textObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.sizeDelta = new Vector2(480f, 54f);

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.text = textValue;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;
            ApplyChineseFont(text);

            return text;
        }

        private static void ApplyChineseFont(Transform root)
        {
            if (root == null)
            {
                return;
            }

            TMP_FontAsset font = LoadChineseFont();
            if (font == null)
            {
                return;
            }

            TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                ApplyChineseFont(texts[i], font);
            }
        }

        private static void ApplyChineseFont(TMP_Text text)
        {
            ApplyChineseFont(text, LoadChineseFont());
        }

        private static void ApplyChineseFont(TMP_Text text, TMP_FontAsset font)
        {
            if (text == null || font == null)
            {
                return;
            }

            text.font = font;
            text.characterSpacing = 0f;
            text.wordSpacing = 0f;
            text.lineSpacing = 0f;
        }

        private static TMP_FontAsset LoadChineseFont()
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SimHei_TMP.asset");
#else
            return null;
#endif
        }
    }
}

using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class HudPopupArtSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup HUD Popup Art";
        private const string PopupSpritePath = "Assets/Art/UI/Buttons/pop_up.png";
        private const string PopupButtonSpritePath = "Assets/Art/UI/Buttons/pop_up_button.png";
        private const string ChineseFontPath = "Assets/Fonts/SimHei_TMP.asset";
        private const string RequiredChineseGlyphs = "\u4fe1\u606f\u8bf4\u660e\u97f3\u6548\u4e50\u9707\u52a8\u661f\u91d1\u5e01\u6c34\u6676\u77ff\u77f3\u5e94\u7528\u5173\u95ed\u98de\u884c\u68a6\u60f3\u5bb6\u6635\u79f0\u73a9\u8bbe\u7f6e\u4ea7\u51fa\u6765\u6e90\u7528\u9014\u5efa\u9020\u5347\u7ea7\u5546\u5e97\u9053\u5177\u53d1\u5c04\u5668\u672a\u7b49\u9762\u677f\u8d44\u6e90\u5df2\u6570\u503c\u8f93\u5165\u540e\u70b9\u51fb\u5f00\u53d1\u6d4b\u8bd5";

        private enum AnchorPreset
        {
            Center
        }

        [MenuItem(MenuPath)]
        public static void SetupHudPopupArt()
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogWarning("[Flight Dreamer] Canvas not found. Open SampleScene first.");
                return;
            }

            GameObject popupRoot = EnsureRect(canvas.transform, "PopupRoot", AnchorPreset.Center, Vector2.zero, Vector2.zero);
            RectTransform popupRootRect = popupRoot.GetComponent<RectTransform>();
            if (popupRoot.transform.parent == canvas.transform && popupRoot.transform.childCount == 0)
            {
                popupRootRect.anchorMin = Vector2.zero;
                popupRootRect.anchorMax = Vector2.one;
                popupRootRect.offsetMin = Vector2.zero;
                popupRootRect.offsetMax = Vector2.zero;
            }

            GameObject panel = EnsureImage(popupRoot.transform, "Panel_HudInfoPopup", AnchorPreset.Center, Vector2.zero, new Vector2(560f, 430f), new Color(0.06f, 0.08f, 0.12f, 0.92f), true);
            Image panelImage = panel.GetComponent<Image>();
            Sprite popupSprite = LoadSprite(PopupSpritePath);
            if (popupSprite != null)
            {
                panelImage.sprite = popupSprite;
                panelImage.color = Color.white;
                panelImage.type = HasSpriteBorder(popupSprite) ? Image.Type.Sliced : Image.Type.Simple;
            }

            EnsureText(panel.transform, "Txt_HudPopupTitle", "\u4fe1\u606f", new Vector2(0.5f, 0.84f), new Vector2(470f, 54f), 34f, TextAlignmentOptions.Center);
            TMP_Text bodyText = EnsureText(panel.transform, "Txt_HudPopupBody", "\u8bf4\u660e", new Vector2(0.5f, 0.66f), new Vector2(470f, 120f), 22f, TextAlignmentOptions.Center);
            bodyText.enableWordWrapping = true;

            EnsureNicknameInput(panel.transform);
            EnsureToggle(panel.transform, "Toggle_Sound", "\u97f3\u6548", new Vector2(0.26f, 0.40f));
            EnsureToggle(panel.transform, "Toggle_Music", "\u97f3\u4e50", new Vector2(0.50f, 0.40f));
            EnsureToggle(panel.transform, "Toggle_Vibration", "\u9707\u52a8", new Vector2(0.74f, 0.40f));

            EnsureGmInput(panel.transform, "Input_GMStars", "\u661f\u661f", new Vector2(-150f, -8f));
            EnsureGmInput(panel.transform, "Input_GMCoins", "\u91d1\u5e01", new Vector2(150f, -8f));
            EnsureGmInput(panel.transform, "Input_GMCrystals", "\u6c34\u6676", new Vector2(-150f, -82f));
            EnsureGmInput(panel.transform, "Input_GMIronOre", "\u77ff\u77f3", new Vector2(150f, -82f));
            EnsureButton(panel.transform, "Btn_ApplyGMResources", "\u5e94\u7528", new Vector2(0.32f, 0.15f), new Vector2(170f, 44f), new Color(0.35f, 0.82f, 0.54f, 1f));
            EnsureButton(panel.transform, "Btn_HudPopupClose", "\u5173\u95ed", new Vector2(0.68f, 0.15f), new Vector2(170f, 44f), new Color(1f, 1f, 1f, 0.28f));
            ApplyButtonArtToChildren(panel.transform, LoadSprite(PopupButtonSpritePath));
            ApplyChineseFontToChildren(panel.transform);

            panel.SetActive(false);
            EditorUtility.SetDirty(panel);
            EditorSceneManager.MarkSceneDirty(panel.scene);
            Debug.Log("[Flight Dreamer] HUD popup art setup completed. Panel_HudInfoPopup now uses pop_up.png.");
        }

        private static void EnsureNicknameInput(Transform parent)
        {
            GameObject inputObject = EnsureImage(parent, "Input_Nickname", AnchorPreset.Center, Vector2.zero, new Vector2(360f, 54f), new Color(1f, 1f, 1f, 0.18f), true);
            RectTransform rectTransform = inputObject.GetComponent<RectTransform>();
            if (inputObject.transform.childCount == 0)
            {
                rectTransform.anchorMin = new Vector2(0.5f, 0.52f);
                rectTransform.anchorMax = new Vector2(0.5f, 0.52f);
            }

            TMP_InputField input = EnsureComponent<TMP_InputField>(inputObject);
            TextMeshProUGUI valueText = EnsureText(inputObject.transform, "Txt_NicknameValue", "\u98de\u884c\u68a6\u60f3\u5bb6", new Vector2(0.5f, 0.5f), new Vector2(340f, 44f), 24f, TextAlignmentOptions.Center) as TextMeshProUGUI;
            TextMeshProUGUI placeholderText = EnsureText(inputObject.transform, "Txt_NicknamePlaceholder", "\u6635\u79f0", new Vector2(0.5f, 0.5f), new Vector2(340f, 44f), 24f, TextAlignmentOptions.Center) as TextMeshProUGUI;
            if (placeholderText != null)
            {
                placeholderText.color = new Color(1f, 1f, 1f, 0.45f);
            }

            input.textComponent = valueText;
            input.placeholder = placeholderText;
            input.text = "\u98de\u884c\u68a6\u60f3\u5bb6";
        }

        private static void EnsureGmInput(Transform parent, string objectName, string label, Vector2 position)
        {
            TMP_Text labelText = EnsureText(parent, "Txt_" + objectName + "Label", label, new Vector2(0.5f, 0.5f), new Vector2(90f, 42f), 21f, TextAlignmentOptions.Right);
            labelText.rectTransform.anchoredPosition = position + new Vector2(-150f, 0f);

            GameObject inputObject = EnsureImage(parent, objectName, AnchorPreset.Center, position, new Vector2(160f, 42f), new Color(1f, 1f, 1f, 0.18f), true);
            TMP_InputField input = EnsureComponent<TMP_InputField>(inputObject);
            TextMeshProUGUI valueText = EnsureText(inputObject.transform, "Txt_" + objectName + "Value", "0", new Vector2(0.5f, 0.5f), new Vector2(140f, 34f), 22f, TextAlignmentOptions.Center) as TextMeshProUGUI;
            TextMeshProUGUI placeholderText = EnsureText(inputObject.transform, "Txt_" + objectName + "Placeholder", "0", new Vector2(0.5f, 0.5f), new Vector2(140f, 34f), 22f, TextAlignmentOptions.Center) as TextMeshProUGUI;
            if (placeholderText != null)
            {
                placeholderText.color = new Color(1f, 1f, 1f, 0.45f);
            }

            input.textComponent = valueText;
            input.placeholder = placeholderText;
        }

        private static void EnsureToggle(Transform parent, string objectName, string label, Vector2 anchor)
        {
            GameObject toggleObject = EnsureRect(parent, objectName, AnchorPreset.Center, Vector2.zero, new Vector2(130f, 44f));
            RectTransform toggleRect = toggleObject.GetComponent<RectTransform>();
            if (toggleObject.transform.childCount == 0)
            {
                toggleRect.anchorMin = anchor;
                toggleRect.anchorMax = anchor;
            }

            Toggle toggle = EnsureComponent<Toggle>(toggleObject);
            GameObject background = EnsureImage(toggleObject.transform, "Img_Checkbox", AnchorPreset.Center, Vector2.zero, new Vector2(34f, 34f), new Color(1f, 1f, 1f, 0.22f), true);
            RectTransform backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = new Vector2(0f, 0.5f);
            backgroundRect.anchorMax = new Vector2(0f, 0.5f);
            backgroundRect.pivot = new Vector2(0f, 0.5f);

            GameObject checkmark = EnsureImage(background.transform, "Img_Checkmark", AnchorPreset.Center, Vector2.zero, new Vector2(20f, 20f), new Color(0.35f, 0.82f, 0.54f, 1f), false);
            toggle.targetGraphic = background.GetComponent<Image>();
            toggle.graphic = checkmark.GetComponent<Image>();
            toggle.isOn = true;

            TMP_Text labelText = EnsureFirstText(toggleObject.transform, "Txt_" + objectName + "Label", label, new Vector2(0.64f, 0.5f), new Vector2(92f, 34f), 20f, TextAlignmentOptions.Left);
            labelText.rectTransform.sizeDelta = new Vector2(92f, 34f);
        }

        private static Button EnsureButton(Transform parent, string objectName, string label, Vector2 anchor, Vector2 size, Color color)
        {
            GameObject buttonObject = EnsureImage(parent, objectName, AnchorPreset.Center, Vector2.zero, size, color, true);
            RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
            if (buttonObject.transform.childCount == 0)
            {
                rectTransform.anchorMin = anchor;
                rectTransform.anchorMax = anchor;
            }

            Button button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = buttonObject.GetComponent<Image>();
            EnsureFirstText(buttonObject.transform, "Txt_" + objectName + "Label", label, new Vector2(0.5f, 0.5f), new Vector2(size.x - 20f, size.y - 8f), 24f, TextAlignmentOptions.Center);
            return button;
        }

        private static GameObject EnsureRect(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size)
        {
            Transform existing = parent == null ? null : parent.Find(objectName);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject gameObject = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(gameObject, "Create " + objectName);
            gameObject.transform.SetParent(parent, false);

            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = size;
            return gameObject;
        }

        private static GameObject EnsureImage(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color, bool raycastTarget)
        {
            GameObject gameObject = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(gameObject);
            image.color = color;
            image.raycastTarget = raycastTarget;
            return gameObject;
        }

        private static TMP_Text EnsureText(Transform parent, string objectName, string value, Vector2 anchor, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            bool existed = parent != null && parent.Find(objectName) != null;
            GameObject textObject = EnsureRect(parent, objectName, AnchorPreset.Center, Vector2.zero, size);
            RectTransform rectTransform = textObject.GetComponent<RectTransform>();
            if (!existed)
            {
                rectTransform.anchorMin = anchor;
                rectTransform.anchorMax = anchor;
            }

            TextMeshProUGUI text = EnsureComponent<TextMeshProUGUI>(textObject);
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;
            ApplyChineseFont(text);
            return text;
        }

        private static TMP_Text EnsureFirstText(Transform parent, string objectName, string value, Vector2 anchor, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            TMP_Text text = parent == null ? null : parent.GetComponentInChildren<TMP_Text>(true);
            if (text == null)
            {
                return EnsureText(parent, objectName, value, anchor, size, fontSize, alignment);
            }

            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;
            ApplyChineseFont(text);
            return text;
        }

        private static void ApplyChineseFontToChildren(Transform parent)
        {
            TMP_FontAsset font = LoadChineseFont();
            if (font == null || parent == null)
            {
                return;
            }

            TMP_Text[] texts = parent.GetComponentsInChildren<TMP_Text>(true);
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
            EditorUtility.SetDirty(text);
        }

        private static TMP_FontAsset LoadChineseFont()
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ChineseFontPath);
            if (font == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing Chinese TMP font: " + ChineseFontPath);
                return null;
            }

            font.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            font.TryAddCharacters(RequiredChineseGlyphs, out string missingCharacters);
            if (!string.IsNullOrEmpty(missingCharacters))
            {
                Debug.LogWarning("[Flight Dreamer] HUD popup font is missing glyphs: " + missingCharacters);
            }

            EditorUtility.SetDirty(font);
            return font;
        }

        private static void ApplyButtonArtToChildren(Transform parent, Sprite sprite)
        {
            if (sprite == null || parent == null)
            {
                return;
            }

            Button[] buttons = parent.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null)
                {
                    continue;
                }

                Image image = buttons[i].GetComponent<Image>();
                if (image == null)
                {
                    continue;
                }

                image.sprite = sprite;
                image.color = Color.white;
                image.type = HasSpriteBorder(sprite) ? Image.Type.Sliced : Image.Type.Simple;
                buttons[i].targetGraphic = image;
                EditorUtility.SetDirty(image);
            }
        }

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component == null ? target.AddComponent<T>() : component;
        }

        private static Sprite LoadSprite(string assetPath)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing HUD popup sprite: " + assetPath);
            }

            return sprite;
        }

        private static bool HasSpriteBorder(Sprite sprite)
        {
            Vector4 border = sprite.border;
            return border.x > 0f || border.y > 0f || border.z > 0f || border.w > 0f;
        }
    }
}

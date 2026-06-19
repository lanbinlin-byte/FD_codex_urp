using System.IO;
using FlightDreamer.Build;
using FlightDreamer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class BuildInfoPopupUiSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Build Info Popup UI";
        private const string RequiredChineseGlyphs = "\u94f6\u884c\u5de5\u5382\u5b66\u6821\u9ad8\u697c\u5efa\u7b51\u7b49\u7ea7\u4ea7\u51fa\u5206\u949f\u91d1\u5e01\u5347\u6d88\u8017\u661f\u661f\u53d6\u6d88\u6c34\u6676\u77ff\u77f3\u8d44\u6e90\u88c5\u9970";
        private const string HudPopupSpritePath = "Assets/Art/UI/Buttons/pop_up.png";
        private const string HudPopupButtonSpritePath = "Assets/Art/UI/Buttons/pop_up_button.png";

        [MenuItem(MenuPath)]
        public static void SetupBuildInfoPopupUi()
        {
            Transform buildScreen = FindSceneTransform("Canvas/BuildScreen");
            if (buildScreen == null)
            {
                Debug.LogWarning("[Flight Dreamer] Canvas/BuildScreen not found.");
                return;
            }

            BuildPrototypeController controller = buildScreen.GetComponent<BuildPrototypeController>();
            if (controller == null)
            {
                controller = buildScreen.GetComponentInChildren<BuildPrototypeController>(true);
            }

            if (controller == null)
            {
                controller = buildScreen.gameObject.AddComponent<BuildPrototypeController>();
            }

            DestroyExistingUpgradePopup(buildScreen);

            GameObject panel = EnsurePanel(buildScreen, "BuildingInfoPanel", AnchorPreset.Center, Vector2.zero, new Vector2(900f, 650f), new Color(0.04f, 0.07f, 0.20f, 0.94f));
            Image panelImage = EnsureComponent<Image>(panel);
            ApplySprite(panelImage, LoadSprite(HudPopupSpritePath));

            TMP_FontAsset chineseFont = FindOrCreateChineseFontAsset();
            GameObject titleGroup = EnsureRect(panel.transform, "TitleGroup", AnchorPreset.TopMiddle, new Vector2(0f, -76f), new Vector2(760f, 96f));
            TMP_Text titleNameText = EnsureText(titleGroup.transform, "TitleNameText", "\u94f6\u884c", AnchorPreset.Center, new Vector2(-176f, 0f), new Vector2(250f, 86f), 54f, TextAlignmentOptions.Right);
            TMP_Text titleLevelLabelText = EnsureText(titleGroup.transform, "TitleLevelLabelText", "\u7b49\u7ea7", AnchorPreset.Center, new Vector2(44f, 0f), new Vector2(170f, 86f), 54f, TextAlignmentOptions.Center);
            TMP_Text titleLevelText = EnsureText(titleGroup.transform, "TitleLevelText", "1", AnchorPreset.Center, new Vector2(182f, 0f), new Vector2(120f, 86f), 54f, TextAlignmentOptions.Left);
            SetTextColor(new Color(0.33f, 0.95f, 1f, 1f), titleNameText, titleLevelLabelText, titleLevelText);
            ApplyFont(chineseFont, titleNameText, titleLevelLabelText, titleLevelText);

            EnsureImage(panel.transform, "DividerLeft", AnchorPreset.TopMiddle, new Vector2(-185f, -178f), new Vector2(320f, 5f), new Color(0.33f, 0.95f, 1f, 0.75f), false);
            EnsureImage(panel.transform, "DividerDot", AnchorPreset.TopMiddle, new Vector2(0f, -178f), new Vector2(12f, 12f), new Color(0.33f, 0.95f, 1f, 1f), false);
            EnsureImage(panel.transform, "DividerRight", AnchorPreset.TopMiddle, new Vector2(185f, -178f), new Vector2(320f, 5f), new Color(0.33f, 0.95f, 1f, 0.75f), false);

            GameObject productionRow = EnsureRect(panel.transform, "ProductionRow", AnchorPreset.Center, new Vector2(0f, 76f), new Vector2(640f, 76f));
            TMP_Text productionLabelText = EnsureText(productionRow.transform, "ProductionLabelText", "\u4ea7\u51fa\uff1a", AnchorPreset.LeftMiddle, new Vector2(44f, 0f), new Vector2(170f, 70f), 42f, TextAlignmentOptions.Right);
            TMP_Text productionValueText = EnsureText(productionRow.transform, "ProductionValueText", "+60/\u5206\u949f \u91d1\u5e01", AnchorPreset.LeftMiddle, new Vector2(240f, 0f), new Vector2(350f, 70f), 42f, TextAlignmentOptions.Left);
            SetTextColor(new Color(0.33f, 0.95f, 1f, 1f), productionLabelText, productionValueText);
            ApplyFont(chineseFont, productionLabelText, productionValueText);
            Image productionIcon = EnsureImage(productionRow.transform, "ProductionIcon", AnchorPreset.RightMiddle, new Vector2(-28f, 0f), new Vector2(64f, 64f), Color.white, false);
            productionIcon.type = Image.Type.Simple;

            GameObject upgradeCostRow = EnsureRect(panel.transform, "UpgradeCostRow", AnchorPreset.Center, new Vector2(0f, -34f), new Vector2(640f, 76f));
            TMP_Text upgradeCostLabelText = EnsureText(upgradeCostRow.transform, "UpgradeCostLabelText", "\u5347\u7ea7\u6d88\u8017\uff1a", AnchorPreset.LeftMiddle, new Vector2(44f, 0f), new Vector2(240f, 70f), 42f, TextAlignmentOptions.Right);
            TMP_Text upgradeCostValueText = EnsureText(upgradeCostRow.transform, "UpgradeCostValueText", "10 \u661f\u661f", AnchorPreset.LeftMiddle, new Vector2(310f, 0f), new Vector2(280f, 70f), 42f, TextAlignmentOptions.Left);
            SetTextColor(new Color(0.33f, 0.95f, 1f, 1f), upgradeCostLabelText, upgradeCostValueText);
            ApplyFont(chineseFont, upgradeCostLabelText, upgradeCostValueText);
            Image upgradeCostIcon = EnsureImage(upgradeCostRow.transform, "UpgradeCostIcon", AnchorPreset.RightMiddle, new Vector2(-28f, 0f), new Vector2(64f, 64f), Color.white, false);
            upgradeCostIcon.type = Image.Type.Simple;

            Button cancelButton = EnsureButton(panel.transform, "CancelButton", "\u53d6\u6d88", AnchorPreset.BottomMiddle, new Vector2(-190f, 74f), new Vector2(280f, 96f), new Color(0.05f, 0.42f, 0.50f, 0.88f), chineseFont);
            Button upgradeButton = EnsureButton(panel.transform, "UpgradeButton", "\u5347\u7ea7", AnchorPreset.BottomMiddle, new Vector2(190f, 74f), new Vector2(280f, 96f), new Color(0.48f, 0.12f, 0.62f, 0.88f), chineseFont);
            Sprite buttonSprite = LoadSprite(HudPopupButtonSpritePath);
            ApplySprite(cancelButton.GetComponent<Image>(), buttonSprite);
            ApplySprite(upgradeButton.GetComponent<Image>(), buttonSprite);
            SetButtonSize(cancelButton, new Vector2(280f, 96f));
            SetButtonSize(upgradeButton, new Vector2(280f, 96f));

            Sprite starSprite = LoadSprite("Assets/Art/UI/HUD/hud_Star.png");
            Sprite coinSprite = LoadSprite("Assets/Art/UI/HUD/hud_Coin.png");
            Sprite crystalSprite = LoadSprite("Assets/Art/UI/HUD/hud_Crystal.png");
            Sprite ironSprite = LoadSprite("Assets/Art/UI/HUD/hud_Iron.png");
            productionIcon.sprite = coinSprite;
            upgradeCostIcon.sprite = starSprite;
            productionIcon.preserveAspect = true;
            upgradeCostIcon.preserveAspect = true;
            panel.SetActive(false);

            SetSerializedObject(controller, "buildingInfoPanel", panel);
            SetSerializedObject(controller, "infoTitleText", null);
            SetSerializedObject(controller, "infoTitleNameText", titleNameText);
            SetSerializedObject(controller, "infoTitleLevelText", titleLevelText);
            SetSerializedObject(controller, "infoProductionText", null);
            SetSerializedObject(controller, "infoProductionValueText", productionValueText);
            SetSerializedObject(controller, "infoUpgradeCostText", null);
            SetSerializedObject(controller, "infoUpgradeCostValueText", upgradeCostValueText);
            SetSerializedObject(controller, "infoProductionIcon", productionIcon);
            SetSerializedObject(controller, "infoUpgradeCostIcon", upgradeCostIcon);
            SetSerializedObject(controller, "infoChineseFontAsset", chineseFont);
            SetSerializedObject(controller, "coinIconSprite", coinSprite);
            SetSerializedObject(controller, "crystalIconSprite", crystalSprite);
            SetSerializedObject(controller, "ironIconSprite", ironSprite);
            SetSerializedObject(controller, "starIconSprite", starSprite);
            SetSerializedObject(controller, "upgradeButton", upgradeButton);
            SetSerializedObject(controller, "infoCloseButton", cancelButton);
            SetSerializedBool(controller, "syncInfoButtonSize", true);
            SetSerializedVector2(controller, "infoButtonSize", new Vector2(280f, 96f));

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Build info popup UI rebuilt. Old BuildingInfoPanel/Panel_BuildingInfo was removed, and the new BuildingInfoPanel is editable in the Hierarchy.");
        }

        private static void DestroyExistingUpgradePopup(Transform buildScreen)
        {
            DestroyDirectChildIfExists(buildScreen, "BuildingInfoPanel");
            DestroyDirectChildIfExists(buildScreen, "Panel_BuildingInfo");
        }

        private static void DestroyDirectChildIfExists(Transform parent, string childName)
        {
            if (parent == null)
            {
                return;
            }

            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                if (child.name == childName)
                {
                    Undo.DestroyObjectImmediate(child.gameObject);
                }
            }
        }

        private static GameObject EnsurePanel(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(panel);
            image.color = color;
            image.type = Image.Type.Sliced;
            return panel;
        }

        private static Image EnsureImage(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color, bool raycastTarget)
        {
            GameObject imageObject = EnsureRect(parent, objectName, preset, position, size);
            Image image = EnsureComponent<Image>(imageObject);
            image.color = color;
            image.type = Image.Type.Sliced;
            image.raycastTarget = raycastTarget;
            return image;
        }

        private static Button EnsureButton(Transform parent, string objectName, string label, AnchorPreset preset, Vector2 position, Vector2 size, Color color, TMP_FontAsset fontAsset)
        {
            GameObject buttonObject = EnsurePanel(parent, objectName, preset, position, size, color);
            Button button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = buttonObject.GetComponent<Image>();
            EnsureComponent<UIButtonFeedback>(buttonObject);
            TMP_Text text = EnsureText(buttonObject.transform, "Text", label, AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 32f, TextAlignmentOptions.Center);
            text.color = new Color(0.62f, 1f, 1f, 1f);
            ApplyFont(fontAsset, text);
            return button;
        }

        private static TMP_Text EnsureTextAny(Transform parent, string preferredObjectName, string fallbackObjectName, string text, AnchorPreset preset, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            Transform existing = parent.Find(preferredObjectName);
            if (existing == null)
            {
                existing = parent.Find(fallbackObjectName);
            }

            if (existing != null)
            {
                TMP_Text existingText = EnsureComponent<TextMeshProUGUI>(existing.gameObject);
                existingText.text = text;
                existingText.fontSize = fontSize;
                existingText.alignment = alignment;
                existingText.raycastTarget = false;
                return existingText;
            }

            return EnsureText(parent, preferredObjectName, text, preset, position, size, fontSize, alignment);
        }

        private static TMP_Text EnsureExistingOptionalText(Transform parent, string objectName, TMP_FontAsset fontAsset)
        {
            Transform existing = parent.Find(objectName);
            if (existing == null)
            {
                existing = parent.Find("ValueText");
            }

            if (existing == null)
            {
                return null;
            }

            TMP_Text text = existing.GetComponent<TMP_Text>();
            if (text != null)
            {
                ApplyFont(fontAsset, text);
            }

            return text;
        }

        private static TMP_Text EnsureText(Transform parent, string objectName, string text, AnchorPreset preset, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObject = EnsureRect(parent, objectName, preset, position, size);
            TextMeshProUGUI textComponent = EnsureComponent<TextMeshProUGUI>(textObject);
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.alignment = alignment;
            textComponent.enableAutoSizing = false;
            textComponent.overflowMode = TextOverflowModes.Overflow;
            textComponent.raycastTarget = false;
            return textComponent;
        }

        private static void SetTextColor(Color color, params TMP_Text[] texts)
        {
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] != null)
                {
                    texts[i].color = color;
                }
            }
        }

        private static void ApplyFont(TMP_FontAsset fontAsset, params TMP_Text[] texts)
        {
            if (fontAsset == null)
            {
                return;
            }

            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] != null)
                {
                    texts[i].font = fontAsset;
                    if (fontAsset.material != null)
                    {
                        texts[i].fontSharedMaterial = fontAsset.material;
                    }

                    texts[i].enableAutoSizing = false;
                    texts[i].overflowMode = TextOverflowModes.Overflow;
                    texts[i].SetAllDirty();
                }
            }
        }

        private static TMP_FontAsset FindOrCreateChineseFontAsset()
        {
            TMP_FontAsset existingFontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/SimHei_TMP.asset");
            if (existingFontAsset != null)
            {
                if (IsFontAssetUsable(existingFontAsset))
                {
                    PrepareChineseFontAsset(existingFontAsset);
                    return existingFontAsset;
                }

                Debug.LogWarning("[Flight Dreamer] Existing SimHei_TMP.asset is missing material or atlas texture. It will be recreated.");
                AssetDatabase.DeleteAsset("Assets/Fonts/SimHei_TMP.asset");
                AssetDatabase.Refresh();
            }

            EnsureFolder("Assets/Fonts");
            string fontAssetPath = "Assets/Fonts/SimHei.ttf";
            if (!File.Exists(fontAssetPath))
            {
                string sourceFontPath = FindSystemChineseFontPath();
                if (string.IsNullOrEmpty(sourceFontPath))
                {
                    Debug.LogWarning("[Flight Dreamer] No Chinese system font found. Please add a Chinese TMP_FontAsset and assign it to BuildPrototypeController.infoChineseFontAsset.");
                    return null;
                }

                FileUtil.CopyFileOrDirectory(sourceFontPath, fontAssetPath);
                AssetDatabase.ImportAsset(fontAssetPath);
            }

            Font font = AssetDatabase.LoadAssetAtPath<Font>(fontAssetPath);
            if (font == null)
            {
                Debug.LogWarning("[Flight Dreamer] Could not load Assets/Fonts/SimHei.ttf as a Unity Font.");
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
                Debug.LogWarning("[Flight Dreamer] Could not create TMP font asset from SimHei.ttf.");
                return null;
            }

            fontAsset.name = "SimHei_TMP";
            AssetDatabase.CreateAsset(fontAsset, "Assets/Fonts/SimHei_TMP.asset");
            PrepareChineseFontAsset(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        private static void PrepareChineseFontAsset(TMP_FontAsset fontAsset)
        {
            if (!IsFontAssetUsable(fontAsset))
            {
                Debug.LogWarning("[Flight Dreamer] Chinese TMP font asset is missing material or atlas texture. Please rerun Tools/Flight Dreamer/Setup Build Info Popup UI.");
                return;
            }

            fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            fontAsset.TryAddCharacters(RequiredChineseGlyphs, out string missingCharacters);
            if (!string.IsNullOrEmpty(missingCharacters))
            {
                Debug.LogWarning("[Flight Dreamer] SimHei_TMP is missing glyphs used by the building info popup: " + missingCharacters);
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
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

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath).Replace("\\", "/");
            string folder = Path.GetFileName(folderPath);
            AssetDatabase.CreateFolder(parent, folder);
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

        private static T EnsureComponent<T>(GameObject target) where T : Component
        {
            T component = target.GetComponent<T>();
            return component == null ? target.AddComponent<T>() : component;
        }

        private static void ApplySprite(Image image, Sprite sprite)
        {
            if (image == null || sprite == null)
            {
                return;
            }

            image.sprite = sprite;
            image.color = Color.white;
            image.type = HasSpriteBorder(sprite) ? Image.Type.Sliced : Image.Type.Simple;
        }

        private static bool HasSpriteBorder(Sprite sprite)
        {
            return sprite != null && sprite.border.sqrMagnitude > 0f;
        }

        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Transform FindSceneTransform(string path)
        {
            string[] parts = path.Split('/');
            if (parts.Length == 0)
            {
                return null;
            }

            GameObject root = GameObject.Find(parts[0]);
            Transform current = root != null ? root.transform : null;
            for (int i = 1; current != null && i < parts.Length; i++)
            {
                current = current.Find(parts[i]);
            }

            return current;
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

        private static void SetSerializedBool(Object target, string propertyName, bool value)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.boolValue = value;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetSerializedVector2(Object target, string propertyName, Vector2 value)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.vector2Value = value;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }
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

        private static void ApplyAnchor(RectTransform rectTransform, AnchorPreset preset)
        {
            switch (preset)
            {
                case AnchorPreset.Stretch:
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    break;
                case AnchorPreset.TopMiddle:
                    rectTransform.anchorMin = new Vector2(0.5f, 1f);
                    rectTransform.anchorMax = new Vector2(0.5f, 1f);
                    rectTransform.pivot = new Vector2(0.5f, 1f);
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
            Center,
            TopMiddle,
            LeftMiddle,
            RightMiddle,
            BottomMiddle
        }
    }
}

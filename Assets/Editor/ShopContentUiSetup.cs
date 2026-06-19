using System.IO;
using FlightDreamer.Shop;
using FlightDreamer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class ShopContentUiSetup
    {
        private const string ChineseFontAssetPath = "Assets/Fonts/SimHei_TMP.asset";
        private const string ChineseFontSourcePath = "Assets/Fonts/SimHei.ttf";
        private const string ShopPreviewFrameSpritePath = "Assets/Art/UI/Shop/shangpinBIG.png";
        private const string ShopSlotSpritePath = "Assets/Art/UI/Shop/shangpinsmall.png";
        private const string ShopButtonSpritePath = "Assets/Art/UI/Shop/anniu.png";
        private const string ShopPriceBadgeSpritePath = "Assets/Art/UI/Shop/shangpinjinbi.png";
        private const string ShopCategoryIndicatorSpritePath = "Assets/Art/UI/Shop/shopbgbig_1.png";
        private const string RequiredChineseGlyphs = "商店名称能力介绍价格装备购买商品金币星星水晶矿石服装道具发射器已拥有待上架即将开放海滩夹克飞行头盔城市墨镜气球背包火箭助推磁铁基础迷你航天机小幅中幅大幅提升体力速度恢复部分短时间更容易收集详情选择成功不足经典时髦卸载✓";
        private static TMP_FontAsset cachedChineseFont;

        private enum AnchorPreset
        {
            Stretch,
            Center,
            TopStretch
        }

        [MenuItem("Tools/Flight Dreamer/Setup Shop Content UI")]
        public static void SetupShopContentUi()
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogWarning("[Flight Dreamer] Canvas not found. Open SampleScene first.");
                return;
            }

            Transform shopScreen = canvas.transform.Find("ShopScreen");
            if (shopScreen == null)
            {
                Debug.LogWarning("[Flight Dreamer] Canvas/ShopScreen not found. Run editable scene setup first.");
                return;
            }

            ShopPrototypeController controller = shopScreen.GetComponent<ShopPrototypeController>();
            if (controller == null)
            {
                controller = Undo.AddComponent<ShopPrototypeController>(shopScreen.gameObject);
            }

            GameObject contentRoot = EnsureRect(shopScreen, "ShopContentRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            RectTransform contentRect = contentRoot.GetComponent<RectTransform>();
            if (contentRoot.transform.childCount == 0)
            {
                contentRect.offsetMin = new Vector2(64f, 330f);
                contentRect.offsetMax = new Vector2(-64f, -430f);
            }

            GameObject titleBar = EnsureImage(contentRoot.transform, "TitleBar", AnchorPreset.TopStretch, new Vector2(0f, -42f), new Vector2(0f, 92f), new Color(0.10f, 0.42f, 0.78f, 0.82f), false);
            EnsureText(titleBar.transform, "TitleText", "\u5546\u5e97", AnchorPreset.Center, Vector2.zero, new Vector2(720f, 72f), 54f, TextAlignmentOptions.Center);

            GameObject contentPanel = EnsureImage(contentRoot.transform, "ContentPanel", AnchorPreset.Stretch, new Vector2(0f, -116f), Vector2.zero, new Color(0.04f, 0.30f, 0.68f, 0.74f), false);
            RectTransform panelRect = contentPanel.GetComponent<RectTransform>();
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = new Vector2(0f, -132f);

            BuildFeaturedPanel(contentPanel.transform);
            BuildItemGrid(contentPanel.transform);
            BuildCategoryIndicator(shopScreen, controller);
            HideLegacyMiddleContent(shopScreen);
            ApplyFontToAllShopText(contentRoot.transform);

            EditorUtility.SetDirty(shopScreen.gameObject);
            EditorSceneManager.MarkSceneDirty(shopScreen.gameObject.scene);
            Debug.Log("[Flight Dreamer] Shop middle content UI setup completed. TopHUD and bottom CategoryTabs were not changed.");
        }

        private static void BuildFeaturedPanel(Transform parent)
        {
            GameObject panel = EnsureImage(parent, "FeaturedPanel", AnchorPreset.TopStretch, new Vector2(0f, -170f), new Vector2(0f, 360f), new Color(1f, 1f, 1f, 0.08f), false);
            GameObject previewFrame = EnsureImage(panel.transform, "PreviewFrame", AnchorPreset.Center, new Vector2(-260f, 8f), new Vector2(330f, 260f), new Color(0.28f, 0.96f, 1f, 0.22f), false);
            ApplySprite(previewFrame, LoadSprite(ShopPreviewFrameSpritePath), Color.white);
            EnsureImage(panel.transform, "PreviewImage", AnchorPreset.Center, new Vector2(-260f, 8f), new Vector2(280f, 220f), new Color(1f, 1f, 1f, 0.68f), false);
            EnsureText(panel.transform, "NameText", "\u540d\u79f0", AnchorPreset.Center, new Vector2(210f, 96f), new Vector2(380f, 74f), 48f, TextAlignmentOptions.Center);
            EnsureText(panel.transform, "DescriptionText", "\u80fd\u529b\u4ecb\u7ecd", AnchorPreset.Center, new Vector2(210f, 26f), new Vector2(440f, 86f), 38f, TextAlignmentOptions.Center);
            EnsureText(panel.transform, "PriceText", "\u4ef7\u683c: 0", AnchorPreset.Center, new Vector2(210f, -54f), new Vector2(360f, 48f), 30f, TextAlignmentOptions.Center);
            ApplySprite(EnsureButton(panel.transform, "EquipButton", "\u88c5\u5907", AnchorPreset.Center, new Vector2(108f, -136f), new Vector2(190f, 82f), new Color(0.90f, 0.60f, 0.14f, 0.94f)).gameObject, LoadSprite(ShopButtonSpritePath), Color.white);
            ApplySprite(EnsureButton(panel.transform, "BuyButton", "\u8d2d\u4e70", AnchorPreset.Center, new Vector2(326f, -136f), new Vector2(190f, 82f), new Color(0.15f, 0.86f, 0.32f, 0.94f)).gameObject, LoadSprite(ShopButtonSpritePath), Color.white);
        }

        private static void BuildItemGrid(Transform parent)
        {
            GameObject gridRoot = EnsureRect(parent, "ItemListRoot", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            RectTransform gridRect = gridRoot.GetComponent<RectTransform>();
            if (gridRoot.transform.childCount == 0)
            {
                gridRect.offsetMin = new Vector2(34f, 34f);
                gridRect.offsetMax = new Vector2(-34f, -390f);
            }

            const int columns = 3;
            Vector2 start = new Vector2(-350f, 220f);
            Vector2 spacing = new Vector2(350f, -260f);
            for (int i = 0; i < 9; i++)
            {
                int row = i / columns;
                int column = i % columns;
                Vector2 position = start + new Vector2(spacing.x * column, spacing.y * row);
                BuildItemSlot(gridRoot.transform, i + 1, position);
            }
        }

        private static void BuildItemSlot(Transform parent, int index, Vector2 position)
        {
            string slotName = "ShopItemSlot_" + index.ToString("00");
            Button slotButton = EnsureButton(parent, slotName, string.Empty, AnchorPreset.Center, position, new Vector2(280f, 230f), new Color(0.12f, 0.45f, 0.72f, 0.78f));
            ApplySprite(slotButton.gameObject, LoadSprite(ShopSlotSpritePath), Color.white);
            Image slotImage = slotButton.GetComponent<Image>();
            if (slotImage != null)
            {
                slotImage.raycastTarget = true;
            }

            EnsureImage(slotButton.transform, "ItemImage", AnchorPreset.Center, new Vector2(0f, 28f), new Vector2(210f, 145f), new Color(1f, 1f, 1f, 0.70f), false);
            GameObject checkmark = EnsureImage(slotButton.transform, "Checkmark", AnchorPreset.Center, new Vector2(108f, 92f), new Vector2(52f, 52f), new Color(0.20f, 1f, 0.36f, 0.95f), false);
            EnsureText(checkmark.transform, "Text", "\u2713", AnchorPreset.Center, Vector2.zero, new Vector2(46f, 46f), 38f, TextAlignmentOptions.Center);
            checkmark.SetActive(false);
            EnsureText(slotButton.transform, "NameText", "\u5546\u54c1", AnchorPreset.Center, new Vector2(0f, 30f), new Vector2(230f, 82f), 30f, TextAlignmentOptions.Center);
            GameObject priceBadge = EnsureImage(slotButton.transform, "PriceBadge", AnchorPreset.Center, new Vector2(0f, -78f), new Vector2(220f, 44f), new Color(0.02f, 0.06f, 0.18f, 0.65f), false);
            ApplySprite(priceBadge, LoadSprite(ShopPriceBadgeSpritePath), Color.white);
            EnsureText(slotButton.transform, "PriceText", "\u4ef7\u683c: 0", AnchorPreset.Center, new Vector2(0f, -78f), new Vector2(200f, 40f), 26f, TextAlignmentOptions.Center);
        }

        private static void BuildCategoryIndicator(Transform shopScreen, ShopPrototypeController controller)
        {
            GameObject indicator = EnsureImage(
                shopScreen,
                "CategoryIndicator",
                AnchorPreset.Center,
                new Vector2(0f, -980f),
                new Vector2(88f, 48f),
                Color.white,
                false);
            ApplySprite(indicator, LoadSprite(ShopCategoryIndicatorSpritePath), Color.white);
            indicator.transform.SetAsLastSibling();

            if (controller == null)
            {
                return;
            }

            SerializedObject serializedController = new SerializedObject(controller);
            SerializedProperty indicatorProperty = serializedController.FindProperty("categoryIndicator");
            if (indicatorProperty != null)
            {
                indicatorProperty.objectReferenceValue = indicator.GetComponent<Image>();
            }

            SerializedProperty indicatorSpriteProperty = serializedController.FindProperty("categoryIndicatorSprite");
            if (indicatorSpriteProperty != null)
            {
                indicatorSpriteProperty.objectReferenceValue = LoadSprite(ShopCategoryIndicatorSpritePath);
            }

            SerializedProperty createFallbackProperty = serializedController.FindProperty("createCategoryIndicatorIfMissing");
            if (createFallbackProperty != null)
            {
                createFallbackProperty.boolValue = false;
            }

            serializedController.ApplyModifiedProperties();
            EditorUtility.SetDirty(controller);
        }

        private static void HideLegacyMiddleContent(Transform shopScreen)
        {
            SetInactiveIfExists(shopScreen, "Panel_ShopDetail");
            SetInactiveIfExists(shopScreen, "Panel_ShopGrid");
            SetInactiveIfExists(shopScreen, "ItemListRoot");
            SetInactiveIfExists(shopScreen, "Txt_ShopTitle");
            SetInactiveIfExists(shopScreen, "Txt_ShopFeedback");
        }

        private static void SetInactiveIfExists(Transform parent, string childName)
        {
            Transform child = parent.Find(childName);
            if (child != null)
            {
                child.gameObject.SetActive(false);
            }
        }

        private static GameObject EnsureRect(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size)
        {
            Transform existing = parent.Find(objectName);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject gameObject = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(gameObject, "Create " + objectName);
            gameObject.transform.SetParent(parent, false);
            RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
            ApplyRect(rectTransform, preset, position, size);
            return gameObject;
        }

        private static GameObject EnsureImage(Transform parent, string objectName, AnchorPreset preset, Vector2 position, Vector2 size, Color color, bool raycastTarget)
        {
            GameObject gameObject = EnsureRect(parent, objectName, preset, position, size);
            Image image = gameObject.GetComponent<Image>();
            if (image == null)
            {
                image = gameObject.AddComponent<Image>();
            }

            image.color = color;
            image.raycastTarget = raycastTarget;
            return gameObject;
        }

        private static TMP_Text EnsureText(Transform parent, string objectName, string value, AnchorPreset preset, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject gameObject = EnsureRect(parent, objectName, preset, position, size);
            TextMeshProUGUI text = gameObject.GetComponent<TextMeshProUGUI>();
            if (text == null)
            {
                text = gameObject.AddComponent<TextMeshProUGUI>();
            }

            text.text = value;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            TMP_FontAsset chineseFont = GetChineseFont();
            if (chineseFont != null)
            {
                text.font = chineseFont;
            }

            return text;
        }

        private static Button EnsureButton(Transform parent, string objectName, string label, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject gameObject = EnsureImage(parent, objectName, preset, position, size, color, true);
            Button button = gameObject.GetComponent<Button>();
            if (button == null)
            {
                button = gameObject.AddComponent<Button>();
            }

            button.targetGraphic = gameObject.GetComponent<Image>();
            if (gameObject.GetComponent<UIButtonFeedback>() == null)
            {
                gameObject.AddComponent<UIButtonFeedback>();
            }

            if (!string.IsNullOrEmpty(label))
            {
                EnsureText(gameObject.transform, "Text", label, AnchorPreset.Center, Vector2.zero, new Vector2(size.x - 24f, size.y - 18f), 32f, TextAlignmentOptions.Center);
            }

            return button;
        }

        private static void ApplyRect(RectTransform rectTransform, AnchorPreset preset, Vector2 position, Vector2 size)
        {
            switch (preset)
            {
                case AnchorPreset.Stretch:
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    rectTransform.offsetMin = Vector2.zero;
                    rectTransform.offsetMax = Vector2.zero;
                    break;
                case AnchorPreset.TopStretch:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.pivot = new Vector2(0.5f, 1f);
                    rectTransform.anchoredPosition = position;
                    rectTransform.sizeDelta = size;
                    break;
                default:
                    rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
                    rectTransform.anchoredPosition = position;
                    rectTransform.sizeDelta = size;
                    break;
            }
        }

        private static TMP_FontAsset GetChineseFont()
        {
            if (cachedChineseFont != null)
            {
                return cachedChineseFont;
            }

            cachedChineseFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ChineseFontAssetPath);
            if (cachedChineseFont != null && IsFontAssetUsable(cachedChineseFont))
            {
                PrepareChineseFontAsset(cachedChineseFont);
                return cachedChineseFont;
            }

            if (cachedChineseFont != null)
            {
                Debug.LogWarning("[Flight Dreamer] SimHei_TMP is missing material or atlas texture. It will be recreated.");
                AssetDatabase.DeleteAsset(ChineseFontAssetPath);
                AssetDatabase.Refresh();
            }

            cachedChineseFont = CreateChineseFontAsset();
            PrepareChineseFontAsset(cachedChineseFont);
            return cachedChineseFont;
        }

        private static Sprite LoadSprite(string assetPath)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite == null)
            {
                string alternateCasePath = assetPath.Replace("Assets/Art/UI/Shop/", "Assets/Art/UI/shop/");
                sprite = AssetDatabase.LoadAssetAtPath<Sprite>(alternateCasePath);
            }

            if (sprite == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing shop UI sprite: " + assetPath);
            }

            return sprite;
        }

        private static void ApplySprite(GameObject target, Sprite sprite, Color fallbackColor)
        {
            if (target == null)
            {
                return;
            }

            Image image = target.GetComponent<Image>();
            if (image == null)
            {
                return;
            }

            image.sprite = sprite;
            image.color = sprite == null ? fallbackColor : Color.white;
            image.type = sprite != null && HasSpriteBorder(sprite) ? Image.Type.Sliced : Image.Type.Simple;
            EditorUtility.SetDirty(image);
        }

        private static bool HasSpriteBorder(Sprite sprite)
        {
            Vector4 border = sprite.border;
            return border.x > 0f || border.y > 0f || border.z > 0f || border.w > 0f;
        }

        private static void ApplyFontToAllShopText(Transform contentRoot)
        {
            TMP_FontAsset chineseFont = GetChineseFont();
            if (chineseFont == null)
            {
                Debug.LogWarning("[Flight Dreamer] SimHei_TMP font asset not found. Shop Chinese text may display as squares.");
                return;
            }

            TMP_Text[] texts = contentRoot.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                if (texts[i] == null)
                {
                    continue;
                }

                texts[i].font = chineseFont;
                texts[i].characterSpacing = 0f;
                texts[i].wordSpacing = 0f;
                texts[i].lineSpacing = 0f;
                texts[i].SetAllDirty();
                EditorUtility.SetDirty(texts[i]);
            }
        }

        private static void PrepareChineseFontAsset(TMP_FontAsset fontAsset)
        {
            if (fontAsset == null)
            {
                return;
            }

            if (!IsFontAssetUsable(fontAsset))
            {
                Debug.LogWarning("[Flight Dreamer] SimHei_TMP is missing material or atlas texture. Shop Chinese text may display as squares.");
                return;
            }

            fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            fontAsset.TryAddCharacters(RequiredChineseGlyphs, out string missingCharacters);
            if (!string.IsNullOrEmpty(missingCharacters))
            {
                Debug.LogWarning("[Flight Dreamer] SimHei_TMP is missing shop glyphs: " + missingCharacters);
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
        }

        private static TMP_FontAsset CreateChineseFontAsset()
        {
            if (!File.Exists(ChineseFontSourcePath))
            {
                Debug.LogWarning("[Flight Dreamer] Missing Assets/Fonts/SimHei.ttf. Please add a Chinese font file before setting up shop UI.");
                return null;
            }

            Font font = AssetDatabase.LoadAssetAtPath<Font>(ChineseFontSourcePath);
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
                Debug.LogWarning("[Flight Dreamer] Could not create SimHei_TMP font asset.");
                return null;
            }

            fontAsset.name = "SimHei_TMP";
            PersistFontAsset(fontAsset, ChineseFontAssetPath);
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

        private static bool IsFontAssetUsable(TMP_FontAsset fontAsset)
        {
            return fontAsset != null
                && fontAsset.material != null
                && fontAsset.atlasTextures != null
                && fontAsset.atlasTextures.Length > 0
                && fontAsset.atlasTextures[0] != null;
        }
    }
}

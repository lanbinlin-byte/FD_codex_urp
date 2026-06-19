using FlightDreamer.Core;
using FlightDreamer.ResourceSystem;
using FlightDreamer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class PageResourceHudSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Cleanup Page Resource HUDs";

        [MenuItem(MenuPath)]
        public static void SetupPageResourceHuds()
        {
            GameObject canvas = GameObject.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogWarning("[Flight Dreamer] Canvas not found. Run the editable scene setup first.");
                return;
            }

            RemovePageHud(canvas.transform, "FlightScreen");
            RemovePageHud(canvas.transform, "BuildScreen");
            RemovePageHud(canvas.transform, "ShopScreen");

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Page ResourceHUD cleanup completed. Home/Build/Shop now share Canvas/TopHUD, and FlightScreen has no resource HUD.");
        }

        private static void RemovePageHud(Transform canvas, string screenName)
        {
            Transform screen = canvas.Find(screenName);
            if (screen == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing screen: Canvas/" + screenName);
                return;
            }

            Transform resourceHud = screen.Find("ResourceHUD");
            if (resourceHud != null)
            {
                Undo.DestroyObjectImmediate(resourceHud.gameObject);
            }
        }

        private static ResourceHudView FindTopHudPopupOwner()
        {
            GameObject topHud = GameObject.Find("TopHUD");
            return topHud != null ? topHud.GetComponent<ResourceHudView>() : null;
        }

        private static void EnsurePageHud(Transform canvas, string screenName, GamePage page, ResourceWallet wallet, ResourceHudView popupOwner)
        {
            Transform screen = canvas.Find(screenName);
            if (screen == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing screen: Canvas/" + screenName);
                return;
            }

            bool hudExisted = screen.Find("ResourceHUD") != null;
            GameObject hud = EnsureRect(screen, "ResourceHUD", AnchorPreset.TopLeft, new Vector2(250f, -48f), new Vector2(980f, 96f));
            if (!hudExisted)
            {
                hud.transform.SetAsLastSibling();
            }

            Image hudImage = EnsureComponent<Image>(hud);
            hudImage.color = new Color(0f, 0f, 0f, 0f);
            hudImage.raycastTarget = false;

            CanvasGroup canvasGroup = EnsureComponent<CanvasGroup>(hud);
            PageResourceHudView view = EnsureComponent<PageResourceHudView>(hud);

            Button starsButton = EnsureResourceGroup(hud.transform, "StarGroup", "StarIcon", "StarText", "Stars: 0", new Vector2(0f, 0f), new Color(1f, 0.86f, 0.24f, 1f));
            Button coinsButton = EnsureResourceGroup(hud.transform, "CoinGroup", "CoinIcon", "CoinText", "Coins: 0", new Vector2(246f, 0f), new Color(1f, 0.68f, 0.22f, 1f));
            Button crystalsButton = EnsureResourceGroup(hud.transform, "CrystalGroup", "CrystalIcon", "CrystalText", "Crystals: 0", new Vector2(492f, 0f), new Color(0.30f, 0.78f, 0.95f, 1f));
            Button ironOreButton = EnsureResourceGroup(hud.transform, "IronGroup", "IronIcon", "IronText", "Iron: 0", new Vector2(738f, 0f), new Color(0.52f, 0.56f, 0.60f, 1f));

            SetSerializedEnum(view, "visiblePage", (int)page);
            SetSerializedObject(view, "wallet", wallet);
            SetSerializedObject(view, "canvasGroup", canvasGroup);
            SetSerializedObject(view, "popupOwner", popupOwner);
            SetSerializedObject(view, "starsButton", starsButton);
            SetSerializedObject(view, "coinsButton", coinsButton);
            SetSerializedObject(view, "crystalsButton", crystalsButton);
            SetSerializedObject(view, "ironOreButton", ironOreButton);
            SetSerializedObject(view, "starsText", FindText(hud.transform, "StarGroup/StarText"));
            SetSerializedObject(view, "coinsText", FindText(hud.transform, "CoinGroup/CoinText"));
            SetSerializedObject(view, "crystalsText", FindText(hud.transform, "CrystalGroup/CrystalText"));
            SetSerializedObject(view, "ironOreText", FindText(hud.transform, "IronGroup/IronText"));
        }

        private static Button EnsureResourceGroup(Transform parent, string groupName, string iconName, string textName, string textValue, Vector2 position, Color iconColor)
        {
            GameObject group = EnsurePanel(parent, groupName, AnchorPreset.LeftMiddle, position, new Vector2(230f, 70f), new Color(1f, 1f, 1f, 0.16f));
            Button button = EnsureComponent<Button>(group);
            button.targetGraphic = group.GetComponent<Image>();

            Image icon = EnsureImage(group.transform, iconName, AnchorPreset.LeftMiddle, new Vector2(30f, 0f), new Vector2(42f, 42f), iconColor);
            icon.raycastTarget = false;
            EnsureText(group.transform, textName, textValue, AnchorPreset.Stretch, new Vector2(62f, 0f), new Vector2(-14f, 0f), 22f, TextAlignmentOptions.MidlineLeft);
            return button;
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
            image.type = Image.Type.Sliced;
            return image;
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

        private static TMP_Text FindText(Transform parent, string path)
        {
            Transform child = parent != null ? parent.Find(path) : null;
            return child != null ? child.GetComponent<TMP_Text>() : null;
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

        private static void SetSerializedEnum(Object target, string propertyName, int value)
        {
            if (target == null)
            {
                return;
            }

            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.enumValueIndex = value;
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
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
                case AnchorPreset.TopLeft:
                    rectTransform.anchorMin = new Vector2(0f, 1f);
                    rectTransform.anchorMax = new Vector2(0f, 1f);
                    rectTransform.pivot = new Vector2(0f, 1f);
                    break;
                case AnchorPreset.LeftMiddle:
                    rectTransform.anchorMin = new Vector2(0f, 0.5f);
                    rectTransform.anchorMax = new Vector2(0f, 0.5f);
                    rectTransform.pivot = new Vector2(0f, 0.5f);
                    break;
            }
        }

        private enum AnchorPreset
        {
            Stretch,
            TopLeft,
            LeftMiddle
        }
    }
}

using FlightDreamer.Build;
using FlightDreamer.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class BuildPopupUiSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Build Popup UI";

        [MenuItem(MenuPath)]
        public static void SetupBuildPopupUi()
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

            GameObject buildPopup = EnsurePanel(buildScreen, "BuildPopup", AnchorPreset.Center, Vector2.zero, new Vector2(1100f, 1520f), new Color(0.03f, 0.06f, 0.20f, 0.92f));
            EnsureImage(buildPopup.transform, "PopupBase", AnchorPreset.Stretch, Vector2.zero, Vector2.zero, new Color(0.03f, 0.06f, 0.20f, 0.92f), false);
            TMP_Text titleText = EnsureText(buildPopup.transform, "TitleText", "建造", AnchorPreset.TopMiddle, new Vector2(0f, -110f), new Vector2(760f, 110f), 58f, TextAlignmentOptions.Center);

            GameObject optionList = EnsureRect(buildPopup.transform, "OptionList", AnchorPreset.Stretch, new Vector2(72f, 170f), new Vector2(-72f, -240f));
            BuildRowReferences bank = EnsureOptionRow(optionList.transform, "BankRow", "银行", "生产金币的基础建筑，提升金币产量。", "5", new Vector2(0f, -120f), new Color(0.14f, 0.86f, 1f, 0.72f));
            BuildRowReferences school = EnsureOptionRow(optionList.transform, "SchoolRow", "学校", "提升科技研究速度，解锁更多高级功能。", "5", new Vector2(0f, -430f), new Color(1f, 0.38f, 1f, 0.72f));
            BuildRowReferences factory = EnsureOptionRow(optionList.transform, "FactoryRow", "工厂", "生产基础资源，提升资源产量。", "5", new Vector2(0f, -740f), new Color(1f, 0.38f, 1f, 0.72f));
            BuildRowReferences tower = EnsureOptionRow(optionList.transform, "TowerRow", "高楼", "提升人口上限，增加城市容量。", "5", new Vector2(0f, -1050f), new Color(0.14f, 0.86f, 1f, 0.72f));

            Button closeButton = FindButton(buildPopup.transform, "CloseButton");
            if (closeButton == null)
            {
                closeButton = EnsureButton(buildPopup.transform, "CloseButton", "关闭", AnchorPreset.BottomMiddle, new Vector2(0f, 80f), new Vector2(240f, 86f), new Color(1f, 1f, 1f, 0.22f));
            }

            HideLegacyBuildButtons(buildPopup.transform);

            GameObject confirmPopup = EnsureRect(buildScreen, "BuildConfirmPopup", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image dimImage = EnsureComponent<Image>(confirmPopup);
            dimImage.color = new Color(0f, 0f, 0f, 0.36f);
            dimImage.raycastTarget = true;

            GameObject confirmPanel = EnsurePanel(confirmPopup.transform, "Panel", AnchorPreset.Center, Vector2.zero, new Vector2(1020f, 520f), new Color(0.06f, 0.08f, 0.14f, 0.94f));
            TMP_Text confirmTitle = EnsureText(confirmPanel.transform, "TitleText", "提示", AnchorPreset.TopMiddle, new Vector2(0f, -58f), new Vector2(760f, 84f), 46f, TextAlignmentOptions.Center);
            TMP_Text confirmMessage = EnsureText(confirmPanel.transform, "MessageText", "确定要执行此操作吗？", AnchorPreset.TopMiddle, new Vector2(0f, -190f), new Vector2(780f, 96f), 34f, TextAlignmentOptions.Center);
            Button cancelButton = EnsureButton(confirmPanel.transform, "CancelButton", "取消", AnchorPreset.BottomMiddle, new Vector2(-230f, 90f), new Vector2(360f, 96f), new Color(0.62f, 0.16f, 0.78f, 0.92f));
            Button okButton = EnsureButton(confirmPanel.transform, "ConfirmButton", "确定", AnchorPreset.BottomMiddle, new Vector2(230f, 90f), new Vector2(360f, 96f), new Color(0.05f, 0.72f, 0.88f, 0.92f));
            confirmPopup.SetActive(false);

            SetSerializedObject(controller, "buildPopup", buildPopup);
            SetSerializedObject(controller, "popupTitleText", titleText);
            SetSerializedObject(controller, "popupDescriptionText", null);
            SetSerializedObject(controller, "bankRowButton", bank.rowButton);
            SetSerializedObject(controller, "schoolRowButton", school.rowButton);
            SetSerializedObject(controller, "factoryRowButton", factory.rowButton);
            SetSerializedObject(controller, "towerRowButton", tower.rowButton);
            SetSerializedObject(controller, "bankBuildButton", bank.buildButton);
            SetSerializedObject(controller, "schoolBuildButton", school.buildButton);
            SetSerializedObject(controller, "factoryBuildButton", factory.buildButton);
            SetSerializedObject(controller, "towerBuildButton", tower.buildButton);
            SetSerializedObject(controller, "closeButton", closeButton);
            SetSerializedObject(controller, "buildConfirmPopup", confirmPopup);
            SetSerializedObject(controller, "buildConfirmTitleText", confirmTitle);
            SetSerializedObject(controller, "buildConfirmMessageText", confirmMessage);
            SetSerializedObject(controller, "buildConfirmCancelButton", cancelButton);
            SetSerializedObject(controller, "buildConfirmButton", okButton);

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Build popup UI setup completed. BuildPopup rows and BuildConfirmPopup are editable in the Hierarchy.");
        }

        private static BuildRowReferences EnsureOptionRow(Transform parent, string rowName, string displayName, string detail, string starCost, Vector2 position, Color accentColor)
        {
            GameObject row = EnsurePanel(parent, rowName, AnchorPreset.TopStretch, position, new Vector2(0f, 260f), new Color(0.02f, 0.08f, 0.22f, 0.82f));
            Button rowButton = EnsureComponent<Button>(row);
            rowButton.targetGraphic = row.GetComponent<Image>();
            EnsureComponent<UIButtonFeedback>(row);

            EnsureImage(row.transform, "IconSlot", AnchorPreset.LeftMiddle, new Vector2(64f, 0f), new Vector2(160f, 160f), accentColor, false);
            EnsureText(row.transform, "NameText", displayName, AnchorPreset.LeftMiddle, new Vector2(250f, 50f), new Vector2(250f, 68f), 42f, TextAlignmentOptions.Left);
            EnsureText(row.transform, "DetailText", detail, AnchorPreset.LeftMiddle, new Vector2(250f, -42f), new Vector2(420f, 110f), 27f, TextAlignmentOptions.Left);
            EnsureText(row.transform, "CostText", "星星 " + starCost, AnchorPreset.RightMiddle, new Vector2(-330f, 36f), new Vector2(190f, 60f), 31f, TextAlignmentOptions.Left);
            Button buildButton = EnsureButton(row.transform, "BuildButton", "建造", AnchorPreset.RightMiddle, new Vector2(-42f, -52f), new Vector2(300f, 82f), accentColor);
            return new BuildRowReferences(rowButton, buildButton);
        }

        private static void HideLegacyBuildButtons(Transform buildPopup)
        {
            SetDirectChildActive(buildPopup, "BankButton", false);
            SetDirectChildActive(buildPopup, "SchoolButton", false);
            SetDirectChildActive(buildPopup, "FactoryButton", false);
            SetDirectChildActive(buildPopup, "TowerButton", false);
            SetDirectChildActive(buildPopup, "EnergyButton", false);
            SetDirectChildActive(buildPopup, "ConfirmButton", false);
        }

        private static void SetDirectChildActive(Transform parent, string childName, bool active)
        {
            Transform child = parent.Find(childName);
            if (child != null)
            {
                child.gameObject.SetActive(active);
            }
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
            else if (preset == AnchorPreset.TopStretch)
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

        private static Button EnsureButton(Transform parent, string objectName, string label, AnchorPreset preset, Vector2 position, Vector2 size, Color color)
        {
            GameObject buttonObject = EnsurePanel(parent, objectName, preset, position, size, color);
            Button button = EnsureComponent<Button>(buttonObject);
            button.targetGraphic = buttonObject.GetComponent<Image>();
            EnsureComponent<UIButtonFeedback>(buttonObject);
            EnsureText(buttonObject.transform, "Text", label, AnchorPreset.Stretch, Vector2.zero, Vector2.zero, 30f, TextAlignmentOptions.Center);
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

        private static Button FindButton(Transform parent, string path)
        {
            Transform child = parent != null ? parent.Find(path) : null;
            return child != null ? child.GetComponent<Button>() : null;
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

        private struct BuildRowReferences
        {
            public Button rowButton;
            public Button buildButton;

            public BuildRowReferences(Button newRowButton, Button newBuildButton)
            {
                rowButton = newRowButton;
                buildButton = newBuildButton;
            }
        }

        private enum AnchorPreset
        {
            Stretch,
            Center,
            TopStretch,
            TopMiddle,
            LeftMiddle,
            RightMiddle,
            BottomMiddle
        }
    }
}

using FlightDreamer.Build;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class BuildBuildingSlotsSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Build Building Slots";

        [MenuItem(MenuPath)]
        public static void SetupBuildBuildingSlots()
        {
            Transform buildScreen = FindSceneTransform("Canvas/BuildScreen");
            Transform gridRoot = FindSceneTransform("Canvas/BuildScreen/BuildViewport/BuildMapRoot/GridRoot");
            Transform buildingRoot = FindSceneTransform("Canvas/BuildScreen/BuildViewport/BuildMapRoot/BuildingRoot");

            if (buildScreen == null || gridRoot == null || buildingRoot == null)
            {
                Debug.LogWarning("[Flight Dreamer] BuildScreen, GridRoot, or BuildingRoot not found. Expected Canvas/BuildScreen/BuildViewport/BuildMapRoot.");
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

            Image[] buildingImages = new Image[8];
            for (int i = 0; i < buildingImages.Length; i++)
            {
                Transform tile = gridRoot.Find("BuildTile_" + (i + 1).ToString("00"));
                buildingImages[i] = EnsureBuildingSlot(buildingRoot, tile, i);
            }

            SerializedObject serializedController = new SerializedObject(controller);
            SetImageArray(serializedController, "buildingImages", buildingImages);
            SetObject(serializedController, "bankBuildingSprite", LoadSprite("Assets/Art/Buildings/build_yinhang.png"));
            SetObject(serializedController, "factoryBuildingSprite", LoadSprite("Assets/Art/Buildings/build_gongchang.png"));
            SetObject(serializedController, "schoolBuildingSprite", LoadSprite("Assets/Art/Buildings/build_xuexiao.png"));
            SetObject(serializedController, "towerBuildingSprite", LoadSprite("Assets/Art/Buildings/build_gaolou.png"));
            SetObject(serializedController, "buildingGlowOutlineMaterial", LoadMaterial("Assets/Materials/UI_BuildingGlowOutline.mat"));
            SetObject(serializedController, "bankCostText", FindTextAny(buildScreen, "BuildPopup/OptionList/BankRow/CostText", "BuildPopup/OptionList/BankRow/costtext"));
            SetObject(serializedController, "factoryCostText", FindTextAny(buildScreen, "BuildPopup/OptionList/FactoryRow/CostText", "BuildPopup/OptionList/FactoryRow/costtext"));
            SetObject(serializedController, "schoolCostText", FindTextAny(buildScreen, "BuildPopup/OptionList/SchoolRow/CostText", "BuildPopup/OptionList/SchoolRow/costtext"));
            SetObject(serializedController, "towerCostText", FindTextAny(buildScreen, "BuildPopup/OptionList/TowerRow/CostText", "BuildPopup/OptionList/TowerRow/costtext"));
            serializedController.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Build building slots setup completed. BuildingSlot_01-08 are editable under BuildingRoot.");
        }

        private static Image EnsureBuildingSlot(Transform buildingRoot, Transform tile, int tileIndex)
        {
            string slotName = "BuildingSlot_" + (tileIndex + 1).ToString("00");
            bool slotExisted = buildingRoot.Find(slotName) != null;
            GameObject slot = EnsureChild(buildingRoot, slotName);
            RectTransform slotRect = EnsureComponent<RectTransform>(slot);

            if (!slotExisted && tile != null && tile.TryGetComponent(out RectTransform tileRect))
            {
                slotRect.anchorMin = tileRect.anchorMin;
                slotRect.anchorMax = tileRect.anchorMax;
                slotRect.pivot = tileRect.pivot;
                slotRect.anchoredPosition = tileRect.anchoredPosition;
                slotRect.sizeDelta = tileRect.sizeDelta;
                slotRect.localScale = Vector3.one;
            }

            bool imageExisted = slot.transform.Find("BuildingImage") != null;
            GameObject imageObject = EnsureChild(slot.transform, "BuildingImage");
            RectTransform imageRect = EnsureComponent<RectTransform>(imageObject);
            if (!imageExisted)
            {
                imageRect.anchorMin = Vector2.zero;
                imageRect.anchorMax = Vector2.one;
                imageRect.pivot = new Vector2(0.5f, 0.5f);
                imageRect.offsetMin = Vector2.zero;
                imageRect.offsetMax = Vector2.zero;
                imageRect.localScale = Vector3.one;
            }

            Image image = EnsureComponent<Image>(imageObject);
            image.preserveAspect = true;
            image.raycastTarget = true;
            image.alphaHitTestMinimumThreshold = 0.1f;
            EnsureComponent<Button>(imageObject);
            EnsureComponent<BuildBuildingClickTarget>(imageObject);
            Outline outline = imageObject.GetComponent<Outline>();
            if (outline != null)
            {
                outline.enabled = false;
            }
            return image;
        }

        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static Material LoadMaterial(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(path);
        }

        private static TMP_Text FindTextAny(Transform root, params string[] paths)
        {
            if (root == null)
            {
                return null;
            }

            for (int i = 0; i < paths.Length; i++)
            {
                Transform target = root.Find(paths[i]);
                if (target != null && target.TryGetComponent(out TMP_Text text))
                {
                    return text;
                }
            }

            return null;
        }

        private static void SetImageArray(SerializedObject target, string propertyName, Image[] images)
        {
            SerializedProperty property = target.FindProperty(propertyName);
            if (property == null)
            {
                return;
            }

            property.arraySize = images.Length;
            for (int i = 0; i < images.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = images[i];
            }
        }

        private static void SetObject(SerializedObject target, string propertyName, Object value)
        {
            SerializedProperty property = target.FindProperty(propertyName);
            if (property != null)
            {
                property.objectReferenceValue = value;
            }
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
    }
}

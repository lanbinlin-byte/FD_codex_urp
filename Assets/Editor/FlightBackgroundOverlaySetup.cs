using FlightDreamer.Flight;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class FlightBackgroundOverlaySetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Background Overlays";
        private const string BackgroundLoopPath = "Canvas/FlightScreen/BackgroundLoop";

        [MenuItem(MenuPath)]
        public static void SetupBackgroundOverlays()
        {
            Transform backgroundLoop = FindSceneTransform(BackgroundLoopPath);
            if (backgroundLoop == null)
            {
                Debug.LogError("[Flight Dreamer] Missing " + BackgroundLoopPath + ". Cannot setup flight background overlays.");
                return;
            }

            FlightBackgroundController controller = backgroundLoop.GetComponent<FlightBackgroundController>();
            if (controller == null)
            {
                Debug.LogError("[Flight Dreamer] Missing FlightBackgroundController on " + BackgroundLoopPath + ".");
                return;
            }

            GameObject root = EnsureRect(backgroundLoop, "OverlayLayers");
            FlightBackgroundLayer cloudLayer = EnsureOverlayLayer(root.transform, "BgCloud");
            FlightBackgroundLayer starLayer = EnsureOverlayLayer(root.transform, "BgStar");
            FlightBackgroundLayer hotBalloonLayer = EnsureOverlayLayer(root.transform, "BgHotBalloon");
            FlightBackgroundLayer satelliteLayer = EnsureOverlayLayer(root.transform, "BgSatellite");

            root.transform.SetAsLastSibling();

            SerializedObject serializedController = new SerializedObject(controller);
            SerializedProperty rules = serializedController.FindProperty("overlayRules");
            if (rules == null)
            {
                Debug.LogError("[Flight Dreamer] FlightBackgroundController.overlayRules field was not found.");
                return;
            }

            rules.arraySize = 4;
            ConfigureRule(rules.GetArrayElementAtIndex(0), "Cloud", cloudLayer, LoadSprite("Assets/Art/Backgrounds/bg_cloud.png"), new[] { "对流层", "平流层" }, 2.15f, 2f);
            ConfigureRule(rules.GetArrayElementAtIndex(1), "Star", starLayer, LoadSprite("Assets/Art/Backgrounds/bg_star.png"), new[] { "散逸层" }, 2.65f, 0f);
            ConfigureRule(rules.GetArrayElementAtIndex(2), "Hot Balloon", hotBalloonLayer, LoadSprite("Assets/Art/Backgrounds/bg_hotballoon.png"), new[] { "平流层", "中间层" }, 2.35f, 0f);
            ConfigureRule(rules.GetArrayElementAtIndex(3), "Satellite", satelliteLayer, LoadSprite("Assets/Art/Backgrounds/bg_satellite.png"), new[] { "热层" }, 2.85f, 0f);
            serializedController.ApplyModifiedPropertiesWithoutUndo();

            HideLayer(cloudLayer);
            HideLayer(starLayer);
            HideLayer(hotBalloonLayer);
            HideLayer(satelliteLayer);

            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Flight background overlays setup completed.");
        }

        private static FlightBackgroundLayer EnsureOverlayLayer(Transform parent, string objectName)
        {
            GameObject layerObject = EnsureRect(parent, objectName);
            CanvasGroup canvasGroup = layerObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = Undo.AddComponent<CanvasGroup>(layerObject);
            }

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            FlightBackgroundLayer layer = layerObject.GetComponent<FlightBackgroundLayer>();
            if (layer == null)
            {
                layer = Undo.AddComponent<FlightBackgroundLayer>(layerObject);
            }

            Image segmentA = EnsureSegment(layerObject.transform, "SegmentA", 0f);
            Image segmentB = EnsureSegment(layerObject.transform, "SegmentB", 2821f);

            SerializedObject serializedLayer = new SerializedObject(layer);
            SetObject(serializedLayer, "canvasGroup", canvasGroup);
            SetObject(serializedLayer, "segmentA", segmentA);
            SetObject(serializedLayer, "segmentB", segmentB);
            SetObject(serializedLayer, "viewport", parent.parent != null ? parent.parent.GetComponent<RectTransform>() : null);
            serializedLayer.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(layerObject);
            return layer;
        }

        private static Image EnsureSegment(Transform parent, string objectName, float anchoredY)
        {
            bool existed = parent.Find(objectName) != null;
            GameObject segmentObject = EnsureRect(parent, objectName);
            RectTransform rectTransform = segmentObject.GetComponent<RectTransform>();
            if (!existed)
            {
                rectTransform.anchoredPosition = new Vector2(0f, anchoredY);
            }

            Image image = segmentObject.GetComponent<Image>();
            if (image == null)
            {
                image = Undo.AddComponent<Image>(segmentObject);
            }

            image.raycastTarget = false;
            image.preserveAspect = true;
            image.enabled = false;
            return image;
        }

        private static GameObject EnsureRect(Transform parent, string objectName)
        {
            Transform existing = parent.Find(objectName);
            if (existing != null)
            {
                return existing.gameObject;
            }

            GameObject target = new GameObject(objectName);
            Undo.RegisterCreatedObjectUndo(target, "Create " + objectName);
            target.transform.SetParent(parent, false);

            RectTransform rectTransform = target.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.localScale = Vector3.one;
            return target;
        }

        private static void ConfigureRule(SerializedProperty rule, string ruleName, FlightBackgroundLayer layer, Sprite sprite, string[] stageNameKeywords, float scrollSpeedMultiplier, float appearDelaySeconds)
        {
            rule.FindPropertyRelative("ruleName").stringValue = ruleName;
            rule.FindPropertyRelative("layer").objectReferenceValue = layer;
            rule.FindPropertyRelative("sprite").objectReferenceValue = sprite;
            rule.FindPropertyRelative("scrollSpeedMultiplier").floatValue = Mathf.Clamp(scrollSpeedMultiplier, 2.01f, 3f);
            rule.FindPropertyRelative("appearDelaySeconds").floatValue = Mathf.Max(0f, appearDelaySeconds);

            SerializedProperty keywords = rule.FindPropertyRelative("stageNameKeywords");
            keywords.arraySize = stageNameKeywords.Length;
            for (int i = 0; i < stageNameKeywords.Length; i++)
            {
                keywords.GetArrayElementAtIndex(i).stringValue = stageNameKeywords[i];
            }
        }

        private static void HideLayer(FlightBackgroundLayer layer)
        {
            if (layer == null)
            {
                return;
            }

            layer.SetSprite(null);
            layer.SetAlpha(0f);
            layer.ResetLoop();
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing background overlay sprite: " + path);
            }

            return sprite;
        }

        private static void SetObject(SerializedObject serializedObject, string propertyName, Object value)
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property != null)
            {
                property.objectReferenceValue = value;
            }
        }

        private static Transform FindSceneTransform(string path)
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

            return current;
        }
    }
}

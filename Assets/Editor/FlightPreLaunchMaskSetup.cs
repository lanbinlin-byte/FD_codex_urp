using FlightDreamer.Flight;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class FlightPreLaunchMaskSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Flight PreLaunch Mask";
        private const string FlightScreenPath = "Canvas/FlightScreen";
        private const string MaskName = "PreLaunchMask";

        [MenuItem(MenuPath)]
        public static void SetupPreLaunchMask()
        {
            Transform flightScreen = FindSceneTransform(FlightScreenPath);
            if (flightScreen == null)
            {
                Debug.LogError("[Flight Dreamer] Missing " + FlightScreenPath + ". Cannot setup pre-launch mask.");
                return;
            }

            GameObject mask = EnsureMask(flightScreen);
            PlaceMaskBelowStartButton(flightScreen, mask.transform);
            BindMaskReference(flightScreen, mask);

            EditorUtility.SetDirty(mask);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Flight pre-launch mask setup completed.");
        }

        private static GameObject EnsureMask(Transform flightScreen)
        {
            Transform existing = flightScreen.Find(MaskName);
            bool existed = existing != null;
            GameObject mask = existed ? existing.gameObject : new GameObject(MaskName);
            if (!existed)
            {
                Undo.RegisterCreatedObjectUndo(mask, "Create Flight PreLaunch Mask");
                mask.transform.SetParent(flightScreen, false);
                RectTransform rectTransform = mask.AddComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
                rectTransform.localScale = Vector3.one;
            }

            Image image = mask.GetComponent<Image>();
            if (image == null)
            {
                image = Undo.AddComponent<Image>(mask);
            }

            image.raycastTarget = true;
            if (!existed)
            {
                image.color = new Color(0.02f, 0.05f, 0.17f, 0.72f);
            }

            return mask;
        }

        private static void PlaceMaskBelowStartButton(Transform flightScreen, Transform mask)
        {
            Transform startButton = flightScreen.Find("StartButton");
            if (startButton == null)
            {
                mask.SetAsLastSibling();
                return;
            }

            mask.SetSiblingIndex(startButton.GetSiblingIndex());
            startButton.SetAsLastSibling();
        }

        private static void BindMaskReference(Transform flightScreen, GameObject mask)
        {
            FlightPrototypeController controller = flightScreen.GetComponent<FlightPrototypeController>();
            if (controller == null)
            {
                controller = flightScreen.GetComponentInChildren<FlightPrototypeController>(true);
            }

            if (controller == null)
            {
                Debug.LogWarning("[Flight Dreamer] FlightPrototypeController not found. PreLaunchMask was created but not bound.");
                return;
            }

            SerializedObject serializedController = new SerializedObject(controller);
            SerializedProperty property = serializedController.FindProperty("preLaunchMask");
            if (property != null)
            {
                property.objectReferenceValue = mask;
                serializedController.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(controller);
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

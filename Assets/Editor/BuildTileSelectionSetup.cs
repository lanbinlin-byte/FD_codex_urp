using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class BuildTileSelectionSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Build Tile Selection Effects";

        [MenuItem(MenuPath)]
        public static void SetupBuildTileSelectionEffects()
        {
            Transform gridRoot = FindSceneTransform("Canvas/BuildScreen/BuildViewport/BuildMapRoot/GridRoot");
            if (gridRoot == null)
            {
                Debug.LogWarning("[Flight Dreamer] GridRoot not found. Expected Canvas/BuildScreen/BuildViewport/BuildMapRoot/GridRoot.");
                return;
            }

            int updated = 0;
            for (int i = 1; i <= 8; i++)
            {
                Transform tile = gridRoot.Find("BuildTile_" + i.ToString("00"));
                if (tile == null)
                {
                    continue;
                }

                EnsureAddEffect(tile);
                updated++;
            }

            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Build tile AddEffect setup completed. Updated " + updated + " tile(s).");
        }

        private static void EnsureAddEffect(Transform tile)
        {
            GameObject addEffect = EnsureRect(tile, "AddEffect", AnchorPreset.Stretch, Vector2.zero, Vector2.zero);
            Image effectImage = EnsureComponent<Image>(addEffect);
            effectImage.color = new Color(0.2f, 0.95f, 1f, 0.55f);
            effectImage.raycastTarget = false;

            TMP_Text plusText = EnsureText(addEffect.transform, "PlusText", "+", AnchorPreset.Center, Vector2.zero, new Vector2(120f, 120f), 86f, TextAlignmentOptions.Center);
            plusText.raycastTarget = false;
            addEffect.SetActive(false);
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

        private static void ApplyAnchor(RectTransform rectTransform, AnchorPreset preset)
        {
            switch (preset)
            {
                case AnchorPreset.Stretch:
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.pivot = new Vector2(0.5f, 0.5f);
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
            Center
        }
    }
}

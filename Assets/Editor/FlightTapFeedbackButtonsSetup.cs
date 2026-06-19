using FlightDreamer.Flight;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FlightTapFeedbackButtonsSetup
{
    private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Tap Feedback Buttons";
    private const string FlightScreenPath = "Canvas/FlightScreen";

    [MenuItem(MenuPath)]
    public static void Setup()
    {
        GameObject flightScreen = FindSceneObject(FlightScreenPath);
        if (flightScreen == null)
        {
            Debug.LogError("[Flight Dreamer] Missing object: " + FlightScreenPath);
            return;
        }

        GameObject root = EnsureRect(flightScreen.transform, "TapFeedbackButtons");
        RectTransform rootRect = root.GetComponent<RectTransform>();
        if (root.transform.parent == flightScreen.transform && rootRect.sizeDelta == Vector2.zero)
        {
            rootRect.anchorMin = new Vector2(0.5f, 0f);
            rootRect.anchorMax = new Vector2(0.5f, 0f);
            rootRect.pivot = new Vector2(0.5f, 0f);
            rootRect.anchoredPosition = new Vector2(0f, 520f);
            rootRect.sizeDelta = new Vector2(560f, 150f);
        }

        Button leftButton = EnsureButton(root.transform, "LeftTapFeedbackButton", "Left", new Vector2(-150f, 0f));
        Button rightButton = EnsureButton(root.transform, "RightTapFeedbackButton", "Right", new Vector2(150f, 0f));

        FlightTapFeedbackButtons feedback = root.GetComponent<FlightTapFeedbackButtons>();
        if (feedback == null)
        {
            feedback = root.AddComponent<FlightTapFeedbackButtons>();
        }

        SerializedObject serializedFeedback = new SerializedObject(feedback);
        serializedFeedback.FindProperty("leftButton").objectReferenceValue = leftButton;
        serializedFeedback.FindProperty("rightButton").objectReferenceValue = rightButton;
        serializedFeedback.ApplyModifiedPropertiesWithoutUndo();

        FlightPrototypeController controller = flightScreen.GetComponent<FlightPrototypeController>();
        if (controller != null)
        {
            SerializedObject serializedController = new SerializedObject(controller);
            SerializedProperty property = serializedController.FindProperty("tapFeedbackButtons");
            if (property != null)
            {
                property.objectReferenceValue = feedback;
                serializedController.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        EditorUtility.SetDirty(root);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Flight Dreamer] Flight tap feedback buttons setup completed.");
    }

    private static Button EnsureButton(Transform parent, string objectName, string label, Vector2 position)
    {
        GameObject buttonObject = EnsureRect(parent, objectName);
        RectTransform rectTransform = buttonObject.GetComponent<RectTransform>();
        if (rectTransform.sizeDelta == Vector2.zero)
        {
            rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = position;
            rectTransform.sizeDelta = new Vector2(220f, 120f);
        }

        Image image = buttonObject.GetComponent<Image>();
        if (image == null)
        {
            image = buttonObject.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.24f);
            image.raycastTarget = false;
        }

        Button button = buttonObject.GetComponent<Button>();
        if (button == null)
        {
            button = buttonObject.AddComponent<Button>();
        }

        button.targetGraphic = image;
        button.interactable = false;
        EnsureLabel(buttonObject.transform, label);
        return button;
    }

    private static void EnsureLabel(Transform parent, string label)
    {
        Transform existing = parent.Find("Text");
        if (existing != null)
        {
            return;
        }

        GameObject labelObject = new GameObject("Text");
        labelObject.transform.SetParent(parent, false);
        RectTransform rectTransform = labelObject.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        TMPro.TextMeshProUGUI text = labelObject.AddComponent<TMPro.TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 28f;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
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
        target.AddComponent<RectTransform>();
        return target;
    }

    private static GameObject FindSceneObject(string path)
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

        return current == null ? null : current.gameObject;
    }
}

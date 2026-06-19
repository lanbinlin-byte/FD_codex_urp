using FlightDreamer.Flight;
using UnityEditor;
using UnityEngine;

public class FlightModuleTuningWindow : EditorWindow
{
    private const string MenuPath = "Tools/Flight Dreamer/Flight Module Tuning";

    private FlightPrototypeController flightController;
    private FlightBackgroundController backgroundController;

    [MenuItem(MenuPath)]
    public static void Open()
    {
        GetWindow<FlightModuleTuningWindow>("Flight Tuning");
    }

    private void OnEnable()
    {
        RefreshReferences();
    }

    private void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Development-only tuning window. This Editor script is under Assets/Editor and is not included in WebGL/iOS builds.",
            MessageType.Info);

        if (GUILayout.Button("Refresh Scene References"))
        {
            RefreshReferences();
        }

        DrawControllerFields();
        EditorGUILayout.Space(12f);
        DrawBackgroundFields();
    }

    private void RefreshReferences()
    {
        flightController = FindFirstObjectByType<FlightPrototypeController>(FindObjectsInactive.Include);
        backgroundController = FindFirstObjectByType<FlightBackgroundController>(FindObjectsInactive.Include);
    }

    private void DrawControllerFields()
    {
        EditorGUILayout.LabelField("Initial Cannon Launch", EditorStyles.boldLabel);

        if (flightController == null)
        {
            EditorGUILayout.HelpBox("FlightPrototypeController not found in the current scene.", MessageType.Warning);
            return;
        }

        SerializedObject serializedController = new SerializedObject(flightController);
        serializedController.Update();

        DrawProperty(serializedController, "launchBurstMaxSpeedMultiplier", "Initial Launch Speed Multiplier");
        DrawProperty(serializedController, "launchBurstSeconds", "Launch Duration Seconds");
        DrawProperty(serializedController, "launchBurstBonusDistanceKm", "Launch Bonus Distance Km");
        DrawProperty(serializedController, "launchBurstEase", "Launch Speed Falloff Curve");

        if (serializedController.ApplyModifiedProperties())
        {
            EditorUtility.SetDirty(flightController);
        }

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Falling Objects", EditorStyles.boldLabel);

        serializedController.Update();
        DrawProperty(serializedController, "starFallSpeed", "Star Fall Speed");
        DrawProperty(serializedController, "entityFallSpeed", "Item / Obstacle Fall Speed");

        if (serializedController.ApplyModifiedProperties())
        {
            EditorUtility.SetDirty(flightController);
        }
    }

    private void DrawBackgroundFields()
    {
        EditorGUILayout.LabelField("Background Loop", EditorStyles.boldLabel);

        if (backgroundController == null)
        {
            EditorGUILayout.HelpBox("FlightBackgroundController not found in the current scene.", MessageType.Warning);
            return;
        }

        SerializedObject serializedBackground = new SerializedObject(backgroundController);
        serializedBackground.Update();

        DrawProperty(serializedBackground, "baseScrollSpeed", "Background Base Scroll Speed");
        DrawProperty(serializedBackground, "useFlightSpeedMultiplier", "Use Flight Speed Multiplier");
        DrawProperty(serializedBackground, "transitionSeconds", "Stage Background Transition Seconds");

        if (serializedBackground.ApplyModifiedProperties())
        {
            EditorUtility.SetDirty(backgroundController);
        }

        EditorGUILayout.Space(6f);
        if (GUILayout.Button("Set Background Speed To 80% Of Falling Objects"))
        {
            SyncBackgroundSpeedToFallingObjects();
        }
    }

    private static void DrawProperty(SerializedObject serializedObject, string propertyName, string label)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property == null)
        {
            EditorGUILayout.HelpBox("Missing property: " + propertyName, MessageType.Warning);
            return;
        }

        EditorGUILayout.PropertyField(property, new GUIContent(label));
    }

    private void SyncBackgroundSpeedToFallingObjects()
    {
        if (flightController == null || backgroundController == null)
        {
            return;
        }

        SerializedObject serializedController = new SerializedObject(flightController);
        SerializedObject serializedBackground = new SerializedObject(backgroundController);
        SerializedProperty starFallSpeed = serializedController.FindProperty("starFallSpeed");
        SerializedProperty entityFallSpeed = serializedController.FindProperty("entityFallSpeed");
        SerializedProperty baseScrollSpeed = serializedBackground.FindProperty("baseScrollSpeed");

        if (starFallSpeed == null || entityFallSpeed == null || baseScrollSpeed == null)
        {
            return;
        }

        float fallingSpeed = Mathf.Min(starFallSpeed.floatValue, entityFallSpeed.floatValue);
        baseScrollSpeed.floatValue = Mathf.Max(0f, fallingSpeed * 0.8f);
        serializedBackground.ApplyModifiedProperties();
        EditorUtility.SetDirty(backgroundController);
    }
}

using FlightDreamer.Flight;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FlightBackgroundSetup
{
    private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Backgrounds";
    private const string BackgroundPrefabPath = "Assets/Prefabs/Flight/background_0.prefab";
    private const string FlightScreenPath = "Canvas/FlightScreen";
    private const string BackgroundLoopPath = "Canvas/FlightScreen/BackgroundLoop";
    private const string WorldRootPath = "WorldRoot";
    private const string FlightRootName = "FlightRoot";
    private const string IntroBackgroundName = "IntroBackground";
    private const string IntroPreviewName = "IntroBackgroundPreview";
    private const string IntroCameraName = "IntroBackgroundCamera";
    private const int IntroBackgroundLayer = 2;

    private static readonly string[] StageBackgroundPaths =
    {
        "Assets/Art/Backgrounds/flybg1.png",
        "Assets/Art/Backgrounds/flybg2.png",
        "Assets/Art/Backgrounds/flybg3.png",
        "Assets/Art/Backgrounds/flybg4.png",
        "Assets/Art/Backgrounds/flybg5.png",
        "Assets/Art/Backgrounds/flybg6.png",
        "Assets/Art/Backgrounds/flybg7.png"
    };

    [MenuItem(MenuPath)]
    public static void SetupFlightBackgrounds()
    {
        GameObject flightScreen = FindSceneObject(FlightScreenPath);
        GameObject backgroundLoop = FindSceneObject(BackgroundLoopPath);
        if (flightScreen == null || backgroundLoop == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup flight backgrounds. Missing FlightScreen or BackgroundLoop.");
            return;
        }

        FlightBackgroundController backgroundController = backgroundLoop.GetComponent<FlightBackgroundController>();
        if (backgroundController == null)
        {
            backgroundController = Undo.AddComponent<FlightBackgroundController>(backgroundLoop);
        }

        FlightStageManager stageManager = flightScreen.GetComponentInChildren<FlightStageManager>(true);
        if (stageManager == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup flight backgrounds. Missing FlightStageManager under FlightScreen.");
            return;
        }

        FlightIntroBackgroundController introController = EnsureIntroBackground();
        RawImage introPreview = EnsureIntroPreview(flightScreen.transform);
        Camera introCamera = EnsureIntroCamera(introController == null ? null : introController.transform);
        if (introController != null)
        {
            SetLayerRecursively(introController.gameObject, IntroBackgroundLayer);
        }

        DisableStaticFlightBackground(flightScreen.transform);
        AssignControllerReferences(backgroundController, stageManager, introController);
        AssignIntroReferences(introController, introPreview, introCamera);
        AssignStageBackgrounds(stageManager);

        EditorUtility.SetDirty(backgroundController);
        EditorUtility.SetDirty(stageManager);
        if (introController != null)
        {
            EditorUtility.SetDirty(introController);
            EditorUtility.SetDirty(introController.gameObject);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Flight Dreamer] Flight backgrounds setup completed. Intro uses background_0; stages use flybg1 to flybg7.");
    }

    private static FlightIntroBackgroundController EnsureIntroBackground()
    {
        GameObject flightRoot = EnsureFlightRoot();
        Transform existing = flightRoot.transform.Find(IntroBackgroundName);
        GameObject introObject = existing == null ? null : existing.gameObject;
        if (introObject == null)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BackgroundPrefabPath);
            if (prefab == null)
            {
                Debug.LogError("[Flight Dreamer] Cannot setup intro background. Missing prefab: " + BackgroundPrefabPath);
                return null;
            }

            introObject = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(introObject, "Create Flight Intro Background");
            introObject.name = IntroBackgroundName;
            introObject.transform.SetParent(flightRoot.transform, false);
            introObject.transform.localPosition = Vector3.zero;
            introObject.transform.localRotation = Quaternion.identity;
            introObject.transform.localScale = Vector3.one;
        }

        FlightIntroBackgroundController introController = introObject.GetComponent<FlightIntroBackgroundController>();
        if (introController == null)
        {
            introController = Undo.AddComponent<FlightIntroBackgroundController>(introObject);
        }

        introObject.SetActive(true);
        return introController;
    }

    private static RawImage EnsureIntroPreview(Transform flightScreen)
    {
        Transform existing = flightScreen.Find(IntroPreviewName);
        GameObject previewObject = existing == null ? null : existing.gameObject;
        if (previewObject == null)
        {
            previewObject = new GameObject(IntroPreviewName);
            Undo.RegisterCreatedObjectUndo(previewObject, "Create Flight Intro Preview");
            previewObject.transform.SetParent(flightScreen, false);
            RectTransform rectTransform = previewObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            rectTransform.localScale = Vector3.one;
        }

        RawImage rawImage = previewObject.GetComponent<RawImage>();
        if (rawImage == null)
        {
            rawImage = Undo.AddComponent<RawImage>(previewObject);
        }

        rawImage.raycastTarget = false;
        previewObject.transform.SetAsFirstSibling();
        EditorUtility.SetDirty(previewObject);
        EditorUtility.SetDirty(rawImage);
        return rawImage;
    }

    private static Camera EnsureIntroCamera(Transform introBackground)
    {
        if (introBackground == null)
        {
            return null;
        }

        Transform existing = introBackground.Find(IntroCameraName);
        GameObject cameraObject = existing == null ? null : existing.gameObject;
        if (cameraObject == null)
        {
            cameraObject = new GameObject(IntroCameraName);
            Undo.RegisterCreatedObjectUndo(cameraObject, "Create Flight Intro Camera");
            cameraObject.transform.SetParent(introBackground, false);
        }

        cameraObject.transform.localPosition = new Vector3(0f, 0f, -10f);
        cameraObject.transform.localRotation = Quaternion.identity;
        cameraObject.transform.localScale = Vector3.one;

        Camera camera = cameraObject.GetComponent<Camera>();
        if (camera == null)
        {
            camera = Undo.AddComponent<Camera>(cameraObject);
        }

        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        camera.orthographic = true;
        camera.orthographicSize = 14.105f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100f;
        camera.cullingMask = 1 << IntroBackgroundLayer;
        camera.depth = -20f;
        camera.enabled = true;
        camera.allowHDR = false;
        camera.allowMSAA = false;
        EditorUtility.SetDirty(cameraObject);
        EditorUtility.SetDirty(camera);
        return camera;
    }

    private static GameObject EnsureFlightRoot()
    {
        GameObject worldRoot = FindSceneObject(WorldRootPath);
        if (worldRoot == null)
        {
            worldRoot = new GameObject(WorldRootPath);
            Undo.RegisterCreatedObjectUndo(worldRoot, "Create WorldRoot");
        }

        Transform flightRoot = worldRoot.transform.Find(FlightRootName);
        if (flightRoot != null)
        {
            return flightRoot.gameObject;
        }

        GameObject flightRootObject = new GameObject(FlightRootName);
        Undo.RegisterCreatedObjectUndo(flightRootObject, "Create FlightRoot");
        flightRootObject.transform.SetParent(worldRoot.transform, false);
        return flightRootObject;
    }

    private static void AssignControllerReferences(
        FlightBackgroundController backgroundController,
        FlightStageManager stageManager,
        FlightIntroBackgroundController introController)
    {
        SerializedObject serializedController = new SerializedObject(backgroundController);
        SetObject(serializedController, "stageManager", stageManager);
        SetObject(serializedController, "introBackground", introController);
        SetBool(serializedController, "useIntroBackground", introController != null);
        SetFloatIfAbove(serializedController, "baseScrollSpeed", 200f, 45f);
        SetFloatIfBelow(serializedController, "transitionSeconds", 1.8f, 2.4f);
        serializedController.ApplyModifiedProperties();
    }

    private static void AssignIntroReferences(
        FlightIntroBackgroundController introController,
        RawImage introPreview,
        Camera introCamera)
    {
        if (introController == null)
        {
            return;
        }

        SerializedObject serializedIntro = new SerializedObject(introController);
        SetObject(serializedIntro, "renderCamera", introCamera);
        SetObject(serializedIntro, "previewImage", introPreview);
        SetBool(serializedIntro, "renderToUiPreview", introPreview != null && introCamera != null);
        serializedIntro.ApplyModifiedProperties();
    }

    private static void DisableStaticFlightBackground(Transform flightScreen)
    {
        Transform background = flightScreen.Find("Background");
        if (background != null)
        {
            background.gameObject.SetActive(false);
            EditorUtility.SetDirty(background.gameObject);
        }
    }

    private static void AssignStageBackgrounds(FlightStageManager stageManager)
    {
        SerializedObject serializedStageManager = new SerializedObject(stageManager);
        SerializedProperty localStages = serializedStageManager.FindProperty("localStages");
        if (localStages == null)
        {
            return;
        }

        for (int i = 0; i < localStages.arraySize && i < StageBackgroundPaths.Length; i++)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(StageBackgroundPaths[i]);
            localStages.GetArrayElementAtIndex(i).FindPropertyRelative("backgroundSprite").objectReferenceValue = sprite;
        }

        serializedStageManager.ApplyModifiedProperties();
    }

    private static void SetObject(SerializedObject serializedObject, string propertyName, Object value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null)
        {
            property.objectReferenceValue = value;
        }
    }

    private static void SetBool(SerializedObject serializedObject, string propertyName, bool value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null)
        {
            property.boolValue = value;
        }
    }

    private static void SetFloatIfAbove(SerializedObject serializedObject, string propertyName, float maxAllowedValue, float replacementValue)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null && property.floatValue > maxAllowedValue)
        {
            property.floatValue = replacementValue;
        }
    }

    private static void SetFloatIfBelow(SerializedObject serializedObject, string propertyName, float minAllowedValue, float replacementValue)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyName);
        if (property != null && property.floatValue < minAllowedValue)
        {
            property.floatValue = replacementValue;
        }
    }

    private static void SetLayerRecursively(GameObject gameObject, int layer)
    {
        if (gameObject == null)
        {
            return;
        }

        gameObject.layer = layer;
        for (int i = 0; i < gameObject.transform.childCount; i++)
        {
            SetLayerRecursively(gameObject.transform.GetChild(i).gameObject, layer);
        }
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

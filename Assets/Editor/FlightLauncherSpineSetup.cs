using FlightDreamer.Flight;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class FlightLauncherSpineSetup
{
    private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Launcher Spine";
    private const string FlightScreenPath = "Canvas/FlightScreen";
    private const string PlayerPath = "Canvas/FlightScreen/Player";
    private const string BackSkeletonDataPath = "Assets/Art/Spine/fasheqi/fasheqi_idle_B_SkeletonData.asset";
    private const string FrontSkeletonDataPath = "Assets/Art/Spine/fasheqi/fasheqi_idle_F_SkeletonData.asset";

    [MenuItem(MenuPath)]
    public static void SetupFlightLauncherSpine()
    {
        GameObject flightScreen = FindSceneObject(FlightScreenPath);
        GameObject player = FindSceneObject(PlayerPath);
        if (flightScreen == null || player == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup launcher Spine. Missing FlightScreen or Player.");
            return;
        }

        SkeletonDataAsset backSkeletonData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(BackSkeletonDataPath);
        SkeletonDataAsset frontSkeletonData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(FrontSkeletonDataPath);
        if (backSkeletonData == null || frontSkeletonData == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup launcher Spine. Missing fasheqi SkeletonData assets.");
            return;
        }

        RectTransform flightScreenRect = flightScreen.GetComponent<RectTransform>();
        RectTransform playerRect = player.GetComponent<RectTransform>();
        if (flightScreenRect == null || playerRect == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup launcher Spine. FlightScreen and Player must be UI RectTransforms.");
            return;
        }

        GameObject controllerObject = EnsureRectObject(flightScreen.transform, "LauncherController");
        GameObject backLayer = EnsureRectObject(flightScreen.transform, "LauncherBack");
        GameObject frontLayer = EnsureRectObject(flightScreen.transform, "LauncherFront");

        ConfigureLauncherRect(backLayer.GetComponent<RectTransform>());
        ConfigureLauncherRect(frontLayer.GetComponent<RectTransform>());

        SkeletonGraphic backSkeleton = EnsureSkeletonGraphic(backLayer, backSkeletonData);
        SkeletonGraphic frontSkeleton = EnsureSkeletonGraphic(frontLayer, frontSkeletonData);

        FlightLauncherSpineController launcherController = controllerObject.GetComponent<FlightLauncherSpineController>();
        if (launcherController == null)
        {
            launcherController = controllerObject.AddComponent<FlightLauncherSpineController>();
        }

        launcherController.Configure(
            backLayer.GetComponent<RectTransform>(),
            backSkeleton,
            frontLayer.GetComponent<RectTransform>(),
            frontSkeleton);

        PlaceLauncherLayersAroundPlayer(flightScreen.transform, player.transform, backLayer.transform, frontLayer.transform, controllerObject.transform);
        BindLauncherToFlightController(flightScreen, launcherController);

        EditorUtility.SetDirty(controllerObject);
        EditorUtility.SetDirty(backLayer);
        EditorUtility.SetDirty(frontLayer);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Flight Dreamer] Flight launcher Spine setup completed. LauncherBack is below Player, LauncherFront is above Player.");
    }

    private static GameObject EnsureRectObject(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        if (existing != null)
        {
            return existing.gameObject;
        }

        GameObject gameObject = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(gameObject, "Create " + name);
        gameObject.transform.SetParent(parent, false);

        RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0f);
        rectTransform.anchorMax = new Vector2(0.5f, 0f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(0f, 260f);
        rectTransform.sizeDelta = new Vector2(900f, 700f);
        rectTransform.localScale = Vector3.one;
        return gameObject;
    }

    private static void ConfigureLauncherRect(RectTransform rectTransform)
    {
        if (rectTransform == null)
        {
            return;
        }

        rectTransform.anchorMin = new Vector2(0.5f, 0f);
        rectTransform.anchorMax = new Vector2(0.5f, 0f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(0f, 260f);
        rectTransform.sizeDelta = new Vector2(900f, 700f);
        rectTransform.localScale = Vector3.one;
    }

    private static SkeletonGraphic EnsureSkeletonGraphic(GameObject layer, SkeletonDataAsset skeletonData)
    {
        SkeletonGraphic skeletonGraphic = layer.GetComponent<SkeletonGraphic>();
        if (skeletonGraphic == null)
        {
            skeletonGraphic = layer.AddComponent<SkeletonGraphic>();
        }

        skeletonGraphic.skeletonDataAsset = skeletonData;
        skeletonGraphic.startingAnimation = "idle";
        skeletonGraphic.startingLoop = true;
        skeletonGraphic.raycastTarget = false;
        skeletonGraphic.Initialize(true);
        EditorUtility.SetDirty(skeletonGraphic);
        return skeletonGraphic;
    }

    private static void PlaceLauncherLayersAroundPlayer(
        Transform flightScreen,
        Transform player,
        Transform backLayer,
        Transform frontLayer,
        Transform controller)
    {
        backLayer.SetParent(flightScreen, false);
        frontLayer.SetParent(flightScreen, false);
        controller.SetParent(flightScreen, false);

        int playerIndex = player.GetSiblingIndex();
        backLayer.SetSiblingIndex(Mathf.Max(0, playerIndex));
        player.SetSiblingIndex(backLayer.GetSiblingIndex() + 1);
        frontLayer.SetSiblingIndex(player.GetSiblingIndex() + 1);
    }

    private static void BindLauncherToFlightController(GameObject flightScreen, FlightLauncherSpineController launcherController)
    {
        FlightPrototypeController flightController = flightScreen.GetComponent<FlightPrototypeController>();
        if (flightController == null)
        {
            flightController = flightScreen.GetComponentInChildren<FlightPrototypeController>(true);
        }

        if (flightController == null)
        {
            Debug.LogWarning("[Flight Dreamer] FlightPrototypeController not found. Launcher was created but not bound.");
            return;
        }

        SerializedObject serializedController = new SerializedObject(flightController);
        SerializedProperty launcherProperty = serializedController.FindProperty("launcherSpineController");
        if (launcherProperty != null)
        {
            launcherProperty.objectReferenceValue = launcherController;
            serializedController.ApplyModifiedProperties();
            EditorUtility.SetDirty(flightController);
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

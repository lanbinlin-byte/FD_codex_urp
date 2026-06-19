using FlightDreamer.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public static class HomeVideoBackgroundSetup
{
    private const string MenuPath = "Tools/Flight Dreamer/Setup Home Video Background";
    private const string BackgroundPath = "Canvas/MainScreen/Background";
    private const string VideoLayerName = "VideoLayer";
    private const string VideoClipPath = "Assets/Art/Backgrounds/home_bg.mp4";

    [MenuItem(MenuPath)]
    public static void SetupHomeVideoBackground()
    {
        GameObject background = FindSceneObject(BackgroundPath);
        if (background == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup home video background. Missing object: " + BackgroundPath);
            return;
        }

        VideoClip videoClip = AssetDatabase.LoadAssetAtPath<VideoClip>(VideoClipPath);
        if (videoClip == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup home video background. Missing video: " + VideoClipPath);
            return;
        }

        Image fallbackImage = background.GetComponent<Image>();
        if (fallbackImage != null)
        {
            fallbackImage.raycastTarget = false;
        }

        GameObject videoLayer = EnsureVideoLayer(background.transform);
        RawImage rawImage = videoLayer.GetComponent<RawImage>();
        if (rawImage == null)
        {
            rawImage = Undo.AddComponent<RawImage>(videoLayer);
        }

        if (rawImage == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup home video background. Failed to add RawImage on VideoLayer.");
            return;
        }

        rawImage.raycastTarget = false;
        rawImage.enabled = false;

        VideoPlayer videoPlayer = videoLayer.GetComponent<VideoPlayer>();
        if (videoPlayer == null)
        {
            videoPlayer = Undo.AddComponent<VideoPlayer>(videoLayer);
        }

        if (videoPlayer == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup home video background. Failed to add VideoPlayer on VideoLayer.");
            return;
        }

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = true;
        videoPlayer.source = VideoSource.VideoClip;
        videoPlayer.clip = videoClip;
        videoPlayer.renderMode = VideoRenderMode.APIOnly;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.None;

        HomeVideoBackground videoBackground = videoLayer.GetComponent<HomeVideoBackground>();
        if (videoBackground == null)
        {
            videoBackground = Undo.AddComponent<HomeVideoBackground>(videoLayer);
        }

        if (videoBackground == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup home video background. Failed to add HomeVideoBackground on VideoLayer.");
            return;
        }

        videoBackground.Configure(videoClip, rawImage, fallbackImage);

        EditorUtility.SetDirty(background);
        EditorUtility.SetDirty(videoLayer);
        EditorUtility.SetDirty(rawImage);
        EditorUtility.SetDirty(videoPlayer);
        EditorUtility.SetDirty(videoBackground);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Flight Dreamer] Home video background setup completed. MainScreen/Background now uses home_bg.mp4.");
    }

    private static GameObject EnsureVideoLayer(Transform background)
    {
        Transform existing = background.Find(VideoLayerName);
        if (existing != null)
        {
            return existing.gameObject;
        }

        GameObject videoLayer = new GameObject(VideoLayerName);
        Undo.RegisterCreatedObjectUndo(videoLayer, "Create Home VideoLayer");
        videoLayer.transform.SetParent(background, false);

        RectTransform rectTransform = videoLayer.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        return videoLayer;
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

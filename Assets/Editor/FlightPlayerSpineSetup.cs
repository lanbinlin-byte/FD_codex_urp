using FlightDreamer.Flight;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FlightPlayerSpineSetup
{
    private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Player Spine";
    private const string PlayerPath = "Canvas/FlightScreen/Player";
    private const string SkeletonDataPath = "Assets/Art/Spine/player/player_SkeletonData.asset";

    [MenuItem(MenuPath)]
    public static void SetupFlightPlayerSpine()
    {
        GameObject player = FindSceneObject(PlayerPath);
        if (player == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup Spine player. Missing object: " + PlayerPath);
            return;
        }

        SkeletonDataAsset skeletonData = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>(SkeletonDataPath);
        if (skeletonData == null)
        {
            Debug.LogError("[Flight Dreamer] Cannot setup Spine player. Missing asset: " + SkeletonDataPath);
            return;
        }

        RectTransform playerRect = player.GetComponent<RectTransform>();
        Image playerImage = player.GetComponent<Image>();
        GameObject spineSlot = EnsureSpineSlot(player.transform);
        SkeletonGraphic skeletonGraphic = EnsureSkeletonGraphic(spineSlot, skeletonData);
        FlightSpineCharacterAnimator animator = player.GetComponent<FlightSpineCharacterAnimator>();
        if (animator == null)
        {
            animator = player.AddComponent<FlightSpineCharacterAnimator>();
        }

        animator.Configure(playerRect, skeletonGraphic, playerImage);

        if (playerImage != null)
        {
            playerImage.raycastTarget = false;
            playerImage.enabled = false;
        }

        EditorUtility.SetDirty(player);
        EditorUtility.SetDirty(spineSlot);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Flight Dreamer] Flight player Spine setup completed. Player uses fly_idle / fly_left / fly_right.");
    }

    private static GameObject EnsureSpineSlot(Transform player)
    {
        Transform existing = player.Find("SpineSlot");
        if (existing != null)
        {
            return existing.gameObject;
        }

        GameObject slot = new GameObject("SpineSlot");
        Undo.RegisterCreatedObjectUndo(slot, "Create Flight Player SpineSlot");
        slot.transform.SetParent(player, false);

        RectTransform rectTransform = slot.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        return slot;
    }

    private static SkeletonGraphic EnsureSkeletonGraphic(GameObject spineSlot, SkeletonDataAsset skeletonData)
    {
        SkeletonGraphic skeletonGraphic = spineSlot.GetComponent<SkeletonGraphic>();
        if (skeletonGraphic == null)
        {
            skeletonGraphic = spineSlot.AddComponent<SkeletonGraphic>();
        }

        skeletonGraphic.skeletonDataAsset = skeletonData;
        skeletonGraphic.startingAnimation = "fly_idle";
        skeletonGraphic.startingLoop = true;
        skeletonGraphic.raycastTarget = false;
        skeletonGraphic.Initialize(true);
        EditorUtility.SetDirty(skeletonGraphic);
        return skeletonGraphic;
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

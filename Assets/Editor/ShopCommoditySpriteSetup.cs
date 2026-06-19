using FlightDreamer.Shop;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace FlightDreamer.EditorTools
{
    public static class ShopCommoditySpriteSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Apply Shop Commodity Sprites";

        [MenuItem(MenuPath)]
        public static void ApplyShopCommoditySprites()
        {
            ShopPrototypeController controller = FindSceneShopController();
            if (controller == null)
            {
                Debug.LogWarning("[Flight Dreamer] ShopPrototypeController not found in the open scene.");
                return;
            }

            SerializedObject serializedController = new SerializedObject(controller);
            SetSpriteArray(
                serializedController.FindProperty("costumeItemSprites"),
                new[]
                {
                    "Assets/Art/UI/Shop/commodity/clothing/helmet1.png",
                    "Assets/Art/UI/Shop/commodity/clothing/helmet2.png",
                    "Assets/Art/UI/Shop/commodity/clothing/helmet3.png",
                    "Assets/Art/UI/Shop/commodity/clothing/coat1.png",
                    "Assets/Art/UI/Shop/commodity/clothing/coat2.png",
                    "Assets/Art/UI/Shop/commodity/clothing/coat3.png",
                    "Assets/Art/UI/Shop/commodity/clothing/pants1.png",
                    "Assets/Art/UI/Shop/commodity/clothing/pants2.png",
                    "Assets/Art/UI/Shop/commodity/clothing/pants3.png"
                });

            SetSpriteArray(
                serializedController.FindProperty("itemItemSprites"),
                new[]
                {
                    "Assets/Art/UI/Shop/commodity/prop/prop1.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_magnet_1.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_shield_1.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop2.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_magnet_2.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_shield_2.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop3.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_magnet_3.png",
                    "Assets/Art/UI/Shop/commodity/prop/prop_shield_3.png"
                });

            SetSpriteArray(
                serializedController.FindProperty("launcherItemSprites"),
                new[]
                {
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter1.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter2.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter3.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter4.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter5.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter6.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter7.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter8.png",
                    "Assets/Art/UI/Shop/commodity/transmitter/transmitter9.png"
                });

            SetSprite(serializedController.FindProperty("categoryIndicatorSprite"), "Assets/Art/UI/Shop/shopbgbig_1.png");

            serializedController.ApplyModifiedProperties();
            EditorUtility.SetDirty(controller);
            EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
            Debug.Log("[Flight Dreamer] Shop commodity sprites applied. Item columns are rocket, magnet shield, obstacle shield.");
        }

        private static ShopPrototypeController FindSceneShopController()
        {
            ShopPrototypeController[] controllers = Resources.FindObjectsOfTypeAll<ShopPrototypeController>();
            for (int i = 0; i < controllers.Length; i++)
            {
                if (controllers[i] != null && !EditorUtility.IsPersistent(controllers[i]))
                {
                    return controllers[i];
                }
            }

            return null;
        }

        private static void SetSpriteArray(SerializedProperty property, string[] spritePaths)
        {
            if (property == null || !property.isArray)
            {
                return;
            }

            property.arraySize = spritePaths.Length;
            for (int i = 0; i < spritePaths.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = LoadSprite(spritePaths[i]);
            }
        }

        private static void SetSprite(SerializedProperty property, string spritePath)
        {
            if (property == null)
            {
                return;
            }

            property.objectReferenceValue = LoadSprite(spritePath);
        }

        private static Sprite LoadSprite(string assetPath)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sprite != null)
            {
                return sprite;
            }

            string alternateCasePath = assetPath.Replace("Assets/Art/UI/Shop/", "Assets/Art/UI/shop/");
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>(alternateCasePath);
            if (sprite == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing shop commodity sprite: " + assetPath);
            }

            return sprite;
        }
    }
}

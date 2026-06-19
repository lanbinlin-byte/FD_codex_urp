using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.EditorTools
{
    public static class FlightPopupArtSetup
    {
        private const string MenuPath = "Tools/Flight Dreamer/Setup Flight Popup Art";
        private const string FlightScreenPath = "Canvas/FlightScreen";
        private const string PopupSpritePath = "Assets/Art/UI/Buttons/pop_up.png";
        private const string ButtonSpritePath = "Assets/Art/UI/Buttons/pop_up_button.png";
        private const string FlightHudFontPath = "Assets/Fonts/FlightHud_TMP.asset";
        private const string SimHeiFontPath = "Assets/Fonts/SimHei_TMP.asset";
        private const string RequiredChineseGlyphs = "\u98de\u884c\u5df2\u6682\u505c\u662f\u5426\u7ee7\u7eed\u6e38\u620f\u7ed3\u7b97\u9ad8\u5ea6\u83b7\u5f97\u661f\u661f\u6700\u4f73\u65b0\u7eaa\u5f55\u91cd\u65b0\u5f00\u59cb\u786e\u8ba4";

        [MenuItem(MenuPath)]
        public static void SetupFlightPopupArt()
        {
            Transform flightScreen = FindSceneTransform(FlightScreenPath);
            if (flightScreen == null)
            {
                Debug.LogError("[Flight Dreamer] Missing " + FlightScreenPath + ". Cannot setup flight popup art.");
                return;
            }

            Sprite popupSprite = AssetDatabase.LoadAssetAtPath<Sprite>(PopupSpritePath);
            Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ButtonSpritePath);
            TMP_FontAsset fontAsset = LoadUsableFont();

            SetupPausePopup(flightScreen.Find("PausePopup"), popupSprite, buttonSprite, fontAsset);
            SetupResultPanel(flightScreen.Find("ResultPanel"), popupSprite, buttonSprite, fontAsset);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Flight popup art setup completed.");
        }

        private static void SetupPausePopup(Transform pausePopup, Sprite popupSprite, Sprite buttonSprite, TMP_FontAsset fontAsset)
        {
            if (pausePopup == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing FlightScreen/PausePopup.");
                return;
            }

            ApplyPanelSprite(pausePopup.Find("Panel"), popupSprite);
            SetText(pausePopup.Find("Panel/MessageText"), "\u98de\u884c\u5df2\u6682\u505c\n\u662f\u5426\u7ee7\u7eed\uff1f", fontAsset);
            ApplyButton(pausePopup.Find("Panel/ResumeButton"), "\u7ee7\u7eed\u6e38\u620f", buttonSprite, fontAsset);
            ApplyButton(pausePopup.Find("Panel/SettleButton"), "\u7ed3\u7b97\u6e38\u620f", buttonSprite, fontAsset);
        }

        private static void SetupResultPanel(Transform resultPanel, Sprite popupSprite, Sprite buttonSprite, TMP_FontAsset fontAsset)
        {
            if (resultPanel == null)
            {
                Debug.LogWarning("[Flight Dreamer] Missing FlightScreen/ResultPanel.");
                return;
            }

            ApplyPanelSprite(resultPanel, popupSprite);
            SetText(resultPanel.Find("TitleText"), "\u98de\u884c\u7ed3\u7b97", fontAsset);
            SetText(resultPanel.Find("AltitudeText"), "\u9ad8\u5ea6\uff1a0.0 km", fontAsset);
            SetText(resultPanel.Find("StarsText"), "\u83b7\u5f97\u661f\u661f\uff1a0", fontAsset);
            SetText(resultPanel.Find("RecordText"), "\u6700\u4f73\uff1a0.0 km", fontAsset);
            ApplyButton(resultPanel.Find("RetryButton"), "\u91cd\u65b0\u5f00\u59cb", buttonSprite, fontAsset);
            ApplyButton(resultPanel.Find("ConfirmButton"), "\u786e\u8ba4", buttonSprite, fontAsset);
        }

        private static void ApplyPanelSprite(Transform panel, Sprite sprite)
        {
            if (panel == null)
            {
                return;
            }

            Image image = panel.GetComponent<Image>();
            if (image == null)
            {
                image = Undo.AddComponent<Image>(panel.gameObject);
            }

            if (sprite != null)
            {
                image.sprite = sprite;
                image.type = Image.Type.Sliced;
            }

            EditorUtility.SetDirty(image);
        }

        private static void ApplyButton(Transform buttonTransform, string labelText, Sprite sprite, TMP_FontAsset fontAsset)
        {
            if (buttonTransform == null)
            {
                return;
            }

            Image image = buttonTransform.GetComponent<Image>();
            if (image != null && sprite != null)
            {
                image.sprite = sprite;
                image.type = Image.Type.Sliced;
                EditorUtility.SetDirty(image);
            }

            SetText(buttonTransform.Find("Text"), labelText, fontAsset);
            TMP_Text childText = buttonTransform.GetComponentInChildren<TMP_Text>(true);
            if (childText != null)
            {
                SetText(childText.transform, labelText, fontAsset);
            }
        }

        private static void SetText(Transform textTransform, string value, TMP_FontAsset fontAsset)
        {
            if (textTransform == null)
            {
                return;
            }

            TMP_Text text = textTransform.GetComponent<TMP_Text>();
            if (text == null)
            {
                return;
            }

            text.text = value;
            if (IsFontUsable(fontAsset))
            {
                fontAsset.TryAddCharacters(value, out _);
                text.font = fontAsset;
                text.fontSharedMaterial = fontAsset.material;
            }

            text.SetAllDirty();
            EditorUtility.SetDirty(text);
        }

        private static TMP_FontAsset LoadUsableFont()
        {
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FlightHudFontPath);
            if (!IsFontUsable(fontAsset))
            {
                fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SimHeiFontPath);
            }

            if (IsFontUsable(fontAsset))
            {
                fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                fontAsset.TryAddCharacters(RequiredChineseGlyphs, out _);
                EditorUtility.SetDirty(fontAsset);
                return fontAsset;
            }

            Debug.LogWarning("[Flight Dreamer] No usable Chinese TMP font found for flight popups.");
            return null;
        }

        private static bool IsFontUsable(TMP_FontAsset fontAsset)
        {
            return fontAsset != null
                && fontAsset.material != null
                && fontAsset.atlasTextures != null
                && fontAsset.atlasTextures.Length > 0
                && fontAsset.atlasTextures[0] != null;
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

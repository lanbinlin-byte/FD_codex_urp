using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace FlightDreamer.EditorTools
{
    [InitializeOnLoad]
    public static class UrpProjectMigration
    {
        private const string MenuRoot = "Tools/Flight Dreamer/URP/";
        private const string SettingsFolder = "Assets/Settings";
        private const string UrpFolder = SettingsFolder + "/URP";
        private const string RendererPath = UrpFolder + "/FlightDreamerUniversalRenderer.asset";
        private const string PipelinePath = UrpFolder + "/FlightDreamerUniversalRenderPipeline.asset";
        private const string VolumeProfilePath = UrpFolder + "/FlightDreamerGlobalVolumeProfile.asset";

        static UrpProjectMigration()
        {
            EditorApplication.delayCall += SetupProjectAfterPackageImport;
        }

        [MenuItem(MenuRoot + "Setup Project")]
        public static void SetupProject()
        {
            UniversalRenderPipelineAsset pipelineAsset = EnsurePipelineAssets();
            AssignPipeline(pipelineAsset);
            Debug.Log("[Flight Dreamer] URP project settings are configured.");
        }

        [MenuItem(MenuRoot + "Setup Active Scene Post Processing")]
        public static void SetupActiveScenePostProcessing()
        {
            if (!TrySetupActiveScenePostProcessing())
            {
                return;
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[Flight Dreamer] Active scene is ready for URP post processing. Save the scene to keep the changes.");
        }

        private static void SetupProjectAfterPackageImport()
        {
            if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            UniversalRenderPipelineAsset pipelineAsset = EnsurePipelineAssets();
            AssignPipeline(pipelineAsset);
        }

        private static UniversalRenderPipelineAsset EnsurePipelineAssets()
        {
            EnsureFolder(SettingsFolder);
            EnsureFolder(UrpFolder);

            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                rendererData.name = "FlightDreamerUniversalRenderer";
                AssetDatabase.CreateAsset(rendererData, RendererPath);
            }

            UniversalRenderPipelineAsset pipelineAsset =
                AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipelineAsset == null)
            {
                pipelineAsset = UniversalRenderPipelineAsset.Create(rendererData);
                pipelineAsset.name = "FlightDreamerUniversalRenderPipeline";
                AssetDatabase.CreateAsset(pipelineAsset, PipelinePath);
            }

            AssetDatabase.SaveAssets();
            return pipelineAsset;
        }

        private static void AssignPipeline(UniversalRenderPipelineAsset pipelineAsset)
        {
            if (pipelineAsset == null)
            {
                Debug.LogError("[Flight Dreamer] Failed to create the URP pipeline asset.");
                return;
            }

            GraphicsSettings.renderPipelineAsset = pipelineAsset;

            int currentQuality = QualitySettings.GetQualityLevel();
            for (int index = 0; index < QualitySettings.names.Length; index++)
            {
                QualitySettings.SetQualityLevel(index, false);
                QualitySettings.renderPipeline = pipelineAsset;
            }

            QualitySettings.SetQualityLevel(currentQuality, false);
            AssetDatabase.SaveAssets();
        }

        private static bool TrySetupActiveScenePostProcessing()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogError("[Flight Dreamer] No loaded scene is available for URP setup.");
                return false;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                if (cameras.Length > 0)
                {
                    mainCamera = cameras[0];
                }
            }

            if (mainCamera == null)
            {
                Debug.LogError("[Flight Dreamer] No camera was found in the active scene.");
                return false;
            }

            UniversalAdditionalCameraData cameraData = mainCamera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = true;
            EditorUtility.SetDirty(mainCamera);
            EditorUtility.SetDirty(cameraData);

            GameObject volumeObject = GameObject.Find("Global Volume");
            if (volumeObject == null)
            {
                volumeObject = new GameObject("Global Volume");
                Undo.RegisterCreatedObjectUndo(volumeObject, "Create URP Global Volume");
            }

            Volume volume = volumeObject.GetComponent<Volume>();
            if (volume == null)
            {
                volume = Undo.AddComponent<Volume>(volumeObject);
            }

            volume.isGlobal = true;

            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name = "FlightDreamerGlobalVolumeProfile";
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
                AssetDatabase.SaveAssets();
            }

            volume.sharedProfile = profile;
            EditorUtility.SetDirty(volumeObject);
            EditorUtility.SetDirty(volume);
            return true;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            int separatorIndex = path.LastIndexOf('/');
            string parent = path.Substring(0, separatorIndex);
            string folderName = path.Substring(separatorIndex + 1);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}

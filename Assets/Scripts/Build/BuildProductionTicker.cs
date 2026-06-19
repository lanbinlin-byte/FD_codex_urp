using UnityEngine;

namespace FlightDreamer.Build
{
    public sealed class BuildProductionTicker : MonoBehaviour
    {
        private BuildPrototypeController buildController;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateTicker()
        {
            if (FindFirstObjectByType<BuildProductionTicker>() != null)
            {
                return;
            }

            GameObject tickerObject = new GameObject("BuildProductionTicker");
            DontDestroyOnLoad(tickerObject);
            tickerObject.AddComponent<BuildProductionTicker>();
        }

        private void Update()
        {
            if (buildController == null)
            {
                buildController = FindFirstObjectByType<BuildPrototypeController>(FindObjectsInactive.Include);
            }

            if (buildController != null && !buildController.isActiveAndEnabled)
            {
                buildController.TickProduction();
            }
        }
    }
}

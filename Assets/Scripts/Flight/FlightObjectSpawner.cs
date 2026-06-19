using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    public class FlightObjectSpawner : MonoBehaviour
    {
        [Header("Collectible Prefabs")]
        [SerializeField] private GameObject starPrefab;

        [Header("Entity Prefabs")]
        [SerializeField] private GameObject rocketPrefab;
        [SerializeField] private GameObject balloonPrefab;
        [SerializeField] private GameObject magnetPrefab;
        [SerializeField] private GameObject eaglePrefab;
        [SerializeField] private GameObject cloudPrefab;
        [SerializeField] private GameObject hotAirBalloonObstaclePrefab;
        [SerializeField] private GameObject satelliteObstaclePrefab;
        [SerializeField] private GameObject meteorObstaclePrefab;

        public bool TrySpawnStar(Transform parent, Vector2 anchoredPosition, out RectTransform spawned)
        {
            return TrySpawn(starPrefab, parent, anchoredPosition, out spawned);
        }

        public bool TrySpawnEntity(FlightEntityType type, Transform parent, Vector2 anchoredPosition, out RectTransform spawned)
        {
            return TrySpawn(GetPrefab(type), parent, anchoredPosition, out spawned);
        }

        private GameObject GetPrefab(FlightEntityType type)
        {
            switch (type)
            {
                case FlightEntityType.Rocket:
                    return rocketPrefab;
                case FlightEntityType.Balloon:
                    return balloonPrefab;
                case FlightEntityType.Eagle:
                    return eaglePrefab;
                case FlightEntityType.Cloud:
                    return cloudPrefab;
                case FlightEntityType.HotAirBalloonObstacle:
                    return hotAirBalloonObstaclePrefab;
                case FlightEntityType.SatelliteObstacle:
                    return satelliteObstaclePrefab;
                case FlightEntityType.MeteorObstacle:
                    return meteorObstaclePrefab;
                default:
                    return null;
            }
        }

        private static bool TrySpawn(GameObject prefab, Transform parent, Vector2 anchoredPosition, out RectTransform spawned)
        {
            spawned = null;
            if (prefab == null || parent == null)
            {
                return false;
            }

            GameObject instance = Instantiate(prefab, parent, false);
            spawned = instance.GetComponent<RectTransform>();
            if (spawned == null)
            {
                spawned = instance.AddComponent<RectTransform>();
            }

            spawned.anchoredPosition = anchoredPosition;
            DisableRaycastTargets(instance);
            return true;
        }

        private static void DisableRaycastTargets(GameObject target)
        {
            Graphic[] graphics = target.GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < graphics.Length; i++)
            {
                graphics[i].raycastTarget = false;
            }
        }
    }
}

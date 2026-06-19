using Spine.Unity;
using UnityEngine;

namespace FlightDreamer.Flight
{
    [DisallowMultipleComponent]
    public sealed class FlightLauncherSpineController : MonoBehaviour
    {
        [Header("Layer References")]
        [SerializeField] private RectTransform backLayer;
        [SerializeField] private SkeletonGraphic backSkeleton;
        [SerializeField] private RectTransform frontLayer;
        [SerializeField] private SkeletonGraphic frontSkeleton;

        [Header("Animation")]
        [SerializeField] private string idleAnimation = "idle";
        [SerializeField] private bool playIdleOnEnable = true;

        [Header("Scroll")]
        [SerializeField] private float baseScrollSpeed = 180f;
        [SerializeField] private bool visibleBeforeLaunch = true;

        private Vector2 backStartPosition;
        private Vector2 frontStartPosition;
        private bool hasStartPositions;
        private bool launched;
        private bool scrollingEnabled;
        private float speedMultiplier = 1f;

        private void Awake()
        {
            AutoBindMissingReferences();
            CaptureStartPositions();
            InitializeSkeletons();
        }

        private void OnEnable()
        {
            AutoBindMissingReferences();
            CaptureStartPositions();
            InitializeSkeletons();
            ResetLauncher();
        }

        private void Update()
        {
            if (!launched || !scrollingEnabled)
            {
                return;
            }

            float distance = Mathf.Max(0f, baseScrollSpeed) * Mathf.Max(0f, speedMultiplier) * Time.deltaTime;
            MoveLayer(backLayer, distance);
            MoveLayer(frontLayer, distance);
        }

        public void Configure(
            RectTransform newBackLayer,
            SkeletonGraphic newBackSkeleton,
            RectTransform newFrontLayer,
            SkeletonGraphic newFrontSkeleton)
        {
            backLayer = newBackLayer;
            backSkeleton = newBackSkeleton;
            frontLayer = newFrontLayer;
            frontSkeleton = newFrontSkeleton;
            CaptureStartPositions();
            InitializeSkeletons();
            ResetLauncher();
        }

        public void ResetLauncher()
        {
            CaptureStartPositions();
            launched = false;
            scrollingEnabled = false;
            SetLayerPosition(backLayer, backStartPosition);
            SetLayerPosition(frontLayer, frontStartPosition);
            SetLayersVisible(visibleBeforeLaunch);

            if (playIdleOnEnable)
            {
                PlayIdle();
            }
        }

        public void Launch()
        {
            launched = true;
            scrollingEnabled = true;
            SetLayersVisible(true);
            PlayIdle();
        }

        public void SetScrollingEnabled(bool enabled)
        {
            scrollingEnabled = launched && enabled;
        }

        public void SetFlightSpeedMultiplier(float multiplier)
        {
            speedMultiplier = Mathf.Max(0f, multiplier);
        }

        private void AutoBindMissingReferences()
        {
            if (backSkeleton == null && backLayer != null)
            {
                backSkeleton = backLayer.GetComponent<SkeletonGraphic>();
            }

            if (frontSkeleton == null && frontLayer != null)
            {
                frontSkeleton = frontLayer.GetComponent<SkeletonGraphic>();
            }
        }

        private void CaptureStartPositions()
        {
            if (hasStartPositions)
            {
                return;
            }

            backStartPosition = backLayer == null ? Vector2.zero : backLayer.anchoredPosition;
            frontStartPosition = frontLayer == null ? Vector2.zero : frontLayer.anchoredPosition;
            hasStartPositions = true;
        }

        private void InitializeSkeletons()
        {
            InitializeSkeleton(backSkeleton);
            InitializeSkeleton(frontSkeleton);
        }

        private void PlayIdle()
        {
            PlayLoop(backSkeleton, idleAnimation);
            PlayLoop(frontSkeleton, idleAnimation);
        }

        private static void InitializeSkeleton(SkeletonGraphic skeletonGraphic)
        {
            if (skeletonGraphic == null || skeletonGraphic.skeletonDataAsset == null)
            {
                return;
            }

            skeletonGraphic.raycastTarget = false;
            skeletonGraphic.Initialize(false);
        }

        private static void PlayLoop(SkeletonGraphic skeletonGraphic, string animationName)
        {
            if (skeletonGraphic == null
                || skeletonGraphic.AnimationState == null
                || string.IsNullOrEmpty(animationName)
                || skeletonGraphic.Skeleton == null
                || skeletonGraphic.Skeleton.Data == null
                || skeletonGraphic.Skeleton.Data.FindAnimation(animationName) == null)
            {
                return;
            }

            skeletonGraphic.AnimationState.SetAnimation(0, animationName, true);
        }

        private static void MoveLayer(RectTransform layer, float distance)
        {
            if (layer == null)
            {
                return;
            }

            Vector2 position = layer.anchoredPosition;
            position.y -= distance;
            layer.anchoredPosition = position;
        }

        private static void SetLayerPosition(RectTransform layer, Vector2 position)
        {
            if (layer != null)
            {
                layer.anchoredPosition = position;
            }
        }

        private void SetLayersVisible(bool visible)
        {
            SetLayerVisible(backLayer, visible);
            SetLayerVisible(frontLayer, visible);
        }

        private static void SetLayerVisible(RectTransform layer, bool visible)
        {
            if (layer != null)
            {
                layer.gameObject.SetActive(visible);
            }
        }
    }
}

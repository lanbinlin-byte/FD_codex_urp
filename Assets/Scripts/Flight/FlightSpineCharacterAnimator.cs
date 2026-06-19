using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [DisallowMultipleComponent]
    public sealed class FlightSpineCharacterAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RectTransform movementTarget;
        [SerializeField] private SkeletonGraphic skeletonGraphic;
        [SerializeField] private Image fallbackImage;

        [Header("Animation Names")]
        [SerializeField] private string idleAnimation = "fly_idle";
        [SerializeField] private string leftAnimation = "fly_left";
        [SerializeField] private string rightAnimation = "fly_right";
        [SerializeField] private string lightLeftAnimation = "fly_left2";
        [SerializeField] private string lightRightAnimation = "fly_right2";
        [SerializeField] private string launchFireLoopAnimation = "fly_fire_start";
        [SerializeField] private string fireEndAnimation = "fly_fire_idle";
        [SerializeField] private string rocketStartAnimation = "fly_idle_fire";
        [SerializeField] private string hitAnimation = "fly_hit";
        [SerializeField] private string landStartAnimation = "fly_idle_land";
        [SerializeField] private string landLoopAnimation = "fly_land";

        [Header("Tuning")]
        [SerializeField] private bool hideFallbackImageWhenSpineReady = true;

        private string currentAnimation;
        private bool fireLoopActive;
        private bool landingActive;

        private void Awake()
        {
            AutoBindMissingReferences();
            InitializeSpine();
        }

        private void OnEnable()
        {
            AutoBindMissingReferences();
            InitializeSpine();
            PlayIdle();
        }

        private void LateUpdate()
        {
            if (string.IsNullOrEmpty(currentAnimation))
            {
                PlayIdle();
            }
        }

        public void PlayMoveDirection(float direction)
        {
            PlayMoveDirection(direction, false);
        }

        public void PlayMoveDirection(float direction, bool useContinuousMoveAnimation)
        {
            if (Mathf.Approximately(direction, 0f))
            {
                return;
            }

            if (landingActive)
            {
                return;
            }

            string moveAnimation = GetMoveAnimation(direction, useContinuousMoveAnimation);
            PlayOneShotThenLoop(moveAnimation, GetCurrentLoopAnimation());
        }

        public void PlayIdle()
        {
            fireLoopActive = false;
            landingActive = false;
            PlayLoop(idleAnimation, true);
        }

        public void PlayLaunchFireLoop()
        {
            fireLoopActive = true;
            landingActive = false;
            PlayLoop(launchFireLoopAnimation, true);
        }

        public void PlayFireEndThenIdle()
        {
            fireLoopActive = false;
            landingActive = false;
            PlayOneShotThenLoop(fireEndAnimation, idleAnimation);
        }

        public void PlayRocketStartThenFireLoop()
        {
            fireLoopActive = true;
            landingActive = false;
            PlayOneShotThenLoop(rocketStartAnimation, launchFireLoopAnimation);
        }

        public void PlayHitThenIdle()
        {
            if (landingActive)
            {
                return;
            }

            fireLoopActive = false;
            PlayOneShotThenLoop(hitAnimation, idleAnimation);
        }

        public void PlayLanding()
        {
            fireLoopActive = false;
            landingActive = true;
            PlayOneShotThenLoop(landStartAnimation, landLoopAnimation);
        }

        public void Configure(RectTransform newMovementTarget, SkeletonGraphic newSkeletonGraphic, Image newFallbackImage)
        {
            movementTarget = newMovementTarget;
            skeletonGraphic = newSkeletonGraphic;
            fallbackImage = newFallbackImage;
            InitializeSpine();
            PlayIdle();
        }

        private void AutoBindMissingReferences()
        {
            if (movementTarget == null)
            {
                movementTarget = GetComponentInParent<RectTransform>();
            }

            if (skeletonGraphic == null)
            {
                skeletonGraphic = GetComponentInChildren<SkeletonGraphic>(true);
            }

            if (fallbackImage == null && movementTarget != null)
            {
                fallbackImage = movementTarget.GetComponent<Image>();
            }
        }

        private void InitializeSpine()
        {
            if (skeletonGraphic == null || skeletonGraphic.skeletonDataAsset == null)
            {
                SetFallbackVisible(true);
                return;
            }

            skeletonGraphic.Initialize(false);
            SetFallbackVisible(!hideFallbackImageWhenSpineReady || !skeletonGraphic.IsValid);
        }

        private string GetCurrentLoopAnimation()
        {
            if (landingActive)
            {
                return landLoopAnimation;
            }

            return fireLoopActive ? launchFireLoopAnimation : idleAnimation;
        }

        private string GetMoveAnimation(float direction, bool useContinuousMoveAnimation)
        {
            if (direction < 0f)
            {
                return useContinuousMoveAnimation ? leftAnimation : lightLeftAnimation;
            }

            return useContinuousMoveAnimation ? rightAnimation : lightRightAnimation;
        }

        private void PlayLoop(string animationName, bool forceRestart = false)
        {
            if (!TrySetAnimation(animationName, true, forceRestart))
            {
                return;
            }
        }

        private void PlayOneShotThenLoop(string oneShotAnimation, string loopAnimation)
        {
            string resolvedLoopAnimation = string.IsNullOrEmpty(loopAnimation) ? idleAnimation : loopAnimation;
            if (!TrySetAnimation(oneShotAnimation, false, true))
            {
                PlayLoop(resolvedLoopAnimation, true);
                return;
            }

            if (CanPlayAnimation(resolvedLoopAnimation))
            {
                skeletonGraphic.AnimationState.AddAnimation(0, resolvedLoopAnimation, true, 0f);
            }
        }

        private bool TrySetAnimation(string animationName, bool loop, bool forceRestart)
        {
            if (string.IsNullOrEmpty(animationName) || (!forceRestart && currentAnimation == animationName))
            {
                return false;
            }

            if (!CanPlayAnimation(animationName))
            {
                return false;
            }

            skeletonGraphic.AnimationState.SetAnimation(0, animationName, loop);
            currentAnimation = animationName;
            return true;
        }

        private bool CanPlayAnimation(string animationName)
        {
            if (string.IsNullOrEmpty(animationName) || skeletonGraphic == null || skeletonGraphic.AnimationState == null)
            {
                return false;
            }

            if (skeletonGraphic.Skeleton == null || skeletonGraphic.Skeleton.Data == null)
            {
                return false;
            }

            return skeletonGraphic.Skeleton.Data.FindAnimation(animationName) != null;
        }

        private void SetFallbackVisible(bool visible)
        {
            if (fallbackImage != null)
            {
                fallbackImage.enabled = visible;
            }
        }
    }
}

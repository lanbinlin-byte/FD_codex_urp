using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [DisallowMultipleComponent]
    public sealed class FlightIntroBackgroundController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Camera renderCamera;
        [SerializeField] private RawImage previewImage;

        [Header("Animator States")]
        [SerializeField] private string idleStateName = "background_0_idle";
        [SerializeField] private string fireStateName = "background_0_fire";
        [SerializeField] private string fireFallbackStateName = "background_0";
        [SerializeField] private string fireClipName = "background_0_fire";

        [Header("Screen Fit")]
        [SerializeField] private bool fitToCamera = true;
        [SerializeField] private float fitPadding = 1.02f;
        [SerializeField] private float scaleMultiplier = 1f;
        [SerializeField] private Vector2 cameraCenterOffset;

        [Header("UI Preview")]
        [SerializeField] private bool renderToUiPreview = true;
        [SerializeField] private Material premultipliedPreviewMaterial;
        [SerializeField] private int previewTextureWidth = 1302;
        [SerializeField] private int previewTextureHeight = 2821;

        [Header("Timing")]
        [SerializeField] private float fallbackFireSeconds = 1f;

        private float fireTimer;
        private float fireDuration;
        private float hideFadeTimer;
        private float hideFadeSeconds;
        private bool playingFire;
        private bool hiding;
        private Vector3 baseLocalScale = Vector3.one;
        private bool capturedBaseScale;
        private RenderTexture previewTexture;
        private Material runtimePreviewMaterial;

        public bool IsPlayingFire => playingFire;
        public float FireProgress
        {
            get
            {
                if (fireDuration <= 0f)
                {
                    return playingFire ? 0f : 1f;
                }

                return Mathf.Clamp01(fireTimer / fireDuration);
            }
        }

        private void Awake()
        {
            ResolveReferences();
            CaptureBaseScale();
            EnsurePreviewTexture();
        }

        private void OnEnable()
        {
            ResolveReferences();
            CaptureBaseScale();
            EnsurePreviewTexture();
        }

        private void OnDisable()
        {
            SetPreviewVisible(false);
        }

        private void Update()
        {
            UpdateHideFade();

            if (!playingFire)
            {
                return;
            }

            fireTimer += Time.deltaTime;
            if (fireTimer >= fireDuration)
            {
                FreezeFireLastFrame();
                playingFire = false;
            }
        }

        public void ShowIdle()
        {
            ResolveReferences();
            gameObject.SetActive(true);
            SetAnimatorEnabled(true);
            SetPreviewVisible(true);
            SetPreviewAlpha(1f);
            hiding = false;
            playingFire = false;
            PlayState(idleStateName);
            FitToCameraIfNeeded();
        }

        public void PlayFire()
        {
            ResolveReferences();
            gameObject.SetActive(true);
            SetAnimatorEnabled(true);
            SetPreviewVisible(true);
            SetPreviewAlpha(1f);
            hiding = false;
            fireTimer = 0f;
            fireDuration = GetClipLength(fireClipName, fallbackFireSeconds);
            playingFire = true;

            if (!PlayState(fireStateName))
            {
                PlayState(fireFallbackStateName);
            }

            FitToCameraIfNeeded();
        }

        public void Hide()
        {
            playingFire = false;
            hiding = false;
            SetPreviewVisible(false);
            SetPreviewAlpha(1f);
            gameObject.SetActive(false);
        }

        public void FadeOutAndHide(float seconds)
        {
            ResolveReferences();
            playingFire = false;
            FreezeFireLastFrame();
            if (seconds <= 0f)
            {
                Hide();
                return;
            }

            hideFadeSeconds = Mathf.Max(0.01f, seconds);
            hideFadeTimer = 0f;
            hiding = true;
            SetAnimatorEnabled(false);
            gameObject.SetActive(true);
            SetPreviewVisible(true);
        }

        private void FreezeFireLastFrame()
        {
            if (animator == null || string.IsNullOrEmpty(fireStateName) || !HasState(fireStateName))
            {
                return;
            }

            animator.Play(fireStateName, 0, 0.999f);
            animator.Update(0f);
        }

        private void ResolveReferences()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (renderCamera == null)
            {
                renderCamera = GetComponentInChildren<Camera>(true);
            }

            if (previewImage != null)
            {
                previewImage.raycastTarget = false;
            }
        }

        private void CaptureBaseScale()
        {
            if (capturedBaseScale)
            {
                return;
            }

            baseLocalScale = transform.localScale;
            capturedBaseScale = true;
        }

        private bool PlayState(string stateName)
        {
            if (animator == null || string.IsNullOrEmpty(stateName))
            {
                return false;
            }

            if (!HasState(stateName))
            {
                return false;
            }

            animator.Play(stateName, 0, 0f);
            animator.Update(0f);
            return true;
        }

        private bool HasState(string stateName)
        {
            return animator.HasState(0, Animator.StringToHash(stateName))
                || animator.HasState(0, Animator.StringToHash("Base Layer." + stateName));
        }

        private float GetClipLength(string clipName, float fallbackSeconds)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                return Mathf.Max(0.01f, fallbackSeconds);
            }

            AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
            for (int i = 0; i < clips.Length; i++)
            {
                AnimationClip clip = clips[i];
                if (clip != null && clip.name == clipName)
                {
                    return Mathf.Max(0.01f, clip.length);
                }
            }

            return Mathf.Max(0.01f, fallbackSeconds);
        }

        private void FitToCameraIfNeeded()
        {
            Camera cameraToFit = renderToUiPreview && renderCamera != null ? renderCamera : targetCamera;
            if (!fitToCamera || cameraToFit == null)
            {
                return;
            }

            transform.localScale = baseLocalScale;
            Bounds bounds = CalculateRendererBounds();
            if (bounds.size.x <= 0f || bounds.size.y <= 0f)
            {
                return;
            }

            float cameraHeight;
            float cameraWidth;
            if (cameraToFit.orthographic)
            {
                cameraHeight = cameraToFit.orthographicSize * 2f;
                cameraWidth = cameraHeight * cameraToFit.aspect;
            }
            else
            {
                float distance = Mathf.Abs(transform.position.z - cameraToFit.transform.position.z);
                cameraHeight = 2f * distance * Mathf.Tan(cameraToFit.fieldOfView * Mathf.Deg2Rad * 0.5f);
                cameraWidth = cameraHeight * cameraToFit.aspect;
            }

            float scaleX = cameraWidth / bounds.size.x;
            float scaleY = cameraHeight / bounds.size.y;
            float scale = Mathf.Max(scaleX, scaleY) * Mathf.Max(0.01f, fitPadding) * Mathf.Max(0.01f, scaleMultiplier);
            transform.localScale = new Vector3(baseLocalScale.x * scale, baseLocalScale.y * scale, baseLocalScale.z);

            Vector3 cameraPosition = cameraToFit.transform.position;
            transform.position = new Vector3(
                cameraPosition.x + cameraCenterOffset.x,
                cameraPosition.y + cameraCenterOffset.y,
                transform.position.z);
        }

        private void EnsurePreviewTexture()
        {
            if (!renderToUiPreview || renderCamera == null || previewImage == null)
            {
                return;
            }

            int width = Mathf.Max(16, previewTextureWidth);
            int height = Mathf.Max(16, previewTextureHeight);
            if (previewTexture == null || previewTexture.width != width || previewTexture.height != height)
            {
                if (previewTexture != null)
                {
                    previewTexture.Release();
                }

                previewTexture = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32);
                previewTexture.name = "FlightIntroBackgroundPreview";
                previewTexture.Create();
            }

            renderCamera.targetTexture = previewTexture;
            renderCamera.clearFlags = CameraClearFlags.SolidColor;
            Color clearColor = renderCamera.backgroundColor;
            clearColor.a = 0f;
            renderCamera.backgroundColor = clearColor;
            previewImage.texture = previewTexture;
            previewImage.raycastTarget = false;
            ApplyPreviewMaterial();
        }

        private void ApplyPreviewMaterial()
        {
            if (previewImage == null)
            {
                return;
            }

            Material material = premultipliedPreviewMaterial;
            if (material == null)
            {
                if (runtimePreviewMaterial == null)
                {
                    Shader shader = Shader.Find("FlightDreamer/UI/Premultiplied RenderTexture");
                    if (shader != null)
                    {
                        runtimePreviewMaterial = new Material(shader)
                        {
                            name = "RuntimeIntroPreviewPremultiplied"
                        };
                    }
                }

                material = runtimePreviewMaterial;
            }

            if (material != null)
            {
                previewImage.material = material;
            }
        }

        private void SetPreviewVisible(bool visible)
        {
            if (previewImage != null)
            {
                previewImage.enabled = visible;
            }
        }

        private void SetPreviewAlpha(float alpha)
        {
            if (previewImage == null)
            {
                return;
            }

            Color color = previewImage.color;
            color.a = Mathf.Clamp01(alpha);
            previewImage.color = color;
        }

        private void SetAnimatorEnabled(bool enabled)
        {
            if (animator != null)
            {
                animator.enabled = enabled;
            }
        }

        private void UpdateHideFade()
        {
            if (!hiding)
            {
                return;
            }

            hideFadeTimer += Time.deltaTime;
            float progress = Mathf.Clamp01(hideFadeTimer / hideFadeSeconds);
            SetPreviewAlpha(1f - progress);
            if (progress < 1f)
            {
                return;
            }

            hiding = false;
            Hide();
        }

        private Bounds CalculateRendererBounds()
        {
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            Bounds bounds = new Bounds(transform.position, Vector3.zero);
            bool hasBounds = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                    continue;
                }

                bounds.Encapsulate(renderer.bounds);
            }

            return bounds;
        }
    }
}

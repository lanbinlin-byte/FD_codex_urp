using Spine.Unity;
using UnityEngine;

namespace FlightDreamer.Flight
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SkeletonGraphic))]
    public sealed class FlightCharacterContactEffect : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SkeletonGraphic skeletonGraphic;
        [SerializeField] private Material contactEffectMaterial;

        [Header("Balloon Flash")]
        [SerializeField] private Color balloonGlowColor = new Color(1f, 0.12f, 1f, 1f);
        [SerializeField] private float balloonFlashSeconds = 2f;
        [SerializeField, Range(0f, 8f)] private float balloonOutlineWidth = 8f;

        [Header("Rocket Glow")]
        [SerializeField] private Color rocketGlowColor = new Color(1f, 1f, 1f, 0.95f);
        [SerializeField, Range(0f, 8f)] private float rocketOutlineWidth = 8f;

        [Header("Cloud Overlay")]
        [SerializeField] private Color cloudEdgeColor = new Color(0.16f, 0.04f, 0.24f, 0.72f);
        [SerializeField, Range(0f, 1f)] private float cloudColorStrength = 0.5f;
        [SerializeField] private float cloudFadeSpeed = 8f;
        [SerializeField] private float cloudDisturbSpeed = 7f;
        [SerializeField] private float cloudDisturbScale = 0.055f;

        private Material originalMaterial;
        private Material runtimeMaterial;
        private float balloonFlashTimer;
        private bool rocketGlowActive;
        private float cloudTarget;
        private float cloudAmount;

        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int OutlineOpaqueAlphaId = Shader.PropertyToID("_OutlineOpaqueAlpha");
        private static readonly int ThresholdEndId = Shader.PropertyToID("_ThresholdEnd");
        private static readonly int OutlineSmoothnessId = Shader.PropertyToID("_OutlineSmoothness");
        private static readonly int GlowIntensityId = Shader.PropertyToID("_GlowIntensity");
        private const float BalloonGlowAttackSeconds = 0.08f;

        private void Awake()
        {
            BindSkeletonGraphic();
            CreateRuntimeMaterial();
        }

        private void OnEnable()
        {
            BindSkeletonGraphic();
            CreateRuntimeMaterial();
            SubscribeVertexProcessing();
            ApplyMaterialState();
        }

        private void OnDisable()
        {
            UnsubscribeVertexProcessing();
        }

        private void OnDestroy()
        {
            UnsubscribeVertexProcessing();
            if (skeletonGraphic != null && originalMaterial != null)
            {
                skeletonGraphic.material = originalMaterial;
            }

            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
            }
        }

        private void Update()
        {
            if (balloonFlashTimer > 0f)
            {
                balloonFlashTimer = Mathf.Max(0f, balloonFlashTimer - Time.unscaledDeltaTime);
            }

            cloudAmount = Mathf.MoveTowards(
                cloudAmount,
                cloudTarget,
                Mathf.Max(0.01f, cloudFadeSpeed) * Time.unscaledDeltaTime);
            ApplyMaterialState();
        }

        public void FlashBalloonGlow()
        {
            balloonFlashTimer = Mathf.Max(0.01f, balloonFlashSeconds);
            ApplyMaterialState();
        }

        public void CancelBalloonGlow()
        {
            if (balloonFlashTimer <= 0f)
            {
                return;
            }

            balloonFlashTimer = 0f;
            ApplyMaterialState();
        }

        public void SetRocketGlow(bool active)
        {
            if (rocketGlowActive == active)
            {
                return;
            }

            rocketGlowActive = active;
            if (active)
            {
                balloonFlashTimer = 0f;
            }
            ApplyMaterialState();
        }

        public void SetCloudOverlay(bool active)
        {
            cloudTarget = active ? 1f : 0f;
            if (active)
            {
                balloonFlashTimer = 0f;
            }
        }

        public void ResetEffect()
        {
            balloonFlashTimer = 0f;
            rocketGlowActive = false;
            cloudTarget = 0f;
            cloudAmount = 0f;
            ApplyMaterialState();
        }

        private void BindSkeletonGraphic()
        {
            if (skeletonGraphic == null)
            {
                skeletonGraphic = GetComponent<SkeletonGraphic>();
            }
        }

        private void CreateRuntimeMaterial()
        {
            if (skeletonGraphic == null || runtimeMaterial != null)
            {
                return;
            }

            originalMaterial = skeletonGraphic.material;
            Material source = contactEffectMaterial;
            if (source == null)
            {
                Shader outlineShader = Shader.Find("Spine/Outline/SkeletonGraphic");
                if (outlineShader != null)
                {
                    source = new Material(outlineShader);
                }
            }

            if (source == null)
            {
                return;
            }

            runtimeMaterial = Instantiate(source);
            runtimeMaterial.name = source.name + " (Flight Runtime)";
            runtimeMaterial.EnableKeyword("_STRAIGHT_ALPHA_INPUT");
        }

        private void SubscribeVertexProcessing()
        {
            if (skeletonGraphic == null)
            {
                return;
            }

            skeletonGraphic.OnPostProcessVertices -= ProcessVertices;
            skeletonGraphic.OnPostProcessVertices += ProcessVertices;
        }

        private void UnsubscribeVertexProcessing()
        {
            if (skeletonGraphic != null)
            {
                skeletonGraphic.OnPostProcessVertices -= ProcessVertices;
            }
        }

        private void ApplyMaterialState()
        {
            CreateRuntimeMaterial();
            if (runtimeMaterial == null)
            {
                return;
            }

            float balloonDuration = Mathf.Max(0.01f, balloonFlashSeconds);
            float balloonElapsed = balloonDuration - balloonFlashTimer;
            float balloonAttack = Mathf.Clamp01(
                balloonElapsed / Mathf.Min(BalloonGlowAttackSeconds, balloonDuration));
            float balloonFade = Mathf.Clamp01(
                balloonFlashTimer / Mathf.Max(0.01f, balloonDuration - BalloonGlowAttackSeconds));
            float balloonAmount = balloonFlashTimer > 0f
                ? balloonAttack * Mathf.Pow(balloonFade, 0.55f)
                : 0f;

            Color outlineColor = Color.clear;
            float outlineAmount = 0f;
            float currentOutlineWidth = 0f;
            float glowIntensity = 1f;
            if (cloudAmount > 0.001f)
            {
                outlineColor = cloudEdgeColor;
                outlineAmount = cloudAmount;
                currentOutlineWidth = balloonOutlineWidth * 0.6f;
            }
            else if (rocketGlowActive)
            {
                outlineColor = rocketGlowColor;
                outlineAmount = 1f;
                currentOutlineWidth = rocketOutlineWidth;
            }
            else if (balloonAmount > 0.001f)
            {
                outlineColor = balloonGlowColor;
                outlineAmount = balloonAmount;
                currentOutlineWidth = balloonOutlineWidth;
                glowIntensity = 1.7f;
            }

            outlineColor.a *= outlineAmount;
            SetEffectMaterialActive(outlineAmount > 0.001f);
            runtimeMaterial.SetFloat(OutlineWidthId, outlineAmount > 0.001f ? currentOutlineWidth : 0f);
            runtimeMaterial.SetColor(OutlineColorId, outlineColor);
            runtimeMaterial.SetFloat(OutlineOpaqueAlphaId, 1f);
            runtimeMaterial.SetFloat(ThresholdEndId, 0.2f);
            runtimeMaterial.SetFloat(OutlineSmoothnessId, 1f);
            runtimeMaterial.SetFloat(GlowIntensityId, glowIntensity);
        }

        private void SetEffectMaterialActive(bool active)
        {
            Material targetMaterial = active ? runtimeMaterial : originalMaterial;
            if (skeletonGraphic == null || targetMaterial == null || skeletonGraphic.material == targetMaterial)
            {
                return;
            }

            skeletonGraphic.material = targetMaterial;
            skeletonGraphic.SetMaterialDirty();
        }

        private void ProcessVertices(MeshGeneratorBuffers buffers)
        {
            if (!enabled || cloudAmount <= 0.001f)
            {
                return;
            }

            int vertexCount = buffers.vertexCount;
            Vector3[] vertices = buffers.vertexBuffer;
            Color32[] colors = buffers.colorBuffer;
            float time = Time.unscaledTime * cloudDisturbSpeed;
            for (int i = 0; i < vertexCount; i++)
            {
                Color32 source = colors[i];
                Vector3 position = vertices[i];
                float noise = Mathf.Sin(
                    position.x * cloudDisturbScale
                    + position.y * cloudDisturbScale * 0.83f
                    + time
                    + i * 0.11f) * 0.5f + 0.5f;

                float strength = cloudAmount * Mathf.Clamp01(cloudColorStrength);
                float redMultiplier = Mathf.Lerp(1f, Mathf.Lerp(0.12f, 0.3f, noise), strength);
                float greenMultiplier = Mathf.Lerp(1f, Mathf.Lerp(0.035f, 0.1f, noise), strength);
                float blueMultiplier = Mathf.Lerp(1f, Mathf.Lerp(0.22f, 0.48f, noise), strength);
                colors[i] = new Color32(
                    (byte)Mathf.Clamp(source.r * redMultiplier, 0f, 255f),
                    (byte)Mathf.Clamp(source.g * greenMultiplier, 0f, 255f),
                    (byte)Mathf.Clamp(source.b * blueMultiplier, 0f, 255f),
                    source.a);
            }
        }
    }
}

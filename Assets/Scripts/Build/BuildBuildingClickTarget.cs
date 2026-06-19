using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlightDreamer.Build
{
    public class BuildBuildingClickTarget : MonoBehaviour, ICanvasRaycastFilter, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private BuildPrototypeController controller;
        [SerializeField] private int tileIndex = -1;
        [SerializeField] private Image targetImage;
        [SerializeField, Range(0f, 1f)] private float alphaRaycastThreshold = 0.1f;
        [SerializeField] private bool ignoreTransparentPixels = true;
        [Header("Glow Outline")]
        [SerializeField] private Material glowOutlineMaterial;
        [SerializeField] private bool glowOutlineEnabled = true;
        [SerializeField] private Color glowOutlineColor = new Color(0.2f, 0.95f, 1f, 0.95f);
        [SerializeField] private Vector2 glowOutlineDistance = new Vector2(8f, 8f);
        [SerializeField, Range(0f, 4f)] private float glowOutlineStrength = 1.8f;

        private bool warnedUnreadableTexture;
        private bool warnedAlphaHitTestDisabled;
        private Material originalMaterial;
        private Material runtimeGlowMaterial;
        private Material sourceGlowMaterial;
        private bool pointerInside;
        private bool pointerPressed;
        private bool originalMaterialCaptured;

        private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");
        private static readonly int GlowSizeId = Shader.PropertyToID("_GlowSize");
        private static readonly int GlowStrengthId = Shader.PropertyToID("_GlowStrength");
        private static readonly int AlphaThresholdId = Shader.PropertyToID("_AlphaThreshold");

        public void Configure(
            BuildPrototypeController newController,
            int newTileIndex,
            Image newTargetImage,
            float newAlphaRaycastThreshold,
            Material newGlowOutlineMaterial,
            bool newGlowOutlineEnabled,
            Color newGlowOutlineColor,
            Vector2 newGlowOutlineDistance,
            float newGlowOutlineStrength)
        {
            controller = newController;
            tileIndex = newTileIndex;
            targetImage = newTargetImage;
            alphaRaycastThreshold = Mathf.Clamp01(newAlphaRaycastThreshold);
            glowOutlineMaterial = newGlowOutlineMaterial;
            glowOutlineEnabled = newGlowOutlineEnabled;
            glowOutlineColor = newGlowOutlineColor;
            glowOutlineDistance = newGlowOutlineDistance;
            glowOutlineStrength = Mathf.Max(0f, newGlowOutlineStrength);
            ApplyAlphaHitTest();
            ApplyGlowSettings();
            UpdateGlowVisibility();
        }

        private void Awake()
        {
            ApplyAlphaHitTest();
            ApplyGlowSettings();
            UpdateGlowVisibility();
        }

        private void OnDisable()
        {
            pointerInside = false;
            pointerPressed = false;
            SetGlowVisible(false);
        }

        private void OnDestroy()
        {
            if (runtimeGlowMaterial != null)
            {
                Destroy(runtimeGlowMaterial);
                runtimeGlowMaterial = null;
            }
        }

        public void HandleClick()
        {
            if (controller != null && tileIndex >= 0)
            {
                controller.HandleBuildingClicked(tileIndex);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            pointerInside = true;
            UpdateGlowVisibility();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            pointerInside = false;
            pointerPressed = false;
            UpdateGlowVisibility();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            pointerPressed = true;
            UpdateGlowVisibility();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pointerPressed = false;
            UpdateGlowVisibility();
        }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!ignoreTransparentPixels || alphaRaycastThreshold <= 0f)
            {
                return true;
            }

            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }

            if (targetImage == null || targetImage.sprite == null || targetImage.sprite.texture == null)
            {
                return false;
            }

            RectTransform rectTransform = targetImage.rectTransform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out Vector2 localPoint))
            {
                return false;
            }

            Rect rect = rectTransform.rect;
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return false;
            }

            Vector2 normalizedPoint = GetSpriteNormalizedPoint(rect, localPoint);
            if (normalizedPoint.x < 0f || normalizedPoint.x > 1f || normalizedPoint.y < 0f || normalizedPoint.y > 1f)
            {
                return false;
            }

            Sprite sprite = targetImage.sprite;
            Rect textureRect = sprite.textureRect;
            Texture2D texture = sprite.texture;
            if (!texture.isReadable)
            {
                WarnUnreadableTextureOnce(texture);
                return true;
            }

            float textureU = (textureRect.x + textureRect.width * normalizedPoint.x) / texture.width;
            float textureV = (textureRect.y + textureRect.height * normalizedPoint.y) / texture.height;

            try
            {
                return texture.GetPixelBilinear(textureU, textureV).a >= alphaRaycastThreshold;
            }
            catch (UnityException)
            {
                WarnUnreadableTextureOnce(texture);
                return true;
            }
        }

        private Vector2 GetSpriteNormalizedPoint(Rect rect, Vector2 localPoint)
        {
            float x = localPoint.x - rect.xMin;
            float y = localPoint.y - rect.yMin;

            if (targetImage == null || targetImage.sprite == null || !targetImage.preserveAspect)
            {
                return new Vector2(x / rect.width, y / rect.height);
            }

            Rect spriteRect = targetImage.sprite.rect;
            float spriteAspect = spriteRect.width / spriteRect.height;
            float rectAspect = rect.width / rect.height;

            if (rectAspect > spriteAspect)
            {
                float displayedWidth = rect.height * spriteAspect;
                float xOffset = (rect.width - displayedWidth) * 0.5f;
                return new Vector2((x - xOffset) / displayedWidth, y / rect.height);
            }

            float displayedHeight = rect.width / spriteAspect;
            float yOffset = (rect.height - displayedHeight) * 0.5f;
            return new Vector2(x / rect.width, (y - yOffset) / displayedHeight);
        }

        private void ApplyGlowSettings()
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }

            if (targetImage == null)
            {
                return;
            }

            Outline oldOutline = targetImage.GetComponent<Outline>();
            if (oldOutline != null)
            {
                oldOutline.enabled = false;
            }

            CaptureOriginalMaterial();
            EnsureRuntimeGlowMaterial();
            ApplyMaterialProperties();
        }

        private void UpdateGlowVisibility()
        {
            SetGlowVisible(glowOutlineEnabled && (pointerInside || pointerPressed));
        }

        private void SetGlowVisible(bool visible)
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }

            if (targetImage == null)
            {
                return;
            }

            ApplyAlphaHitTest();
            targetImage.material = visible && runtimeGlowMaterial != null ? runtimeGlowMaterial : originalMaterial;
            targetImage.SetMaterialDirty();
        }

        private void ApplyAlphaHitTest()
        {
            if (targetImage == null)
            {
                targetImage = GetComponent<Image>();
            }

            if (targetImage == null)
            {
                return;
            }

            float threshold = 0f;
            Texture2D texture = targetImage.sprite != null ? targetImage.sprite.texture : null;
            if (ignoreTransparentPixels && alphaRaycastThreshold > 0f && texture != null && texture.isReadable)
            {
                threshold = alphaRaycastThreshold;
            }
            else if (ignoreTransparentPixels && alphaRaycastThreshold > 0f && texture != null)
            {
                WarnAlphaHitTestDisabledOnce(texture);
            }

            try
            {
                targetImage.alphaHitTestMinimumThreshold = threshold;
            }
            catch (UnityException)
            {
                targetImage.alphaHitTestMinimumThreshold = 0f;
                if (texture != null)
                {
                    WarnAlphaHitTestDisabledOnce(texture);
                }
            }
        }

        private void CaptureOriginalMaterial()
        {
            if (originalMaterialCaptured || targetImage == null)
            {
                return;
            }

            originalMaterial = targetImage.material;
            originalMaterialCaptured = true;
        }

        private void EnsureRuntimeGlowMaterial()
        {
            if (glowOutlineMaterial == null)
            {
                Shader shader = Shader.Find("FlightDreamer/UI/Building Glow Outline");
                if (shader != null)
                {
                    glowOutlineMaterial = new Material(shader);
                }
            }

            if (glowOutlineMaterial == null)
            {
                return;
            }

            if (runtimeGlowMaterial != null && sourceGlowMaterial == glowOutlineMaterial)
            {
                return;
            }

            if (runtimeGlowMaterial != null)
            {
                Destroy(runtimeGlowMaterial);
            }

            sourceGlowMaterial = glowOutlineMaterial;
            runtimeGlowMaterial = new Material(glowOutlineMaterial)
            {
                name = glowOutlineMaterial.name + "_Runtime"
            };
        }

        private void ApplyMaterialProperties()
        {
            if (runtimeGlowMaterial == null)
            {
                return;
            }

            runtimeGlowMaterial.SetColor(GlowColorId, glowOutlineColor);
            runtimeGlowMaterial.SetFloat(GlowSizeId, Mathf.Max(Mathf.Max(glowOutlineDistance.x, glowOutlineDistance.y), 0f));
            runtimeGlowMaterial.SetFloat(GlowStrengthId, glowOutlineStrength);
            runtimeGlowMaterial.SetFloat(AlphaThresholdId, alphaRaycastThreshold);
        }

        private void WarnUnreadableTextureOnce(Texture2D texture)
        {
            if (warnedUnreadableTexture)
            {
                return;
            }

            warnedUnreadableTexture = true;
            Debug.LogWarning("[Flight Dreamer] Building texture is not readable for transparent click filtering: " + texture.name + ". Enable Read/Write on the building sprite import settings.");
        }

        private void WarnAlphaHitTestDisabledOnce(Texture2D texture)
        {
            if (warnedAlphaHitTestDisabled)
            {
                return;
            }

            warnedAlphaHitTestDisabled = true;
            Debug.LogWarning("[Flight Dreamer] Building alpha hit test is disabled because the texture is not readable: " + texture.name + ".");
        }
    }
}

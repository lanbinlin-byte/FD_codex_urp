using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    public class FlightBackgroundLayer : MonoBehaviour
    {
        [Header("Layer References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Image segmentA;
        [SerializeField] private Image segmentB;

        [Header("Loop Settings")]
        [SerializeField] private RectTransform viewport;
        [SerializeField] private float manualLoopHeight;
        [SerializeField, Min(0f)] private float segmentOverlapPixels = 2f;
        [SerializeField, Min(0f)] private float minimumDeviceOverlapPixels = 10f;
        [SerializeField] private bool snapToWholePixels = true;

        private RectTransform segmentRectA;
        private RectTransform segmentRectB;
        private Canvas rootCanvas;
        private float offsetY;

        public Sprite CurrentSprite => segmentA != null ? segmentA.sprite : null;
        public float CurrentAlpha => canvasGroup != null ? canvasGroup.alpha : 0f;

        private void Awake()
        {
            CacheReferences();
            SetRaycastTarget(false);
        }

        private void OnValidate()
        {
            CacheReferences();
            SetRaycastTarget(false);
        }

        public void SetSprite(Sprite sprite)
        {
            CacheReferences();

            if (segmentA != null)
            {
                segmentA.sprite = sprite;
                segmentA.enabled = sprite != null;
            }

            if (segmentB != null)
            {
                segmentB.sprite = sprite;
                segmentB.enabled = sprite != null;
            }
        }

        public void SetAlpha(float alpha)
        {
            CacheReferences();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Clamp01(alpha);
            }
        }

        public void ResetLoop()
        {
            offsetY = 0f;
            ApplyOffset();
        }

        public void CopyLoopOffsetFrom(FlightBackgroundLayer source)
        {
            if (source == null)
            {
                return;
            }

            offsetY = source.offsetY;
            ApplyOffset();
        }

        public void Scroll(float distance)
        {
            float loopDistance = GetLoopDistance();
            if (loopDistance <= 0f)
            {
                return;
            }

            offsetY -= distance;
            while (offsetY <= -loopDistance)
            {
                offsetY += loopDistance;
            }

            while (offsetY > 0f)
            {
                offsetY -= loopDistance;
            }

            ApplyOffset();
        }

        private void CacheReferences()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            if (rootCanvas == null)
            {
                rootCanvas = GetComponentInParent<Canvas>();
            }

            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            if (segmentA == null)
            {
                segmentA = GetComponent<Image>();
            }

            if (segmentA != null)
            {
                segmentRectA = segmentA.rectTransform;
                ConfigureLoopImage(segmentA);
            }

            if (segmentB != null)
            {
                segmentRectB = segmentB.rectTransform;
                ConfigureLoopImage(segmentB);
            }
        }

        private static void ConfigureLoopImage(Image image)
        {
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.useSpriteMesh = false;
        }

        private void SetRaycastTarget(bool raycastTarget)
        {
            if (segmentA != null)
            {
                segmentA.raycastTarget = raycastTarget;
            }

            if (segmentB != null)
            {
                segmentB.raycastTarget = raycastTarget;
            }
        }

        private void ApplyOffset()
        {
            CacheReferences();

            float loopDistance = GetLoopDistance();
            float appliedOffsetY = snapToWholePixels ? SnapToDevicePixel(offsetY, false) : offsetY;
            if (segmentRectA != null)
            {
                Vector2 position = segmentRectA.anchoredPosition;
                position.y = appliedOffsetY;
                segmentRectA.anchoredPosition = position;
            }

            if (segmentRectB != null)
            {
                Vector2 position = segmentRectB.anchoredPosition;
                position.y = appliedOffsetY + loopDistance;
                segmentRectB.anchoredPosition = position;
            }
        }

        private float GetLoopDistance()
        {
            float loopHeight = GetLoopHeight();
            if (loopHeight <= 0f)
            {
                return 0f;
            }

            float scaleFactor = GetCanvasScaleFactor();
            float requestedDeviceOverlap = Mathf.Max(
                minimumDeviceOverlapPixels,
                segmentOverlapPixels * scaleFactor);
            float deviceOverlap = Mathf.Ceil(requestedDeviceOverlap) / scaleFactor;
            float loopDistance = Mathf.Max(1f, loopHeight - deviceOverlap);
            return snapToWholePixels ? SnapToDevicePixel(loopDistance, true) : loopDistance;
        }

        private float SnapToDevicePixel(float value, bool floor)
        {
            float scaleFactor = GetCanvasScaleFactor();
            float scaledValue = value * scaleFactor;
            return (floor ? Mathf.Floor(scaledValue) : Mathf.Round(scaledValue)) / scaleFactor;
        }

        private float GetCanvasScaleFactor()
        {
            return rootCanvas != null ? Mathf.Max(0.01f, rootCanvas.scaleFactor) : 1f;
        }

        private float GetLoopHeight()
        {
            if (manualLoopHeight > 0f)
            {
                return manualLoopHeight;
            }

            if (viewport != null)
            {
                return viewport.rect.height;
            }

            if (segmentRectA != null)
            {
                return segmentRectA.rect.height;
            }

            return 0f;
        }
    }
}

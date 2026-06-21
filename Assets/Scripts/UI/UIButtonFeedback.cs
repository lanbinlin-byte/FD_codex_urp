using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FlightDreamer.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Transform targetTransform;
        [SerializeField] private float hoverScale = 1.04f;
        [SerializeField] private float pressScale = 0.94f;
        [SerializeField] private float disabledScale = 1f;
        [SerializeField] private float returnSpeed = 18f;
        [SerializeField] private bool useUnscaledTime = true;
        [SerializeField] private bool resetScaleOnDisable = false;

        private Button button;
        private Vector3 normalScale = Vector3.one;
        private Transform normalScaleTarget;
        private bool pointerInside;
        private bool pointerDown;

        private void Awake()
        {
            CacheReferences();
            CacheNormalScale();
        }

        private void OnEnable()
        {
            CacheReferences();
            CacheNormalScale();
            targetTransform.localScale = normalScale;
            pointerInside = false;
            pointerDown = false;
        }

        private void OnDisable()
        {
            if (resetScaleOnDisable && targetTransform != null)
            {
                targetTransform.localScale = normalScale;
            }
        }

        private void Update()
        {
            if (targetTransform == null)
            {
                return;
            }

            Vector3 targetScale = GetTargetScale();
            float deltaTime = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float lerpAmount = 1f - Mathf.Exp(-returnSpeed * deltaTime);
            targetTransform.localScale = Vector3.Lerp(targetTransform.localScale, targetScale, lerpAmount);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            pointerInside = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            pointerInside = false;
            pointerDown = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsInteractable())
            {
                pointerDown = true;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pointerDown = false;
        }

        private void CacheReferences()
        {
            if (targetTransform == null)
            {
                targetTransform = transform;
            }

            if (button == null)
            {
                button = GetComponent<Button>();
            }
        }

        private void CacheNormalScale()
        {
            if (targetTransform == null || normalScaleTarget == targetTransform)
            {
                return;
            }

            normalScale = targetTransform.localScale;
            normalScaleTarget = targetTransform;
        }

        private Vector3 GetTargetScale()
        {
            if (!IsInteractable())
            {
                return normalScale * disabledScale;
            }

            if (pointerDown)
            {
                return normalScale * pressScale;
            }

            return pointerInside ? normalScale * hoverScale : normalScale;
        }

        private bool IsInteractable()
        {
            return button == null || button.IsInteractable();
        }
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

namespace FlightDreamer.Build
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class DraggableBuildMap : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Movement Limits")]
        [SerializeField] private float minX = -260f;
        [SerializeField] private float maxX = 260f;
        [SerializeField] private float minY = -360f;
        [SerializeField] private float maxY = 360f;

        [Header("Drag")]
        [SerializeField] private float dragSpeed = 1f;
        [SerializeField] private bool useInertia = true;
        [SerializeField] private float inertiaDamping = 8f;
        [SerializeField] private bool clampOnEnable = false;

        private RectTransform rectTransform;
        private Vector2 lastDragPosition;
        private Vector2 velocity;
        private bool dragging;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            if (rectTransform == null)
            {
                rectTransform = GetComponent<RectTransform>();
            }

            if (clampOnEnable)
            {
                ClampToLimits();
            }
        }

        private void Update()
        {
            if (dragging || !useInertia || velocity.sqrMagnitude <= 0.01f)
            {
                return;
            }

            MoveBy(velocity * Time.unscaledDeltaTime);
            velocity = Vector2.Lerp(velocity, Vector2.zero, 1f - Mathf.Exp(-inertiaDamping * Time.unscaledDeltaTime));
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragging = true;
            velocity = Vector2.zero;
            lastDragPosition = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 delta = (eventData.position - lastDragPosition) * dragSpeed;
            lastDragPosition = eventData.position;
            MoveBy(delta);
            velocity = delta / Mathf.Max(Time.unscaledDeltaTime, 0.001f);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            dragging = false;
            if (!useInertia)
            {
                velocity = Vector2.zero;
            }
        }

        private void MoveBy(Vector2 delta)
        {
            rectTransform.anchoredPosition += delta;
            ClampToLimits();
        }

        private void ClampToLimits()
        {
            if (rectTransform == null)
            {
                return;
            }

            Vector2 position = rectTransform.anchoredPosition;
            position.x = Mathf.Clamp(position.x, minX, maxX);
            position.y = Mathf.Clamp(position.y, minY, maxY);
            rectTransform.anchoredPosition = position;

            if (position.x <= minX || position.x >= maxX)
            {
                velocity.x = 0f;
            }

            if (position.y <= minY || position.y >= maxY)
            {
                velocity.y = 0f;
            }
        }
    }
}

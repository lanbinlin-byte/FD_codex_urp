using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    [DisallowMultipleComponent]
    public sealed class FlightTapFeedbackButtons : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;

        [Header("Feedback")]
        [SerializeField] private float pressScale = 0.9f;
        [SerializeField] private float feedbackSeconds = 0.12f;
        [SerializeField] private float returnSpeed = 18f;

        private Vector3 leftNormalScale = Vector3.one;
        private Vector3 rightNormalScale = Vector3.one;
        private float leftTimer;
        private float rightTimer;
        private bool visible = true;

        private void Awake()
        {
            CacheScales();
            MakeVisualOnly(leftButton);
            MakeVisualOnly(rightButton);
        }

        private void OnEnable()
        {
            CacheScales();
            leftTimer = 0f;
            rightTimer = 0f;
        }

        private void Update()
        {
            UpdateButtonScale(leftButton, leftNormalScale, ref leftTimer);
            UpdateButtonScale(rightButton, rightNormalScale, ref rightTimer);
        }

        public void PlayDirection(float direction)
        {
            if (!visible)
            {
                return;
            }

            if (direction < 0f)
            {
                leftTimer = Mathf.Max(0.01f, feedbackSeconds);
                return;
            }

            if (direction > 0f)
            {
                rightTimer = Mathf.Max(0.01f, feedbackSeconds);
            }
        }

        public void SetVisible(bool isVisible)
        {
            visible = isVisible;
            SetButtonVisible(leftButton, visible);
            SetButtonVisible(rightButton, visible);
        }

        private void CacheScales()
        {
            if (leftButton != null)
            {
                leftNormalScale = leftButton.transform.localScale;
            }

            if (rightButton != null)
            {
                rightNormalScale = rightButton.transform.localScale;
            }
        }

        private void UpdateButtonScale(Button button, Vector3 normalScale, ref float timer)
        {
            if (button == null)
            {
                return;
            }

            if (timer > 0f)
            {
                timer = Mathf.Max(0f, timer - Time.unscaledDeltaTime);
            }

            Vector3 targetScale = timer > 0f ? normalScale * pressScale : normalScale;
            float lerpAmount = 1f - Mathf.Exp(-returnSpeed * Time.unscaledDeltaTime);
            button.transform.localScale = Vector3.Lerp(button.transform.localScale, targetScale, lerpAmount);
        }

        private static void MakeVisualOnly(Button button)
        {
            if (button == null)
            {
                return;
            }

            button.interactable = false;

            Graphic graphic = button.targetGraphic;
            if (graphic == null)
            {
                graphic = button.GetComponent<Graphic>();
            }

            if (graphic != null)
            {
                graphic.raycastTarget = false;
            }
        }

        private static void SetButtonVisible(Button button, bool isVisible)
        {
            if (button != null)
            {
                button.gameObject.SetActive(isVisible);
            }
        }
    }
}

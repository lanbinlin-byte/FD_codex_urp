using UnityEngine;
using UnityEngine.UI;

namespace FlightDreamer.Flight
{
    public class FlightAirflowEffect : MonoBehaviour
    {
        [SerializeField] private Image effectImage;
        [SerializeField, Range(0f, 1f)] private float normalIntensity = 0.38f;
        [SerializeField, Range(0f, 1f)] private float boostIntensity = 0.9f;
        [SerializeField] private float fadeSpeed = 3.5f;

        private Material runtimeMaterial;
        private float targetIntensity;
        private float currentIntensity;

        private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

        private void Awake()
        {
            if (effectImage == null)
            {
                effectImage = GetComponent<Image>();
            }

            if (effectImage != null)
            {
                effectImage.raycastTarget = false;
                if (effectImage.material != null)
                {
                    runtimeMaterial = Instantiate(effectImage.material);
                    effectImage.material = runtimeMaterial;
                    runtimeMaterial.SetFloat(IntensityId, 0f);
                }
            }
        }

        private void Update()
        {
            currentIntensity = Mathf.MoveTowards(
                currentIntensity,
                targetIntensity,
                Mathf.Max(0.01f, fadeSpeed) * Time.unscaledDeltaTime);

            if (runtimeMaterial != null)
            {
                runtimeMaterial.SetFloat(IntensityId, currentIntensity);
            }
        }

        public void SetFlightState(bool visible, float boostAmount)
        {
            targetIntensity = visible
                ? Mathf.Lerp(normalIntensity, boostIntensity, Mathf.Clamp01(boostAmount))
                : 0f;
        }

        private void OnDestroy()
        {
            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
            }
        }
    }
}

using System;
using UnityEngine;

namespace FlightDreamer.Flight
{
    [Serializable]
    public class FlightStageData
    {
        [SerializeField] private string stageName;
        [SerializeField] private float startAltitudeKm;
        [SerializeField] private float endAltitudeKm;
        [SerializeField] private bool endless;
        [TextArea(2, 4)]
        [SerializeField] private string description;
        [SerializeField] private int buildingLevelLimit = 1;
        [SerializeField] private float difficultyMultiplier = 1f;
        [SerializeField] private float starRewardMultiplier = 1f;
        [SerializeField] private float baseStaminaDrainPerSecond = 1f;
        [Range(0f, 100f)]
        [SerializeField] private float eagleCurrentStaminaDamagePercent = 15f;
        [Range(0f, 300f)]
        [SerializeField] private float cloudDrainIncreasePercent = 20f;
        [SerializeField] private float cloudEffectSeconds = 5f;
        [SerializeField] private float starSpawnWeight = 70f;
        [SerializeField] private float rocketSpawnWeight = 8f;
        [SerializeField] private float balloonSpawnWeight = 12f;
        [SerializeField] private float eagleSpawnWeight = 5f;
        [SerializeField] private float cloudSpawnWeight = 5f;
        [SerializeField] private Sprite backgroundSprite;
        [Tooltip("0 means this stage uses the controller's normal altitude speed. Greater than 0 makes the stage last this many seconds before reaching the next altitude range.")]
        [SerializeField] private float targetFlightSeconds;

        public string StageName => stageName;
        public float StartAltitudeKm => startAltitudeKm;
        public float EndAltitudeKm => endAltitudeKm;
        public bool Endless => endless;
        public string Description => description;
        public int BuildingLevelLimit => buildingLevelLimit;
        public float DifficultyMultiplier => Mathf.Max(0f, difficultyMultiplier);
        public float StarRewardMultiplier => Mathf.Max(0f, starRewardMultiplier);
        public float BaseStaminaDrainPerSecond => Mathf.Max(0f, baseStaminaDrainPerSecond);
        public float EagleCurrentStaminaDamagePercent => Mathf.Max(0f, eagleCurrentStaminaDamagePercent);
        public float CloudDrainIncreasePercent => Mathf.Max(0f, cloudDrainIncreasePercent);
        public float CloudEffectSeconds => Mathf.Max(0f, cloudEffectSeconds);
        public float StarSpawnWeight => Mathf.Max(0f, starSpawnWeight);
        public float RocketSpawnWeight => Mathf.Max(0f, rocketSpawnWeight);
        public float BalloonSpawnWeight => Mathf.Max(0f, balloonSpawnWeight);
        public float EagleSpawnWeight => Mathf.Max(0f, eagleSpawnWeight);
        public float CloudSpawnWeight => Mathf.Max(0f, cloudSpawnWeight);
        public Sprite BackgroundSprite => backgroundSprite;
        public float TargetFlightSeconds => Mathf.Max(0f, targetFlightSeconds);

        public FlightStageData()
        {
        }

        public FlightStageData(
            string stageName,
            float startAltitudeKm,
            float endAltitudeKm,
            bool endless,
            string description,
            int buildingLevelLimit,
            float difficultyMultiplier,
            float starRewardMultiplier,
            float baseStaminaDrainPerSecond,
            float eagleCurrentStaminaDamagePercent,
            float cloudDrainIncreasePercent,
            float cloudEffectSeconds,
            float starSpawnWeight,
            float rocketSpawnWeight,
            float balloonSpawnWeight,
            float eagleSpawnWeight,
            float cloudSpawnWeight,
            float targetFlightSeconds = 0f,
            Sprite backgroundSprite = null)
        {
            this.stageName = stageName;
            this.startAltitudeKm = startAltitudeKm;
            this.endAltitudeKm = endAltitudeKm;
            this.endless = endless;
            this.description = description;
            this.buildingLevelLimit = buildingLevelLimit;
            this.difficultyMultiplier = difficultyMultiplier;
            this.starRewardMultiplier = starRewardMultiplier;
            this.baseStaminaDrainPerSecond = baseStaminaDrainPerSecond;
            this.eagleCurrentStaminaDamagePercent = eagleCurrentStaminaDamagePercent;
            this.cloudDrainIncreasePercent = cloudDrainIncreasePercent;
            this.cloudEffectSeconds = cloudEffectSeconds;
            this.starSpawnWeight = starSpawnWeight;
            this.rocketSpawnWeight = rocketSpawnWeight;
            this.balloonSpawnWeight = balloonSpawnWeight;
            this.eagleSpawnWeight = eagleSpawnWeight;
            this.cloudSpawnWeight = cloudSpawnWeight;
            this.targetFlightSeconds = targetFlightSeconds;
            this.backgroundSprite = backgroundSprite;
        }

        public bool ContainsAltitude(float altitudeKm)
        {
            return altitudeKm >= startAltitudeKm && (endless || altitudeKm < endAltitudeKm);
        }
    }
}

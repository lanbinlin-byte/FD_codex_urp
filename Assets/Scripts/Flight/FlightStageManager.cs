using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace FlightDreamer.Flight
{
    [Serializable]
    public class FlightStageChangedUnityEvent : UnityEvent<FlightStageData>
    {
    }

    [Serializable]
    public class FlightBuildLevelLimitChangedUnityEvent : UnityEvent<int>
    {
    }

    public class FlightStageManager : MonoBehaviour
    {
        [Header("Stage Source")]
        [SerializeField] private FlightStageConfig stageConfig;
        [SerializeField] private List<FlightStageData> localStages = FlightStageDefaults.CreateDefaultStages();

        [Header("Events")]
        [SerializeField] private FlightStageChangedUnityEvent stageChanged;
        [SerializeField] private FlightBuildLevelLimitChangedUnityEvent buildLevelLimitChanged;

        private FlightStageData currentStage;
        private int currentBuildLevelLimit = -1;

        public event Action<FlightStageData> OnStageChanged;
        public event Action<int> OnBuildLevelLimitChanged;

        public FlightStageData CurrentStage => currentStage;
        public int CurrentBuildLevelLimit => currentStage != null ? currentStage.BuildingLevelLimit : 0;

        private IReadOnlyList<FlightStageData> ActiveStages
        {
            get
            {
                if (stageConfig != null && stageConfig.Stages != null && stageConfig.Stages.Count > 0)
                {
                    return stageConfig.Stages;
                }

                return localStages;
            }
        }

        private void Awake()
        {
            SetAltitude(0f);
        }

        public void SetAltitude(float altitudeKm)
        {
            FlightStageData nextStage = FindStage(altitudeKm);
            if (ReferenceEquals(nextStage, currentStage))
            {
                return;
            }

            currentStage = nextStage;
            OnStageChanged?.Invoke(currentStage);
            stageChanged?.Invoke(currentStage);

            int nextBuildLevelLimit = CurrentBuildLevelLimit;
            if (nextBuildLevelLimit != currentBuildLevelLimit)
            {
                currentBuildLevelLimit = nextBuildLevelLimit;
                OnBuildLevelLimitChanged?.Invoke(currentBuildLevelLimit);
                buildLevelLimitChanged?.Invoke(currentBuildLevelLimit);
            }
        }

        private FlightStageData FindStage(float altitudeKm)
        {
            IReadOnlyList<FlightStageData> stages = ActiveStages;
            if (stages == null || stages.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < stages.Count; i++)
            {
                FlightStageData stage = stages[i];
                if (stage != null && stage.ContainsAltitude(altitudeKm))
                {
                    return stage;
                }
            }

            return stages[stages.Count - 1];
        }
    }
}

using System;
using UnityEngine;
using SL = FourtySevenSunshine.MaskProtoType.ServiceLocator;
namespace FourtySevenSunshine.MaskProtoType.Manager.Mission
{
    public class MissionManager : MonoBehaviour
    {
        [SerializeField] private MissionData[] missionData;
        public event Action<MissionType, int, int> OnMissionProgress;
        public event Action<MissionData> OnMissionCompleted;
        private int totalScore = 0;

        private void Awake()
        {
            SL.ServiceLocator.ForSceneOf(this).Register(this);
        }

        private void Start()
        {   
            foreach (var m in missionData)
                m.ResetProgress();
        }

        public void ProgressMission(MissionType Type, int customAmount = 0)
        {
            foreach (var m in missionData)
            {
                if (m.MissionType != Type)
                    continue;

                if (Type != MissionType.Score && m.IsCompleted) continue;

                int addValue = m.UseCustomValue ? customAmount : m.GetPoint();

                m.Progress(addValue);

                if (Type == MissionType.Score)
                    totalScore += addValue;

                OnMissionProgress?.Invoke(Type, addValue, totalScore);

                if (m.IsCompleted)
                    OnMissionCompleted?.Invoke(m);
            }
        }

        public int GetTotalScore() => totalScore;

        public MissionData[] Missions => missionData;
    }
}

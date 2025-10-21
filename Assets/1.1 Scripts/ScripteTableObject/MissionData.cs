using UnityEngine;

namespace FourtySevenSunshine.MaskProtoType.Manager.Mission
{
    [CreateAssetMenu(menuName = "Mission/MissionData")]
    public class MissionData : ScriptableObject
    {
        [Header("Mission Information")]
        [SerializeField] private string missionName;
        [SerializeField] private MissionType missionType;

        [Header("Mission Value")]
        [SerializeField] private int pointPerTrigger = 1;
        [SerializeField] private int requiredAmount = 1;
        [SerializeField] private int currentAmount;

        [Header("Special Settings")]
        [SerializeField] private bool useCustomValue;

        public bool IsCompleted => currentAmount >= requiredAmount;

        public void ResetProgress() => currentAmount = 0;

        public void Progress(int amount)
        {
            currentAmount = Mathf.Min(currentAmount + 1, requiredAmount);
        }

        public bool UseCustomValue => useCustomValue;

        public int GetPoint() => pointPerTrigger;

        public int RequiredAmount => requiredAmount;

        public int CurrentAmount => currentAmount;

        public MissionType MissionType => missionType;
    }

}

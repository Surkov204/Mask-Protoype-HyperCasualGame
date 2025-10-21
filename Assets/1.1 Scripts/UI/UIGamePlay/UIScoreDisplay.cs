using UnityEngine;
using TMPro;
using FourtySevenSunshine.MaskProtoType.Manager.Mission;
using SL = FourtySevenSunshine.MaskProtoType.ServiceLocator;
public class UIScoreDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    private MissionManager missionManager;

    private void Start()
    {
        SL.ServiceLocator.ForSceneOf(this).Get(out missionManager);
        missionManager.OnMissionProgress += OnMissionProgress;
        OnMissionProgress(MissionType.Score, 0, missionManager.GetTotalScore());
    }

    private void OnMissionProgress(MissionType type, int amount, int total)
    {
        if (type != MissionType.Score) return;
        scoreText.text = $"{total}";
    }

    private void OnDestroy()
    {
        if (missionManager != null)
            missionManager.OnMissionProgress -= OnMissionProgress;
    }
}

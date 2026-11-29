using Map;
using TMPro;
using UnityEngine;

namespace UI {
    public class StageDisplay : MonoBehaviour {
        [SerializeField] private TMP_Text stageText;
        [SerializeField] private TMP_Text leftText;

        private StageManager stageManager;

        private void OnEnable() {
            stageManager = GameManager.Instance.CurrentStageManager;
            stageManager.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable() {
            stageManager.OnChanged -= Refresh;
        }

        private void Refresh() {
            stageText.text = $"Stage {stageManager.StageNumber}";
            leftText.text = $"{stageManager.RemainingFishCount} left";
        }
    }
}
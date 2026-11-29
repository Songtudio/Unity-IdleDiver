using Cysharp.Threading.Tasks;
using Map;
using Popup;
using UnityEngine;
using UnityEngine.UI;

namespace Scene {
    public class MainSceneHandler : MonoBehaviour {
        [SerializeField] private Button rebirthButton;
        [SerializeField] private Button settingsButton;

        private StageManager stage;
        private bool isPopupOpen;

        private void OnEnable() {
            rebirthButton.onClick.AddListener(OnClickRebirth);
            settingsButton.onClick.AddListener(OnClickSettings);

            stage = GameManager.Instance.CurrentStageManager;
            stage.OnCleared += OnStageCleared;
            ShowRebirthIfAllCleared();
        }

        private void OnDisable() {
            rebirthButton.onClick.RemoveListener(OnClickRebirth);
            settingsButton.onClick.RemoveListener(OnClickSettings);

            if (stage != null) {
                stage.OnCleared -= OnStageCleared;
                stage = null;
            }
        }

        private void OnStageCleared(int stageNumber) {
            ShowRebirthIfAllCleared();
        }

        // 모든 스테이지를 클리어하면 환생 팝업을 자동으로 보여줌. (클리어 후 재접속한 경우 포함)
        private void ShowRebirthIfAllCleared() {
            if (stage.IsAllCleared) {
                ShowPopupAsync(nameof(RebirthPopup)).Forget();
            }
        }

        private void OnClickRebirth() {
            ShowPopupAsync(nameof(RebirthPopup)).Forget();
        }

        private void OnClickSettings() {
            ShowPopupAsync(nameof(SettingPopup)).Forget();
        }

        private async UniTask ShowPopupAsync(string popupName) {
            if (isPopupOpen) return;

            isPopupOpen = true;
            try {
                await PopupManager.Instance.ShowAsync(popupName);
            } finally {
                isPopupOpen = false;
            }
        }
    }
}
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
        private bool pendingRebirthPopup;

        private void OnEnable() {
            rebirthButton.onClick.AddListener(OnClickRebirth);
            settingsButton.onClick.AddListener(OnClickSettings);

            stage = GameManager.Instance.CurrentStageManager;
            stage.OnCleared += OnStageCleared;
            QueueRebirthIfAllCleared();
        }

        private void OnDisable() {
            pendingRebirthPopup = false;
            rebirthButton.onClick.RemoveListener(OnClickRebirth);
            settingsButton.onClick.RemoveListener(OnClickSettings);

            if (stage != null) {
                stage.OnCleared -= OnStageCleared;
                stage = null;
            }
        }

        private void OnStageCleared(int stageNumber) {
            QueueRebirthIfAllCleared();
        }

        // 모든 스테이지를 클리어하면 환생 팝업을 자동으로 보여줌. (클리어 후 재접속한 경우 포함)
        private void QueueRebirthIfAllCleared() {
            if (!stage.IsAllCleared) return;

            pendingRebirthPopup = true;
            TryShowPendingRebirth();
        }

        private void TryShowPendingRebirth() {
            if (!pendingRebirthPopup || isPopupOpen) return;

            pendingRebirthPopup = false;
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
                // 초기화 때문에 닫힌 경우 Main이 먼저 비활성화되도록 한 프레임 기다림.
                bool canceled = pendingRebirthPopup &&
                    await UniTask.NextFrame(cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
                isPopupOpen = false;
                if (!canceled && pendingRebirthPopup && isActiveAndEnabled) {
                    TryShowPendingRebirth();
                }
            }
        }
    }
}
using Cysharp.Threading.Tasks;
using Popup;
using UnityEngine;
using UnityEngine.UI;

namespace Scene {
    public class MainSceneHandler : MonoBehaviour {
        [SerializeField] private Button rebirthButton;
        [SerializeField] private Button settingsButton;

        private bool isPopupOpen;

        private void OnEnable() {
            rebirthButton.onClick.AddListener(OnClickRebirth);
            settingsButton.onClick.AddListener(OnClickSettings);
        }

        private void OnDisable() {
            rebirthButton.onClick.RemoveListener(OnClickRebirth);
            settingsButton.onClick.RemoveListener(OnClickSettings);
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
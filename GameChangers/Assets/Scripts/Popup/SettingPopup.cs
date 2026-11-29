using Cysharp.Threading.Tasks;
using Song.Haptic;
using UnityEngine;
using UnityEngine.UI;

namespace Popup {
    public sealed class SettingPopup : PopupHandler {
        [SerializeField] private Toggle hapticToggle;

        private const string ConfirmPrefab = "ResetDataConfirmPopup";
        private bool isConfirming;

        private void OnEnable() {
            hapticToggle.SetIsOnWithoutNotify(HapticHelper.Enabled);
            hapticToggle.onValueChanged.AddListener(OnChangedHaptic);
        }

        private void OnDisable() {
            hapticToggle.onValueChanged.RemoveListener(OnChangedHaptic);
        }

        private void OnChangedHaptic(bool isOn) {
            HapticHelper.Enabled = isOn;
        }

        protected override void OnClickOk() {
            ConfirmResetAsync().Forget();
        }

        private async UniTask ConfirmResetAsync() {
            if (isConfirming) return;

            isConfirming = true;
            okButton.interactable = false;
            quitButton.interactable = false;
            try {
                var param = new TwoButtonPopup.Param("Reset Data", "Are you sure you want to delete all save data?");
                var result = await PopupManager.Instance.ShowAsync(ConfirmPrefab, param);
                if (result is TwoButtonPopup.Result { isClickedOk: true } && this != null && isActiveAndEnabled) {
                    await GameManager.Instance.ResetDataAsync();
                }
            } finally {
                isConfirming = false;
                if (this != null && isActiveAndEnabled) {
                    okButton.interactable = true;
                    quitButton.interactable = true;
                }
            }
        }
    }
}
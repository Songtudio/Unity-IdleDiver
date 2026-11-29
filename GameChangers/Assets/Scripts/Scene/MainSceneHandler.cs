using Cysharp.Threading.Tasks;
using Popup;
using UnityEngine;
using UnityEngine.UI;

namespace Scene {
    public class MainSceneHandler : MonoBehaviour {
        [SerializeField] private Button rebirthButton;

        private bool isRebirthOpen;

        private void OnEnable() {
            rebirthButton.onClick.AddListener(OnClickRebirth);
        }

        private void OnDisable() {
            rebirthButton.onClick.RemoveListener(OnClickRebirth);
        }

        private void OnClickRebirth() {
            if (isRebirthOpen) return;

            isRebirthOpen = true;
            ShowRebirthAsync().Forget();
        }

        private async UniTask ShowRebirthAsync() {
            try {
                await PopupManager.Instance.ShowAsync(nameof(RebirthPopup));
            } finally {
                isRebirthOpen = false;
            }
        }
    }
}
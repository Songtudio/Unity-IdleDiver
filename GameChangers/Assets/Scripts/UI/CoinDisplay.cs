using TMPro;
using UnityEngine;

namespace UI {
    public class CoinDisplay : MonoBehaviour {
        [SerializeField] private TMP_Text coinText;

        private void OnEnable() {
            SaveManager.Instance.CoinsChanged += Refresh;
            Refresh();
        }

        private void OnDisable() {
            SaveManager.Instance.CoinsChanged -= Refresh;
        }

        private void Refresh() {
            coinText.text = SaveManager.Instance.Coins.ToString("N0");
        }
    }
}
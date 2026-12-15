using TMPro;
using UnityEngine;

namespace UI {
    public class CoinDisplay : MonoBehaviour {
        [SerializeField] private TMP_Text coinText;

        private CountTextTweener coinCounter;

        private void OnEnable() {
            coinCounter ??= new CountTextTweener(coinText, static coins => coins.ToString("N0"));
            SaveManager.Instance.CoinsChanged += Refresh;
            Refresh();
        }

        private void OnDisable() {
            SaveManager.Instance.CoinsChanged -= Refresh;
            coinCounter.Kill();
        }

        private void Refresh() {
            coinCounter.Set(SaveManager.Instance.Coins);
        }
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class ProgressBar : MonoBehaviour {
        [SerializeField] private Image progressBar;
        [SerializeField] private TextMeshProUGUI progressText;

        public void Initialize() {
            progressBar.fillAmount = 0;
            if (progressText) progressText.text = "Loading...";
        }

        public void SetValue(float value) {
            progressBar.fillAmount = value;
            if (progressText) progressText.text = $"{(int)(value * 100)}%";
        }
    }
}
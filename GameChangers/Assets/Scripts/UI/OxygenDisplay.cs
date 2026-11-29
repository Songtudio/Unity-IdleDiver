using Player;
using TMPro;
using UnityEngine;

namespace UI {
    public class OxygenDisplay : MonoBehaviour {
        [SerializeField] private UnityEngine.UI.Image gauge;
        [SerializeField] private TMP_Text oxygenText;

        private void LateUpdate() {
            float oxygen = PlayerStatus.Instance.Oxygen;
            gauge.fillAmount = oxygen / PlayerStatus.Instance.MaxOxygen;
            oxygenText.SetText("{0:0}", oxygen);
        }
    }
}
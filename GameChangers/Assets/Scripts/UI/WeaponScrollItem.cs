using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;
using Weapon;

namespace UI {
    public class WeaponScrollItem : MonoBehaviour {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text weaponName;
        [SerializeField] private TMP_Text details;
        [SerializeField] private TMP_Text level;
        [SerializeField] private Button upgradeBtn;
        [SerializeField] private TMP_Text cost;
        [SerializeField] private ProgressBar progressBar;

        public WeaponBase Weapon { get; private set; }

        public void Initialize(WeaponBase weapon) {
            Weapon = weapon;
            icon.sprite = SpriteCacheHelper.Get(weapon.SpriteName);
            transform.localScale = Vector3.one;
            progressBar.Initialize();

            upgradeBtn.onClick.AddListener(()=>WeaponManager.Instance.UpgradeWeapon(weapon.Type));

            SaveManager.Instance.CoinsChanged += Refresh;
            Refresh();
        }

        public void Refresh() {
            weaponName.text = Weapon.DisplayName;
            details.text = $"Damage {Weapon.AttackDamage}";
            level.text = $"Lv. {Weapon.Level}";
            cost.text = Weapon.UpgradeCost.ToString("N0");
            upgradeBtn.interactable = SaveManager.Instance.Coins >= Weapon.UpgradeCost;
        }

        public void Release() {
            SaveManager.Instance.CoinsChanged -= Refresh;
            upgradeBtn.onClick.RemoveAllListeners();
        }
    }
}
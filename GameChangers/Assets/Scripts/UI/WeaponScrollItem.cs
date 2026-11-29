using Player;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Utility;
using Weapon;

namespace UI {
    public class WeaponScrollItem : MonoBehaviour {
        [SerializeField] private Image icon;
        [SerializeField] private Image cooldownOverlay;
        [SerializeField] private TMP_Text weaponName;
        [SerializeField] private TMP_Text details;
        [SerializeField] private TMP_Text level;
        [SerializeField] private Button upgradeBtn;
        [SerializeField] private TMP_Text cost;

        public WeaponBase Weapon { get; private set; }
        private UnityAction upgradeAction;

        public void InitializeWeapon(WeaponBase weapon) {
            Weapon = weapon;
            icon.sprite = SpriteCacheHelper.Get(weapon.SpriteName);
            InitializeInternal(() => WeaponManager.Instance.UpgradeWeapon(weapon.Type));
        }

        public void InitializeOxygenTank() {
            Weapon = null;
            icon.sprite = SpriteCacheHelper.Get("WeaponIcons/OxygenTank");
            InitializeInternal(PlayerStatus.Instance.UpgradeOxygenTank);
        }

        private void InitializeInternal(UnityAction upgrade) {
            transform.localScale = Vector3.one;

            upgradeAction = upgrade;
            upgradeBtn.onClick.AddListener(upgradeAction);

            SaveManager.Instance.CoinsChanged += Refresh;
            Refresh();
        }

        private void Update() {
            RefreshCooldown();
        }

        private void RefreshCooldown() {
            float ratio = Weapon != null ? Weapon.GetCooldownRatio() : 0f;
            bool isCooling = ratio > 0f;
            if (cooldownOverlay.enabled != isCooling) {
                cooldownOverlay.enabled = isCooling;
            }

            if (isCooling) {
                cooldownOverlay.fillAmount = ratio;
            }
        }

        public void Refresh() {
            if (Weapon == null) {
                var status = PlayerStatus.Instance;
                weaponName.text = "Oxygen Tank";
                details.text = $"Oxygen -{status.OxygenDecreasement:0.00}/s";
                RefreshUpgradeItem(status.OxygenTankLevel, status.OxygenTankUpgradeCost, status.CanUpgradeOxygenTank);
                return;
            }

            weaponName.text = Weapon.DisplayName;
            details.text = $"Damage {Weapon.AttackDamage}";
            RefreshUpgradeItem(Weapon.Level, Weapon.UpgradeCost);
        }

        private void RefreshUpgradeItem(int currentLevel, long price, bool canUpgrade = true) {
            level.text = $"Lv. {currentLevel}";
            cost.text = canUpgrade ? price.ToString("N0") : "Max";
            upgradeBtn.interactable = canUpgrade && SaveManager.Instance.Coins >= price;
        }

        private void OnDisable() {
            SaveManager.Instance.CoinsChanged -= Refresh;
            if (upgradeAction != null) {
                upgradeBtn.onClick.RemoveListener(upgradeAction);
                upgradeAction = null;
            }
            Weapon = null;
            icon.sprite = null;
            cooldownOverlay.enabled = false;
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

namespace Player {
    public class PlayerStatus {
        public static PlayerStatus Instance { get; } = new PlayerStatus();
        
        private const float BaseMaxOxygen = 100f;
        private const float BaseMoveSpeed = 5f;
        private const float OxygenDecreaseTime = 1f;
        private const float BaseOxygenDecreasement = 2f;
        private const float MinOxygenDecreasement = .8f;
        private const int MaxOxygenTankLevel = 30;

        private float oxygenElapsedTime;
        private bool isInitialized = false;

        public float Oxygen { get; set; } = BaseMaxOxygen;
        public float MaxOxygen => BaseMaxOxygen * (1 + RebirthManager.Instance.Data
            .GetUpgrade(RebirthUpgrade.OxygenTank).oxygenPerLevel * RebirthManager.Instance.GetLevel(RebirthUpgrade.OxygenTank));
        public int OxygenTankLevel => SaveManager.Instance.SaveData.oxygenTankUpgrades + 1;
        public bool CanUpgradeOxygenTank => OxygenTankLevel < MaxOxygenTankLevel;
        public long OxygenTankUpgradeCost => 5 + 2L * (OxygenTankLevel - 1);
        public float OxygenDecreasement => Mathf.Lerp(BaseOxygenDecreasement, MinOxygenDecreasement,
            (OxygenTankLevel - 1f) / (MaxOxygenTankLevel - 1));
        public float MoveSpeed => BaseMoveSpeed * (1 + RebirthManager.Instance.Data
            .GetUpgrade(RebirthUpgrade.MovementSpeed).moveSpeedPerLevel * RebirthManager.Instance.GetLevel(RebirthUpgrade.MovementSpeed));
        public float AttackReach { get; set; } = 2f;
        
        private PlayerStatus() { }

        public void Initialize() {
            Oxygen = MaxOxygen;
            oxygenElapsedTime = 0f;
            isInitialized = true;
        }

        public void UpgradeOxygenTank() {
            if (!CanUpgradeOxygenTank) return;

            long beforeCost = OxygenTankUpgradeCost;
            if (SaveManager.Instance.Coins < beforeCost) return;

            SaveManager.Instance.SaveData.oxygenTankUpgrades++;
            SaveManager.Instance.Coins -= beforeCost;
        }

        public void Update() {
            if (!isInitialized) return;

            oxygenElapsedTime += Time.deltaTime;
            while (oxygenElapsedTime >= OxygenDecreaseTime) {
                oxygenElapsedTime -= OxygenDecreaseTime;
                Oxygen = Mathf.Max(0f, Oxygen - OxygenDecreasement);
            }
        }

        public void RefillOxygen(float initialOxygen, float progress) {
            Oxygen = Mathf.Lerp(initialOxygen, MaxOxygen, progress);
            oxygenElapsedTime = 0f;
        }
    }
}
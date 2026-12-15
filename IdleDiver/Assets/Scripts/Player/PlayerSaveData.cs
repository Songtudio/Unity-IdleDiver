using System;
using System.Collections.Generic;

namespace Player {
    [Serializable]
    public sealed class PlayerSaveData {
        public int currentStage;
        public int highestClearedStage;
        public int[] fishLeft;
        public long coins;
        public int rebirthCount;
        public RebirthSaveData rebirth = new RebirthSaveData();
        public int oxygenTankUpgrades;
        public List<EquipmentSaveData> equipment = new List<EquipmentSaveData>();
    }

    [Serializable]
    public sealed class RebirthSaveData {
        public int coins;
        public int[] levels = new int[(int)RebirthUpgrade.Count];
    }

    [Serializable]
    public sealed class EquipmentSaveData {
        public WeaponManager.WeaponType type;
        public int upgradeLevel;
        public int unlockOrder;
    }
}
using System;
using System.Collections.Generic;

namespace Player {
    [Serializable]
    public sealed class PlayerSaveData {
        public int currentStage;
        public long coins;
        public int rebirthCount;
        public int oxygenTankUpgrades;
        public List<EquipmentSaveData> equipment = new List<EquipmentSaveData>();
    }

    [Serializable]
    public sealed class EquipmentSaveData {
        public WeaponManager.WeaponType type;
        public int upgradeLevel;
        public int unlockOrder;
    }
}
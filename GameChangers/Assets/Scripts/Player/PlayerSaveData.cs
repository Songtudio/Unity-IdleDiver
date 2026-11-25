using System;
using System.Collections.Generic;

namespace Player {
    [Serializable]
    public sealed class PlayerSaveData {
        public int version;
        public int currentStage;
        public long coins;
        public int rebirthCount;
        public List<EquipmentSaveData> equipment = new List<EquipmentSaveData>();
    }

    [Serializable]
    public sealed class EquipmentSaveData {
        public string weaponId;
        public int upgradeLevel;
    }
}

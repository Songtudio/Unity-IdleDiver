using System;
using UnityEngine;

namespace Weapon {
    [CreateAssetMenu(menuName = "Scriptable Objects/Unlock Data")]
    public class UnlockData : ScriptableObject {
        [Serializable]
        public class Info {
            public long cost;
            public int damageMultiplier;
            public long baseUpgradeCost;
        }

        public Info[] unlocks;
        public int upgradeCostGrowthPercent;
    }
}
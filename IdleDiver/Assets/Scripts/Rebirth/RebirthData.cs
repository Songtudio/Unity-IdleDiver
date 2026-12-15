using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Rebirth Data")]
public sealed class RebirthData : ScriptableObject {
    [Serializable]
    public struct Info {
        public string displayName;
        public string spriteName;
        public float oxygenPerLevel;
        public float moveSpeedPerLevel;
        public float rangePerLevel;
        public float radiusPerLevel;
        public float cooldownReductionPerLevel;
        public int piercePerLevel;
    }

    public int[] stageRewards;
    public int[] upgradeCosts;
    public Info[] upgrades;

    public Info GetUpgrade(RebirthUpgrade type) => upgrades[(int)type];
}

public enum RebirthUpgrade {
    OxygenTank = 0,
    MovementSpeed = 1,
    Harpoon = 2,
    FishingNet = 3,
    ElectricShocker = 4,
    VortexCannon = 5,
    Count = 6
}
using System;
using System.Collections.Generic;
using System.Linq;
using Player;
using UnityEngine;
using Weapon;

public class WeaponManager {
    public static WeaponManager Instance { get; } = new WeaponManager();

    public enum WeaponType { Harpoon = 0, FishingNet = 1, VortexCannon = 2, ElectricShocker = 3, Count = 4 }

    private readonly List<WeaponBase> equipments = new List<WeaponBase> { new Harpoon() };
    public IReadOnlyList<WeaponBase> Equipments { get; }
    public WeaponData WeaponData { get; private set; }
    public UnlockData UnlockData { get; private set; }
    public bool CanUnlock => Equipments.Count < UnlockData.unlocks.Length;
    public long UnlockCost => CanUnlock ? UnlockData.unlocks[Equipments.Count].cost : 0;

    private WeaponManager() {
        Equipments = equipments.AsReadOnly();
    }

    internal void Initialize(WeaponData weaponData, UnlockData unlockData) {
        WeaponData = weaponData;
        UnlockData = unlockData;
    }

    public WeaponData.Info GetWeaponData(WeaponType type) => WeaponData.weapons.First(weapon => weapon.type == type);

    public long GetUpgradeCost(int unlockOrder, int level) {
        decimal cost = UnlockData.unlocks[unlockOrder].baseUpgradeCost;
        decimal multiplier = 1m + UnlockData.upgradeCostGrowthPercent / 100m;
        for (int i = 1; i < level; i++) {
            cost *= multiplier;
        }
        return (long)decimal.Ceiling(cost);
    }

    public WeaponBase CreateWeapon(WeaponType type) {
        return type switch {
            WeaponType.Harpoon => new Harpoon(),
            WeaponType.FishingNet => new FishingNet(),
            WeaponType.VortexCannon => new VortexCannon(),
            WeaponType.ElectricShocker => new ElectricShocker(),
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
    }

    public void AddWeapon(WeaponBase weapon) {
        if (HasWeapon(weapon.Type)) {
            Debug.LogError($"WeaponManager.AddWeapon::{weapon.Type} already contains");
            return;
        }
        equipments.Add(weapon);
    }

    public bool HasWeapon(WeaponType type) {
        for (int i = 0; i < Equipments.Count; ++i) {
            if (Equipments[i].Type == type) return true;
        }
        return false;
    }

    public bool UpgradeWeapon(WeaponType type) {
        var weapon = Equipments.FirstOrDefault(owned => owned.Type == type);
        if (weapon == null) {
            Debug.LogError($"WeaponManager.AddWeapon::Can not find {type} in my equipments");
            return false;
        }

        long cost = weapon.UpgradeCost;
        if (SaveManager.Instance.Coins < cost) return false;

        weapon.Upgrade();
        SaveManager.Instance.Coins -= cost;
        return true;
    }

    public void Restore(IReadOnlyList<EquipmentSaveData> equipment) {
        equipments.Clear();

        foreach (var saved in equipment ?? Array.Empty<EquipmentSaveData>()) {
            var type = saved.type;
            if (type < 0 || type >= WeaponType.Count) {
                Debug.LogError($"WeaponManager.Restore::invalid type {type}/{(int)type}");
                continue;
            }

            int order = saved.unlockOrder;
            if (order < 0 || order >= UnlockData.unlocks.Length) {
                order = Equipments.Count;
            }

            if (HasWeapon(type)) continue;

            var weapon = CreateWeapon(type);
            weapon.Initialize(saved.upgradeLevel, order);
            equipments.Add(weapon);
        }

        if (Equipments.Count == 0) {
            equipments.Add(new Harpoon());
        }
        equipments.Sort(static (left, right) => left.UnlockOrder.CompareTo(right.UnlockOrder));
    }

    public List<EquipmentSaveData> Capture() {
        return Equipments.Select(static weapon => new EquipmentSaveData {
            type = weapon.Type,
            upgradeLevel = weapon.Level,
            unlockOrder = weapon.UnlockOrder
        }).ToList();
    }

    public float GetClosestAttackRange() {
        float range = float.PositiveInfinity;
        foreach (var weapon in Equipments) {
            range = Mathf.Min(range, weapon.AttackRange);
        }
        return range;
    }
}
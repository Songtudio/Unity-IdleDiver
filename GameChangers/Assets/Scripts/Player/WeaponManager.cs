using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Weapon;

public class WeaponManager {
    public static WeaponManager Instance { get; } = new WeaponManager();

    public enum WeaponType {Harpoon, FishingNet, VortexCannon, ElectricShocker, Count}

    public List<WeaponBase> Equipments { get; } = new List<WeaponBase> {
        new Harpoon()
    };

    public void AddWeapon(WeaponBase weapon) {
        if (Equipments.Any(elem => elem.Type == weapon.Type)) {
            Debug.LogError($"WeaponManager.AddWeapon::{weapon.Type} already contains");
            return;
        }

        Equipments.Add(weapon);
    }

    public void Reset() {
        Equipments.Clear();
    }

    public void UpgradeWeapon(WeaponType type) {
        WeaponBase target = Equipments.FirstOrDefault(elem => elem.Type == type);
        if (target == null) {
            Debug.LogError($"WeaponManager.AddWeapon::Can not find {type} in my equipments");
            return;
        }

        target.Upgrade();
    }
}
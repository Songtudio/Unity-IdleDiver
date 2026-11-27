using Map;
using UnityEngine;
using Weapon;

public class ElectricShocker : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.ElectricShocker;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        var data = Data;
        stage.DamageFishInRange(playerPosition, data.radius, AttackDamage, data.duration);
        WeaponEffect.Play(data.effectPrefabName, playerPosition, data.radius);
        return true;
    }
}
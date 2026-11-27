using Map;
using UnityEngine;
using Weapon;

public class FishingNet : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.FishingNet;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        var data = Data;
        stage.DamageFishInRange(targetPosition, data.radius, AttackDamage);
        WeaponEffect.Play(data.effectPrefabName, targetPosition, data.radius);
        return true;
    }
}
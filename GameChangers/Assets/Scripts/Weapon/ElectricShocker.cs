using Map;
using UnityEngine;
using Weapon;

public class ElectricShocker : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.ElectricShocker;
    protected override RebirthUpgrade RebirthType => RebirthUpgrade.ElectricShocker;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        var data = Data;
        float radius = AttackRadius;

        stage.DamageFishInRange(playerPosition, radius, AttackDamage, data.duration);
        WeaponEffect.Play(data.effectPrefabName, playerPosition, radius, stage.attackManager.AttackRoot);
        return true;
    }
}
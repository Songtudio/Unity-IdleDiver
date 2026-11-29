using Map;
using UnityEngine;
using Weapon;

public class VortexCannon : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.VortexCannon;
    protected override RebirthUpgrade RebirthType => RebirthUpgrade.VortexCannon;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        stage.attackManager.StartVortex(targetPosition, Data, AttackRadius, AttackDamage);
        return true;
    }
}
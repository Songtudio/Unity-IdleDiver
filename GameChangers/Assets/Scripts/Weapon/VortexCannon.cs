using Map;
using UnityEngine;
using Weapon;

public class VortexCannon : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.VortexCannon;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        stage.StartVortex(targetPosition, Data, AttackDamage);
        return true;
    }
}
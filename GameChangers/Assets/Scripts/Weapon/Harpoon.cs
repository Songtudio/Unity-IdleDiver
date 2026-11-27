using Map;
using UnityEngine;
using Weapon;

public class Harpoon : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.Harpoon;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        if (target.Health <= 0) return false;

        stage.DamageFish(target, AttackDamage);
        return true;
    }
}
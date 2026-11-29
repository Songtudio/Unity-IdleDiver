using Map;
using UnityEngine;
using Weapon;

public class Harpoon : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.Harpoon;
    protected override RebirthUpgrade RebirthType => RebirthUpgrade.Harpoon;
    public int MaxHitCount => 1 + RebirthBonus.piercePerLevel * RebirthLevel;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        if (target.Health <= 0) return false;

        return stage.attackManager.FireHarpoon(playerPosition, targetPosition, AttackRange, MaxHitCount, AttackDamage);
    }
}
using Map;
using UnityEngine;
using Weapon;

public class FishingNet : WeaponBase {
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.FishingNet;
    protected override RebirthUpgrade RebirthType => RebirthUpgrade.FishingNet;

    protected override bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
        var data = Data;
        float radius = AttackRadius;

        stage.DamageFishInRange(targetPosition, radius, AttackDamage);
        WeaponEffect.Play(data.effectPrefabName, targetPosition, radius, stage.attackManager.AttackRoot);
        return true;
    }
}
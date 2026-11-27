using Weapon;

public class FishingNet : WeaponBase {
    public override string DisplayName => "Fishing Net";
    public override string SpriteName => "WeaponIcons/Placeholder";
    public override float DamageIncreaseRatio { get; set; } = 1f;
    public override float CooldownTime => 10f;
    public override int OriginalAttackDamage { get; set; } = 1;
    public override int Level { get; protected set; } = 1;
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.FishingNet;
}
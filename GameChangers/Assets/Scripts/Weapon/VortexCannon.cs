using Weapon;

public class VortexCannon : WeaponBase {
    public override string DisplayName => "Vortex Cannon";
    public override string SpriteName => "WeaponIcons/Placeholder";
    public override float DamageIncreaseRatio { get; set; } = 1f;
    public override float CooldownTime => 30f;
    public override int OriginalAttackDamage { get; set; } = 1;
    public override int Level { get; protected set; } = 1;
    public override WeaponManager.WeaponType Type => WeaponManager.WeaponType.VortexCannon;
}
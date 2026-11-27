namespace Weapon {
    public abstract class WeaponBase {
        public abstract string DisplayName { get; }
        public abstract string SpriteName { get; }
        public abstract float DamageIncreaseRatio { get; set; }
        public abstract float CooldownTime { get; }
        public abstract int OriginalAttackDamage { get; set; }
        public abstract WeaponManager.WeaponType Type { get; }
        public virtual int Level { get; protected set; }

        public int AttackDamage 
            => UnityEngine.Mathf.CeilToInt(OriginalAttackDamage * (1f + DamageIncreaseRatio * (Level - 1)));

        public void Upgrade() {
            ++Level;
        }
    }
}
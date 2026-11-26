namespace Weapon {
    public abstract class WeaponBase {
        protected int AttackDamage { get; }
        
        public float AdditionalDamageRatio { get; set; }
    }
}
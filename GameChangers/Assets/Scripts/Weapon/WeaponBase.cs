using UnityEngine;

namespace Weapon {
    public abstract class WeaponBase {
        public abstract WeaponManager.WeaponType Type { get; }
        public WeaponData.Info Data => WeaponManager.Instance.GetWeaponData(Type);
        public string DisplayName => Data.displayName;
        public string SpriteName => Data.spriteName;
        public float CooldownTime => Data.cooldown;
        public int Level { get; private set; } = 1;
        public int UnlockOrder { get; private set; }
        public int OriginalAttackDamage => Data.initialDamage * WeaponManager.Instance.UnlockData.unlocks[UnlockOrder].damageMultiplier;
        public int DamagePerLevel => Data.damagePerLevel * WeaponManager.Instance.UnlockData.unlocks[UnlockOrder].damageMultiplier;
        public int AttackDamage => OriginalAttackDamage + DamagePerLevel * (Level - 1);
        public long UpgradeCost => WeaponManager.Instance.GetUpgradeCost(UnlockOrder, Level);

        private double nextAttackTime;

        public void TryAttack(FishBase target) {
            if (Time.timeAsDouble < nextAttackTime || target.Health <= 0) return;
            nextAttackTime = Time.timeAsDouble + CooldownTime;
            target.TakeDamage(AttackDamage);
        }

        internal void Initialize(int level, int unlockOrder) {
            Level = Mathf.Max(1, level);
            UnlockOrder = unlockOrder;
        }

        internal void Upgrade() {
            ++Level;
        }
    }
}
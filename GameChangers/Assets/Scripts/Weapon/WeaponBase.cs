using Map;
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

        public void TryAttack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
            double now = Time.timeAsDouble;
            if (now < nextAttackTime) return;

            if (Attack(stage, target, playerPosition, targetPosition)) {
                nextAttackTime = now + CooldownTime;
            }
        }

        protected abstract bool Attack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition);

        internal void Initialize(int level, int unlockOrder) {
            Level = Mathf.Max(1, level);
            UnlockOrder = unlockOrder;
        }

        internal void Upgrade() {
            ++Level;
        }
    }
}
using Map;
using Player;
using UnityEngine;

namespace Weapon {
    public abstract class WeaponBase {
        public abstract WeaponManager.WeaponType Type { get; }
        protected abstract RebirthUpgrade RebirthType { get; }

        protected int RebirthLevel => RebirthManager.Instance.GetLevel(RebirthType);
        protected RebirthData.Info RebirthBonus => RebirthManager.Instance.Data.GetUpgrade(RebirthType);

        public WeaponData.Info Data => WeaponManager.Instance.GetWeaponData(Type);
        public string DisplayName => Data.displayName;
        public string SpriteName => Data.spriteName;
        public long UpgradeCost => WeaponManager.Instance.GetUpgradeCost(UnlockOrder, Level);
        public float CooldownTime => Data.cooldown * (1 - RebirthBonus.cooldownReductionPerLevel * RebirthLevel);
        public float AttackRange => PlayerStatus.Instance.AttackReach * (1 + RebirthBonus.rangePerLevel * RebirthLevel);
        public float AttackRadius => Data.radius * (1 + RebirthBonus.radiusPerLevel * RebirthLevel);
        public int Level { get; private set; } = 1;
        public int UnlockOrder { get; private set; }
        public int OriginalAttackDamage => Data.initialDamage * WeaponManager.Instance.UnlockData.unlocks[UnlockOrder].damageMultiplier;
        public int DamagePerLevel => Data.damagePerLevel * WeaponManager.Instance.UnlockData.unlocks[UnlockOrder].damageMultiplier;
        public int AttackDamage => OriginalAttackDamage + DamagePerLevel * (Level - 1);

        private double nextAttackTime;

        public void TryAttack(StageManager stage, FishBase target, Vector2 playerPosition, Vector2 targetPosition) {
            double now = Time.timeAsDouble;
            if (now < nextAttackTime) return;

            if (Attack(stage, target, playerPosition, targetPosition)) {
                nextAttackTime = now + CooldownTime;
            }
        }

        /// <summary>남은 쿨타임 비율. 0이면 사용 가능, 1이면 방금 사용함.</summary>
        public float GetCooldownRatio() {
            float cooldown = CooldownTime;
            if (cooldown <= 0f) return 0f;

            return Mathf.Clamp01((float)(nextAttackTime - Time.timeAsDouble) / cooldown);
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
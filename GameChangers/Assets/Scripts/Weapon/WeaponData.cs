using System;
using UnityEngine;

namespace Weapon {
    [CreateAssetMenu(menuName = "Scriptable Objects/Weapon Data")]
    public class WeaponData : ScriptableObject {
        public enum AttackEffect { SingleTarget, Area, DamageOverTime }

        [Serializable]
        public class Info {
            public WeaponManager.WeaponType type;
            public string displayName;
            public string spriteName;
            public int initialDamage;
            public int damagePerLevel;
            public float cooldown;
            public AttackEffect effect;
            public float radius;
            public float duration;
            public float tickInterval;
        }

        public Info[] weapons;
    }
}
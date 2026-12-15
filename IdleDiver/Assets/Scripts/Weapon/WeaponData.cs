using System;
using UnityEngine;

namespace Weapon {
    [CreateAssetMenu(menuName = "Scriptable Objects/Weapon Data")]
    public class WeaponData : ScriptableObject {
        [Serializable]
        public class Info {
            public WeaponManager.WeaponType type;
            public string displayName;
            public string spriteName;
            public string effectPrefabName;
            public int initialDamage;
            public int damagePerLevel;
            public float cooldown;
            public float radius;
            public float duration;
            public float tickInterval;
            public float pullSpeed;
        }

        public Info[] weapons;
    }
}
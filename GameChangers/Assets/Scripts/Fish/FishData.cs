using System;
using UnityEngine;

namespace Fish {
    [CreateAssetMenu(menuName = "Scriptable Objects/Fish Data")]
    public class FishData : ScriptableObject {
        [Serializable]
        public class Info {
            public int health;
            public int reward;
            public float moveSpeed;
            public float moveRadius;
        }

        public Info sardine;
        public Info mackerel;
        public Info tuna;
    }
}
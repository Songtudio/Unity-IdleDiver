using System;
using Fish;
using UnityEngine;

namespace Map {
    [CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/Map Info")]
    public class MapInfo : ScriptableObject {

        [Serializable]
        public class FishInMap {
            public FishInfo.Species species;
            public int count;
        }

        public int stageNumber;
        public float healthMultiplier = 1f;
        public float rewardMultiplier = 1f;
        public float moveSpeedMultiplier = 1f;
        public float moveRadiusMultiplier = 1f;
        public FishInMap[] fishes;
    }
}
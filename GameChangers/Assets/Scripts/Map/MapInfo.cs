using System;
using System.Collections.Generic;
using Fish;
using UnityEngine;

namespace Map {
    [CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/Map Info")]
    public class MapInfo : ScriptableObject {

        [Serializable]
        public class FishInMap {
            public FishInfo.Species species;
            public int count;
            public int health;
            public int reward;
        }

        public int stageNumber;
        public FishInMap[] fishes;
    }
}
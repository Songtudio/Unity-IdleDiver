using System;
using System.Collections.Generic;
using Fish;
using UnityEngine;

namespace Map {
    [CreateAssetMenu(fileName = "MapInfo", menuName = "Scriptable Objects/MapInfo")]
    public class MapInfo : ScriptableObject {

        [Serializable]
        public class FishInMap {
            public FishInfo.Species species;
            public int count;
        }

        public int stageNumber;
        public FishInMap[] fishes;
    }
}
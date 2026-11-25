using Fish;
using UnityEngine;
using Utility;

namespace Map {
    public class StageManager : MonoBehaviour {
        [SerializeField] private Transform mapRoot;

        private readonly Rect SpawnArea = new Rect(-8f, -12f, 16f, 24f);
        private int remainFishCount = 0;
        
        public void SetStage(MapInfo curStage) {
            if (curStage == null) {
                Debug.LogError("StageManager.SetStage::curStage is null");
                return;
            }

            remainFishCount = 0;

            for (int i = 0; i < curStage.fishes.Length; ++i) {
                var fish = curStage.fishes[i];
                string prefabName = FishInfo.GetPrefabName(fish.species);

                for (int j = 0; j < fish.count; ++j) {
                    var obj = ObjectPooling.Instance.Get(prefabName, mapRoot);
                    if (obj != null) {
                        ++remainFishCount;

                        obj.transform.localPosition = new Vector3(
                            Random.Range(SpawnArea.xMin, SpawnArea.xMax),
                            Random.Range(SpawnArea.yMin, SpawnArea.yMax), 0);
                    }
                }
            }
        }
    }
}
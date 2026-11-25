using Fish;
using UnityEngine;
using Utility;

namespace Map {
    public class StageManager : MonoBehaviour {
        [SerializeField] private Transform mapRoot;

        private const float SpawnAreaWidth = 32f;
        private const float SpawnAreaHeight = 48f;
        private readonly Rect SpawnArea = new Rect(-(SpawnAreaWidth/2), -(SpawnAreaHeight/2), SpawnAreaWidth, SpawnAreaHeight);
        private int remainFishCount = 0;

        public bool isCleared => remainFishCount == 0;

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
                    var obj = ObjectPooling.Instance.Get<FishBase>(prefabName, mapRoot);
                    if (obj != null) {
                        ++remainFishCount;

                        obj.Initialize(new Vector3(
                            Random.Range(SpawnArea.xMin, SpawnArea.xMax),
                            Random.Range(SpawnArea.yMin, SpawnArea.yMax), 0));
                    }
                }
            }
        }

        public void CatchFish(int count) {
            remainFishCount -= count;
        }
    }
}
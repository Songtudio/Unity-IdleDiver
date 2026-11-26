using Fish;
using UnityEngine;
using Utility;

namespace Map {
    public class StageManager : MonoBehaviour {
        [SerializeField] private Transform mapRoot;

        private const string OxygenTankName = "OxygenTank";
        private const float SpawnAreaWidth = 32f;
        private const float SpawnAreaHeight = 48f;
        private const float SpawnAreaMaxX = SpawnAreaWidth / 2;
        private const float SpawnAreaMaxY = SpawnAreaHeight / 2;

        private static readonly Vector3[] OxygenTankPositions = {
            new Vector3(-SpawnAreaMaxX, -SpawnAreaMaxY, 0f),
            new Vector3(SpawnAreaMaxX, -SpawnAreaMaxY, 0f),
            new Vector3(0f, 6f, 0f),
            new Vector3(-SpawnAreaMaxX, SpawnAreaMaxY, 0f),
            new Vector3(SpawnAreaMaxX, SpawnAreaMaxY, 0f)
        };

        private readonly Rect SpawnArea = new Rect(-SpawnAreaMaxX, -SpawnAreaMaxY, SpawnAreaWidth, SpawnAreaHeight);
        private readonly GameObject[] oxygenTanks = new GameObject[OxygenTankPositions.Length];
        private int remainFishCount = 0;

        public bool isCleared => remainFishCount == 0;

        public void SetStage(MapInfo curStage) {
            if (curStage == null) {
                Debug.LogError("StageManager.SetStage::curStage is null");
                return;
            }

            remainFishCount = 0;

            foreach (var tank in oxygenTanks) {
                if (tank != null && tank.activeSelf) {
                    ObjectPooling.Instance.TryAbandon(OxygenTankName, tank);
                }
            }

            for (int i = 0; i < OxygenTankPositions.Length; ++i) {
                var tank = ObjectPooling.Instance.Get(OxygenTankName, mapRoot);
                oxygenTanks[i] = tank;
                if (tank != null) {
                    tank.transform.localPosition = OxygenTankPositions[i];
                }
            }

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
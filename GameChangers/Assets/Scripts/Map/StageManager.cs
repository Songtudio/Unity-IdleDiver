using Action = System.Action;
using Fish;
using System.Collections.Generic;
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

        private readonly Transform[] oxygenTanks = new Transform[OxygenTankPositions.Length];
        private readonly Dictionary<FishBase, string> stageFish = new Dictionary<FishBase, string>();

        private MapInfo currentStage;

        public event Action OnChanged;
        public int StageNumber => currentStage != null ? currentStage.stageNumber : 0;
        public int RemainingFishCount => stageFish.Count;

        public bool isCleared => currentStage != null && stageFish.Count == 0;

        public const int MaxStage = 5;

        public void SetStage(MapInfo curStage) {
            if (curStage == null) {
                Debug.LogError("StageManager.SetStage::curStage is null");
                return;
            }

            currentStage = curStage;

            Release();

            for (int i = 0; i < OxygenTankPositions.Length; ++i) {
                var tank = ObjectPooling.Instance.Get(OxygenTankName, mapRoot);
                if (tank != null) {
                    oxygenTanks[i] = tank.transform;
                    oxygenTanks[i].localPosition = OxygenTankPositions[i];
                }
            }

            for (int i = 0; i < curStage.fishes.Length; ++i) {
                var fish = curStage.fishes[i];
                string prefabName = FishInfo.GetPrefabName(fish.species);

                for (int j = 0; j < fish.count; ++j) {
                    var obj = ObjectPooling.Instance.Get<FishBase>(prefabName, mapRoot);
                    if (obj != null) {
                        obj.Initialize(new Vector3(
                            Random.Range(SpawnArea.xMin, SpawnArea.xMax),
                            Random.Range(SpawnArea.yMin, SpawnArea.yMax), 0), fish.health, fish.reward);
                        stageFish.Add(obj, prefabName);
                    }
                }
            }
            OnChanged?.Invoke();
        }
        
        public void Release() {
            foreach (var entry in stageFish) {
                if (entry.Key != null && entry.Key.gameObject.activeSelf) {
                    ObjectPooling.Instance.TryAbandon(entry.Value, entry.Key.gameObject);
                }
            }
            stageFish.Clear();

            for (int i = 0; i < oxygenTanks.Length; ++i) {
                var tank = oxygenTanks[i];
                oxygenTanks[i] = null;
                if (tank != null && tank.gameObject.activeSelf) {
                    ObjectPooling.Instance.TryAbandon(OxygenTankName, tank.gameObject);
                }
            }
            OnChanged?.Invoke();
        }

        public void MoveToNextStage() {
            
        }

        public void CatchFish(FishBase fish) {
            if (fish == null || fish.Health > 0 || !stageFish.Remove(fish, out string prefabName)) return;

            SaveManager.Instance.Coins += fish.Reward;

            ObjectPooling.Instance.TryAbandon(prefabName, fish.gameObject);
            OnChanged?.Invoke();
        }

        public FishBase FindNearestFish(Vector2 origin) => FindNearest(origin, stageFish.Keys);

        public Transform FindNearestOxygenTank(Vector2 origin) => FindNearest(origin, oxygenTanks);

        private static T FindNearest<T>(Vector2 origin, IEnumerable<T> targets) where T : Component {
            T nearest = null;
            float nearestDistance = float.PositiveInfinity;

            foreach (var target in targets) {
                if (target == null) continue;

                float distance = ((Vector2)target.transform.position - origin).sqrMagnitude;
                if (distance < nearestDistance) {
                    nearest = target;
                    nearestDistance = distance;
                }
            }
            return nearest;
        }
    }
}
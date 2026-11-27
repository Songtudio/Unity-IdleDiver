using Action = System.Action;
using Cysharp.Threading.Tasks;
using Fish;
using Player;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Utility;
using Weapon;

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
        private readonly List<FishBase> fishInRange = new List<FishBase>();

        private MapInfo currentStage;
        private FishData fishData;
        private CancellationTokenSource vortexCancellation;
        private WeaponEffect vortexEffect;

        public event Action OnChanged;
        public int StageNumber => currentStage != null ? currentStage.stageNumber : 0;
        public int RemainingFishCount => stageFish.Count;

        public bool isCleared => currentStage != null && stageFish.Count == 0;

        public const int MaxStage = 5;

        private void Awake() {
            fishData = Resources.Load<FishData>("FishData");
        }

        private void OnDisable() {
            StopVortex();
        }

        public void SetStage(MapInfo curStage) {
            if (curStage == null) {
                Debug.LogError("StageManager.SetStage::curStage is null");
                return;
            }

            currentStage = curStage;

            Release();

            // 산소통 배치
            for (int i = 0; i < OxygenTankPositions.Length; ++i) {
                var tank = ObjectPooling.Instance.Get(OxygenTankName, mapRoot);
                if (tank != null) {
                    oxygenTanks[i] = tank.transform;
                    oxygenTanks[i].localPosition = OxygenTankPositions[i];
                }
            }

            // 물고기 배치
            for (int i = 0; i < curStage.fishes.Length; ++i) {
                var fish = curStage.fishes[i];
                string prefabName = FishInfo.GetPrefabName(fish.species);

                for (int j = 0; j < fish.count; ++j) {
                    var obj = ObjectPooling.Instance.Get<FishBase>(prefabName, mapRoot);
                    if (obj != null) {
                        FishData.Info stats = obj.GetBaseStats(fishData);
                        int health = Mathf.RoundToInt(stats.health * curStage.healthMultiplier);
                        int reward = Mathf.RoundToInt(stats.reward * curStage.rewardMultiplier);
                        float moveSpeed = Mathf.Min(stats.moveSpeed * curStage.moveSpeedMultiplier, PlayerStatus.Instance.MoveSpeed);
                        float moveRadius = stats.moveRadius * curStage.moveRadiusMultiplier;
                        var position = new Vector3(
                            Random.Range(SpawnArea.xMin, SpawnArea.xMax),
                            Random.Range(SpawnArea.yMin, SpawnArea.yMax), 0);
                        obj.Initialize(position, health, reward, moveSpeed, moveRadius);
                        stageFish.Add(obj, prefabName);
                    }
                }
            }
            OnChanged?.Invoke();
        }
        
        public void Release() {
            StopVortex();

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

        public void DamageFish(FishBase fish, int damage) {
            fish.TakeDamage(damage);
            if (fish.Health <= 0) {
                CatchFish(fish);
            }
        }

        public void DamageFishInRange(Vector2 center, float radius, int damage, float stunDuration = 0) {
            FindFishInRange(center, radius);
            foreach (var fish in fishInRange) {
                if (stunDuration > 0) {
                    fish.Stun(stunDuration);
                }
                DamageFish(fish, damage);
            }
        }

        public void StartVortex(Vector2 center, WeaponData.Info data, int damage) {
            if (vortexCancellation != null || data.tickInterval <= 0 || data.duration < data.tickInterval) return;

            vortexCancellation = new CancellationTokenSource();
            vortexEffect = WeaponEffect.Play(data.effectPrefabName, center, data.radius);

            RunVortexAsync(center, data, damage, vortexCancellation).Forget();
        }

        private async UniTask RunVortexAsync(Vector2 center, WeaponData.Info data, int damage, CancellationTokenSource cancellation) {
            var token = cancellation.Token;
            double startedAt = Time.timeAsDouble;
            double endsAt = startedAt + data.duration;
            int tickCount = Mathf.FloorToInt(data.duration / data.tickInterval);
            int nextTick = 1;

            try {
                while (nextTick <= tickCount && !token.IsCancellationRequested) {
                    double elapsed = Time.timeAsDouble - startedAt;

                    FindFishInRange(center, data.radius);
                    foreach (var fish in fishInRange) {
                        fish.PullTowards(center, data.pullSpeed, endsAt);
                    }

                    while (nextTick <= tickCount && elapsed >= nextTick * (double)data.tickInterval) {
                        foreach (var fish in fishInRange) {
                            if (token.IsCancellationRequested) return;

                            if (fish.Health > 0) {
                                DamageFish(fish, damage);
                            }
                        }
                        nextTick++;
                    }

                    if (nextTick > tickCount) break;

                    await UniTask.NextFrame(PlayerLoopTiming.LastUpdate, token);
                }
            } finally {
                if (vortexCancellation == cancellation) FinishVortex();
                cancellation.Dispose();
            }
        }

        private void StopVortex() {
            if (vortexCancellation == null) return;

            vortexCancellation.Cancel();
            FinishVortex();
        }

        private void FinishVortex() {
            vortexCancellation = null;
            if (vortexEffect != null) vortexEffect.ReturnToPool();
            vortexEffect = null;
        }

        private void FindFishInRange(Vector2 center, float radius) {
            float radiusSquared = radius * radius;

            fishInRange.Clear();
            foreach (var fish in stageFish.Keys) {
                if (((Vector2)fish.transform.position - center).sqrMagnitude <= radiusSquared) {
                    fishInRange.Add(fish);
                }
            }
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
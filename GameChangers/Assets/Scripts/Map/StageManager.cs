using Action = System.Action;
using Common;
using Fish;
using Lofelt.NiceVibrations;
using Player;
using System.Collections.Generic;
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
        private readonly Dictionary<FishBase, FishInfo.Species> stageFish = new Dictionary<FishBase, FishInfo.Species>();
        private readonly List<FishBase> fishInRange = new List<FishBase>();

        private MapInfo currentStage;
        private FishData fishData;

        public event Action OnChanged;
        public event System.Action<int> OnCleared;
        public AttackManager attackManager { get; private set; }
        public int StageNumber => currentStage != null ? currentStage.stageNumber : 0;
        public int RemainingFishCount => stageFish.Count;

        public bool isCleared => currentStage != null && stageFish.Count == 0;

        public bool IsAllCleared => StageNumber >= MaxStage && isCleared;

        public const int MaxStage = 5;

        private void Awake() {
            attackManager = new AttackManager(this, mapRoot);
        }

        internal void InitializeFishData(FishData data) {
            fishData = data;
        }

        private void OnDisable() {
            attackManager.StopAll();
        }

        public void SetStage(MapInfo curStage, bool cleared = false, int[] fishLeft = null) {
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

            if (cleared) return;

            // 물고기 배치
            var restored = fishLeft == null ? null : (int[])fishLeft.Clone();
            for (int i = 0; i < curStage.fishes.Length; ++i) {
                var fish = curStage.fishes[i];
                string prefabName = FishInfo.GetPrefabName(fish.species);
                int count = fish.count;
                int species = (int)fish.species;
                if (restored != null && species < restored.Length) {
                    count = Mathf.Clamp(restored[species], 0, count);
                    restored[species] -= count;
                }

                for (int j = 0; j < count; ++j) {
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
                        stageFish.Add(obj, fish.species);
                    }
                }
            }
            OnChanged?.Invoke();
        }

        internal int[] GetFishLeft() {
            var counts = new int[(int)FishInfo.Species.Count];
            foreach (var species in stageFish.Values) {
                counts[(int)species]++;
            }
            return counts;
        }

        public void Release() {
            attackManager.StopAll();

            foreach (var entry in stageFish) {
                if (entry.Key != null && entry.Key.gameObject.activeSelf) {
                    ObjectPooling.Instance.TryAbandon(FishInfo.GetPrefabName(entry.Value), entry.Key.gameObject);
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

        public void DamageFish(FishBase fish, int damage) {
            int previousHealth = fish.Health;

            fish.TakeDamage(damage);
            if (fish.Health < previousHealth) {
                FishHitEffect.Play(fish.HitCollider.bounds.center, mapRoot);
                if (fish.Health > 0) {
                    TimedHapticHelper.PlayPreset(HapticPatterns.PresetType.LightImpact);
                }
            }

            if (fish.Health <= 0) {
                CatchFish(fish);
            }
        }

        /// <summary>
        /// 작살이 이번 프레임 동안 지나가는 구간에서 가장 먼저 맞는 물고기 반환
        /// </summary>
        internal FishBase FindFirstFishOnSegment(Vector2 origin, Vector2 direction, float distance, HashSet<FishBase> excludedFish) {
            FishBase nearest = null;
            float nearestDistance = distance;

            foreach (var fish in stageFish.Keys) {
                if (excludedFish.Contains(fish)) continue;

                var collider = fish.HitCollider;
                Vector2 offset = (Vector2)collider.transform.TransformPoint(collider.offset) - origin;
                Vector3 scale = collider.transform.lossyScale;
                float radius = collider.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
                float along = Vector2.Dot(offset, direction);

                float halfChordSquared = radius * radius - (offset - direction * along).sqrMagnitude;
                if (halfChordSquared < 0f) continue;

                float halfChord = Mathf.Sqrt(halfChordSquared);
                float entryDistance = Mathf.Max(0f, along - halfChord);
                if (along + halfChord < 0f || entryDistance > nearestDistance) continue;

                nearest = fish;
                nearestDistance = entryDistance;
            }
            return nearest;
        }

        public void DamageFishInRange(Vector2 center, float radius, int damage, float stunDuration = 0) {
            FindFishInRange(center, radius, fishInRange);

            foreach (var fish in fishInRange) {
                if (stunDuration > 0) {
                    fish.Stun(stunDuration);
                }
                DamageFish(fish, damage);
            }
        }

        internal void FindFishInRange(Vector2 center, float radius, List<FishBase> results) {
            float radiusSquared = radius * radius;

            results.Clear();
            foreach (var fish in stageFish.Keys) {
                if (((Vector2)fish.transform.position - center).sqrMagnitude <= radiusSquared) {
                    results.Add(fish);
                }
            }
        }

        public void CatchFish(FishBase fish) {
            if (fish == null || fish.Health > 0 || !stageFish.Remove(fish, out var species)) return;

            SaveManager.Instance.Coins += fish.Reward;
            TimedHapticHelper.PlayPreset(HapticPatterns.PresetType.MediumImpact);
            if (fish.Reward > 0) {
                FishCoinEffect.Play(fish.HitCollider.bounds.center, fish.Reward, mapRoot);
            }

            ObjectPooling.Instance.TryAbandon(FishInfo.GetPrefabName(species), fish.gameObject);
            OnChanged?.Invoke();

            if (isCleared) {
                OnCleared?.Invoke(StageNumber);
            }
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
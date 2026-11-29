using System;
using System.Collections;
using System.Linq;
using Cysharp.Threading.Tasks;
using Fish;
using Map;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Utility;
using Weapon;
using Object = UnityEngine.Object;

namespace GameChangers.Tests.PlayMode {
    public sealed class StageCombatTests {
        private ObjectPooling pool;
        private StageManager stage;
        private FishData fishData;
        private MapInfo map;
        private long prevCoins;
        private RebirthData prevRebirth;
        private UnityEngine.Random.State prevRandom;

        [SetUp]
        public void CreateStage() {
            Assert.That(ObjectPooling.Instance == null, Is.True, "테스트에는 빈 씬이 필요해요.");
            prevCoins = SaveManager.Instance.Coins;
            prevRebirth = RebirthManager.Instance.Data;
            prevRandom = UnityEngine.Random.state;

            pool = new GameObject("Test Pool").AddComponent<ObjectPooling>();
            stage = new GameObject("Test Stage").AddComponent<StageManager>();
            var rebirth = ScriptableObject.CreateInstance<RebirthData>();
            rebirth.upgrades = new RebirthData.Info[(int)RebirthUpgrade.Count];
            RebirthManager.Instance.Initialize(rebirth);

            fishData = ScriptableObject.CreateInstance<FishData>();
            fishData.sardine = new FishData.Info { health = 10, reward = 5 };
            fishData.mackerel = new FishData.Info { health = 20, reward = 8 };
            fishData.tuna = new FishData.Info { health = 40, reward = 15 };
            stage.InitializeFishData(fishData);
            map = ScriptableObject.CreateInstance<MapInfo>();
            map.stageNumber = 1;
            map.fishes = new[] {
                new MapInfo.FishInMap { species = FishInfo.Species.Sardine, count = 3 },
                new MapInfo.FishInMap { species = FishInfo.Species.Mackerel, count = 2 },
                new MapInfo.FishInMap { species = FishInfo.Species.Tuna, count = 1 }
            };
        }

        [UnityTearDown]
        public IEnumerator ReleaseStage() => UniTask.ToCoroutine(async () => {
            if (stage == null) return;

            stage.Release();
            pool.ClearAll();
            Object.Destroy(stage.gameObject);
            Object.Destroy(pool.gameObject);
            Object.Destroy(fishData);
            Object.Destroy(map);
            Object.Destroy(RebirthManager.Instance.Data);
            RebirthManager.Instance.Initialize(prevRebirth);
            SaveManager.Instance.Coins = prevCoins;
            UnityEngine.Random.state = prevRandom;
            await UniTask.NextFrame();
        });

        [Test]
        public void RestoringFishClampsCountsBySpeciesAndAppliesStageMultipliers() {
            map.healthMultiplier = 2f;
            map.rewardMultiplier = 3f;
            int[] saved = { 8, -1, 1 };

            stage.SetStage(map, fishLeft: saved);

            Assert.That(stage.GetFishLeft(), Is.EqualTo(new[] { 3, 0, 1 }));
            Assert.That(saved, Is.EqualTo(new[] { 8, -1, 1 }));
            var tuna = pool.GetComponentInChildren<Tuna>();
            Assert.That(tuna.Health, Is.EqualTo(80));
            Assert.That(tuna.Reward, Is.EqualTo(45));

            stage.SetStage(map, cleared: true);
            Assert.That(stage.RemainingFishCount, Is.Zero);
            Assert.That(stage.isCleared, Is.True);
            Assert.That(stage.FindNearestFish(Vector2.zero), Is.Null);
            Assert.That(stage.FindNearestOxygenTank(new Vector2(0, 6)).position, Is.EqualTo(new Vector3(0, 6, 0)));
        }

        [Test]
        public void CapturingLastFishAwardsCoinsAndSignalsClearOnlyOnce() {
            stage.SetStage(map, fishLeft: new[] { 1, 0, 0 });
            var fish = stage.FindNearestFish(Vector2.zero);
            long coins = SaveManager.Instance.Coins;
            int clears = 0;
            stage.OnCleared += number => {
                Assert.That(number, Is.EqualTo(1));
                clears++;
            };

            stage.DamageFish(fish, 9);
            Assert.That(fish.Health, Is.EqualTo(1));
            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(coins));

            stage.DamageFish(fish, 11);
            stage.CatchFish(fish);

            Assert.That(fish.Health, Is.Zero);
            Assert.That(stage.RemainingFishCount, Is.Zero);
            Assert.That(fish.gameObject.activeSelf, Is.False);
            Assert.That(SaveManager.Instance.Coins, Is.EqualTo(coins + 5));
            Assert.That(clears, Is.EqualTo(1));
        }

        [Test]
        public void AreaDamageIncludesBoundaryAndExcludesFishOutside() {
            var fish = PlaceFish(Vector2.zero, Vector2.right * 2f, Vector2.right * 2.01f);

            stage.DamageFishInRange(Vector2.zero, 2f, 3);

            Assert.That(fish.Select(static item => item.Health), Is.EqualTo(new[] { 7, 7, 10 }));
        }

        [UnityTest]
        public IEnumerator HarpoonHonorsPierceLimitAndResetsHitsOnReuse() => UniTask.ToCoroutine(async () => {
            var fish = PlaceFish(Vector2.zero, Vector2.right, Vector2.right * 2f);
            var attacks = stage.attackManager;
            Vector2 origin = Vector2.left * 2;

            Assert.That(attacks.FireHarpoon(origin, Vector2.right, 6f, 2, 3), Is.True);
            Assert.That(attacks.FireHarpoon(origin, Vector2.right, 6f, 2, 3), Is.False);
            await UniTask.WaitUntil(() => pool.GetComponentInChildren<HarpoonProjectile>() == null)
                .Timeout(TimeSpan.FromSeconds(4));
            Assert.That(fish.Select(static item => item.Health), Is.EqualTo(new[] { 7, 7, 10 }));

            Assert.That(attacks.FireHarpoon(origin, Vector2.right, 6f, 1, 3), Is.True);
            await UniTask.WaitUntil(() => pool.GetComponentInChildren<HarpoonProjectile>() == null)
                .Timeout(TimeSpan.FromSeconds(4));
            Assert.That(fish.Select(static item => item.Health), Is.EqualTo(new[] { 4, 7, 10 }));
        });

        [UnityTest]
        public IEnumerator VortexAppliesPeriodicDamageOnlyInsideRadius() => UniTask.ToCoroutine(async () => {
            var fish = PlaceFish(Vector2.zero, Vector2.right * 3f);
            var data = new WeaponData.Info { duration = .375f, tickInterval = .125f };

            stage.attackManager.StartVortex(Vector2.zero, data, 2f, 2);
            Assert.That(fish[0].Health, Is.EqualTo(10));
            await UniTask.WaitUntil(() => fish[0].Health <= 4).Timeout(TimeSpan.FromSeconds(4));
            await UniTask.Delay(TimeSpan.FromSeconds(.15f));

            Assert.That(fish.Select(static item => item.Health), Is.EqualTo(new[] { 4, 10 }));
        });

        [UnityTest]
        public IEnumerator DisablingStageCancelsPendingVortexTicks() => UniTask.ToCoroutine(async () => {
            var fish = PlaceFish(Vector2.zero);
            var data = new WeaponData.Info { duration = .25f, tickInterval = .125f };

            stage.attackManager.StartVortex(Vector2.zero, data, 2f, 2);
            stage.enabled = false;
            await UniTask.Delay(TimeSpan.FromSeconds(.3f));

            Assert.That(fish[0].Health, Is.EqualTo(10));
        });

        private FishBase[] PlaceFish(params Vector2[] positions) {
            stage.SetStage(map, fishLeft: new[] { positions.Length, 0, 0 });
            var fish = pool.GetComponentsInChildren<FishBase>();
            Assert.That(fish.Length, Is.EqualTo(positions.Length));

            for (int i = 0; i < fish.Length; i++) {
                fish[i].transform.position = positions[i];
                fish[i].IsMovementPaused = true;
            }
            return fish;
        }
    }
}
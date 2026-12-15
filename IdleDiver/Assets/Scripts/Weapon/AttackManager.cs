using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;
using Utility;

namespace Weapon {
    public sealed class AttackManager {
        private readonly List<FishBase> vortexTargets = new List<FishBase>();   // 목록을 매번 새로 만들지 않도록 필드에 보관.
        private HarpoonProjectile harpoon;
        private CancellationTokenSource vortexCts;
        private WeaponEffect vortexEffect;

        internal StageManager stageManager { get; }
        internal HarpoonView PlayerHarpoon { private get; set; }
        internal Transform AttackRoot { get; }

        internal AttackManager(StageManager stageManager, Transform attackRoot) {
            this.stageManager = stageManager;
            AttackRoot = attackRoot;
        }

        public bool FireHarpoon(Vector2 origin, Vector2 target, float range, int maxHits, int damage) {
            if (harpoon != null) return false;

            harpoon = ObjectPooling.Instance.Get<HarpoonProjectile>(HarpoonProjectile.PoolKey, AttackRoot);
            if (harpoon == null) return false;

            Vector2 direction = (target - origin).normalized;
            if (direction == Vector2.zero) direction = Vector2.right;

            Vector2 visualOrigin = PlayerHarpoon != null ? PlayerHarpoon.Fire(direction) : origin;
            harpoon.Launch(this, origin, direction, visualOrigin, range, maxHits, damage);
            return true;
        }

        internal void ReleaseHarpoon() {
            if (harpoon == null) return;

            harpoon.ReturnToPool();
            harpoon = null;
            if (PlayerHarpoon != null) {
                PlayerHarpoon.Reload();
            }
        }

        public void StartVortex(Vector2 center, WeaponData.Info data, float radius, int damage) {
            if (vortexCts != null || data.tickInterval <= 0 || data.duration < data.tickInterval) return;

            vortexCts = new CancellationTokenSource();
            vortexEffect = WeaponEffect.Play(data.effectPrefabName, center, radius, AttackRoot);

            RunVortexAsync(center, data, radius, damage, vortexCts).Forget();
        }

        internal void StopAll() {
            if (vortexCts != null) {
                vortexCts.Cancel();
                FinishVortex();
            }

            ReleaseHarpoon();
        }

        private async UniTask RunVortexAsync(Vector2 center, WeaponData.Info data, float radius, int damage, CancellationTokenSource cancellation) {
            var token = cancellation.Token;
            double startedAt = Time.timeAsDouble;
            double endsAt = startedAt + data.duration;
            int tickCount = Mathf.FloorToInt(data.duration / data.tickInterval);
            int nextTick = 1;

            try {
                while (nextTick <= tickCount && !token.IsCancellationRequested) {
                    double elapsed = Time.timeAsDouble - startedAt;

                    stageManager.FindFishInRange(center, radius, vortexTargets);
                    foreach (var fish in vortexTargets) {
                        fish.PullTowards(center, data.pullSpeed, endsAt);
                    }

                    while (nextTick <= tickCount && elapsed >= nextTick * (double)data.tickInterval) {
                        foreach (var fish in vortexTargets) {
                            if (token.IsCancellationRequested) return;

                            if (fish.Health > 0) {
                                stageManager.DamageFish(fish, damage);
                            }
                        }
                        ++nextTick;
                    }

                    if (nextTick > tickCount) break;

                    await UniTask.NextFrame(PlayerLoopTiming.LastUpdate, token);
                }
            } finally {
                if (vortexCts == cancellation) FinishVortex();
                cancellation.Dispose();
            }
        }

        private void FinishVortex() {
            vortexCts = null;
            if (vortexEffect != null) vortexEffect.ReturnToPool();
            vortexEffect = null;
        }
    }
}
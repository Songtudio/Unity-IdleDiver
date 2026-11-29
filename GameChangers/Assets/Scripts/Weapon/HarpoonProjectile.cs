using System.Collections.Generic;
using UnityEngine;
using Utility;

namespace Weapon {
    public sealed class HarpoonProjectile : MonoBehaviour {
        public const string PoolKey = "HarpoonProjectile";
        private const float TravelSpeed = 18f;

        private readonly HashSet<FishBase> hitFish = new HashSet<FishBase>();
        private AttackManager attacks;
        private Vector2 origin;
        private Vector2 direction;
        private Vector2 visualOffset;
        private float visualBlendDistance;
        private float range;
        private float distanceTravelled;
        private int maxHits;
        private int damage;

        public void Launch(AttackManager attacks, Vector2 origin, Vector2 direction, Vector2 visualOrigin, float range, int maxHits, int damage) {
            this.attacks = attacks;
            this.origin = origin;
            this.range = range;
            this.maxHits = maxHits;
            this.damage = damage;
            distanceTravelled = 0f;
            hitFish.Clear();
            this.direction = direction;
            visualOffset = visualOrigin - origin;
            visualBlendDistance = 2f * visualOffset.magnitude + .1f;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation(visualOrigin, Quaternion.Euler(0f, 0f, angle));
        }

        private void Update() {
            float nextDistance = Mathf.Min(range, distanceTravelled + TravelSpeed * Time.deltaTime);
            Vector2 segmentStart = origin + direction * distanceTravelled;
            float segmentLength = nextDistance - distanceTravelled;

            // 관통 처리
            while (hitFish.Count < maxHits) {
                var fish = attacks.stageManager.FindFirstFishOnSegment(segmentStart, direction, segmentLength, hitFish);
                if (fish == null) break;

                hitFish.Add(fish);
                attacks.stageManager.DamageFish(fish, damage);
            }

            distanceTravelled = nextDistance;
            // 총구에서 출발한 작살의 표시 위치를 실제 충돌 판정 경로에 서서히 맞춤.
            float offsetWeight = 1f - Mathf.Clamp01(distanceTravelled / visualBlendDistance);
            transform.position = origin + direction * distanceTravelled + visualOffset * offsetWeight;

            if (hitFish.Count >= maxHits || distanceTravelled >= range) {
                attacks.ReleaseHarpoon();
            }
        }

        internal void ReturnToPool() {
            attacks = null;
            hitFish.Clear();
            var pool = ObjectPooling.Instance;
            if (pool != null) {
                pool.TryAbandon(PoolKey, gameObject);
            } else {
                gameObject.SetActive(false);
            }
        }
    }
}
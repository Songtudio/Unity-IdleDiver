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
        private float range;
        private float distanceTravelled;
        private int maxHits;
        private int damage;

        public void Launch(AttackManager attacks, Vector2 origin, Vector2 target, float range, int maxHits, int damage) {
            this.attacks = attacks;
            this.origin = origin;
            this.range = range;
            this.maxHits = maxHits;
            this.damage = damage;
            distanceTravelled = 0f;
            hitFish.Clear();
            direction = (target - origin).normalized;
            if (direction == Vector2.zero) direction = Vector2.right;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation(origin, Quaternion.Euler(0f, 0f, angle));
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
            transform.position = origin + direction * distanceTravelled;

            if (hitFish.Count >= maxHits || distanceTravelled >= range) {
                attacks.ReleaseHarpoon();
            }
        }

        internal void ReturnToPool() {
            attacks = null;
            ObjectPooling.Instance.TryAbandon(PoolKey, gameObject);
        }
    }
}
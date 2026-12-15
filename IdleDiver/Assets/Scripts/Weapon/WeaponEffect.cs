using Common;
using DG.Tweening;
using UnityEngine;
using Utility;

namespace Weapon {
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class WeaponEffect : CommonPooledEffect {
        [SerializeField] private float duration = .45f;
        [SerializeField] private float rotationSpeed;

        private SpriteRenderer spriteRenderer;
        private Color color;

        private void Awake() {
            spriteRenderer = GetComponent<SpriteRenderer>();
            color = spriteRenderer.color;
        }

        public static WeaponEffect Play(string prefabName, Vector2 center, float radius, Transform parent) {
            if (string.IsNullOrEmpty(prefabName)) return null;

            var effect = ObjectPooling.Instance.Get<WeaponEffect>(prefabName, parent);
            if (effect == null) return null;

            effect.BeginEffect(prefabName);
            effect.transform.SetPositionAndRotation(center, Quaternion.identity);
            float scale = radius * 2f / effect.spriteRenderer.sprite.bounds.size.x;
            effect.transform.localScale = new Vector3(scale, scale, 1f);
            effect.spriteRenderer.color = effect.color;
            effect.PlayAnimation();
            return effect;
        }

        private void PlayAnimation() {
            if (rotationSpeed != 0f) {
                float rotation = 360f * Mathf.Sign(rotationSpeed);
                transform.DOLocalRotate(new Vector3(0f, 0f, rotation), 360f / Mathf.Abs(rotationSpeed), RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart).SetTarget(this);
            }

            if (duration > 0f) {
                spriteRenderer.DOFade(0f, duration).SetEase(Ease.Linear).SetTarget(this).OnComplete(ReturnToPool);
            }
        }

        protected override void OnDisable() {
            DOTween.Kill(this);
            base.OnDisable();
        }
    }
}
using Common;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Utility;

namespace Fish {
    public sealed class FishCoinEffect : CommonPooledEffect {
        [SerializeField] private TextMeshPro text;
        [SerializeField] private SpriteRenderer coinIcon;

        private const float IconGap = .08f;
        private const float StartHeight = .6f;
        private const float Rise = 1.05f;
        private const float Duration = .72f;
        private const float FadeDelay = .28f;

        internal static void Play(Vector3 position, int reward, Transform parent) {
            var effect = ObjectPooling.Instance.Get<FishCoinEffect>(nameof(FishCoinEffect), parent);
            if (effect == null) return;

            effect.BeginEffect(nameof(FishCoinEffect));
            effect.transform.position = position + Vector3.up * StartHeight;
            effect.text.text = $"+{reward}";
            effect.SetAlpha(1f);
            effect.text.ForceMeshUpdate();

            var bounds = effect.text.textBounds;
            var iconTransform = effect.coinIcon.transform;
            float iconHalfWidth = effect.coinIcon.sprite.bounds.extents.x * iconTransform.localScale.x;
            iconTransform.localPosition = new Vector3(bounds.min.x - iconHalfWidth - IconGap, bounds.center.y, 0f);

            DOTween.Sequence().SetTarget(effect)
                .Append(effect.transform.DOMoveY(effect.transform.position.y + Rise, Duration).SetEase(Ease.OutQuad))
                .Insert(FadeDelay, DOTween.To(() => effect.text.alpha, effect.SetAlpha, 0f, Duration - FadeDelay))
                .OnComplete(effect.ReturnToPool);
        }

        private void SetAlpha(float alpha) {
            text.alpha = alpha;
            var color = coinIcon.color;
            color.a = alpha;
            coinIcon.color = color;
        }

        protected override void OnDisable() {
            DOTween.Kill(this);
            base.OnDisable();
        }
    }
}
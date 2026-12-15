using System;
using DG.Tweening;
using DG.Tweening.Core;
using TMPro;

namespace UI {
    /// <summary>숫자 텍스트가 증가할 때만 DOTween으로 올라가게 하고, 감소할 때는 즉시 반영함.</summary>
    public sealed class CountTextTweener {
        private const float Duration = .3f;

        private readonly TMP_Text text;
        private readonly Func<long, string> format;
        private readonly DOGetter<long> getter;
        private readonly DOSetter<long> setter;
        private Tween tween;
        private long shown;
        private long target;
        private bool hasValue;

        public CountTextTweener(TMP_Text text, Func<long, string> format) {
            this.text = text;
            this.format = format;
            getter = () => shown;
            setter = value => {
                shown = value;
                this.text.text = this.format(value);
            };
        }

        public void Set(long value) {
            if (hasValue && value == target) return;

            bool isIncrease = hasValue && value > target;
            target = value;
            if (!isIncrease) {
                Show(value);
                return;
            }

            tween?.Kill();
            tween = DOTween.To(getter, setter, value, Duration).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(text.gameObject);
        }

        public void Kill() {
            tween?.Kill();
            tween = null;
            hasValue = false;
        }

        private void Show(long value) {
            tween?.Kill();
            tween = null;
            hasValue = true;
            shown = value;
            text.text = format(value);
        }
    }
}

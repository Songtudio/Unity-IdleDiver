using DG.Tweening;
using UnityEngine;

namespace Weapon {
    public sealed class HarpoonView : MonoBehaviour {
        [SerializeField] private SpriteRenderer visual;

        private const float BarrelEnd = .576f;
        private const float BarrelHeight = .61f;
        private const float RecoilDistance = .35f;
        private const float RecoilAngle = 16f;
        private const float RecoilTime = .26f;

        private Sprite loaded;
        private Sprite unloaded;
        private Vector3 restPosition;
        private Quaternion restRotation;
        private Quaternion restVisualRotation;
        private Vector2 muzzle;
        private bool restFlipY;

        private void Awake() {
            loaded = visual.sprite;
            restPosition = visual.transform.localPosition;
            restRotation = transform.localRotation;
            restVisualRotation = visual.transform.localRotation;
            restFlipY = visual.flipY;

            // 장전 상태 스프라이트에는 작살총과 작살이 함께 들어 있음.
            var barrelRect = loaded.rect;
            barrelRect.width *= BarrelEnd;
            Vector2 pivot = loaded.pivot;
            unloaded = Sprite.Create(loaded.texture, barrelRect, pivot / barrelRect.size, loaded.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            muzzle = new Vector2(barrelRect.width - pivot.x, barrelRect.height * BarrelHeight - pivot.y) / loaded.pixelsPerUnit;
        }

        internal Vector2 Fire(Vector2 direction) {
            Vector2 localDirection = transform.parent.InverseTransformVector(direction);
            float angle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            visual.flipY = restFlipY ^ (localDirection.x < 0f);

            DOTween.Kill(this);
            var spriteTransform = visual.transform;
            spriteTransform.SetLocalPositionAndRotation(restPosition, restVisualRotation);
            Vector2 origin = spriteTransform.TransformPoint(new Vector2(muzzle.x, visual.flipY ? -muzzle.y : muzzle.y));
            visual.sprite = unloaded;

            float kick = visual.flipY ? -RecoilAngle : RecoilAngle;
            spriteTransform.SetLocalPositionAndRotation(restPosition + Vector3.left * RecoilDistance,
                restVisualRotation * Quaternion.Euler(0f, 0f, kick));
            spriteTransform.DOLocalMove(restPosition, RecoilTime).SetEase(Ease.OutQuad).SetTarget(this);
            spriteTransform.DOLocalRotateQuaternion(restVisualRotation, RecoilTime).SetEase(Ease.OutQuad).SetTarget(this);
            return origin;
        }

        internal void Reload() {
            visual.sprite = loaded;
            visual.flipY = restFlipY;
            transform.localRotation = restRotation;
        }

        private void OnDisable() {
            DOTween.Kill(this);
            visual.transform.SetLocalPositionAndRotation(restPosition, restVisualRotation);
            Reload();
        }

        private void OnDestroy() {
            Destroy(unloaded);
        }
    }
}
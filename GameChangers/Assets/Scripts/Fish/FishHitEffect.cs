using Common;
using UnityEngine;
using Utility;

namespace Fish {
    public sealed class FishHitEffect : CommonPooledEffect {
        [SerializeField] private ParticleSystem particles;

        internal static void Play(Vector3 position, Transform parent) {
            var effect = ObjectPooling.Instance.Get<FishHitEffect>(nameof(FishHitEffect), parent);
            if (effect == null) return;

            effect.BeginEffect(nameof(FishHitEffect));
            effect.transform.position = position;
            var main = effect.particles.main;
            main.stopAction = ParticleSystemStopAction.Callback;
            effect.particles.Play();
        }

        private void OnParticleSystemStopped() {
            if (isActiveAndEnabled && !particles.IsAlive()) {
                ReturnToPool();
            }
        }

        protected override void OnDisable() {
            var main = particles.main;
            main.stopAction = ParticleSystemStopAction.None;
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            base.OnDisable();
        }
    }
}
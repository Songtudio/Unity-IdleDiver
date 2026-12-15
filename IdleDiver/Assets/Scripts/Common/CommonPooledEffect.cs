using Cysharp.Threading.Tasks;
using UnityEngine;
using Utility;

namespace Common {
    public abstract class CommonPooledEffect : MonoBehaviour {
        private string poolKey;
        private bool isInUse;

        protected void BeginEffect(string key) {
            poolKey = key;
            enabled = true;
            isInUse = true;
        }

        public void ReturnToPool() {
            if (!isInUse) return;

            isInUse = false;
            var pool = ObjectPooling.Instance;
            if (pool != null) {
                pool.TryAbandon(poolKey, gameObject);
            }
        }

        protected virtual void OnDisable() {
            if (!isInUse) return;

            isInUse = false;
            ReturnAfterDisableAsync().Forget();
        }

        private async UniTask ReturnAfterDisableAsync() {
            if (await UniTask.NextFrame(cancellationToken: destroyCancellationToken).SuppressCancellationThrow()) return;

            var pool = ObjectPooling.Instance;
            if (isInUse || pool == null || transform.parent == pool.transform) return;

            // 풀은 활성 상태만 반환받으므로 비활성화가 끝난 뒤 반환 직전에만 켬.
            if (!gameObject.activeSelf) {
                gameObject.SetActive(true);
            }
            pool.TryAbandon(poolKey, gameObject);
        }
    }
}
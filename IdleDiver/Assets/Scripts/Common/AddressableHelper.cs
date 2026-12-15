using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace Common {
    public static class AddressableHelper {
        internal static async UniTask<AsyncOperationHandle<T>> LoadAsync<T>(string address, CancellationToken token) where T : Object {
            token.ThrowIfCancellationRequested();
            var handle = Addressables.LoadAssetAsync<T>(address);
            try {
                // 취소 후 도착하는 완료 콜백이 다음 요청에 전달되지 않도록 핸들의 상태를 직접 확인함.
                if (!handle.IsDone) {
                    await UniTask.WaitUntil(() => handle.IsDone, cancellationToken: token);
                }
                token.ThrowIfCancellationRequested();
                if (handle.Status != AsyncOperationStatus.Succeeded || handle.Result == null) {
                    throw new InvalidOperationException($"Addressable 에셋을 불러오지 못했어요. {address}", handle.OperationException);
                }
                return handle;
            } catch {
                Release(ref handle);
                throw;
            }
        }

        internal static void Release<T>(ref AsyncOperationHandle<T> handle) {
            var previous = handle;
            handle = default;
            if (previous.IsValid()) {
                Addressables.Release(previous);
            }
        }
    }
}
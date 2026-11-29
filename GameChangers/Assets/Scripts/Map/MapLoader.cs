using System;
using System.Threading;
using Common;
using Cysharp.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Map {
    internal sealed class MapLoader {
        private AsyncOperationHandle<MapInfo> current;

        internal async UniTask ApplyAsync(int stageNumber, Action<MapInfo> apply, CancellationToken token) {
            var next = await AddressableHelper.LoadAsync<MapInfo>($"Assets/Scriptable Objects/Map_{stageNumber}.asset", token);
            try {
                if (next.Result.stageNumber != stageNumber) {
                    throw new InvalidOperationException($"불러온 맵의 스테이지 번호가 달라요. {stageNumber}");
                }

                apply(next.Result);
                AddressableHelper.Release(ref current);
                current = next;
                next = default;
            } finally {
                AddressableHelper.Release(ref next);
            }
        }

        internal void Release() {
            AddressableHelper.Release(ref current);
        }
    }
}
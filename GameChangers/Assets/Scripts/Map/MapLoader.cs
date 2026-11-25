using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Map {
    public class MapLoader {
        private static MapLoader instance;
        public static MapLoader Instance => instance;
        
        public MapInfo CurMap { get; private set; }

        public async UniTask LoadMapAsync(int stageNumber) {
            var handle = Addressables.LoadAssetAsync<MapInfo>($"Map_{stageNumber}");
            var res = await handle.ToUniTask();

            if (handle.Status == AsyncOperationStatus.Succeeded) {
                CurMap = res;
            } else {
                Debug.LogError($"MapManager.LoadMapAsync::failed to load ModeInfo/{handle.Status}/{handle.OperationException}");
            }
        }
    }
}
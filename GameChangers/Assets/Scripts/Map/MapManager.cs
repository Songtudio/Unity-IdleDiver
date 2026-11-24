using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Map {
    public class MapManager {
        private static MapManager instance;
        public static MapManager Instance => instance ??= new MapManager();
        
        public MapInfo CurMap { get; private set; }

        public async UniTask LoadMapAsync(int levelNumber) {
            var handle = Addressables.LoadAssetAsync<MapInfo>($"Map_{levelNumber}");
            var res = await handle.ToUniTask();

            if (handle.Status == AsyncOperationStatus.Succeeded) {
                CurMap = res;
            } else {
                Debug.LogError($"MapManager.LoadMapAsync::failed to load ModeInfo/{handle.Status}/{handle.OperationException}");
            }
        }
    }
}
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Map {
    public class MapLoader {
        public static MapLoader Instance { get; } = new MapLoader();
        
        public MapInfo CurMap { get; private set; }
        
        private MapLoader() { }

        public async UniTask LoadMapAsync(int stageNumber) {
            var handle = Addressables.LoadAssetAsync<MapInfo>($"Assets/Scriptable Objects/Map_{stageNumber}.asset");
            var res = await handle.ToUniTask();

            if (handle.Status == AsyncOperationStatus.Succeeded) {
                CurMap = res;
            } else {
                Debug.LogError($"MapManager.LoadMapAsync::failed to load ModeInfo/{handle.Status}/{handle.OperationException}");
            }
        }
    }
}
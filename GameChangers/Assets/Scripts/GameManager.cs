using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;

    public async UniTask InitializeAsync() {
        await SaveManager.Instance.LoadAsync();
        
        await MapLoader.Instance.LoadMapAsync(SaveManager.Instance.SaveData.currentStage);

        stageManager.SetStage(MapLoader.Instance.CurMap);
    }
}

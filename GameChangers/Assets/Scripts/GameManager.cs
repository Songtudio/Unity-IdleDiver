using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;

    private int curStageNumber;

    public async UniTask Initialize() {
        // Load Saved Info
    }

    public async UniTask SetMapAsync() {
        await MapLoader.Instance.LoadMapAsync(curStageNumber);
    }
}

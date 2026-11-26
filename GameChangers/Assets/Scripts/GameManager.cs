using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;
    private PlayerFSM playerFsm;

    private void Start() {
        PlayerFSM.BreatheCompleted += OnBreatheCompleted;
    }

    private void OnDestroy() {
        PlayerFSM.BreatheCompleted -= OnBreatheCompleted;
    }

    public async UniTask InitializeAsync() {
        await SaveManager.Instance.LoadAsync();
        
        await MapLoader.Instance.LoadMapAsync(SaveManager.Instance.SaveData.currentStage);

        stageManager.SetStage(MapLoader.Instance.CurMap);
    }

    public void InitializePlayer(PlayerFSM player) {
        if (player == null) {
            Debug.LogError("GameManager.InitializePlayer::player is null");
            return;
        }

        playerFsm = player;
        playerFsm.Initialize(stageManager);
    }

    private void OnBreatheCompleted() {
        if (stageManager.isCleared) {
            stageManager.MoveToNextStage();
        }
    }
}
using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;
    public StageManager CurrentStageManager => stageManager;
    private PlayerFSM playerFsm;
    private bool isProcessingClear;

    private void Start() {
        PlayerFSM.BreatheCompleted += OnBreatheCompleted;
    }

    private void OnDestroy() {
        PlayerFSM.BreatheCompleted -= OnBreatheCompleted;
    }

    public async UniTask InitializeAsync() {
        WeaponManager.Instance.Initialize();

        await SaveManager.Instance.LoadAsync();
        
        await MapLoader.Instance.LoadMapAsync(SaveManager.Instance.SaveData.currentStage);

        stageManager.SetStage(MapLoader.Instance.CurMap);
        isProcessingClear = false;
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
        if (stageManager.isCleared && !isProcessingClear) {
            isProcessingClear = true;
            MoveToNextStage().Forget();
        }
    }

    private async UniTask MoveToNextStage() {
        ++SaveManager.Instance.SaveData.currentStage;

        await MapLoader.Instance.LoadMapAsync(SaveManager.Instance.SaveData.currentStage);

        stageManager.SetStage(MapLoader.Instance.CurMap);

        isProcessingClear = false;
    }
}
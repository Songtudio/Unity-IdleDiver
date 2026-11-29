using Cysharp.Threading.Tasks;
using Map;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utility;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;
    public StageManager CurrentStageManager => stageManager;

    private PlayerFSM playerFsm;
    private Vector3 playerSpawnPosition;
    private bool isChangingStage;
    private bool isInitialized;
    private bool isResetting;

    private void Start() {
        PlayerFSM.BreatheCompleted += OnBreatheCompleted;
        stageManager.OnCleared += OnStageOnCleared;
    }

    private void OnDestroy() {
        PlayerFSM.BreatheCompleted -= OnBreatheCompleted;
        stageManager.OnCleared -= OnStageOnCleared;
    }

    private void OnApplicationPause(bool paused) {
        if (!paused || !isInitialized) return;

        SaveProgress();
    }

    public async UniTask InitializeAsync() {
        isInitialized = false;
        WeaponManager.Instance.Initialize();
        RebirthManager.Instance.Initialize();

        await SaveManager.Instance.LoadAsync();

        var save = SaveManager.Instance.SaveData;
        await MapLoader.Instance.LoadMapAsync(save.currentStage);

        var map = MapLoader.Instance.CurMap;
        if (map != null && map.stageNumber == save.currentStage) {
            stageManager.SetStage(map, save.highestClearedStage >= save.currentStage, save.fishLeft);
            isInitialized = true;
        }
    }

    public void InitializePlayer(PlayerFSM player) {
        if (player == null) {
            Debug.LogError("GameManager.InitializePlayer::player is null");
            return;
        }

        playerFsm = player;
        playerSpawnPosition = player.transform.position;
        playerFsm.Initialize(stageManager);
    }

    private void OnStageOnCleared(int stage) {
        var saveData = SaveManager.Instance.SaveData;
        if (saveData.highestClearedStage >= stage) return;

        saveData.highestClearedStage = stage;
        SaveProgress();
    }

    internal void SaveProgress() {
        SaveManager.Instance.SaveData.fishLeft = stageManager.GetFishLeft();
        SaveManager.Instance.Save();
    }

    private void OnBreatheCompleted() {
        if (stageManager.isCleared && stageManager.StageNumber < StageManager.MaxStage && !isChangingStage && !isResetting) {
            MoveToNextStageAsync().Forget();
        }
    }

    private async UniTask MoveToNextStageAsync() {
        isChangingStage = true;
        try {
            int nextStageNumber = stageManager.StageNumber + 1;
            await MapLoader.Instance.LoadMapAsync(nextStageNumber);

            var map = MapLoader.Instance.CurMap;
            if (map == null || map.stageNumber != nextStageNumber) return;

            SaveManager.Instance.SaveData.currentStage = nextStageNumber;
            stageManager.SetStage(map);
        } finally {
            isChangingStage = false;
        }
    }

    internal async UniTask<bool> TryRestartRunAsync() {
        if (RebirthManager.Instance.PendingReward == 0 || isChangingStage || isResetting) return false;

        isChangingStage = true;
        try {
            await MapLoader.Instance.LoadMapAsync(1);
            var map = MapLoader.Instance.CurMap;
            if (map == null || map.stageNumber != 1) return false;

            SaveManager.Instance.ResetRun(RebirthManager.Instance.PendingReward);
            playerFsm.transform.position = playerSpawnPosition;
            playerFsm.Initialize(stageManager);
            stageManager.SetStage(map);
            return true;
        } finally {
            isChangingStage = false;
        }
    }

    internal async UniTask ResetDataAsync() {
        if (!isInitialized || isResetting) return;

        isResetting = true;
        try {
            if (isChangingStage) {
                await UniTask.WaitUntil(() => !isChangingStage, cancellationToken: destroyCancellationToken);
            }
            SaveManager.Instance.ResetData();
        } catch {
            isResetting = false;
            throw;
        }

        isInitialized = false;
        playerFsm.enabled = false;
        stageManager.Release();

        ObjectPooling.Instance.ClearAll();
        Destroy(ObjectPooling.Instance.gameObject);
        Destroy(gameObject);

        await UniTask.NextFrame();
        await SceneManager.LoadSceneAsync("Splash").ToUniTask();
    }
}
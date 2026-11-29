using System;
using System.Threading;
using Common;
using Cysharp.Threading.Tasks;
using Fish;
using Map;
using Popup;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using Utility;
using Weapon;

public class GameManager : SingletonMonoBehaviour<GameManager> {
    [SerializeField] private StageManager stageManager;
    public StageManager CurrentStageManager => stageManager;

    private readonly MapLoader mapLoader = new MapLoader();
    private AsyncOperationHandle<WeaponData> weaponData;
    private AsyncOperationHandle<UnlockData> unlockData;
    private AsyncOperationHandle<RebirthData> rebirthData;
    private AsyncOperationHandle<FishData> fishData;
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
        mapLoader.Release();
        ReleaseBalanceData();
    }

    private void OnApplicationPause(bool paused) {
        if (!paused || !isInitialized) return;

        SaveProgress();
    }

    public async UniTask InitializeAsync(CancellationToken cancellationToken = default) {
        if (isInitialized) return;
        if (isChangingStage) throw new InvalidOperationException("게임 초기화가 이미 진행 중이에요.");

        using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, destroyCancellationToken);
        var token = lifetime.Token;
        isChangingStage = true;
        try {
            weaponData = await AddressableHelper.LoadAsync<WeaponData>(nameof(WeaponData), token);
            unlockData = await AddressableHelper.LoadAsync<UnlockData>(nameof(UnlockData), token);
            rebirthData = await AddressableHelper.LoadAsync<RebirthData>(nameof(RebirthData), token);
            fishData = await AddressableHelper.LoadAsync<FishData>(nameof(FishData), token);
            WeaponManager.Instance.Initialize(weaponData.Result, unlockData.Result);
            RebirthManager.Instance.Initialize(rebirthData.Result);
            stageManager.InitializeFishData(fishData.Result);

            await SaveManager.Instance.LoadAsync(token);
            var save = SaveManager.Instance.SaveData;
            await mapLoader.ApplyAsync(save.currentStage,
                map => stageManager.SetStage(map, save.highestClearedStage >= save.currentStage, save.fishLeft), token);
            isInitialized = true;
        } catch {
            ReleaseBalanceData();
            throw;
        } finally {
            isChangingStage = false;
        }
    }

    private void ReleaseBalanceData() {
        AddressableHelper.Release(ref fishData);
        AddressableHelper.Release(ref rebirthData);
        AddressableHelper.Release(ref unlockData);
        AddressableHelper.Release(ref weaponData);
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
        if (isInitialized && stageManager.isCleared && stageManager.StageNumber < StageManager.MaxStage && !isChangingStage && !isResetting) {
            MoveToNextStageAsync().Forget();
        }
    }

    private async UniTask MoveToNextStageAsync() {
        isChangingStage = true;
        try {
            int nextStageNumber = stageManager.StageNumber + 1;
            await mapLoader.ApplyAsync(nextStageNumber, map => {
                stageManager.SetStage(map);
                SaveManager.Instance.SaveData.currentStage = nextStageNumber;
            }, destroyCancellationToken);
        } finally {
            isChangingStage = false;
        }
    }

    internal async UniTask<bool> TryRestartRunAsync() {
        if (!isInitialized || RebirthManager.Instance.PendingReward == 0 || isChangingStage || isResetting) return false;

        isChangingStage = true;
        try {
            await mapLoader.ApplyAsync(1, map => {
                SaveManager.Instance.ResetRun(RebirthManager.Instance.PendingReward);
                playerFsm.transform.position = playerSpawnPosition;
                playerFsm.Initialize(stageManager);
                stageManager.SetStage(map);
            }, destroyCancellationToken);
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
        PopupManager.Instance.CloseAll();
        foreach (var root in playerFsm.gameObject.scene.GetRootGameObjects()) {
            root.SetActive(false);
        }
        stageManager.Release();

        ObjectPooling.Instance.ClearAll();
        Destroy(ObjectPooling.Instance.gameObject);
        Destroy(gameObject);

        // 새 Splash가 싱글턴을 만들기 전에 기존 인스턴스의 파괴가 끝나도록 기다림.
        await UniTask.NextFrame();
        await SceneManager.LoadSceneAsync("Splash").ToUniTask();
    }
}
using System;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Player;
using UnityEngine;

public class SaveManager {
    public static SaveManager Instance { get; } = new SaveManager();
    public event Action CoinsChanged;
    public event Action RunReset;

    private readonly string saveFilePath;

    private SaveManager() { }

    internal SaveManager(string saveFilePath) {
        this.saveFilePath = saveFilePath;
    }

    public PlayerSaveData SaveData { get; private set; } = new PlayerSaveData {
        currentStage = 1
    };

    public long Coins {
        get => SaveData.coins;
        set {
            SaveData.coins = value;
            CoinsChanged?.Invoke();
        }
    }

    private string SaveFilePath => saveFilePath ?? Path.Combine(Application.persistentDataPath, "save.json");

    public async UniTask LoadAsync(CancellationToken token = default) {
        var data = new PlayerSaveData { currentStage = 1 };
        if (File.Exists(SaveFilePath)) {
            string json = await File.ReadAllTextAsync(SaveFilePath, token).AsUniTask();
            data = JsonUtility.FromJson<PlayerSaveData>(json)
                ?? throw new InvalidDataException("저장 데이터를 읽을 수 없어요.");
        }

        token.ThrowIfCancellationRequested();
        data.rebirth ??= new RebirthSaveData();
        int levelCount = (int)RebirthUpgrade.Count;
        if (data.rebirth.levels == null || data.rebirth.levels.Length != levelCount) {
            Array.Resize(ref data.rebirth.levels, levelCount);
        }

        WeaponManager.Instance.Restore(data.equipment);
        SaveData = data;
        CoinsChanged?.Invoke();
    }

    public void Save() {
        SaveData.equipment = WeaponManager.Instance.Capture();
        Write(SaveData);
    }

    internal void ResetData() {
        Write(new PlayerSaveData { currentStage = 1 });
    }

    public void ResetRun(int reward) {
        var newRun = new PlayerSaveData {
            currentStage = 1,
            rebirthCount = SaveData.rebirthCount + 1,
            rebirth = new RebirthSaveData {
                coins = SaveData.rebirth.coins + reward,
                levels = SaveData.rebirth.levels
            }
        };
        Write(newRun);
        SaveData = newRun;
        WeaponManager.Instance.Restore(newRun.equipment);
        CoinsChanged?.Invoke();
        RunReset?.Invoke();
    }

    private void Write(PlayerSaveData data) {
        Directory.CreateDirectory(Path.GetDirectoryName(SaveFilePath));
        File.WriteAllText(SaveFilePath, JsonUtility.ToJson(data));
    }
}
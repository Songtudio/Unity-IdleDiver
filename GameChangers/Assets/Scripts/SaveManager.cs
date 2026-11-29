using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Player;
using UnityEngine;

public class SaveManager {
    public static SaveManager Instance { get; } = new SaveManager();
    public event Action CoinsChanged;

    private SaveManager() { }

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

    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public async UniTask LoadAsync() {
        if (File.Exists(SaveFilePath)) {
            string json = await File.ReadAllTextAsync(SaveFilePath).AsUniTask();
            SaveData = JsonUtility.FromJson<PlayerSaveData>(json);
        }
        WeaponManager.Instance.Restore(SaveData.equipment);
        CoinsChanged?.Invoke();
    }

    public async UniTask SaveAsync() {
        SaveData.equipment = WeaponManager.Instance.Capture();
        Directory.CreateDirectory(Application.persistentDataPath);
        string json = JsonUtility.ToJson(SaveData);
        await File.WriteAllTextAsync(SaveFilePath, json).AsUniTask();
    }
}
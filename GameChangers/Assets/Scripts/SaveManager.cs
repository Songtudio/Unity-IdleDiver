using System.IO;
using Cysharp.Threading.Tasks;
using Map;
using Player;
using UnityEngine;

public class SaveManager {
    public static SaveManager Instance { get; } = new SaveManager();
    
    public PlayerSaveData SaveData { get; private set; } = new PlayerSaveData {
        version = 1,
        currentStage = 1
    };

    private static string SaveFilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public async UniTask LoadAsync() {
        if (File.Exists(SaveFilePath)) {
            string json = await File.ReadAllTextAsync(SaveFilePath);
            SaveData = JsonUtility.FromJson<PlayerSaveData>(json);
        }
    }

    public async UniTask SaveAsync() {
        Directory.CreateDirectory(Application.persistentDataPath);
        string json = JsonUtility.ToJson(SaveData);
        await File.WriteAllTextAsync(SaveFilePath, json);
    }
}
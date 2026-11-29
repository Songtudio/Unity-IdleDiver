using System.IO;
using Player;
using UnityEditor;
using UnityEngine;

public static class SaveDataMenu {
    private const string MenuPath = "Tools/GameChangers/Reset Save Data";

    [MenuItem(MenuPath)]
    private static void ResetSaveData() {
        var data = new PlayerSaveData { currentStage = 1 };
        data.equipment.Add(new EquipmentSaveData {
            type = WeaponManager.WeaponType.Harpoon,
            upgradeLevel = 1
        });

        Directory.CreateDirectory(Application.persistentDataPath);
        string path = Path.Combine(Application.persistentDataPath, "save.json");
        File.WriteAllText(path, JsonUtility.ToJson(data));
        Debug.Log($"Save data reset: {path}");
    }

    [MenuItem(MenuPath, true)]
    private static bool CanResetSaveData() => !EditorApplication.isPlayingOrWillChangePlaymode;
}
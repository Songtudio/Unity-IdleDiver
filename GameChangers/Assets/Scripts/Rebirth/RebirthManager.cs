using Cysharp.Threading.Tasks;

public class RebirthManager {
    public static RebirthManager Instance { get; } = new RebirthManager();
    private RebirthManager() { }

    public RebirthData Data { get; private set; }
    public int Pearls => SaveManager.Instance.SaveData.rebirth.coins;
    public int MaxLevel => Data.upgradeCosts.Length;

    public int PendingReward {
        get {
            int stage = SaveManager.Instance.SaveData.highestClearedStage;
            return stage > 0 && stage <= Data.stageRewards.Length ? Data.stageRewards[stage - 1] : 0;
        }
    }

    internal void Initialize(RebirthData data) {
        Data = data;
    }

    public int GetLevel(RebirthUpgrade type) => SaveManager.Instance.SaveData.rebirth.levels[(int)type];

    public int GetUpgradeCost(RebirthUpgrade type) {
        int level = GetLevel(type);
        return level < MaxLevel ? Data.upgradeCosts[level] : 0;
    }

    public bool TryUpgrade(RebirthUpgrade type) {
        int cost = GetUpgradeCost(type);
        var rebirth = SaveManager.Instance.SaveData.rebirth;
        if (cost == 0 || rebirth.coins < cost) return false;

        rebirth.levels[(int)type]++;
        rebirth.coins -= cost;
        try {
            GameManager.Instance.SaveProgress();
        } catch {
            rebirth.levels[(int)type]--;
            rebirth.coins += cost;
            throw;
        }
        return true;
    }

    public UniTask<bool> TryRebirthAsync() => GameManager.Instance.TryRestartRunAsync();
}
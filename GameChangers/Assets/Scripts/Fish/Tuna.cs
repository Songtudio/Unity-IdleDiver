using Fish;

public class Tuna : FishBase {
    public override FishData.Info GetBaseStats(FishData data) => data.tuna;
}
using Gallop.CutIn.Cutt;

public static class GachaPreviewConditions
{
    // CutInOwnerGacha.OnCheckPrefabTimeline0x46FE450 returns at the FIRST populated
    // condition. These fields are an ordered choice, not a conjunction of filters.
    public static bool Matches(TimelineKeyEffectDataList key, GachaPreviewRequest request, int resultIndex)
    {
        if (key == null || request == null) return false;
        if (request.IsStandaloneCutIn) return true;
        if (key.GachaConditionCorridorDoor != 0)
            return (key.GachaConditionCorridorDoor & (1 << request.CorridorVariant)) != 0;
        if (key.GachaConditionGate != 0)
            return (key.GachaConditionGate & (1 << request.GateVariant)) != 0;
        if (key.GachaConditionDoor != 0)
        {
            int index = key.GachaConditionDoorIndex >= 0 ? key.GachaConditionDoorIndex : resultIndex;
            return index >= 0 && index < request.DrawCount
                && (key.GachaConditionDoor & (1 << request.InitialDoorRarities[index])) != 0;
        }
        if (key.GachaConditionChara != 0)
        {
            int index = key.GachaConditionCharaIndex >= 0 ? key.GachaConditionCharaIndex : resultIndex;
            return index >= 0 && index < request.DrawCount
                && (key.GachaConditionChara & (1 << (System.Math.Min(request.Results[index].Rarity, 3) - 1))) != 0;
        }
        return key.GachaConditionAlbumPageIndex <= 0 || resultIndex == key.GachaConditionAlbumPageIndex - 1;
    }
}

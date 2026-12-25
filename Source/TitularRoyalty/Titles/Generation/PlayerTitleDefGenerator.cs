using HarmonyLib;

namespace TitularRoyalty.Titles.Generation;

/// <summary>Registers the permanent player title slots during implied def generation.</summary>
[HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PreResolve))]
internal static class PlayerTitleDefGenerator
{
    /// <summary>Creates the pool before cross-reference resolution and reapplies designs after hot reload.</summary>
    private static void Postfix(bool hotReload)
    {
        if (!ModsConfig.RoyaltyActive) return;
        for (int i = 1; i <= TitlePool.Capacity; i++)
        {
            var title = new PlayerTitleDef
            {
                defName = TitlePool.GetDefName(i), modContentPack = LoadedModManager.GetMod<TitularRoyaltyMod>().Content,
                changeHeirQuestPoints = 1000, awardWorkerClass = typeof(RoyalTitleAwardWorker_Instant)
            };
            title.Reset();
            DefGenerator.AddImpliedDef<RoyalTitleDef>(title, hotReload);
        }
        if (hotReload) LongEventHandler.ExecuteWhenFinished(() => Find.PlayerTitles?.ApplyChanges());
    }
}

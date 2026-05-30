using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.PruningTime
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.PruningTime)]
    [HarmonyPatch(typeof(CompTreeConnection))]
    [HarmonyPatch(nameof(CompTreeConnection.ShouldBePrunedNow))]
    public static class Patch_CompTreeConnection_ShouldBePrunedNow
    {
        public static void Prefix(ref float ___TimeBetweenAutoPruning)
        {
            if (Settings.PruningTime.Enabled())
            {
                ___TimeBetweenAutoPruning = 0f;
            }
            else
            {
                ___TimeBetweenAutoPruning = 10000f;
            }
        }
    }
}

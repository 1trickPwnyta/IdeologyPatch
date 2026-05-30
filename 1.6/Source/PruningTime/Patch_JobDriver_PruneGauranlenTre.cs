using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.PruningTime
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.PruningTime)]
    [HarmonyPatch(typeof(JobDriver_PruneGauranlenTre))]
    [HarmonyPatch(nameof(JobDriver_PruneGauranlenTre.Notify_Starting))]
    public static class Patch_JobDriver_PruneGauranlenTre_Notify_Starting
    {
        public static void Postfix(ref int ___numPositions)
        {
            if (Settings.PruningTime.Enabled())
            {
                ___numPositions = 1;
            }
        }
    }
}

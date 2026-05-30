using HarmonyLib;
using RimWorld;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.FactionRelationAdjustment
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.FactionRelationAdjustment)]
    [HarmonyPatch(typeof(FactionUtility))]
    [HarmonyPatch(nameof(FactionUtility.ResetAllFactionRelations))]
    public static class Patch_FactionUtility
    {
        public static void Postfix()
        {
            FactionRelationUtility.AdjustFactionRelations();
        }
    }
}

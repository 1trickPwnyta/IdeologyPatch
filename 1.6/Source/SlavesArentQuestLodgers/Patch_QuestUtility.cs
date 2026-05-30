using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using Verse;

namespace IdeologyPatch.SlavesArentQuestLodgers
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.SlavesArentQuestLodgers)]
    [HarmonyPatch(typeof(QuestUtility))]
    [HarmonyPatch(nameof(QuestUtility.IsQuestLodger))]
    public static class Patch_QuestUtility
    {
        public static void Postfix(Pawn p, ref bool __result)
        {
            if (Settings.SlavesArentQuestLodgers.Enabled() && p.IsSlaveOfColony)
            {
                __result = false;
            }
        }
    }
}

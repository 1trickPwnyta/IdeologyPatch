using HarmonyLib;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using Verse;
using Verse.AI;

namespace IdeologyPatch.SlavesCantRunWild
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.SlavesCantRunWild)]
    [HarmonyPatch(typeof(MentalBreakWorker_RunWild))]
    [HarmonyPatch(nameof(MentalBreakWorker_RunWild.BreakCanOccur))]
    public static class Patch_MentalBreakWorker_RunWild
    {
        public static void Postfix(Pawn pawn, ref bool __result)
        {
            if (Settings.SlavesCantRunWild.Enabled() && pawn.IsSlave)
            {
                __result = false;
            }
        }
    }
}

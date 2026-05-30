using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using Verse;

namespace IdeologyPatch.FungusPreferredDisablesDarkThought
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.FungusPreferredDisablesDarkThought)]
    [HarmonyPatch(typeof(ThoughtWorker_Dark))]
    [HarmonyPatch("CurrentStateInternal")]
    public static class Patch_ThoughtWorker_Dark
    {
        public static void Postfix(Pawn p, ref ThoughtState __result)
        {
            if (Settings.FungusPreferredDisablesDarkThought.Enabled() && __result.Active && p.Ideo != null && p.Ideo.PreceptsListForReading.Any(precept => precept.def == DefDatabase<PreceptDef>.GetNamed("FungusEating_Preferred")))
            {
                __result = false;
            }
        }
    }
}

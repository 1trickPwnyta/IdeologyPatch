using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using System.Collections.Generic;

namespace IdeologyPatch.DisableHumanFoodPlantThought
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.DisableHumanFoodPlantThought)]
    [HarmonyPatch(typeof(PreceptComp_Thought))]
    [HarmonyPatch(nameof(PreceptComp_Thought.GetDescriptions))]
    public static class Patch_PreceptComp_Thought_GetDescriptions
    {
        public static bool Prefix(PreceptComp_Thought __instance, ref IEnumerable<string> __result)
        {
            if (Settings.DisableHumanFoodPlantThought.Enabled() && __instance.thought == ThoughtDef.Named("Ranching_SowedPlant"))
            {
                __result = new List<string>();
                return false;
            }
            return true;
        }
    }
}

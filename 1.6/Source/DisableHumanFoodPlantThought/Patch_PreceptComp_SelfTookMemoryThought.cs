using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.DisableHumanFoodPlantThought
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.DisableHumanFoodPlantThought)]
    [HarmonyPatch(typeof(PreceptComp_SelfTookMemoryThought))]
    [HarmonyPatch(nameof(PreceptComp_SelfTookMemoryThought.Notify_MemberTookAction))]
    public static class Patch_PreceptComp_SelfTookMemoryThought_Notify_MemberTookAction
    {
        public static bool Prefix(PreceptComp_SelfTookMemoryThought __instance)
        {
            if (Settings.DisableHumanFoodPlantThought.Enabled() && __instance.thought == ThoughtDef.Named("Ranching_SowedPlant"))
            {
                return false;
            }
            return true;
        }
    }
}

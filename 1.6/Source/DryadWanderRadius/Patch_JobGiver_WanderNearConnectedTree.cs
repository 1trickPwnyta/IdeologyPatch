using HarmonyLib;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using Verse.AI;

namespace IdeologyPatch.DryadWanderRadius
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.DryadWanderRadius)]
    [HarmonyPatch(typeof(JobGiver_WanderNearConnectedTree))]
    [HarmonyPatch("TryGiveJob")]
    public static class Patch_JobGiver_WanderNearConnectedTree_TryGiveJob
    {
        public static void Postfix(ref float ___wanderRadius)
        {
            if (Settings.DryadWanderRadius.Enabled())
            {
                ___wanderRadius = 7.9f;
            }
            else
            {
                ___wanderRadius = 12f;
            }
        }
    }
}

using HarmonyLib;
using Verse.AI;

namespace IdeologyPatch.DryadWanderRadius
{
    [HarmonyPatch(typeof(JobGiver_WanderNearConnectedTree), "TryGiveJob")]
    public static class Patch_JobGiver_WanderNearConnectedTree_TryGiveJob
    {
        public static void Prefix(ref float ___wanderRadius, out float? __state)
        {
            __state = null;
            if (!IdeologyPatchSettings.DryadWanderRadius)
                return;

            // Restrict this job search without changing the radius used when the option is off.
            __state = ___wanderRadius;
            ___wanderRadius = 7.9f;
        }

        public static void Finalizer(ref float ___wanderRadius, float? __state)
        {
            if (__state.HasValue)
                ___wanderRadius = __state.Value;
        }
    }
}

using HarmonyLib;
using RimWorld;

namespace IdeologyPatch.PruningTime
{
    [HarmonyPatch(typeof(CompTreeConnection), nameof(CompTreeConnection.ShouldBePrunedNow))]
    public static class Patch_CompTreeConnection_ShouldBePrunedNow
    {
        public static void Prefix(ref float ___TimeBetweenAutoPruning, out float? __state)
        {
            __state = null;
            if (!IdeologyPatchSettings.PruningTime)
                return;

            // Apply the shorter interval only for this call.
            __state = ___TimeBetweenAutoPruning;
            ___TimeBetweenAutoPruning = 0f;
        }

        public static void Finalizer(ref float ___TimeBetweenAutoPruning, float? __state)
        {
            if (__state.HasValue)
                ___TimeBetweenAutoPruning = __state.Value;
        }
    }
}

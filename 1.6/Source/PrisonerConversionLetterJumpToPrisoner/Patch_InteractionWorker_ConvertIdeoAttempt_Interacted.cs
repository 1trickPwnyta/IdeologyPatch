using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using System.Linq;
using Verse;

namespace IdeologyPatch.PrisonerConversionLetterJumpToPrisoner
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.PrisonerConversionLetterJumpToPrisoner)]
    [HarmonyPatch(typeof(InteractionWorker_ConvertIdeoAttempt))]
    [HarmonyPatch(nameof(InteractionWorker_ConvertIdeoAttempt.Interacted))]
    public static class Patch_InteractionWorker_ConvertIdeoAttempt_Interacted
    {
        public static void Postfix(Pawn initiator, Pawn recipient, LookTargets lookTargets)
        {
            if (Settings.PrisonerConversionLetterJumpToPrisoner.Enabled() && lookTargets != null)
            {
                lookTargets.targets = (new GlobalTargetInfo[] { recipient, initiator }).ToList();
            }
        }
    }
}

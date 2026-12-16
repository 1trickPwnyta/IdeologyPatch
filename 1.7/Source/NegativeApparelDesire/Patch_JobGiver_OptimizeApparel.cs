using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;
using Verse;

namespace IdeologyPatch.NegativeApparelDesire
{
    [HarmonyPatch(typeof(JobGiver_OptimizeApparel))]
    [HarmonyPatch(nameof(JobGiver_OptimizeApparel.ApparelScoreRaw))]
    public static class Patch_JobGiver_OptimizeApparel
    {
        // Prevents vanilla bug in dev mode that throws errors when apparel logging options are on
        public static bool Prefix(Pawn pawn, ref float __result)
        {
            if (pawn == null)
            {
                __result = 0f;
                return false;
            }
            return true;
        }

        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var codes = instructions.ToList();
            var blocksVision = AccessTools.Field(typeof(ApparelProperties), nameof(ApparelProperties.blocksVision));
            var scoreOffset = AccessTools.Field(typeof(ApparelProperties), nameof(ApparelProperties.scoreOffset));

            // Match the values the game reads. Branch encodings and instruction
            // order can change when another mod patches the scoring method.
            if (codes.Count(code => code.LoadsField(blocksVision)) != 1 ||
                codes.Count(code => code.LoadsField(scoreOffset)) != 1)
            {
                Log.Warning("[Ideology Patch] Apparel scoring fields changed. Skipping the negative apparel desire patch.");
                return codes;
            }

            ReplaceFieldRead(codes, blocksVision, nameof(PatchUtility_JobGiver_OptimizeApparel.BlocksVisionForScoring));
            ReplaceFieldRead(codes, scoreOffset, nameof(PatchUtility_JobGiver_OptimizeApparel.AdjustedScoreOffset));
            return codes;
        }

        private static void ReplaceFieldRead(List<CodeInstruction> codes, FieldInfo field, string helper)
        {
            int index = codes.FindIndex(code => code.LoadsField(field));
            // Keep labels and exception block markers on the original instruction.
            // ApparelProperties is already on the stack before the field read.
            codes[index].opcode = OpCodes.Ldarg_0;
            codes[index].operand = null;
            codes.Insert(index + 1, new CodeInstruction(OpCodes.Ldarg_1));
            codes.Insert(index + 2, new CodeInstruction(OpCodes.Call,
                AccessTools.Method(typeof(PatchUtility_JobGiver_OptimizeApparel), helper)));
        }
    }

    public static class PatchUtility_JobGiver_OptimizeApparel
    {
        public static bool Desires(this Pawn pawn, Apparel apparel)
        {
            return IdeologyPatchSettings.NegativeApparelDesire && pawn.Ideo != null && pawn.Ideo.PreceptsListForReading.Where(p => p is Precept_Apparel).Select(p => (Precept_Apparel)p).Any(p => (p.TargetGender == Gender.None || p.TargetGender == pawn.gender) && p.apparelDef == apparel.def);
        }

        public static bool BlocksVisionForScoring(ApparelProperties properties, Pawn pawn, Apparel apparel)
        {
            return properties.blocksVision && !pawn.Desires(apparel);
        }

        public static float AdjustedScoreOffset(ApparelProperties properties, Pawn pawn, Apparel apparel)
        {
            return pawn.Desires(apparel) ? Mathf.Max(properties.scoreOffset, 0f) : properties.scoreOffset;
        }
    }
}

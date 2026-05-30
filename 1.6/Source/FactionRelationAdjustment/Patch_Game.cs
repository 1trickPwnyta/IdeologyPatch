using HarmonyLib;
using SpecialSauce.Multipatch;
using Verse;

namespace IdeologyPatch.FactionRelationAdjustment
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.FactionRelationAdjustment)]
    [HarmonyPatch(typeof(Game))]
    [HarmonyPatch(nameof(Game.InitNewGame))]
    public static class Patch_Game
    {
        public static void Postfix()
        {
            FactionRelationUtility.AdjustFactionRelations();
        }
    }
}

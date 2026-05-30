using HarmonyLib;
using RimWorld;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.LookChangeDesiredFix
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.LookChangeDesiredFix)]
    [HarmonyPatch(typeof(Dialog_StylingStation))]
    [HarmonyPatch(nameof(Dialog_StylingStation.PostOpen))]
    public static class Patch_Dialog_StylingStation
    {
        public static void Postfix()
        {
            LookChangeDesiredUtility.ClearCache();
        }
    }
}

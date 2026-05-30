using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;

namespace IdeologyPatch.RelicsCollectedNotAgain
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.RelicsCollectedNotAgain)]
    [HarmonyPatch(typeof(IdeoUtility))]
    [HarmonyPatch(nameof(IdeoUtility.Notify_NewColonyStarted))]
    public static class Patch_IdeoUtility
    {
        public static void Postfix()
        {
            if (Settings.RelicsCollectedNotAgain.Enabled())
            {
                foreach (Ideo ideo in Faction.OfPlayer.ideos.AllIdeos)
                {
                    if ((bool)typeof(Ideo).Method("AllRelicsNewlyCollected").Invoke(ideo, new object[] { }))
                    {
                        ideo.relicsCollected = true;
                    }
                }
            }
        }
    }
}

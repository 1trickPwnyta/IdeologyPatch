using HarmonyLib;
using IdeologyPatch.SlavesWearHumanLeather;
using SpecialSauce.Multipatch;
using Verse;

namespace IdeologyPatch
{
    public class SpecialMod_Multipatch_Ideology : SpecialMod_Multipatch<SpecialModSettings_Multipatch_Ideology, Settings>
    {
        public const string PACKAGE_ID = "1trickpwnyta.ideologypatch";
        public const string PACKAGE_NAME = "1trickPwnyta's Ideology Patch";

        public SpecialMod_Multipatch_Ideology(ModContentPack content) : base(content)
        {
        }

        protected override string PackageName => PACKAGE_NAME;

        protected override string PackageId => PACKAGE_ID;

        protected override void OnInitialized()
        {
            base.OnInitialized();
            var harmony = new Harmony(PackageId);
            harmony.PatchCategory(HarmonyPatch_Compatibility.EnabledCategory);
            if (AccessTools.TypeByName("AnomalyPatch.AvoidDreadLeather.PatchUtility_JobGiver_OptimizeApparel") != null)
            {
                SpecialModSettings_Multipatch_Ideology settings = Settings as SpecialModSettings_Multipatch_Ideology;
                if (settings.ShouldEnableCodeForSetting(IdeologyPatch.Settings.SlavesWearHumanLeather))
                {
                    harmony.Patch(AccessTools.TypeByName("AnomalyPatch.AvoidDreadLeather.PatchUtility_JobGiver_OptimizeApparel").Method("ModifyApparelScore"), transpiler: typeof(CompatibilityPatch_AnomalyPatch_PatchUtility_JobGiver_OptimizeApparel).Method(nameof(CompatibilityPatch_AnomalyPatch_PatchUtility_JobGiver_OptimizeApparel.Transpiler)));
                }
            }
            Log.Info("Ready.");
        }
    }
}

using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;

namespace IdeologyPatch
{
    public class SpecialModSettings_Multipatch_Ideology : SpecialModSettings_Multipatch<Settings>
    {
        protected override string SettingKeyPrefix => "IdeologyPatch";
    }

    public static class Category
    {
        public const string MemesPrecepts = "IdeologyPatch_MemesPrecepts";
        public const string Slaves = "IdeologyPatch_Slaves";
        public const string Practices = "IdeologyPatch_Practices";
        public const string Misc = "IdeologyPatch_Misc";
    }

    public enum Settings
    {
        [MultipatchSetting(Category.MemesPrecepts, restartRequired: true)] PremaritalSex,
        [MultipatchSetting(Category.MemesPrecepts, restartRequired: true)] FemaleNudity,
        [MultipatchSetting(Category.MemesPrecepts, restartRequired: true)] PantsOnly,
        [MultipatchSetting(Category.MemesPrecepts)] DisableHumanFoodPlantThought,
        [MultipatchSetting(Category.MemesPrecepts, restartRequired: true, enablerType: typeof(SettingEnabler_Biotech))] BloodfeedingCorpsesDontCare,
        [MultipatchSetting(Category.MemesPrecepts)] FungusPreferredDisablesDarkThought,
        [MultipatchSetting(Category.MemesPrecepts)] DarklightDefault,
        [MultipatchSetting(Category.MemesPrecepts)] ResearchMissingMemes,

        [MultipatchSetting(Category.Slaves)] SlavesArentQuestLodgers,
        [MultipatchSetting(Category.Slaves)] SlavesWearHumanLeather,
        [MultipatchSetting(Category.Slaves)] SlavesCantRunWild,

        [MultipatchSetting(Category.Practices)] PrisonerConversionLetterJumpToPrisoner,
        [MultipatchSetting(Category.Practices)] RoleChangeUseUntaken,
        [MultipatchSetting(Category.Practices)] RitualCooldownMessage,
        [MultipatchSetting(Category.Practices, bugFix: true)] LookChangeDesiredFix,
        [MultipatchSetting(Category.Practices)] NegativeApparelDesire,

        [MultipatchSetting(Category.Misc)] PruningTime,
        [MultipatchSetting(Category.Misc)] DryadWanderRadius,
        [MultipatchSetting(Category.Misc)] RelicsCollectedNotAgain,
        [MultipatchSetting(Category.Misc)] ForbidArchonexusCorpses,
        [MultipatchSetting(Category.Misc)] FactionRelationAdjustment,
        [MultipatchSetting(Category.Misc, restartRequired: true)] PaintableIdeoFloors
    }
}

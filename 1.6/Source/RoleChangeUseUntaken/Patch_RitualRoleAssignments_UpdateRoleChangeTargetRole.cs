using HarmonyLib;
using RimWorld;
using SpecialSauce.ModSettings;
using SpecialSauce.Multipatch;
using System.Linq;
using Verse;

namespace IdeologyPatch.RoleChangeUseUntaken
{
    [HarmonyPatch_Compatibility(SpecialMod_Multipatch_Ideology.PACKAGE_ID, Settings.RoleChangeUseUntaken)]
    [HarmonyPatch(typeof(RitualRoleAssignments))]
    [HarmonyPatch(nameof(RitualRoleAssignments.UpdateRoleChangeTargetRole))]
    public static class Patch_RitualRoleAssignments_UpdateRoleChangeTargetRole
    {
        public static void Postfix(RitualRoleAssignments __instance, Pawn pawn)
        {
            if (Settings.RoleChangeUseUntaken.Enabled())
            {
                Ideo ideo = pawn.Ideo;
                if ((ideo != null ? ideo.GetRole(pawn) : null) == null)
                {
                    Precept_Role roleToChangeTo = RitualUtility.AllRolesForPawn(pawn).FirstOrDefault(role =>
                        role.Active &&
                        role.RequirementsMet(pawn) &&
                        role.ChosenPawnSingle() == null
                    );
                    if (roleToChangeTo != null)
                    {
                        __instance.SetRoleChangeSelection(roleToChangeTo);
                    }
                }
            }
        }
    }
}

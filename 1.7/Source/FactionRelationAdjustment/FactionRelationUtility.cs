using RimWorld;
using System.Linq;
using UnityEngine;
using Verse;

namespace IdeologyPatch.FactionRelationAdjustment
{
    public static class FactionRelationUtility
    {
        public static void AdjustFactionRelations()
        {
            if (IdeologyPatchSettings.FactionRelationAdjustment)
            {
                foreach (Faction faction in Find.FactionManager.AllFactions.Where(f => !f.IsPlayer))
                {
                    FactionRelation relation = faction.RelationWith(Faction.OfPlayer);
                    if (relation.baseGoodwill > faction.NaturalGoodwill + 50)
                    {
                        Faction player = Faction.OfPlayer;
                        FactionRelation reciprocal = player.RelationWith(faction);
                        // This is an exact initial clamp. TryAffectGoodwillWith applies
                        // an additional adjustment based on the faction's natural goodwill.
                        reciprocal.baseGoodwill = relation.baseGoodwill =
                            Mathf.Max(faction.NaturalGoodwill + 50, -100);
                        if (!faction.def.permanentEnemy)
                        {
                            relation.CheckKindThresholds(faction, false, null, default, out _);
                            reciprocal.kind = relation.kind;
                        }
                    }
                }
            }
        }
    }
}

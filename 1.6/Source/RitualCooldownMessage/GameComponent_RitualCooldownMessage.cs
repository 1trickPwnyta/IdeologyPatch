using RimWorld;
using SpecialSauce.ModSettings;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace IdeologyPatch.RitualCooldownMessage
{
    public class GameComponent_RitualCooldownMessage : GameComponent
    {
        public GameComponent_RitualCooldownMessage(Game game)
        {
        }

        public override void GameComponentTick()
        {
            if (Settings.RitualCooldownMessage.Enabled())
            {
                IEnumerable<Precept> precepts = Find.FactionManager.OfPlayer.ideos.AllIdeos.SelectMany(i => i.PreceptsListForReading.Where(p => p is Precept_Ritual));
                foreach (Precept precept in precepts)
                {
                    Precept_Ritual ritual = precept as Precept_Ritual;
                    if (ritual.isAnytime && ritual.lastFinishedTick != -1 && ritual.def.useRepeatPenalty && ritual.TicksSinceLastPerformed == 1200000)
                    {
                        Messages.Message("IdeologyPatch_RitualCanBePerformedAgain".Translate(ritual.LabelCap), MessageTypeDefOf.PositiveEvent);
                    }
                }
            }
        }
    }
}

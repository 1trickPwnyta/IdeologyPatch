using RimWorld;
using Verse;

namespace IdeologyPatch.RitualCooldownMessage
{
    public static class RitualCooldownUtility
    {
        private const int CheckInterval = 60;

        public static void ShowRitualCooldownMessageOnTick()
        {
            if (!IdeologyPatchSettings.RitualCooldownMessage || GenTicks.TicksGame % CheckInterval != 0)
                return;

            const int cooldown = Precept_Ritual.RepeatPenaltyDurationDays * GenDate.TicksPerDay;
            var ideos = Faction.OfPlayer?.ideos?.AllIdeos;
            if (ideos == null)
                return;

            foreach (Ideo ideo in ideos)
            {
                foreach (Precept precept in ideo.PreceptsListForReading)
                {
                    // Use game time so the same window applies across save and reload.
                    if (precept is Precept_Ritual ritual && ritual.isAnytime &&
                        ritual.lastFinishedTick != -1 && ritual.def.useRepeatPenalty &&
                        ritual.TicksSinceLastPerformed >= cooldown &&
                        ritual.TicksSinceLastPerformed < cooldown + CheckInterval)
                    {
                        Messages.Message("IdeologyPatch_RitualCanBePerformedAgain".Translate(ritual.LabelCap),
                            MessageTypeDefOf.PositiveEvent);
                    }
                }
            }
        }
    }
}

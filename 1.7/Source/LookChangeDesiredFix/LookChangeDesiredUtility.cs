using System;
using LudeonTK;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace IdeologyPatch.LookChangeDesiredFix
{
    public static class LookChangeDesiredUtility
    {
        private static Pawn cachedPawn;
        private static readonly Dictionary<Type, HashSet<StyleItemDef>> allowedStyles = new();
        private static readonly Dictionary<TattooType, HashSet<StyleItemDef>> allowedTattoos = new();

        public static bool CanUseStyle(Pawn pawn, StyleItemDef style, TattooType? tattooType, bool allowCache = false)
        {
            IEnumerable<StyleItemDef> candidates;
            Type category;
            switch (style)
            {
                case HairDef:
                    category = typeof(HairDef);
                    candidates = DefDatabase<HairDef>.AllDefsListForReading;
                    break;
                case BeardDef:
                    category = typeof(BeardDef);
                    candidates = DefDatabase<BeardDef>.AllDefsListForReading;
                    break;
                case TattooDef when tattooType.HasValue:
                    category = typeof(TattooDef);
                    candidates = DefDatabase<TattooDef>.AllDefsListForReading.Where(t => t.tattooType == tattooType.Value);
                    break;
                default:
                    return true;
            }

            // An unrelated style check can run while the styling window is open.
            // Only reuse results when they belong to the pawn being evaluated.
            bool isTattoo = category == typeof(TattooDef);
            HashSet<StyleItemDef> allowed;
            if (allowCache)
            {
                if (cachedPawn != pawn)
                {
                    ClearCache();
                    cachedPawn = pawn;
                }

                bool found = isTattoo
                    ? allowedTattoos.TryGetValue(tattooType.Value, out allowed)
                    : allowedStyles.TryGetValue(category, out allowed);
                if (found)
                    return allowed.Count == 0 || allowed.Contains(style);
            }

            allowed = candidates.Where(item =>
                pawn.genes.StyleItemAllowed(item) &&
                pawn.Ideo.style.GetFrequency(item) > StyleItemFrequency.Never).ToHashSet();

            if (allowCache)
            {
                if (isTattoo)
                    allowedTattoos[tattooType.Value] = allowed;
                else
                    allowedStyles[category] = allowed;
            }

            return allowed.Count == 0 || allowed.Contains(style);
        }

        public static void ClearCache()
        {
            cachedPawn = null;
            allowedStyles.Clear();
            allowedTattoos.Clear();
        }

#if DEBUG
        [DebugAction("Pawns", "Force look change desire", actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void ForceLookChangeDesire(Pawn p)
        {
            if (p.style.CanDesireLookChange && p.style.HasAnyUnwantedStyleItem)
            {
                p.style.RequestLookChange();
                p.style.nextStyleChangeAttemptTick = GenTicks.TicksGame;
            }
            else
            {
                Messages.Message(p.LabelShortCap + " is already happy with their look.", MessageTypeDefOf.RejectInput, false);
            }
        }
#endif
    }
}

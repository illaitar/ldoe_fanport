// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;

namespace Assets.Core.Game.Dialogs
{
    internal static class TrophyRoadChapterState
    {
        // PORTED_RVA: 0x4da13a8
        public static bool IsActive(ITrophyRoadChapter chapter)
        {
            if (chapter.InProgress)
            {
                return true;
            }

            foreach (ITrophyRoadChapterPart part in chapter.Parts.Values)
            {
                if (part.IsAnyRewardReadyForClaim())
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4da1828
        public static bool IsToggleable(ITrophyRoadChapter chapter, bool isFirstInSection)
        {
            if (IsActive(chapter))
            {
                return false;
            }

            return chapter.Completed || !isFirstInSection;
        }

        // PORTED_RVA: 0x4d9d440
        public static bool IsCollapsed(ITrophyRoadChapter chapter, bool isFirstInSection, bool isExpanded)
        {
            return IsToggleable(chapter, isFirstInSection) && !isExpanded;
        }
    }
}

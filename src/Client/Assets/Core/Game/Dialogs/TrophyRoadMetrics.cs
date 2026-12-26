// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadMetrics
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;

namespace Assets.Core.Game.Dialogs
{
    internal static class TrophyRoadMetrics
    {
        public const float ChapterExpandedWidth = 1232f;
        public const float ChapterCollapsedWidth = 526f;
        public const float QuestRowPitch = 94f;
        public const float TaskRowPitch = 44f;
        public const float QuestTasksTrailing = 10f;
        public const float QuestListLockedLeading = 40f;
        public const float QuestPanelMaxHeight = 500f;

        // PORTED_RVA: 0x4da0494
        public static float GetQuestExtent(ITrophyRoadChapterPart part)
        {
            int taskCount = GetTaskCount(part);
            return taskCount == 0
                ? QuestRowPitch
                : QuestRowPitch + taskCount * TaskRowPitch + QuestTasksTrailing;
        }

        // PORTED_RVA: 0x4da9e40
        private static int GetTaskCount(ITrophyRoadChapterPart part)
        {
            return part != null && part.InProgress ? part.GetCurrentStepTaskCount() : 0;
        }
    }
}

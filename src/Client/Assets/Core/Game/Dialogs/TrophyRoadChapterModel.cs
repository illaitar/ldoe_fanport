// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterModel
    {
        public ITrophyRoadChapter Chapter { get; }
        public TrophyRoadChapterPlacement Placement { get; }
        public int Index { get; set; }
        public float Width { get; set; }
        public float TargetWidth { get; set; }
        public bool IsExpanded { get; set; }
        public bool IsAnimating { get; set; }

        // PORTED_RVA: 0x4d9b298
        public bool IsCollapsedByState
            => TrophyRoadChapterState.IsToggleable(Chapter, Placement.IsFirstInSection) && !IsExpanded;

        // PORTED_RVA: 0x4d9d45c
        public bool IsCollapsed
            => !IsAnimating && TrophyRoadChapterState.IsToggleable(Chapter, Placement.IsFirstInSection) && !IsExpanded;

        // PORTED_RVA: 0x4d9d49c
        public TrophyRoadChapterModel(ITrophyRoadChapter chapter, TrophyRoadChapterPlacement placement)
        {
            Chapter = chapter;
            Placement = placement;
        }
    }
}

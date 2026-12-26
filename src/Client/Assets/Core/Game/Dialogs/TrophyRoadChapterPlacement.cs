// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterPlacement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;

namespace Assets.Core.Game.Dialogs
{
    internal readonly struct TrophyRoadChapterPlacement
    {
        public readonly SectionDescription Section;
        public readonly bool IsFirstInSection;

        // PORTED_RVA: 0x4d9d4f0
        public TrophyRoadChapterPlacement(SectionDescription section, bool isFirstInSection)
        {
            Section = section;
            IsFirstInSection = isFirstInSection;
        }
    }
}

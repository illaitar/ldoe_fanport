// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadChapterRef
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public readonly struct TrophyRoadChapterRef
    {
        public readonly string Id;
        public readonly string NameTerm;

        // PORTED_RVA: 0x4dfcab0
        public TrophyRoadChapterRef(string id, string nameTerm)
        {
            Id = id;
            NameTerm = nameTerm;
        }
    }
}

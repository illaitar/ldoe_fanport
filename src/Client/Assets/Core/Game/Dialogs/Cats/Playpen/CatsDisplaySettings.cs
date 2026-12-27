// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsDisplaySettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsDisplaySettings
    {
        // PORTED_RVA: 0x5282070
        // PORTED_RVA: 0x5282078
        public CatListFilter CatsFilter { get; set; }
        // PORTED_RVA: 0x5282080
        // PORTED_RVA: 0x5282088
        public bool HideIfNoStack { get; set; }
        // PORTED_RVA: 0x5282090
        // PORTED_RVA: 0x5282098
        public bool DontSelectInHouse { get; set; }
        // PORTED_RVA: 0x52820a0
        // PORTED_RVA: 0x52820a8
        public bool DontSelectCurrent { get; set; }
        // PORTED_RVA: 0x52820b0
        // PORTED_RVA: 0x52820b8
        public string ExperienceTerm { get; set; }
        // PORTED_RVA: 0x52820c0
        // PORTED_RVA: 0x52820c8
        public string ChooseCatTerm { get; set; }
        // PORTED_RVA: 0x52820d0
        // PORTED_RVA: 0x52820d8
        public string RandomRewardTooltipHeader { get; set; }
        // PORTED_RVA: 0x52820e0
        // PORTED_RVA: 0x52820e8
        public string RandomRewardTooltipBody { get; set; }
        // PORTED_RVA: 0x52820f0
        // PORTED_RVA: 0x52820f8
        public bool HideRankTexts { get; set; }

        // PORTED_RVA: 0x5282100
        public CatsDisplaySettings()
        {
        }
    }
}

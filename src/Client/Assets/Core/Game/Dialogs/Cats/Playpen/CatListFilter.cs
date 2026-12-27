// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatListFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatListFilter
    {
        public enum CatGenderFilter
        {
            Male = 0,
            Female = 1,
            All = 2,
        }

        // PORTED_RVA: 0x5282108
        // PORTED_RVA: 0x5282110
        public CatGenderFilter GenderFilter { get; set; }
        // PORTED_RVA: 0x5282118
        // PORTED_RVA: 0x5282120
        public bool ShowKittens { get; set; }
        // PORTED_RVA: 0x5282128
        // PORTED_RVA: 0x5282130
        public bool ShowInHouse { get; set; }

        // PORTED_RVA: 0x5282138
        public CatListFilter()
        {
        }
    }
}

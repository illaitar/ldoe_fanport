// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatPlacementSlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Cats
{
    public class CatPlacementSlot
    {
        private CatDescription _cat;
        private bool _blocked;

        // PORTED_RVA: 0x4be8630
        public bool IsFree => _cat == null && !_blocked;

        // PORTED_RVA: 0x4be8ccc
        public CatPlacementSlotDescription Description { get; }

        // PORTED_RVA: 0x4be8134
        public CatPlacementSlot(CatPlacementSlotDescription description)
        {
            Description = description;
        }

        // PORTED_RVA: 0x4be8cd4
        public void PlaceCat(CatDescription cat)
        {
            _cat = cat;
        }

        // PORTED_RVA: 0x4be8538
        public void Block()
        {
            _blocked = true;
        }

        // PORTED_RVA: 0x4be8cdc
        public void Free()
        {
            _cat = null;
            _blocked = false;
        }
    }
}

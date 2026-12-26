// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatFurnitureSlots
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Randoms;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatFurnitureSlots
    {
        private readonly Dictionary<string, CatPlacementSlot> _slots = new Dictionary<string, CatPlacementSlot>();
        private readonly List<CatPlacementSlot> _freeSlots = new List<CatPlacementSlot>();

        // PORTED_RVA: 0x4be7e1c
        public IFurnitureBuilding Furniture { get; }

        // PORTED_RVA: 0x4be7e24
        public IAmount RollWeight { get; }

        // PORTED_RVA: 0x4be7e2c
        public CatFurnitureSlots(CatFurnitureSlotsDescription description, IFurnitureBuilding furniture)
        {
            Furniture = furniture;
            RollWeight = description.RollWeight;
            foreach (CatPlacementSlotDescription slotDesc in description.PlacementSlots.Values)
            {
                CatPlacementSlot slot = new CatPlacementSlot(slotDesc);
                _slots.Add(slot.Description.Id, slot);
            }
            _freeSlots.AddRange(_slots.Values);
        }

        // PORTED_RVA: 0x4be8164
        public CatPlacementSlot PlaceCat(CatDescription cat, IRandomModel randomModel)
        {
            CatPlacementSlot slot = _freeSlots.ElementAt(randomModel.FromRange(0, _freeSlots.Count, true));
            slot.PlaceCat(cat);
            foreach (string blockSlot in slot.Description.BlockSlots)
            {
                _slots[blockSlot].Block();
            }
            _freeSlots.Clear();
            _freeSlots.AddRange(_slots.Values.Where(s => s.IsFree));
            return slot;
        }

        // PORTED_RVA: 0x4be8544
        public bool CheckPlaceCat(CatDescription cat)
        {
            return _freeSlots.Count != 0;
        }
    }
}

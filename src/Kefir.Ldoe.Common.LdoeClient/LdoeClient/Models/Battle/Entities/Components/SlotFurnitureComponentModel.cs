// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.SlotFurnitureComponentModel
using System;
using Framework.Legacy.Ecs.Model;
using Models.Model.FurnitureDescription;
using Models.Model.UseSlots;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class SlotFurnitureComponentModel : ISlotFurnitureComponentModel
    {
        private readonly IUseSlots _useSlots;
        private readonly ISelectedModel<IFurnitureDescription> _furniture;

        // PORTED_RVA: 0x8a54540
        public event Action SlotOccupied;

        // PORTED_RVA: 0x8a54678
        public event Action SlotReleased;

        // PORTED_RVA: 0x8a54aa8
        public bool IsUseAvailable
        {
            get
            {
                return _useSlots.OccupiedSlotsCount < _furniture.Value.UseSlotsCount;
            }
        }

        // PORTED_RVA: 0x8a54c4c
        public bool IsAnyOccupied
        {
            get
            {
                return _useSlots.OccupiedSlotsCount > 0;
            }
        }

        // PORTED_RVA: 0x8a547b0
        public SlotFurnitureComponentModel(IUseSlots useSlots, ISelectedModel<IFurnitureDescription> furniture)
        {
            _useSlots = useSlots;
            _furniture = furniture;
        }

        // PORTED_RVA: 0x8a547f4
        public int GetEntityOccupiedSlot(int entityId)
        {
            foreach ((int slotIndex, int entityIndex) in _useSlots)
            {
                if (entityIndex == entityId)
                {
                    return slotIndex;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x8a54cfc
        private void OnSlotOccupy(IUseSlots useslots, int slotindex, int entityindex)
        {
            if (SlotOccupied != null)
            {
                SlotOccupied();
            }
        }

        // PORTED_RVA: 0x8a54d18
        private void OnSlotFree(IUseSlots useSlots, int slotIndex, int entityIndex)
        {
            if (SlotReleased != null)
            {
                SlotReleased();
            }
        }

        // PORTED_RVA: 0x8a54d34
        public void AddListener()
        {
            _useSlots.OnSlotOccupy += OnSlotOccupy;
            _useSlots.OnSlotFree += OnSlotFree;
        }

        // PORTED_RVA: 0x8a54ec4
        public void RemoveListener()
        {
            _useSlots.OnSlotOccupy -= OnSlotOccupy;
            _useSlots.OnSlotFree -= OnSlotFree;
        }
    }
}

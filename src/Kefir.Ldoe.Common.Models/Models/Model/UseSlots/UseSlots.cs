// PORTED_CLASS: Models.Model.UseSlots.UseSlots
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.Int;

namespace Models.Model.UseSlots
{
    public class UseSlots : Model<ICollectionModel<IInt>>, IUseSlots, IModel, IProperty, IIdentified, IEnumerable<(int, int)>, IEnumerable
    {
        // PORTED_RVA: 0x8b30f54
        // PORTED_RVA: 0x8b30ff0
        public event UseSlotsHandler OnSlotOccupy;

        // PORTED_RVA: 0x8b3108c
        // PORTED_RVA: 0x8b31128
        public event UseSlotsHandler OnSlotFree;

        // PORTED_RVA: 0x8b3146c
        public int OccupiedSlotsCount => _data.Count;

        // PORTED_RVA: 0x8b311c4
        public UseSlots(string id, IEntity entity)
            : base(entity, new CollectionModel<IInt>(id, slotId => BuildSlot(slotId, entity)))
        {
            _data.Added += OnSlotAdded;
            _data.Removed += OnSlotRemoved;
        }

        // PORTED_RVA: 0x8b31510
        private void OnSlotAdded(ICollectionModel<IInt> model, IInt item)
        {
            CallOnSlotOccupy(SlotIdToIndex(item.Id), item.Value);
        }

        // PORTED_RVA: 0x8b31694
        private void OnSlotRemoved(ICollectionModel<IInt> model, IInt item)
        {
            CallOnSlotFree(SlotIdToIndex(item.Id), item.Value);
        }

        // PORTED_RVA: 0x8b3180c
        private static IInt BuildSlot(string slotId, IEntity entity)
        {
            return new Int.Int(slotId, entity);
        }

        // PORTED_RVA: 0x8b3187c
        public IEnumerator<(int, int)> GetEnumerator()
        {
            return _data.Select(slot => (SlotIdToIndex(slot.Id), slot.Value)).GetEnumerator();
        }

        // PORTED_RVA: 0x8b31990
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8b31668
        private void CallOnSlotOccupy(int slotIndex, int entityIndex)
        {
            OnSlotOccupy?.Invoke(this, slotIndex, entityIndex);
        }

        // PORTED_RVA: 0x8b317e0
        private void CallOnSlotFree(int slotIndex, int entityIndex)
        {
            OnSlotFree?.Invoke(this, slotIndex, entityIndex);
        }

        // PORTED_RVA: 0x8b3165c
        private int SlotIdToIndex(string slotId)
        {
            return int.Parse(slotId);
        }
    }
}

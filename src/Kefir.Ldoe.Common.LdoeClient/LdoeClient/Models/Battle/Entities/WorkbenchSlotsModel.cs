// PORTED_CLASS: LdoeClient.Models.Battle.Entities.WorkbenchSlotsModel
using System.Collections;
using System.Collections.Generic;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.WorkbenchSlot;

namespace LdoeClient.Models.Battle.Entities
{
    public class WorkbenchSlotsModel : IWorkbenchSlotsModel, IEnumerable<IWorkbenchSlotModel>, IEnumerable
    {
        private readonly Dictionary<string, IWorkbenchSlotModel> _slots = new Dictionary<string, IWorkbenchSlotModel>();

        // PORTED_RVA: 0x8a4de24
        public IWorkbenchSlotModel this[string slotId] => _slots[slotId];

        // PORTED_RVA: 0x8a43d70
        public WorkbenchSlotsModel(
            IUpdater<IBattleCharacterEntity> updater,
            IWorkbenchSlots workbenchSlots,
            IBusinessMinimapModel businessMinimapModel)
        {
            foreach (IWorkbenchSlot slot in workbenchSlots)
            {
                WorkbenchSlotModel slotModel = new WorkbenchSlotModel(updater, slot, businessMinimapModel);
                _slots.Add(slot.Id, slotModel);
            }
        }

        // PORTED_RVA: 0x8a4de7c
        public IEnumerator<IWorkbenchSlotModel> GetEnumerator()
        {
            return _slots.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a4df2c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8a488a0
        public void Dispose()
        {
            foreach (IWorkbenchSlotModel slot in _slots.Values)
            {
                slot.Dispose();
            }
        }
    }
}

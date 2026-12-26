// PORTED_CLASS: LdoeClient.Models.Fields.WorkbenchSlots.WorkbenchSlotEntityIdField
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.WorkbenchSlot;

namespace LdoeClient.Models.Fields.WorkbenchSlots
{
    public class WorkbenchSlotEntityIdField
    {
        private readonly IUpdater<IBattleCharacterEntity> _updater;
        private readonly IWorkbenchSlot _slot;
        private bool _isDirty;
        private string _oldValue;

        // PORTED_RVA: 0x89b22bc
        // PORTED_RVA: 0x89b2358
        public event WorkbenchSlotStringHandler Changed;

        // PORTED_RVA: 0x89b2570
        public string Value => _slot.SlotWorkbenchEntityId;

        // PORTED_RVA: 0x89b23f4
        public WorkbenchSlotEntityIdField(IUpdater<IBattleCharacterEntity> updater, IWorkbenchSlot slot)
        {
            _updater = updater;
            _slot = slot;
        }

        // PORTED_RVA: 0x89b2438
        private void OnChanged(IWorkbenchSlot workbenchSlot, string oldValue, string newValue)
        {
            if (!_isDirty && oldValue != newValue)
            {
                _oldValue = oldValue;
                _isDirty = true;
            }
        }

        // PORTED_RVA: 0x89b2490
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke(_oldValue, _slot.SlotWorkbenchEntityId);
            }
        }

        // PORTED_RVA: 0x89b2614
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _slot.SlotWorkbenchEntityIdChanged += OnChanged;
        }

        // PORTED_RVA: 0x89b27c4
        public void RemoveListeners()
        {
            _slot.SlotWorkbenchEntityIdChanged -= OnChanged;
            _updater.Updated -= OnUpdated;
        }
    }
}

// PORTED_CLASS: LdoeClient.Models.Fields.WorkbenchSlots.WorkbenchSlotUnlockedField
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.WorkbenchSlot;

namespace LdoeClient.Models.Fields.WorkbenchSlots
{
    public class WorkbenchSlotUnlockedField
    {
        private readonly IUpdater<IBattleCharacterEntity> _updater;
        private readonly IWorkbenchSlot _slot;
        private bool _isDirty;
        private bool _oldValue;

        // PORTED_RVA: 0x89b2a2c
        // PORTED_RVA: 0x89b2ac8
        public event WorkbenchSlotBoolHandler Changed;

        // PORTED_RVA: 0x89b2b64
        public WorkbenchSlotUnlockedField(IUpdater<IBattleCharacterEntity> updater, IWorkbenchSlot slot)
        {
            _updater = updater;
            _slot = slot;
        }

        // PORTED_RVA: 0x89b2ba8
        private void OnChanged(IWorkbenchSlot workbenchSlot, bool oldValue, bool newValue)
        {
            if (oldValue != newValue && !_isDirty)
            {
                _isDirty = true;
                _oldValue = oldValue;
            }
        }

        // PORTED_RVA: 0x89b2bd4
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke(_oldValue, _slot.Unlocked);
            }
        }

        // PORTED_RVA: 0x89b2cc0
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _slot.UnlockedChanged += OnChanged;
        }

        // PORTED_RVA: 0x89b2e6c
        public void RemoveListeners()
        {
            _slot.UnlockedChanged -= OnChanged;
            _updater.Updated -= OnUpdated;
        }
    }
}

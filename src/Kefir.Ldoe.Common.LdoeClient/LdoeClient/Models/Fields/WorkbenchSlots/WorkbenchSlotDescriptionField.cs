// PORTED_CLASS: LdoeClient.Models.Fields.WorkbenchSlots.WorkbenchSlotDescriptionField
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.SlotWorkbench;
using Models.Model.WorkbenchSlot;

namespace LdoeClient.Models.Fields.WorkbenchSlots
{
    public class WorkbenchSlotDescriptionField
    {
        private readonly IUpdater<IBattleCharacterEntity> _updater;
        private readonly IWorkbenchSlot _slot;
        private bool _isDirty;
        private ISlotWorkbenchDescription _oldValue;

        // PORTED_RVA: 0x89b3140
        // PORTED_RVA: 0x89b31dc
        public event WorkbenchSlotDescriptionHandler Changed;

        // PORTED_RVA: 0x89b33c4
        public ISlotWorkbenchDescription Value => _slot.SlotWorkbenchDescription;

        // PORTED_RVA: 0x89b3278
        public WorkbenchSlotDescriptionField(IUpdater<IBattleCharacterEntity> updater, IWorkbenchSlot slot)
        {
            _updater = updater;
            _slot = slot;
        }

        // PORTED_RVA: 0x89b32bc
        private void OnChanged(IWorkbenchSlot workbenchSlot, ISlotWorkbenchDescription oldValue, ISlotWorkbenchDescription newValue)
        {
            if (oldValue != newValue && !_isDirty)
            {
                _oldValue = oldValue;
                _isDirty = true;
            }
        }

        // PORTED_RVA: 0x89b32e4
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke(_oldValue, _slot.SlotWorkbenchDescription);
            }
        }

        // PORTED_RVA: 0x89b3468
        public void AddListeners()
        {
            _updater.Updated += OnUpdated;
            _slot.SlotWorkbenchDescriptionChanged += OnChanged;
        }

        // PORTED_RVA: 0x89b3618
        public void RemoveListeners()
        {
            _slot.SlotWorkbenchDescriptionChanged -= OnChanged;
            _updater.Updated -= OnUpdated;
        }
    }
}

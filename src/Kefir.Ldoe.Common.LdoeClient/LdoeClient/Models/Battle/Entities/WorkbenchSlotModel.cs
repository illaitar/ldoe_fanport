// PORTED_CLASS: LdoeClient.Models.Battle.Entities.WorkbenchSlotModel
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.WorkbenchSlots;
using Models.Entities;
using Models.Model.WorkbenchSlot;

namespace LdoeClient.Models.Battle.Entities
{
    public class WorkbenchSlotModel : IWorkbenchSlotModel
    {
        private readonly IWorkbenchSlot _slot;
        private readonly IBusinessMinimapModel _businessMinimapModel;
        private readonly WorkbenchSlotUnlockedField _unlockedField;
        private readonly WorkbenchSlotEntityIdField _entityIdField;
        private readonly WorkbenchSlotDescriptionField _descriptionField;

        // PORTED_RVA: 0x8a4de08
        public WorkbenchSlotUnlockedField UnlockedField => _unlockedField;

        // PORTED_RVA: 0x8a4de10
        public WorkbenchSlotEntityIdField EntityIdField => _entityIdField;

        // PORTED_RVA: 0x8a4de18
        public WorkbenchSlotDescriptionField DescriptionField => _descriptionField;

        // PORTED_RVA: 0x8a4dca8
        public string Id => _slot.Id;

        // PORTED_RVA: 0x8a4d9dc
        public WorkbenchSlotModel(
            IUpdater<IBattleCharacterEntity> updater,
            IWorkbenchSlot slot,
            IBusinessMinimapModel businessMinimapModel)
        {
            _slot = slot;
            _businessMinimapModel = businessMinimapModel;
            _unlockedField = new WorkbenchSlotUnlockedField(updater, slot);
            _entityIdField = new WorkbenchSlotEntityIdField(updater, slot);
            _descriptionField = new WorkbenchSlotDescriptionField(updater, slot);
            AddListeners();
        }

        // PORTED_RVA: 0x8a4dbdc
        private void OnSlotUnlockedChange(bool oldValue, bool newValue)
        {
            if (newValue)
            {
                _businessMinimapModel.HighlightIcon(BusinessMinimapIconType.Workbench, Id);
            }
        }

        // PORTED_RVA: 0x8a4db1c
        private void AddListeners()
        {
            _unlockedField.AddListeners();
            _entityIdField.AddListeners();
            _descriptionField.AddListeners();
            _unlockedField.Changed += OnSlotUnlockedChange;
        }

        // PORTED_RVA: 0x8a4dd48
        private void RemoveListeners()
        {
            _unlockedField.RemoveListeners();
            _entityIdField.RemoveListeners();
            _descriptionField.RemoveListeners();
            _unlockedField.Changed -= OnSlotUnlockedChange;
        }

        // PORTED_RVA: 0x8a4de20
        public void Dispose()
        {
            RemoveListeners();
        }
    }
}

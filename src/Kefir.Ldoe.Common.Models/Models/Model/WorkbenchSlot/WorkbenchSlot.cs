// PORTED_CLASS: Models.Model.WorkbenchSlot.WorkbenchSlot
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.SlotWorkbench;

namespace Models.Model.WorkbenchSlot
{
    public class WorkbenchSlot : DescribedModel<IWorkbenchSlotDescription>, IWorkbenchSlot, IDescribedModel<IWorkbenchSlotDescription>, IModel, IProperty, IIdentified, IDescribed<IWorkbenchSlotDescription>
    {
        private readonly BoolProperty _unlocked;
        private readonly StringProperty _slotWorkbenchEntityId;
        private readonly ReferenceProperty<ISlotWorkbenchDescription> _slotWorkbenchDescription;

        // PORTED_RVA: 0x8b2d0e0
        // PORTED_RVA: 0x8b2d17c
        public event WorkbenchSlotBoolHandler UnlockedChanged;

        // PORTED_RVA: 0x8b2d218
        // PORTED_RVA: 0x8b2d2b4
        public event WorkbenchSlotStringHandler SlotWorkbenchEntityIdChanged;

        // PORTED_RVA: 0x8b2d350
        // PORTED_RVA: 0x8b2d3ec
        public event WorkbenchSlotsDescriptionHandler SlotWorkbenchDescriptionChanged;

        // PORTED_RVA: 0x8b2d9c4
        public bool Unlocked => _unlocked.Value;

        // PORTED_RVA: 0x8b2da0c
        public string SlotWorkbenchEntityId => _slotWorkbenchEntityId.Value;

        // PORTED_RVA: 0x8b2da54
        public ISlotWorkbenchDescription SlotWorkbenchDescription => _slotWorkbenchDescription.Value;

        // PORTED_RVA: 0x8b2d488
        public WorkbenchSlot(string id, IEntity entity, IWorkbenchSlotDescription description, IReadOnlyCollection<ISlotWorkbenchDescription> slotWorkbenches)
            : base(id, entity, description)
        {
            _unlocked = _data.AddProperty(new BoolProperty("unlocked", description.Unlocked));
            _slotWorkbenchEntityId = _data.AddProperty(new StringProperty("slot_workbench_entity_id"));
            _slotWorkbenchDescription = _data.AddProperty(new ReferenceProperty<ISlotWorkbenchDescription>("slot_workbench", slotWorkbenches));
            _unlocked.Updated += OnUnlockedUpdated;
            _slotWorkbenchEntityId.Updated += OnSlotWorkbenchEntityIdUpdated;
            _slotWorkbenchDescription.Updated += OnSlotWorkbenchDescriptionUpdated;
        }

        // PORTED_RVA: 0x8b2d8b4
        private void OnUnlockedUpdated(bool oldValue, bool newValue)
        {
            CallUnlockedChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b2d914
        private void OnSlotWorkbenchEntityIdUpdated(string oldValue, string newValue)
        {
            CallSlotWorkbenchEntityIdChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b2d96c
        private void OnSlotWorkbenchDescriptionUpdated(ISlotWorkbenchDescription oldValue, ISlotWorkbenchDescription newValue)
        {
            CallSlotWorkbenchDescriptionChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8b2d8e4
        private void CallUnlockedChanged(bool oldValue, bool newValue)
        {
            UnlockedChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b2d940
        private void CallSlotWorkbenchEntityIdChanged(string oldValue, string newValue)
        {
            SlotWorkbenchEntityIdChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8b2d998
        private void CallSlotWorkbenchDescriptionChanged(ISlotWorkbenchDescription oldValue, ISlotWorkbenchDescription newValue)
        {
            SlotWorkbenchDescriptionChanged?.Invoke(this, oldValue, newValue);
        }
    }
}

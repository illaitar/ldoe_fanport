// PORTED_CLASS: LdoeClient.Models.Fields.SlotField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.InventoryItem;
using Models.Model.Slot;

namespace LdoeClient.Models.Fields
{
    public class SlotField : Field<IInventoryItemDescription>, ISlotField, IField<IInventoryItemDescription>, IListener
    {
        private readonly IReadOnlySlot _slot;

        // PORTED_RVA: 0x89b0234
        public override IInventoryItemDescription Value => _slot.ItemDescription;

        // PORTED_RVA: 0x89afcbc
        public SlotField(IUpdater<IEntity> updater, IReadOnlySlot slot) : base(updater)
        {
            _slot = slot;
        }

        // PORTED_RVA: 0x89afd28
        private void OnItemChanged(IInventoryItem model, IInventoryItemDescription oldItem, int oldAmount, IInventoryItemDescription newItem, int newAmount)
        {
            if (oldItem != newItem || oldAmount != newAmount)
            {
                MarkDirty(oldItem);
            }
        }

        // PORTED_RVA: 0x89afdb8
        private void OnDurabilityChanged(IInventoryItem item, int oldAmount, int newAmount)
        {
            if (oldAmount != newAmount)
            {
                MarkDirty(_slot.ItemDescription);
            }
        }

        // PORTED_RVA: 0x89afea8
        public override void AddListener()
        {
            base.AddListener();
            _slot.ItemChanged += OnItemChanged;
            _slot.DurabilityChanged += OnDurabilityChanged;
        }

        // PORTED_RVA: 0x89b006c
        public override void RemoveListener()
        {
            _slot.ItemChanged -= OnItemChanged;
            _slot.DurabilityChanged -= OnDurabilityChanged;
            base.RemoveListener();
        }
    }
}

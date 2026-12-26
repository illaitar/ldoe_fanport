// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.QuickSlotEquippedTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class QuickSlotEquippedTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.QuickSlotEquippedTriggerDescription>
    {
        private readonly global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell _equipInventoryCell;

        // PORTED_RVA: 0x57d3394
        public QuickSlotEquippedTriggerModel(global::Assets.Core.Manager.Triggers.Description.QuickSlotEquippedTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
            _equipInventoryCell = character.TaggedEquip[description.SlotId];
        }

        // PORTED_RVA: 0x57d3438
        public override void Attach()
        {
            _equipInventoryCell.StackAdded += EquipInventoryCellChanged;
            _equipInventoryCell.StackRemoved += EquipInventoryCellChanged;
        }

        // PORTED_RVA: 0x57d3510
        public override void Detach()
        {
            _equipInventoryCell.StackAdded -= EquipInventoryCellChanged;
            _equipInventoryCell.StackRemoved -= EquipInventoryCellChanged;
        }

        // PORTED_RVA: 0x57d35e8
        private void EquipInventoryCellChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            CallTriggered();
        }
    }
}

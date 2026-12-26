// PORTED_CLASS: Assets.Core.Manager.Triggers.Model.InventoryCellCharacterTriggerModel
namespace Assets.Core.Manager.Triggers.Model
{
    public class InventoryCellCharacterTriggerModel : global::Assets.Core.Manager.Triggers.Model.CharacterTriggerModel<global::Assets.Core.Manager.Triggers.Description.InventoryCellTriggerDescription>
    {
        private readonly global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _inventoryCell;

        // PORTED_RVA: 0x57d2f7c
        public InventoryCellCharacterTriggerModel(global::Assets.Core.Manager.Triggers.Description.InventoryCellTriggerDescription description, global::Assets.Core.Models.Characters.CharacterModel character)
            : base(description, character)
        {
            _inventoryCell = _character.Get<global::Assets.Core.Models.InventoryModels.IInventories>(_description.Inventories).InventoryParts[_description.InventoryPart].Cells[_description.CellIndex];
        }

        // PORTED_RVA: 0x57d3168
        public override void Attach()
        {
            _inventoryCell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x57d3258
        private void OnCellChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            CallTriggered();
        }

        // PORTED_RVA: 0x57d32a0
        public override void Detach()
        {
            _inventoryCell.Changed -= OnCellChanged;
        }
    }
}

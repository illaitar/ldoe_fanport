// PORTED_CLASS: Client.Manager.Triggers.Model.TransportInventoryCellTriggerModel
using Assets.Core.Manager.Triggers.Description;
using Assets.Core.Manager.Triggers.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Client.Manager.Triggers.Model
{
    public class TransportInventoryCellTriggerModel : CharacterTriggerModel<InventoryCellTriggerDescription>
    {
        private IInventoryCell _inventoryCell;

        // PORTED_RVA: 0x4d8e4ec
        public TransportInventoryCellTriggerModel(InventoryCellTriggerDescription description, CharacterModel character)
            : base(description, character)
        {
            UpdateTransport();
        }

        // PORTED_RVA: 0x4d8e734
        public override void Attach()
        {
            _character.TransportChanged += OnTransportChanged;
        }

        // PORTED_RVA: 0x4d8e7c4
        public override void Detach()
        {
            _character.TransportChanged -= OnTransportChanged;
            DetachCell();
        }

        // PORTED_RVA: 0x4d8ea18
        private void AttachCell()
        {
            if (_inventoryCell != null)
            {
                _inventoryCell.StackAdded += OnStackAddedOrRemoved;
                _inventoryCell.StackRemoved += OnStackAddedOrRemoved;
            }
        }

        // PORTED_RVA: 0x4d8e85c
        private void DetachCell()
        {
            if (_inventoryCell != null)
            {
                _inventoryCell.StackAdded -= OnStackAddedOrRemoved;
                _inventoryCell.StackRemoved -= OnStackAddedOrRemoved;
                _inventoryCell = null;
            }
        }

        // PORTED_RVA: 0x4d8ebc0
        private void OnTransportChanged()
        {
            UpdateTransport();
            CallTriggered();
        }

        // PORTED_RVA: 0x4d8e554
        private void UpdateTransport()
        {
            DetachCell();
            _inventoryCell = _character.Transport?.Get<IInventories>(_description.Inventories).InventoryParts[_description.InventoryPart].Cells[_description.CellIndex];
            AttachCell();
        }

        // PORTED_RVA: 0x4d8ec10
        private void OnStackAddedOrRemoved(IInventoryCell _, IInventoryStack __)
        {
            CallTriggered();
        }
    }
}

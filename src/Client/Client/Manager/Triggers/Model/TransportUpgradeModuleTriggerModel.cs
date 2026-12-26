// PORTED_CLASS: Client.Manager.Triggers.Model.TransportUpgradeModuleTriggerModel
using Assets.Core.Manager.Triggers.Description;
using Assets.Core.Manager.Triggers.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;

namespace Client.Manager.Triggers.Model
{
    internal class TransportUpgradeModuleTriggerModel : CharacterTriggerModel<TransportUpgradeModuleTriggerDescription>
    {
        private InventoryCellBox _moduleBox;

        // PORTED_RVA: 0x4d8ec58
        public TransportUpgradeModuleTriggerModel(TransportUpgradeModuleTriggerDescription description, CharacterModel character)
            : base(description, character)
        {
            UpdateTransport();
        }

        // PORTED_RVA: 0x4d8ed04
        public override void Attach()
        {
            _character.TransportChanged += OnTransportChanged;
        }

        // PORTED_RVA: 0x4d8ed94
        public override void Detach()
        {
            _character.TransportChanged -= OnTransportChanged;
            DetachCell();
        }

        // PORTED_RVA: 0x4d8ef34
        private void AttachCell()
        {
            if (_moduleBox != null)
            {
                _moduleBox.StackAdded += OnStackChanged;
                _moduleBox.StackRemoved += OnStackChanged;
            }
        }

        // PORTED_RVA: 0x4d8ee2c
        private void DetachCell()
        {
            if (_moduleBox != null)
            {
                _moduleBox.StackAdded -= OnStackChanged;
                _moduleBox.StackRemoved -= OnStackChanged;
                _moduleBox = null;
            }
        }

        // PORTED_RVA: 0x4d8f01c
        private void OnTransportChanged()
        {
            UpdateTransport();
            CallTriggered();
        }

        // PORTED_RVA: 0x4d8ecc0
        private void UpdateTransport()
        {
            DetachCell();
            _moduleBox = _character.Transport?.ModuleBox;
            AttachCell();
        }

        // PORTED_RVA: 0x4d8f06c
        private void OnStackChanged(IInventoryCell _, IInventoryStack stack)
        {
            if (stack != null && stack.Id == _description.StackId)
            {
                CallTriggered();
            }
        }
    }
}

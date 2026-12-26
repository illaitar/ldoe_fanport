// PORTED_CLASS: LdoeClient.Callbacks.InventoryUnsetCallbacks
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Callbacks
{
    public class InventoryUnsetCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly IInventoryModel _inventory;
        private readonly string _slotId;

        // PORTED_RVA: 0x8a85bf0
        public InventoryUnsetCallbacks(IInventoryModel inventory, string slotId)
        {
            _inventory = inventory;
            _slotId = slotId;
        }

        // PORTED_RVA: 0x8a85c34
        public override void Ack(IValue value)
        {
            _inventory.GetSlot(_slotId).SetPredictDiffTs(value.AsLong());
        }

        // PORTED_RVA: 0x8a85dd8
        public override void Fail(IValue value)
        {
            _inventory.GetSlot(_slotId).ResetPrediction();
        }
    }
}

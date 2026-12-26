// PORTED_CLASS: LdoeClient.Callbacks.InventoryUseCallbacks
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Callbacks
{
    public class InventoryUseCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly ISlotModel _slot;

        // PORTED_RVA: 0x8a85efc
        public InventoryUseCallbacks(ISlotModel slot)
        {
            _slot = slot;
        }

        // PORTED_RVA: 0x8a85f2c
        public override void Ack(IValue value)
        {
        }

        // PORTED_RVA: 0x8a85f30
        public override void Fail(IValue value)
        {
            _slot.ResetPrediction();
        }
    }
}

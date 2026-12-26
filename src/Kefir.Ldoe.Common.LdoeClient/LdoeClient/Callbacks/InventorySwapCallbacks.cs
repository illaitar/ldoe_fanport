// PORTED_CLASS: LdoeClient.Callbacks.InventorySwapCallbacks
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Callbacks
{
    public class InventorySwapCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly IInventoryModel _fromInventory;
        private readonly string _fromSlot;
        private readonly IInventoryModel _toInventory;
        private readonly string _toSlot;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x8a85554
        public InventorySwapCallbacks(IInventoryModel fromInventory, string fromSlot, IInventoryModel toInventory, string toSlot, ICallbacks callbacks)
        {
            _fromInventory = fromInventory;
            _fromSlot = fromSlot;
            _toInventory = toInventory;
            _toSlot = toSlot;
            _callbacks = callbacks;
        }

        // PORTED_RVA: 0x8a855e4
        public override void Ack(IValue value)
        {
            _fromInventory.GetSlot(_fromSlot).SetPredictDiffTs(value.AsLong());
            _toInventory.GetSlot(_toSlot).SetPredictDiffTs(value.AsLong());
            _callbacks?.Ack(value);
        }

        // PORTED_RVA: 0x8a85958
        public override void Fail(IValue value)
        {
            _fromInventory.GetSlot(_fromSlot).ResetPrediction();
            _toInventory.GetSlot(_toSlot).ResetPrediction();
            _callbacks?.Fail(value);
        }
    }
}

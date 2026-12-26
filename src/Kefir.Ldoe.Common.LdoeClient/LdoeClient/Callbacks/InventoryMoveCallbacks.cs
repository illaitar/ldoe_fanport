// PORTED_CLASS: LdoeClient.Callbacks.InventoryMoveCallbacks
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Inventories;

namespace LdoeClient.Callbacks
{
    public class InventoryMoveCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly IInventoryModel _fromInventory;
        private readonly string _fromSlot;
        private readonly IInventoryModel _toInventory;
        private readonly string _toSlot;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x8a84eb8
        public InventoryMoveCallbacks(IInventoryModel fromInventory, string fromSlot, IInventoryModel toInventory, string toSlot, ICallbacks callbacks)
        {
            _fromInventory = fromInventory;
            _fromSlot = fromSlot;
            _toInventory = toInventory;
            _toSlot = toSlot;
            _callbacks = callbacks;
        }

        // PORTED_RVA: 0x8a84f48
        public override void Ack(IValue value)
        {
            _fromInventory.GetSlot(_fromSlot).SetPredictDiffTs(value.AsLong());
            _toInventory.GetSlot(_toSlot).SetPredictDiffTs(value.AsLong());
            _callbacks?.Ack(value);
        }

        // PORTED_RVA: 0x8a852bc
        public override void Fail(IValue value)
        {
            _fromInventory.GetSlot(_fromSlot).ResetPrediction();
            _toInventory.GetSlot(_toSlot).ResetPrediction();
            _callbacks?.Fail(value);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters.SimpleInventoryStackPresenter
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters
{
    public class SimpleInventoryStackPresenter : IInventoryStackPresenter, IIdentified
    {
        private readonly IInventoryStack _stack;
        private readonly IInventories _inventories;
        private readonly int _stackMaxAmount;

        // PORTED_RVA: 0x5d7796c
        public string Id => _stack.Id;

        // PORTED_RVA: 0x5d77a0c
        public string SourceId { get; }

        // PORTED_RVA: 0x5d77a14
        public string SourceSection { get; }

        // PORTED_RVA: 0x5d6dd94
        public SimpleInventoryStackPresenter(IInventoryStack stack, IInventories inventories, string sourceSection, string sourceId)
        {
            _stack = stack;
            _inventories = inventories;
            SourceId = sourceId;
            SourceSection = sourceSection;
            _stackMaxAmount = _inventories.GetStackMaxAmountInCell(_stack);
        }

        // PORTED_RVA: 0x5d77a1c
        public int GetAmount()
        {
            return _stack.GetAmount();
        }

        // PORTED_RVA: 0x5d77ac0
        public void SetAmount(int amount)
        {
            _stack.SetAmount(amount);
        }

        // PORTED_RVA: 0x5d77b6c
        public int GetMaxAmount()
        {
            return _stackMaxAmount;
        }

        // PORTED_RVA: 0x5d77b74
        public bool RemoveFromInventory()
        {
            _inventories.RemoveStack(_stack);
            return true;
        }

        // PORTED_RVA: 0x68504c8
        public TStack GetStack<TStack>() where TStack : IInventoryStack
        {
            return (TStack)_stack;
        }
    }
}

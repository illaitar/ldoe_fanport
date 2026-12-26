// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoryStackContext
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using JetBrains.Annotations;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward
{
    public readonly struct InventoryStackContext
    {
        private readonly string _stackId;
        private readonly int _stackAmount;

        // PORTED_RVA: 0x473f1bc
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x473f1c4
        public IInventoryCell Cell { get; }

        // PORTED_RVA: 0x473f1cc
        [CanBeNull]
        public IInventoryStack Stack { get; }

        // PORTED_RVA: 0x473f1d4
        public string StackId => Stack?.Id ?? _stackId;

        // PORTED_RVA: 0x473f27c
        public int StackAmount => Stack != null ? Stack.GetAmount() : _stackAmount;

        // PORTED_RVA: 0x473f32c
        public InventoryStackContext(IInventories inventories, IInventoryCell cell, IInventoryStack stack, string stackId, int stackAmount)
        {
            Inventories = inventories;
            Cell = cell;
            Stack = stack;
            _stackId = stackId;
            _stackAmount = stackAmount;
        }
    }
}

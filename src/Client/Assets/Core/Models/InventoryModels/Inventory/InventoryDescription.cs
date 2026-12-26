using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.Inventory
{
    public class InventoryDescription : global::Assets.Core.Models.Description.Description
    {
        private readonly IDictionary<string, int> _overrideMaxAmountForStacks;

        public HashSet<string> Tags { get; }

        public Dictionary<string, InventoryCellDescription> Cells { get; }

        public int AdditionalCellsCount { get; }

        public bool OnlyOneItemInCell { get; }

        public bool IsVisible { get; }

        public InventoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Cells = BuildTypedDictionaryDescription<InventoryCellDescription>(descrNode.GetNode("cells"));
            AdditionalCellsCount = descrNode.GetInt("additional_cells_count");
            OnlyOneItemInCell = descrNode.GetBool("only_one_item_in_cell");
            Tags = descrNode.GetHashSetString("tags");
            IsVisible = descrNode.GetBool("is_visible", true);
            _overrideMaxAmountForStacks = descrNode.GetDictionaryStringInt("override_max_amount_for_stacks");
        }

        public ValueTuple<bool, int> GetOverrideMaxAmountByStack(IInventoryStack stack)
        {
            return GetOverrideMaxAmountByStack(stack.Id, stack.DefaultMaxAmount());
        }

        public ValueTuple<bool, int> GetOverrideMaxAmountByStack(string stackId, int stackMaxAmount)
        {
            if (_overrideMaxAmountForStacks.TryGetValue(stackId, out int value))
            {
                return new ValueTuple<bool, int>(true, value);
            }
            return new ValueTuple<bool, int>(false, stackMaxAmount);
        }
    }
}

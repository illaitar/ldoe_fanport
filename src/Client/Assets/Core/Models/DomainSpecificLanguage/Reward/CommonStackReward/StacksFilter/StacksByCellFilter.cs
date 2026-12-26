// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.StacksByCellFilter
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class StacksByCellFilter : StacksFilterBase
    {
        private readonly int _cell;
        private readonly int _inventoryIndex;

        // PORTED_RVA: 0x474175c
        public StacksByCellFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _cell = descrNode.GetInt("cell", 0);
            _inventoryIndex = descrNode.GetInt("inventory_index", 0);
        }

        // PORTED_RVA: 0x4741810
        public override bool Check(ref InventoryStackContext stack)
        {
            return stack.Cell.CellIndex == _cell && stack.Cell.InventoryIndex == _inventoryIndex;
        }
    }
}

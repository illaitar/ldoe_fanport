// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EquipCellContainStackRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EquipCellContainStackRequirement : Requirement
    {
        private readonly HashSet<string> _stacks;
        private readonly int _cellIndex;

        // PORTED_RVA: 0x475be1c
        public int CellIndex => _cellIndex;

        // PORTED_RVA: 0x475bd50
        public EquipCellContainStackRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _stacks = descrNode.GetHashSetString("stacks");
            _cellIndex = descrNode.GetInt("cell_index", 0);
        }

        // PORTED_RVA: 0x475be24
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventory inventory = entity.Get<Inventories>("equip").InventoryParts[0];
            if (_cellIndex >= inventory.Cells.Count)
            {
                return false;
            }
            IInventoryCell cell = inventory.Cells[_cellIndex];
            if (cell.IsEmpty())
            {
                return false;
            }
            if (!_stacks.Contains(cell.Stack.GetDescription().Id))
            {
                return false;
            }
            return cell.Stack.GetAmount() > 0;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CellInventoryStackRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CellInventoryStackRequirement : Requirement
    {
        private readonly string _inventory;
        private readonly IAmount _amount;
        private readonly string _stackId;
        private readonly HashSet<string> _stackIds;
        private readonly int _partId;
        private readonly int _cell;

        // PORTED_RVA: 0x47536cc
        public CellInventoryStackRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _amount = BuildDescription<IAmount>(descrNode.GetValue("amount", 0));
            _stackId = descrNode.GetString("stack_id", "");
            _stackIds = descrNode.GetHashSetString("stack_ids");
            _partId = descrNode.GetInt("part_id", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x4753958
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            int requiredAmount = (int)_amount.Generate(entity, arguments);
            IInventoryCell cell = GetCell(entity);
            if (cell.IsEmpty())
            {
                return false;
            }
            if (!CheckStackIds(cell.Stack.GetDescription().Id))
            {
                return false;
            }
            return cell.Stack.GetAmount() >= requiredAmount;
        }

        // PORTED_RVA: 0x4753c70
        public IInventoryCell GetCell(IEntity entity)
        {
            return entity.Get<Inventories>(_inventory).InventoryParts[_partId].Cells[_cell];
        }

        // PORTED_RVA: 0x4753e00
        private bool CheckStackIds(string stackId)
        {
            if (_stackIds.Count > 0)
            {
                return _stackIds.Contains(stackId);
            }
            return stackId == _stackId;
        }
    }
}

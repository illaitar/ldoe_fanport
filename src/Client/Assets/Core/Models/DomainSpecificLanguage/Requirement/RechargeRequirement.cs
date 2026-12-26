// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RechargeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class RechargeRequirement : Requirement
    {
        private readonly string _inventory;
        private readonly int _part;
        private readonly int _cell;
        private readonly string _stack;

        // PORTED_RVA: 0x4774394
        public string Inventory => _inventory;

        // PORTED_RVA: 0x477424c
        public RechargeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
            _stack = descrNode.GetString("stack", "");
        }

        // PORTED_RVA: 0x477439c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IDurabilityInventoryStack stack = GetStack(entity);
            if (stack == null)
            {
                return false;
            }
            int leftCount = stack.DurabilityStackDescription.GetRechargeableLeftCount(stack);
            return stack.DurabilityStackDescription.IsRechargeable && leftCount > 0;
        }

        // PORTED_RVA: 0x47744dc
        private IDurabilityInventoryStack GetStack(IEntity entity)
        {
            IInventoryCell cell = entity.Get<IInventories>(_inventory).InventoryParts[_part].Cells[_cell];
            if (!cell.IsEmpty() && cell.Stack.Id == _stack)
            {
                return cell.Stack as IDurabilityInventoryStack;
            }
            return null;
        }
    }
}

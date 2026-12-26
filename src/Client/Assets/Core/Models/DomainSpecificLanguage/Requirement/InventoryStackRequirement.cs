// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryStackRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InventoryStackRequirement : Requirement
    {
        private readonly string _inventory;
        private readonly IAmount _amount;
        private readonly string _stackId;

        // PORTED_RVA: 0x4766978
        public string Inventory => _inventory;

        // PORTED_RVA: 0x4766814
        public InventoryStackRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
            _stackId = descrNode.GetString("stack_id", "");
        }

        // PORTED_RVA: 0x4766980
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            Inventories inventories = entity.Get<Inventories>(_inventory);
            int targetAmount = (int)_amount.Generate(entity, arguments);
            return inventories.GetStackAmount(_stackId) >= targetAmount;
        }
    }
}

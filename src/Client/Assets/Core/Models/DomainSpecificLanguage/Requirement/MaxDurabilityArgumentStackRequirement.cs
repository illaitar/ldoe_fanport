// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MaxDurabilityArgumentStackRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MaxDurabilityArgumentStackRequirement : Requirement
    {
        // PORTED_RVA: 0x476a510
        public MaxDurabilityArgumentStackRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476a574
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments?.GetObject("inventory_stack") is IDurabilityInventoryStack stack)
            {
                return stack.Durability >= stack.GetDecreasedMaximumDurability();
            }
            return false;
        }
    }
}

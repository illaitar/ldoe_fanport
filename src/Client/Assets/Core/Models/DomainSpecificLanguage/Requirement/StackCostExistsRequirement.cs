// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StackCostExistsRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StackCostExistsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x47785c4
        public StackCostExistsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4778628
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (arguments == null)
            {
                return false;
            }

            object obj = arguments.GetObject("inventory_stack");
            if (obj == null)
            {
                return false;
            }

            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = (global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack)obj;
            return stack.GetDescription().Cost.Amount > 0f;
        }
    }
}

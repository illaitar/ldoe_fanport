// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StackFilterRequirement
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StackFilterRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::System.Collections.Generic.HashSet<string> _stacksIds;
        private readonly global::System.Collections.Generic.HashSet<string> _stacksTags;

        // PORTED_RVA: 0x4778810
        public StackFilterRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stacksIds = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "stacks_ids");
            _stacksTags = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "stacks_tags");
        }

        // PORTED_RVA: 0x47788dc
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
            if (_stacksIds.Contains(stack.Id))
            {
                return true;
            }

            return stack.GetDescription().Tags.Any(_stacksTags.Contains);
        }
    }
}

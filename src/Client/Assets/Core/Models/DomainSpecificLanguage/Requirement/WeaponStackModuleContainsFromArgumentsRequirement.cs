// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.WeaponStackModuleContainsFromArgumentsRequirement
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class WeaponStackModuleContainsFromArgumentsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::System.Collections.Generic.HashSet<string> _modules;

        // PORTED_RVA: 0x477f188
        public WeaponStackModuleContainsFromArgumentsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _modules = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "modules");
        }

        // PORTED_RVA: 0x477f220
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (arguments != null)
            {
                (bool found, global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack stack) = arguments.TryGet<global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack>("inventory_stack");
                if (found && stack != null)
                {
                    return stack.Slots.Any(module => _modules.Contains(module.Value.CurrentModule.Id));
                }
            }
            return false;
        }
    }
}

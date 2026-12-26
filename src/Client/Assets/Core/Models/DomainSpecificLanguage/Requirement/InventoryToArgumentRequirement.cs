// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryToArgumentRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class InventoryToArgumentRequirement : Requirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4766b08
        protected InventoryToArgumentRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x4766bc4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventory inventory = GetInventory(entity, arguments);
            return _requirement.Check(entity, GetFilledArguments((Arguments.Arguments)arguments, inventory));
        }

        // PORTED_RVA: 0x4766cf0
        private IArguments GetFilledArguments(Arguments.Arguments arguments, IInventory inventory)
        {
            arguments ??= new Arguments.Arguments();
            arguments.Set("inventory", inventory);
            return arguments;
        }

        protected abstract IInventory GetInventory(IEntity entity, IArguments arguments);
    }
}

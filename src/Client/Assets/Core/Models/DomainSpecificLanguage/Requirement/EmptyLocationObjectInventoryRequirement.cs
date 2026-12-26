// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EmptyLocationObjectInventoryRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EmptyLocationObjectInventoryRequirement : Requirement
    {
        private readonly string _inventoryKind;

        // PORTED_RVA: 0x475a6d4
        public EmptyLocationObjectInventoryRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventoryKind = descrNode.GetString("inventory_kind", "default");
        }

        // PORTED_RVA: 0x475a788
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments?.GetObject("location") is LocationModel location &&
                arguments.GetObject("location_object") is ILocationObject locationObject)
            {
                IInventories inventory = locationObject.GetInventory(location, _inventoryKind);
                if (inventory != null)
                {
                    return inventory.IsEmpty();
                }
            }
            return true;
        }
    }
}

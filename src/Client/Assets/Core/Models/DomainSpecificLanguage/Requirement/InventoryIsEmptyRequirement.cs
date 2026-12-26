// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryIsEmptyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InventoryIsEmptyRequirement : Requirement
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x4765568
        public string Inventory => _inventory;

        // PORTED_RVA: 0x4765570
        public InventoryIsEmptyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x4765620
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.TryGet<IInventories>(_inventory);
            if (inventories == null)
            {
                return false;
            }
            return inventories.IsEmpty();
        }
    }
}

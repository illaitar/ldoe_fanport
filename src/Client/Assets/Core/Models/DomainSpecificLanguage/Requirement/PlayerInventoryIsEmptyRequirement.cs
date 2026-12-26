// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryIsEmptyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryIsEmptyRequirement : Requirement
    {
        private readonly string _inventory;

        // PORTED_RVA: 0x476dff8
        public string Inventory => _inventory;

        // PORTED_RVA: 0x476df48
        public PlayerInventoryIsEmptyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x476e000
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.PlayerInventories.Get(_inventory).IsEmpty();
        }
    }
}

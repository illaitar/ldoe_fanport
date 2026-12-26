// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EntityInventoryEmptySlotsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class EntityInventoryEmptySlotsRequirement : InventoryEmptySlotsRequirement
    {
        // PORTED_RVA: 0x475b58c
        public EntityInventoryEmptySlotsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475ba0c
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}

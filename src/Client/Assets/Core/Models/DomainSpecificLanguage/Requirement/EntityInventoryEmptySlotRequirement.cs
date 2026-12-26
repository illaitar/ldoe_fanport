// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EntityInventoryEmptySlotRequirement
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EntityInventoryEmptySlotRequirement : InventoryEmptySlotRequirement
    {
        // PORTED_RVA: 0x475b438
        public EntityInventoryEmptySlotRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475b4cc
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}

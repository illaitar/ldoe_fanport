// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryEmptySlotRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InventoryEmptySlotRequirement : InventoryRequirementBase
    {
        protected readonly string _inventory;

        // PORTED_RVA: 0x475b43c
        public InventoryEmptySlotRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x4764348
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventoryStack rewardStack = entity.Context.References.GetInventoryStack(_rewardStack, _rewardStackAmount);
            IInventories inventories = GetInventories(entity);
            return CheckFreeCellsCount(inventories, rewardStack)
                || CheckPriceFreeCell(inventories, rewardStack)
                || CheckStackMerge(inventories, rewardStack);
        }

        // PORTED_RVA: 0x4764474
        public IInventories ResolveInventories(IEntity entity)
        {
            return GetInventories(entity);
        }

        // PORTED_RVA: 0x4764480
        protected virtual IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IEntity>("character").Get<IInventories>(_inventory);
        }
    }
}

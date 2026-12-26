// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.InventoryRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement
{
    public class InventoryRequirement : Requirement
    {
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly IStacksFilter _stacksFilter;
        private readonly ICommonInventoryChecker _checker;

        // PORTED_RVA: 0x4781218
        public InventoryRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventoriesGetter = BuildTyped<IInventoriesGetter>(descrNode.GetNode("inventories_getter"));
            _stacksFilter = BuildTyped<IStacksFilter>(descrNode.GetNode("stacks_filter"));
            _checker = BuildTyped<ICommonInventoryChecker>(descrNode.GetNode("checker"));
        }

        // PORTED_RVA: 0x4781394
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return _inventoriesGetter.GetInventories(entity);
        }

        // PORTED_RVA: 0x478143c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IEnumerable<CommonInventoriesContext> inventories = GetInventories(entity);
            return _checker.Check(entity, _stacksFilter.GetStacks(inventories));
        }
    }
}

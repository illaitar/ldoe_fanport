// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount.InventoryAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount
{
    public sealed class InventoryAmount : global::Assets.Core.Models.DomainSpecificLanguage.Amount.Amount
    {
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly IStacksFilter _stacksFilter;
        private readonly ICommonInventoryAmount _amount;

        // PORTED_RVA: 0x47eee44
        public InventoryAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoriesGetter = BuildTyped<IInventoriesGetter>(descrNode.GetNode("inventories_getter"));
            _stacksFilter = BuildTyped<IStacksFilter>(descrNode.GetNode("stacks_filter"));
            _amount = BuildTyped<ICommonInventoryAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47eefa0
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return _inventoriesGetter.GetInventories(entity);
        }

        // PORTED_RVA: 0x47ef048
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return _amount.Generate(entity, _stacksFilter.GetStacks(GetInventories(entity)));
        }
    }
}

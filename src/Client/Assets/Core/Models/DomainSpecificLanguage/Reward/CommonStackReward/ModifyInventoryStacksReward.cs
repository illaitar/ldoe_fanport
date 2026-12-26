// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.ModifyInventoryStacksReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksModifier;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward
{
    public class ModifyInventoryStacksReward : Reward
    {
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly IStacksFilter _stacksFilter;
        private readonly IStacksModifier _stacksModifier;

        // PORTED_RVA: 0x473f398
        public ModifyInventoryStacksReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoriesGetter = BuildTypedDescription<IInventoriesGetter>(descrNode.GetNode("inventories_getter"));
            _stacksFilter = BuildTypedDescription<IStacksFilter>(descrNode.GetNode("stacks_filter"));
            _stacksModifier = BuildTypedDescription<IStacksModifier>(descrNode.GetNode("stacks_modifier"));
        }

        // PORTED_RVA: 0x473f4f4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InventoryStackContext[] stacks = GetStacks(GetInventories(entity)).ToArray();
            for (int i = 0; i < stacks.Length; i++)
            {
                Modify(entity, ref stacks[i]);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x473f734
        private void Modify(IEntity context, ref InventoryStackContext stackContext)
        {
            _stacksModifier.Modify(context, ref stackContext);
        }

        // PORTED_RVA: 0x473f5e4
        private IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return _inventoriesGetter.GetInventories(entity);
        }

        // PORTED_RVA: 0x473f68c
        private IEnumerable<InventoryStackContext> GetStacks(IEnumerable<CommonInventoriesContext> inventories)
        {
            return _stacksFilter.GetStacks(inventories);
        }
    }
}

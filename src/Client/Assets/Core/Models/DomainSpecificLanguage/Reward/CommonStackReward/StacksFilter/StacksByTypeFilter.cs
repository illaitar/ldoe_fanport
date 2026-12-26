// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.StacksByTypeFilter
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class StacksByTypeFilter : StacksFilterBase
    {
        private readonly string _stackType;

        // PORTED_RVA: 0x4741ce8
        public StacksByTypeFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stackType = descrNode.GetString("stack_type", "");
        }

        // PORTED_RVA: 0x4741d8c
        public override bool Check(ref InventoryStackContext stack)
        {
            InventoryStackDescription description = stack.Stack?.GetDescription() ?? References.Instance.InventoryStacks[stack.StackId];
            return description.Type == _stackType;
        }
    }
}

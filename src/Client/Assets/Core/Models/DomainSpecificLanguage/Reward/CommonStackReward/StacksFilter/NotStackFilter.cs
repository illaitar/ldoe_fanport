// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.NotStackFilter
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class NotStackFilter : StacksFilterBase
    {
        private readonly IStacksFilter _stacksFilter;

        // PORTED_RVA: 0x47415fc
        public NotStackFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stacksFilter = BuildTypedDescription<IStacksFilter>(descrNode.GetNode("stacks_filter"));
        }

        // PORTED_RVA: 0x47416a4
        public override bool Check(ref InventoryStackContext cellStack)
        {
            return !_stacksFilter.Check(ref cellStack);
        }
    }
}

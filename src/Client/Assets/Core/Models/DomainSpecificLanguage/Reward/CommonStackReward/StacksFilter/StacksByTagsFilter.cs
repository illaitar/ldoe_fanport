// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.StacksByTagsFilter
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class StacksByTagsFilter : StacksFilterBase
    {
        private readonly HashSet<string> _tags;

        // PORTED_RVA: 0x4741b1c
        public StacksByTagsFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _tags = descrNode.GetHashSetString("tags");
        }

        // PORTED_RVA: 0x4741ba8
        public override bool Check(ref InventoryStackContext stack)
        {
            InventoryStackDescription description = stack.Stack?.GetDescription() ?? References.Instance.InventoryStacks[stack.StackId];
            return description.Tags.ContainsAny(_tags);
        }
    }
}

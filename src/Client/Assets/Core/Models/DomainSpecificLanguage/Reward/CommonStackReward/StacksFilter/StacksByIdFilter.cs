// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.StacksByIdFilter
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class StacksByIdFilter : StacksFilterBase
    {
        private readonly string _id;

        // PORTED_RVA: 0x4741948
        public StacksByIdFilter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x47419ec
        public override bool Check(ref InventoryStackContext stack)
        {
            InventoryStackDescription description = stack.Stack?.GetDescription() ?? References.Instance.InventoryStacks[stack.StackId];
            return description.Id == _id;
        }
    }
}

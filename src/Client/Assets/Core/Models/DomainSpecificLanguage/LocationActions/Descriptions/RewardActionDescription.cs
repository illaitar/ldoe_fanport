// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RewardActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RewardActionDescription : DelayLocationActionDescription
    {
        public IReward Reward
        {
            // PORTED_RVA: 0x45e22dc
            get;
        }

        // PORTED_RVA: 0x45e22e4
        public RewardActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}

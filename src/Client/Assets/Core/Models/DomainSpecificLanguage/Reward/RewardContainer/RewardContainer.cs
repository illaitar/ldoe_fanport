// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer.RewardContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer
{
    public class RewardContainer : Description.Description, IRewardContainer, IDescription, IIdentified
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x473c154
        public IReward Reward => _reward;

        // PORTED_RVA: 0x473c0d8
        public RewardContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Challenges.Descriptions.SingleChallengeQuestDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Challenges.Descriptions
{
    public class SingleChallengeQuestDescription : global::Assets.Core.Models.Description.Description
    {
        public string ResourceId { get; }
        public IReward ResetReward { get; }
        public IReward StartReward { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5e62070
        public SingleChallengeQuestDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", "");
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            ResetReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reset_reward"));
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}

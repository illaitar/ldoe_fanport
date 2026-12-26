// PORTED_CLASS: Assets.Core.Models.Challenges.Descriptions.SingleChallengeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Challenges.Descriptions
{
    public class SingleChallengeDescription : global::Assets.Core.Models.Description.Description
    {
        public int Time { get; }
        public int WaitTime { get; }
        public int MaxPoints { get; }
        public string QuestId { get; }
        public string RatingId { get; }
        public IReward Reward { get; }
        public IReward StartReward { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5e61e08
        public SingleChallengeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = descrNode.GetInt("time", 0);
            WaitTime = descrNode.GetInt("wait_time", 0);
            MaxPoints = descrNode.GetInt("max_points", 0);
            QuestId = descrNode.GetString("quest_id", "");
            RatingId = descrNode.GetString("rating_id", "");
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            StartReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_reward"));
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}

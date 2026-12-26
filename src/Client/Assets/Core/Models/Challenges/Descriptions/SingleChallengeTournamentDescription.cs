// PORTED_CLASS: Assets.Core.Models.Challenges.Descriptions.SingleChallengeTournamentDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Challenges.Descriptions
{
    public class SingleChallengeTournamentDescription : global::Assets.Core.Models.Description.Description
    {
        public IReward Reward { get; }
        public IRequirement Requirement { get; }
        public IRequirement StartRequirement { get; }
        public List<int> StartDelay { get; }
        public List<string> Challenges { get; }

        // PORTED_RVA: 0x5e62224
        public SingleChallengeTournamentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            StartRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("start_requirement"));
            StartDelay = descrNode.GetIntList("start_delay");
            Challenges = descrNode.GetStringList("challenges");
        }
    }
}

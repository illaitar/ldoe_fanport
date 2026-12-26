// PORTED_CLASS: Assets.Core.Models.Challenges.Descriptions.SingleChallengesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Challenges.Descriptions
{
    public class SingleChallengesDescription : global::Assets.Core.Models.Description.Description
    {
        public Descriptions<SingleChallengeDescription> Challenges { get; }
        public Descriptions<SingleChallengeQuestDescription> Quests { get; }
        public Descriptions<SingleChallengeTournamentDescription> Tournaments { get; }

        // PORTED_RVA: 0x5e623e4
        public SingleChallengesDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Quests = CreateDescriptions<SingleChallengeQuestDescription>(descrNode.GetNode("quests"));
            Challenges = CreateDescriptions<SingleChallengeDescription>(descrNode.GetNode("challenges"));
            Tournaments = CreateDescriptions<SingleChallengeTournamentDescription>(descrNode.GetNode("tournaments"));
        }
    }
}

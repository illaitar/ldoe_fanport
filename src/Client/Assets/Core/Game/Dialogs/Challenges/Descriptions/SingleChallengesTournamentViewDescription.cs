// PORTED_CLASS: Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesTournamentViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Challenges.Descriptions
{
    public class SingleChallengesTournamentViewDescription
    {
        public Dictionary<string, SingleChallengesRewardViewDescription> Variants { get; }

        // PORTED_RVA: 0x527c550
        public SingleChallengesTournamentViewDescription(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> variantsNode = descrNode.GetNode("variants");
            Variants = new Dictionary<string, SingleChallengesRewardViewDescription>();
            foreach (KeyValuePair<string, object> pair in variantsNode)
            {
                Variants[pair.Key] = new SingleChallengesRewardViewDescription((IDictionary<string, object>)pair.Value);
            }
        }
    }
}

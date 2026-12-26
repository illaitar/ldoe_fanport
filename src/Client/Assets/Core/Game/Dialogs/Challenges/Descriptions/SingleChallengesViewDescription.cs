// PORTED_CLASS: Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Challenges.Descriptions
{
    public class SingleChallengesViewDescription
    {
        public Dictionary<string, SingleChallengesQuestViewDescription> Quests { get; }
        public Dictionary<string, SingleChallengesTournamentViewDescription> Tournaments { get; }

        // PORTED_RVA: 0x527c954
        public SingleChallengesViewDescription(IDictionary<string, object> descrNode)
        {
            Quests = new Dictionary<string, SingleChallengesQuestViewDescription>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("quests"))
            {
                Quests.Add(pair.Key, new SingleChallengesQuestViewDescription((IDictionary<string, object>)pair.Value));
            }

            Tournaments = new Dictionary<string, SingleChallengesTournamentViewDescription>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("tournaments"))
            {
                Tournaments.Add(pair.Key, new SingleChallengesTournamentViewDescription((IDictionary<string, object>)pair.Value));
            }
        }
    }
}

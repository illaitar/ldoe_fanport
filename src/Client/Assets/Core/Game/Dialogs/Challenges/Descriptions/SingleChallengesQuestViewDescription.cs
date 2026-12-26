// PORTED_CLASS: Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesQuestViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Challenges.Descriptions
{
    public class SingleChallengesQuestViewDescription
    {
        public string Max { get; }
        public string Description { get; }

        // PORTED_RVA: 0x527bbd4
        public SingleChallengesQuestViewDescription(IDictionary<string, object> descrNode)
        {
            Max = descrNode.GetString("max", "");
            Description = descrNode.GetString("description", "");
        }
    }
}

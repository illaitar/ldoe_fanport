// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.LadderClimbingLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class LadderClimbingLocationActionDescription : SimpleLocationActionDescription
    {
        public float Duration
        {
            // PORTED_RVA: 0x45de0b0
            get;
        }

        public float ClimbDuration
        {
            // PORTED_RVA: 0x45de0b8
            get;
        }

        public IReward ClimbReward
        {
            // PORTED_RVA: 0x45de0c0
            get;
        }

        public IReward CompleteReward
        {
            // PORTED_RVA: 0x45de0c8
            get;
        }

        // PORTED_RVA: 0x45de0d0
        public LadderClimbingLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
            ClimbDuration = descrNode.GetFloat("climb_duration", Duration);
            ClimbReward = BuildTypedDescription<IReward>(descrNode.GetNode("climb_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.GetNode("complete_reward"));
        }
    }
}

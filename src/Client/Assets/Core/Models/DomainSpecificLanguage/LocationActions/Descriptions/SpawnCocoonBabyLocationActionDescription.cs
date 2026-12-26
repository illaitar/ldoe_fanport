// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SpawnCocoonBabyLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SpawnCocoonBabyLocationActionDescription : LocationActionDescriptionBase
    {
        public float Duration
        {
            // PORTED_RVA: 0x45e420c
            get;
        }

        public IReward Reward
        {
            // PORTED_RVA: 0x45e4214
            get;
        }

        // PORTED_RVA: 0x45e421c
        public SpawnCocoonBabyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}

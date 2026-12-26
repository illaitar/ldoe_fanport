// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseLyingObjectLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseLyingObjectLocationActionDescription : LocationActionDescriptionBase
    {
        public float Delay
        {
            // PORTED_RVA: 0x45e7054
            get;
            // PORTED_RVA: 0x45e705c
            private set;
        }

        public string TakeRewardId
        {
            // PORTED_RVA: 0x45e7064
            get;
            // PORTED_RVA: 0x45e706c
            private set;
        }

        // PORTED_RVA: 0x45e7074
        public UseLyingObjectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
            TakeRewardId = descrNode.GetString("take_reward_id");
        }
    }
}

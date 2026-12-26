// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.GrenadeFishShockCollisionLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class GrenadeFishShockCollisionLocationActionDescription : SimpleLocationActionDescription
    {
        public string Reward
        {
            // PORTED_RVA: 0x45dcb90
            get;
        }

        public float Delay
        {
            // PORTED_RVA: 0x45dcb98
            get;
        }

        // PORTED_RVA: 0x45dcba0
        public GrenadeFishShockCollisionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = descrNode.GetString("reward", string.Empty);
            Delay = descrNode.GetFloat("delay");
        }
    }
}

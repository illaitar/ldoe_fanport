// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterHealingLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterHealingLocationActionDescription : LocationActionDescriptionBase
    {
        public double HealthAmount
        {
            // PORTED_RVA: 0x45d9098
            get;
        }

        public double HealingCount
        {
            // PORTED_RVA: 0x45d90a0
            get;
        }

        public double HealingInterval
        {
            // PORTED_RVA: 0x45d90a8
            get;
        }

        // PORTED_RVA: 0x45d90b0
        public CharacterHealingLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HealthAmount = descrNode.GetFloat("health_amount");
            HealingCount = descrNode.GetFloat("healing_count");
            HealingInterval = descrNode.GetFloat("healing_interval");
        }
    }
}

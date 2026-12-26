// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.IncSpeedTrapLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class IncSpeedTrapLocationActionDescription : SimpleLocationActionDescription
    {
        public string SlowAmountId
        {
            // PORTED_RVA: 0x45dd66c
            get;
            // PORTED_RVA: 0x45dd674
            private set;
        }

        // PORTED_RVA: 0x45dd67c
        public IncSpeedTrapLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlowAmountId = descrNode.GetString("slow_amount_id", string.Empty);
        }
    }
}

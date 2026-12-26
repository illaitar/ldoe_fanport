// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TickLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TickLocationActionDescription : LocationActionDescriptionBase
    {
        public float TickTime
        {
            // PORTED_RVA: 0x45e6628
            get;
        }

        // PORTED_RVA: 0x45e6630
        protected TickLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TickTime = descrNode.GetFloat("tick_time");
        }
    }
}

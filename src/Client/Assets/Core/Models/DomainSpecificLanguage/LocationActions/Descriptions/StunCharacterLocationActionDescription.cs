// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.StunCharacterLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class StunCharacterLocationActionDescription : LocationActionDescriptionBase
    {
        public double Duration
        {
            // PORTED_RVA: 0x45e51d8
            get;
            // PORTED_RVA: 0x45e51e0
            private set;
        }

        // PORTED_RVA: 0x45e51e8
        public StunCharacterLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetDouble("duration");
        }
    }
}

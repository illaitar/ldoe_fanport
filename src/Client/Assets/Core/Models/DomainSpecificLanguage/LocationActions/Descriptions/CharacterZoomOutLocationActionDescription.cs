// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterZoomOutLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterZoomOutLocationActionDescription : LocationActionDescriptionBase
    {
        public double Delay
        {
            // PORTED_RVA: 0x45d9620
            get;
            // PORTED_RVA: 0x45d9628
            private set;
        }

        // PORTED_RVA: 0x45d9630
        public CharacterZoomOutLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterRollLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterRollLocationActionDescription : LocationActionDescriptionBase
    {
        public double Delay
        {
            // PORTED_RVA: 0x45d9240
            get;
        }

        // PORTED_RVA: 0x45d9248
        public CharacterRollLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
        }
    }
}

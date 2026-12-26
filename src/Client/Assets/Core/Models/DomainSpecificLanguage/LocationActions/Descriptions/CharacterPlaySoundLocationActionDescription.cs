// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterPlaySoundLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterPlaySoundLocationActionDescription : LocationActionDescriptionBase
    {
        public IRequirement StartRequirement
        {
            // PORTED_RVA: 0x45d9198
            get;
        }

        // PORTED_RVA: 0x45d91a0
        public CharacterPlaySoundLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("start_requirement"));
        }
    }
}

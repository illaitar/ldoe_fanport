// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterLeaveLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterLeaveLocationActionDescription : LocationActionDescriptionBase
    {
        // PORTED_RVA: 0x45d9194
        public CharacterLeaveLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterAutoLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterAutoLocationActionDescription : LocationActionDescriptionBase
    {
        public HashSet<string> Items
        {
            // PORTED_RVA: 0x45d8eb0
            get;
        }

        // PORTED_RVA: 0x45d8eb8
        public CharacterAutoLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Items = descrNode.GetHashSetString("items");
        }
    }
}

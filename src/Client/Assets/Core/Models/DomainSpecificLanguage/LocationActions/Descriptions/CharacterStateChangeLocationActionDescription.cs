// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterStateChangeLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterStateChangeLocationActionDescription : LocationActionDescriptionBase
    {
        public string State
        {
            // PORTED_RVA: 0x45d9464
            get;
        }

        // PORTED_RVA: 0x45d946c
        public CharacterStateChangeLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            State = descrNode.GetString("state", string.Empty);
        }
    }
}

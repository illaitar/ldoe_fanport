// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SpawnCharacterLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SpawnCharacterLocationActionDescription : LocationActionDescriptionBase
    {
        public string Avatar
        {
            // PORTED_RVA: 0x45e3518
            get;
        }

        public string Behaviour
        {
            // PORTED_RVA: 0x45e3520
            get;
        }

        // PORTED_RVA: 0x45e3528
        public SpawnCharacterLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Avatar = descrNode.GetString("avatar");
            Behaviour = descrNode.GetString("behaviour");
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponPerkObjectLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponPerkObjectLocationActionDescription : SimpleLocationActionDescription
    {
        public List<string> UseResolverIds
        {
            // PORTED_RVA: 0x45e7664
            get;
            // PORTED_RVA: 0x45e766c
            private set;
        }

        // PORTED_RVA: 0x45e7674
        public WeaponPerkObjectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseResolverIds = descrNode.GetStringList("use_resolver_ids");
        }
    }
}

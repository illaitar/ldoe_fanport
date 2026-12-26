// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SimpleWeaponAttackLocationActionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SimpleWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        // PORTED_RVA: 0x45e3388
        public SimpleWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

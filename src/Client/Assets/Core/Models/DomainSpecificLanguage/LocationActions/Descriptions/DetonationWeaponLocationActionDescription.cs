// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DetonationWeaponLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DetonationWeaponLocationActionDescription : WeaponAttackEffectPerkLocationActionDescription
    {
        // PORTED_RVA: 0x45dbb74
        public DetonationWeaponLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

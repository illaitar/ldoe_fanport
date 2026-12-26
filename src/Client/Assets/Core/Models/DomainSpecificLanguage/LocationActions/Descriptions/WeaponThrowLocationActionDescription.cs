// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponThrowLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponThrowLocationActionDescription : WeaponPerkAttackLocationActionDescription
    {
        public string FlyAction
        {
            // PORTED_RVA: 0x45e76f4
            get;
            // PORTED_RVA: 0x45e76fc
            private set;
        }

        // PORTED_RVA: 0x45e7704
        public WeaponThrowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FlyAction = descrNode.GetString("fly_action");
        }
    }
}

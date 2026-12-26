// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BikeWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BikeWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float AfterAttackDelay
        {
            // PORTED_RVA: 0x45d6fdc
            get;
            // PORTED_RVA: 0x45d6fe4
            private set;
        }

        // PORTED_RVA: 0x45d6fec
        public BikeWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AfterAttackDelay = descrNode.GetFloat("after_attack_delay");
        }
    }
}

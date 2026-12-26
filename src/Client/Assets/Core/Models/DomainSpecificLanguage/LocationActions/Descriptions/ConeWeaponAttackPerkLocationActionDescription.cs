// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ConeWeaponAttackPerkLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ConeWeaponAttackPerkLocationActionDescription : ConeWeaponAttackLocationActionDescription
    {
        public float DamageModifier
        {
            // PORTED_RVA: 0x45da8a0
            get;
        }

        public float Delay
        {
            // PORTED_RVA: 0x45da8a8
            get;
        }

        public int DurabilityPrice
        {
            // PORTED_RVA: 0x45da8b0
            get;
        }

        // PORTED_RVA: 0x45da8b8
        public ConeWeaponAttackPerkLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageModifier = descrNode.GetFloat("damage_modifier");
            Delay = descrNode.GetFloat("delay");
            DurabilityPrice = descrNode.GetInt("durability_price");
        }
    }
}

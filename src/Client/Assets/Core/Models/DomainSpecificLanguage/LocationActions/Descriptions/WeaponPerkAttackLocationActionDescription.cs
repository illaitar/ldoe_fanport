// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponPerkAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponPerkAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float DamageModifier
        {
            // PORTED_RVA: 0x45e763c
            get;
        }

        public float Delay
        {
            // PORTED_RVA: 0x45e7644
            get;
        }

        public int DurabilityPrice
        {
            // PORTED_RVA: 0x45e764c
            get;
        }

        public List<string> AttackActions
        {
            // PORTED_RVA: 0x45e7654
            get;
        }

        public List<string> IgnoreAttackActionsTags
        {
            // PORTED_RVA: 0x45e765c
            get;
        }

        // PORTED_RVA: 0x45e5dd8
        public WeaponPerkAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageModifier = descrNode.GetFloat("damage_modifier");
            Delay = descrNode.GetFloat("delay");
            DurabilityPrice = descrNode.GetInt("durability_price");
            AttackActions = descrNode.GetStringList("attack_actions");
            IgnoreAttackActionsTags = descrNode.GetStringList("ignore_attack_actions_tags");
        }
    }
}

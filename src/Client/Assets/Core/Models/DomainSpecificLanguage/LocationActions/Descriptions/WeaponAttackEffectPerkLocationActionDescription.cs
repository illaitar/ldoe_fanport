// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponAttackEffectPerkLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponAttackEffectPerkLocationActionDescription : WeaponPerkAttackLocationActionDescription
    {
        public string EffectId
        {
            // PORTED_RVA: 0x45e74ac
            get;
        }

        // PORTED_RVA: 0x45e74b4
        public WeaponAttackEffectPerkLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectId = descrNode.GetString("effect_id");
        }
    }
}

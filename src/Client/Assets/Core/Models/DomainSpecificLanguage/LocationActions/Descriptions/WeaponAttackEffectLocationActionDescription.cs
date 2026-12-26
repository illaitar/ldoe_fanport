// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.WeaponAttackEffectLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class WeaponAttackEffectLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public string EffectId
        {
            // PORTED_RVA: 0x45e7400
            get;
            // PORTED_RVA: 0x45e7408
            private set;
        }

        // PORTED_RVA: 0x45e7410
        public WeaponAttackEffectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            EffectId = descrNode.GetString("effect_id");
        }
    }
}

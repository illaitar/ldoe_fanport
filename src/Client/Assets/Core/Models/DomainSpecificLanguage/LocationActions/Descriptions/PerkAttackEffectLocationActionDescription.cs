// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PerkAttackEffectLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PerkAttackEffectLocationActionDescription : WeaponAttackEffectLocationActionDescription
    {
        public float Delay;
        // PORTED_RVA: 0x45e04a0
        public PerkAttackEffectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay");
        }
    }
}

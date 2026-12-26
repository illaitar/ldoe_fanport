// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponFollowAttackDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponFollowAttackDescription : SwitchWeaponFollowBehaviourDescription
    {
        // PORTED_RVA: 0x467e14c
        public SwitchWeaponFollowAttackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x467e154
        public override IBehaviour GetBehaviour()
        {
            return new SwitchWeaponFollowAttackBehaviour(this);
        }
    }
}

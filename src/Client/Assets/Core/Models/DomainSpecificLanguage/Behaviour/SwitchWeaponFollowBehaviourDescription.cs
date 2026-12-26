// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.SwitchWeaponFollowBehaviourDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class SwitchWeaponFollowBehaviourDescription : SwitchWeaponAttackBehaviourDescription
    {
        // PORTED_RVA: 0x467e150
        public SwitchWeaponFollowBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x467e214
        public override IBehaviour GetBehaviour()
        {
            return new SwitchWeaponFollowBehaviour(this);
        }
    }
}

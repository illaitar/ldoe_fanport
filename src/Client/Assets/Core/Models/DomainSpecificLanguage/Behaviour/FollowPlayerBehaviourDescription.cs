// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.FollowPlayerBehaviourDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class FollowPlayerBehaviourDescription : AttackBehaviourDescription
    {
        // PORTED_RVA: 0x467a3c8
        public FollowPlayerBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x467a3cc
        public override IBehaviour GetBehaviour()
        {
            return new FollowPlayerBehaviour(this);
        }
    }
}

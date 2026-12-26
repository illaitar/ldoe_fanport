// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.AttackTargetResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.Users.LocationObject
{
    public class AttackTargetResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x606f9dc
        public AttackTargetResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606f9e4
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return ((CharacterModel)owner).Weapon.AttackAction;
        }
    }
}

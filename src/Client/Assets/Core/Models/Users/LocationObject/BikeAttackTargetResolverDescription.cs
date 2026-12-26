// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.BikeAttackTargetResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.Users.LocationObject
{
    public class BikeAttackTargetResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x606fba4
        public BikeAttackTargetResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606fbac
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return ((CharacterModel)owner).Weapon.AttackFromBikeAction;
        }

        // PORTED_RVA: 0x606fc1c
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            owner.GetProperty<global::Assets.Core.Models.States.States>("states").Activate("attack_pressed");
            base.Resolve(context, owner, target);
        }
    }
}

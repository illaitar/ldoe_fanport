// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.DistanceDamageChangeResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class DistanceDamageChangeResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x60715d4
        public DistanceDamageChangeResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60715dc
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "distance_damage_change";
        }
    }
}

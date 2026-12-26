// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.MotorcycleDriverLeaveLocationActionResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.Users.LocationObject
{
    public class MotorcycleDriverLeaveLocationActionResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607d120
        public MotorcycleDriverLeaveLocationActionResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607d124
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return context.Player.Character == ((TransportModel)owner).Driver
                ? "player_driver_leave_location"
                : "character_driver_leave_location";
        }
    }
}

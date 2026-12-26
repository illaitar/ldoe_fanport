// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.CharacterLeaveLocationActionResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class CharacterLeaveLocationActionResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x6070484
        public CharacterLeaveLocationActionResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607048c
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return context.Player.Character == owner
                ? "player_leave_location"
                : "character_leave_location";
        }
    }
}

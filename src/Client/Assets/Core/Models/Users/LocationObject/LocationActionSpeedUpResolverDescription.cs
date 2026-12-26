// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionSpeedUpResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionSpeedUpResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x6077ab0
        public LocationActionSpeedUpResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6077ab4
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_speed_up";
        }

        // PORTED_RVA: 0x6077af4
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_right_slot";
        }
    }
}

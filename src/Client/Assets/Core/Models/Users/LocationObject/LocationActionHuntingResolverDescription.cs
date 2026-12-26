// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionHuntingResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionHuntingResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x60774c8
        public LocationActionHuntingResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60774cc
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_hunting";
        }

        // PORTED_RVA: 0x607750c
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_left_slot";
        }
    }
}

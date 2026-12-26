// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionAutoResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionAutoResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x60770e0
        public LocationActionAutoResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60770e8
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_auto";
        }

        // PORTED_RVA: 0x6077128
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_left_slot";
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionZoomOutResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionZoomOutResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x6077b34
        public LocationActionZoomOutResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6077b38
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_zoom_out";
        }

        // PORTED_RVA: 0x6077b78
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_left_slot";
        }
    }
}

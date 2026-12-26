// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionHealingResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionHealingResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x6077444
        public LocationActionHealingResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6077448
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_healing";
        }

        // PORTED_RVA: 0x6077488
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_left_slot";
        }
    }
}

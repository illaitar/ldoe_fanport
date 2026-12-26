// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionCharacterRollResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionCharacterRollResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x6077168
        public LocationActionCharacterRollResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607716c
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "character_roll";
        }

        // PORTED_RVA: 0x60771ac
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_right_slot";
        }
    }
}

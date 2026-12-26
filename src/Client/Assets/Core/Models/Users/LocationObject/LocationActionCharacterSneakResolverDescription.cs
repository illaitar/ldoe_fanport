// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionCharacterSneakResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.States;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationActionCharacterSneakResolverDescription : LocationCharacterUseSlotResolverDescription
    {
        // PORTED_RVA: 0x60771ec
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return owner.GetProperty<IStates>("states")["player_stealth"].Activated
                ? "character_sneak_deactivate"
                : "character_sneak_activate";
        }

        // PORTED_RVA: 0x6077400
        protected override string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_right_slot";
        }

        // PORTED_RVA: 0x6077440
        public LocationActionCharacterSneakResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

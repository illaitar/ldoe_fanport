// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.WeaponPerkUseResolverDescription
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;

namespace Assets.Core.Models.Users.LocationObject
{
    public class WeaponPerkUseResolverDescription : LocationActionResolverDescription
    {
        private const string UseSlotAction = "use_weapon_slot";

        // PORTED_RVA: 0x6082d74
        public WeaponPerkUseResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6082d78
        public override void Resolve(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            base.Resolve(context, owner, target);
            AddActionToLocation(UseSlotAction, context, owner, target);
        }

        // PORTED_RVA: 0x6082df8
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            string perkId = context.Player.Get<PlayerPerkSlots>("perk_slots")["weapon"].CurrentPerkId;
            PlayerPerk perk = context.Player.Get<global::Assets.Core.Models.PlayerPerks.PlayerPerks>("perks")[perkId];
            return ((PlayerWeaponPerkDescription)perk.Description).ActionId;
        }
    }
}

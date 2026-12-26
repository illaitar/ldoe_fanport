// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FollowTargetWeaponPerkDistanceLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FollowTargetWeaponPerkDistanceLocationAction : FollowAbstractLocationAction
    {
        // PORTED_RVA: 0x455e224
        public FollowTargetWeaponPerkDistanceLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x455e228
        protected override float GetAttackRange()
        {
            PlayerPerks.PlayerPerks perks = _context.Player.Get<PlayerPerks.PlayerPerks>("perks");
            PlayerPerkSlots perkSlots = _context.Player.Get<PlayerPerkSlots>("perk_slots");
            string currentPerkId = perkSlots["weapon"].CurrentPerkId;
            return ((PlayerWeaponPerkDescription)perks[currentPerkId].Description).Distance;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponPerkDistanceObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponPerkDistanceObjectLocationAction : WeaponPerkObjectLocationAction
    {
        // PORTED_RVA: 0x45ceb6c
        public WeaponPerkDistanceObjectLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45cecb0
        protected override float GetAttackRange(BattleContext context, CharacterModel character)
        {
            PlayerPerks.PlayerPerks perks = character.Context.Player.Get<PlayerPerks.PlayerPerks>("perks");
            PlayerPerkSlots perkSlots = character.Context.Player.Get<PlayerPerkSlots>("perk_slots");
            string currentPerkId = perkSlots["weapon"].CurrentPerkId;
            return ((PlayerWeaponPerkDescription)perks[currentPerkId].Description).Distance;
        }
    }
}

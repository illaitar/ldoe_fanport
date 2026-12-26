// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StabAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StabAttackLocationAction : WeaponPerkAttackLocationAction
    {
        // PORTED_RVA: 0x45aa4f4
        public StabAttackLocationAction(WeaponPerkAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45aa4fc
        protected override float GetTargetArmor(CharacterModel target)
        {
            return 0f;
        }

        // PORTED_RVA: 0x45aa504
        protected override bool CheckHitTheTarget()
        {
            return true;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CritAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CritAttackLocationAction : WeaponPerkAttackLocationAction
    {
        // PORTED_RVA: 0x454389c
        public CritAttackLocationAction(WeaponPerkAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45438a4
        protected override bool HasCritical()
        {
            return true;
        }
    }
}

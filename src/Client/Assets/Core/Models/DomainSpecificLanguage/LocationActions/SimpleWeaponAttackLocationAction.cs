// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SimpleWeaponAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SimpleWeaponAttackLocationAction : WeaponAttackLocationAction<SimpleWeaponAttackLocationActionDescription>
    {
        // PORTED_RVA: 0x45a6748
        public SimpleWeaponAttackLocationAction(SimpleWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PerkAttackEffectLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PerkAttackEffectLocationAction : AttackEffectLocationAction
    {
        // PORTED_RVA: 0x4584678
        public PerkAttackEffectLocationAction(WeaponAttackEffectLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4584680
        protected override void OnStart()
        {
            base.OnStart();
            _attackDamageTime += ((PerkAttackEffectLocationActionDescription)Description).Delay;
        }
    }
}

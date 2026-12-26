// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseSoftLockLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseSoftLockLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45c99dc
        public UseSoftLockLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c9a54
        protected override void OnStart()
        {
            base.OnStart();
            _character.States.Activate("soft_lock");
        }

        // PORTED_RVA: 0x45c9b3c
        protected override void Completed()
        {
            base.Completed();
            _character.States.Deactivate("soft_lock");
        }
    }
}

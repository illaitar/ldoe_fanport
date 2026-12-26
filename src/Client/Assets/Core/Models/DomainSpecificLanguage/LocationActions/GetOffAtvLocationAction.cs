// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetOffAtvLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetOffAtvLocationAction : GetOffTransportLocationAction
    {
        // PORTED_RVA: 0x455fdfc
        public GetOffAtvLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x455fec8
        protected override void OnStart()
        {
            base.OnStart();
            _character.States.Deactivate("drive_atv");
        }

        // PORTED_RVA: 0x4560128
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            _character.ResetHitProxy();
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetOffBikeLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetOffBikeLocationAction : GetOffTransportLocationAction
    {
        // PORTED_RVA: 0x45601e4
        public GetOffBikeLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45601e8
        protected override void OnStart()
        {
            base.OnStart();
            _character.States.Deactivate("drive_motorcycle");
        }
    }
}

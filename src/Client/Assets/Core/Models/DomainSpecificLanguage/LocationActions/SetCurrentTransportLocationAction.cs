// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetCurrentTransportLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SetCurrentTransportLocationAction : SimpleLocationAction
    {
        private readonly BattleContext _context;
        private TransportModel _target;

        // PORTED_RVA: 0x459b5fc
        public SetCurrentTransportLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = (TransportModel)target;
        }

        // PORTED_RVA: 0x459b788
        protected override void OnInit()
        {
            _target.Ride();
            _context.Player.Transport.SetCurrent(_target);
        }
    }
}

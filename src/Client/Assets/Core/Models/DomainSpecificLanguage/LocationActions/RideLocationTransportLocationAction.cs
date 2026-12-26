// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RideLocationTransportLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RideLocationTransportLocationAction : LocationActionBase<RideLocationTransportLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        private ILocationObject _locationObject;
        private ILocationObject _target;

        // PORTED_RVA: 0x4597358
        public RideLocationTransportLocationAction(
            RideLocationTransportLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            _locationObject = target;
            _target = target;
        }

        // PORTED_RVA: 0x4597410
        protected override void OnInit()
        {
            TransportModel transportModel = null;
            foreach (TransportModel transport in _battleContext.LocationModel.LocationTransports)
            {
                if (transport.Id == Description.Transport)
                {
                    transportModel = transport;
                    break;
                }
            }

            if (transportModel == null)
            {
                return;
            }

            LocationActionDescriptionBase actionDescription = _battleContext.Player.References.LocationActions[Description.LocationAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDescription.Type,
                new object[] { actionDescription, _battleContext, _battleContext.Player.Character, transportModel });
            _battleContext.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45978a4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45978a8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45978ac
        protected override void Disposed()
        {
        }
    }
}

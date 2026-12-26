// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportDriverLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportDriverLocationAction : LocationActionBase<TransportDriverLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _owner;
        private readonly ILocationObject _target;

        // PORTED_RVA: 0x45bb0cc
        public TransportDriverLocationAction(TransportDriverLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x45bb174
        protected override void OnInit()
        {
            LocationActionDescriptionBase innerActionDescr = _context.References.LocationActions[Description.InnerActionId];
            TransportModel transport = (TransportModel)_owner;
            ILocationAction innerAction = FactoryManager.Factory.Build<ILocationAction>(innerActionDescr.Type, innerActionDescr, _context, transport.Driver, _target);
            _context.LocationModel.Actions.AddAction(innerAction);
        }

        // PORTED_RVA: 0x45bb3dc
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45bb424
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bb428
        protected override void Disposed()
        {
        }
    }
}

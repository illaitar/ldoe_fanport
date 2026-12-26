// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetOnAtvLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules.HitProxy;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetOnAtvLocationAction : DelayLocationAction<GetOnAtvLocationActionDescription>
    {
        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x456082c
            get;
        }

        // PORTED_RVA: 0x4560834
        public GetOnAtvLocationAction(GetOnAtvLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            TransportModel = GetTransport(target);
        }

        // PORTED_RVA: 0x456097c
        protected override void OnInit()
        {
            base.OnInit();
            _character.States.Activate("busy");
            _character.States.Activate("stun_resist");
            TransportModel.SetDriver(_character);
        }

        // PORTED_RVA: 0x4560b14
        protected override void OnStart()
        {
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x4560b2c
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4560bb0
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            _context.Player.Transport.SetCurrent(TransportModel);
            LocationActionDescriptionBase actionDescr = _context.References.LocationActions[Description.ActionOnDelayComplete];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(Description.ActionOnDelayComplete, actionDescr, _context, TransportModel);
            _context.LocationModel.Actions.AddAction(action);

            if (string.IsNullOrEmpty(Description.HitProxyId))
            {
                return;
            }

            IHitProxyDescription hitProxyDescr = _context.References.HitProxyDescriptions[Description.HitProxyId];
            IHitProxy hitProxy = FactoryManager.Factory.Build<IHitProxy>(hitProxyDescr.Type, hitProxyDescr, TransportModel);
            _character.SetHitProxy(hitProxy);
        }

        // PORTED_RVA: 0x45608c4
        private TransportModel GetTransport(ILocationObject target)
        {
            if (target is TransportModel transport)
            {
                return transport;
            }

            if (target is TransportUsePointModel usePoint)
            {
                return usePoint.TransportModel;
            }

            return null;
        }
    }
}

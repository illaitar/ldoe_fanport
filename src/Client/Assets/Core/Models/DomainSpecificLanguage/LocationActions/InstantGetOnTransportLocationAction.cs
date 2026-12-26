// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.InstantGetOnTransportLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules.HitProxy;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class InstantGetOnTransportLocationAction : LocationActionBase<InstantGetOnTransportLocationActionDescription>
    {
        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x456af70
            get;
            // PORTED_RVA: 0x456af78
            private set;
        }

        public BattleContext Context
        {
            // PORTED_RVA: 0x456af80
            get;
            // PORTED_RVA: 0x456af88
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x456af90
            get;
            // PORTED_RVA: 0x456af98
            private set;
        }

        // PORTED_RVA: 0x456afa0
        public InstantGetOnTransportLocationAction(InstantGetOnTransportLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Context = context;
            TransportModel = (TransportModel)target;
            Character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x456b0c4
        protected override void OnInit()
        {
            Character.States.Activate("busy");
            Character.States.Activate("stun_resist");
            Character.States.Deactivate("default");
            TransportModel.SetDriver(Character);
            Context.Player.Transport.SetCurrent(TransportModel);
        }

        // PORTED_RVA: 0x456b2dc
        protected override void OnStart()
        {
            Complete();
            LocationActionDescriptionBase driveDescr = Context.References.LocationActions[Description.DriveActionId];
            ILocationAction driveAction = FactoryManager.Factory.Build<ILocationAction>(Description.DriveActionId, driveDescr, Context, TransportModel);
            Context.LocationModel.Actions.AddAction(driveAction);

            if (string.IsNullOrEmpty(Description.HitProxyId))
            {
                return;
            }

            IHitProxyDescription hitProxyDescr = Context.References.HitProxyDescriptions[Description.HitProxyId];
            IHitProxy hitProxy = FactoryManager.Factory.Build<IHitProxy>(hitProxyDescr.Type, hitProxyDescr, TransportModel);
            Character.SetHitProxy(hitProxy);
        }

        // PORTED_RVA: 0x456b6c8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x456b6cc
        protected override void Disposed()
        {
        }
    }
}

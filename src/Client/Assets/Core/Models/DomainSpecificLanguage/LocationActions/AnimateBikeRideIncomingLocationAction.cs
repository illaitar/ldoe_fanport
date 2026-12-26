// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AnimateBikeRideIncomingLocationAction
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.States;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AnimateBikeRideIncomingLocationAction : LocationActionBase<AnimateBikeRideIncomingLocationActionDescription>
    {
        private readonly BattleContext _battleContext;
        private readonly ILocationObject _owner;
        private readonly ILocationObject _target;
        private Vector3 _targetPosition;

        // PORTED_RVA: 0x451a574
        private TransportModel Transport => (TransportModel)_target;

        // PORTED_RVA: 0x451a5ec
        public Vector3 Direction => -Transport.Position;

        // PORTED_RVA: 0x451a624
        public AnimateBikeRideIncomingLocationAction(
            AnimateBikeRideIncomingLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x451a70c
        protected override void OnInit()
        {
            PlaceTransport();
            SetCharacterToTransport();
        }

        // PORTED_RVA: 0x451a724
        private void PlaceTransport()
        {
            _targetPosition = Transport.Position;
            Transport.SetPosition(_targetPosition);
        }

        // PORTED_RVA: 0x451a774
        private void SetCharacterToTransport()
        {
            LocationActionDescriptionBase description = _battleContext.References.LocationActions[Description.StartMoveActionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(Description.StartMoveActionId, description, _battleContext, _owner, Transport);
            _battleContext.LocationModel.Actions.AddAction(action);
            _owner.GetProperty<IStates>("states").Activate("indirect_transport_control");
        }

        // PORTED_RVA: 0x451aa3c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x451aa84
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x451aa88
        protected override void Disposed()
        {
            _owner.GetProperty<IStates>("states").Deactivate("indirect_transport_control");
        }
    }
}

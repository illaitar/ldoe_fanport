// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetOnBikeLocationAction
using System;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetOnBikeLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private IState _leaveLocationState;

        // PORTED_RVA: 0x4560fcc
        // PORTED_RVA: 0x4561068
        public event Action OnDelayCompleted;

        public BattleContext Context
        {
            // PORTED_RVA: 0x4561104
            get;
            // PORTED_RVA: 0x456110c
            private set;
        }

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x4561114
            get;
            // PORTED_RVA: 0x456111c
            private set;
        }

        // PORTED_RVA: 0x4561124
        public GetOnBikeLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Context = context;
            TransportModel = (TransportModel)target;
        }

        // PORTED_RVA: 0x4561208
        protected override void OnInit()
        {
            base.OnInit();
            _character.States.Activate("busy");
            _character.States.Activate("stun_resist");
            TransportModel.SetDriver(_character);
        }

        // PORTED_RVA: 0x45613a0
        protected override void OnStart()
        {
            _leaveLocationState = _character.States["leave_location"];
            _leaveLocationState.Changed += OnLeaveLocation;
            base.OnStart();
        }

        // PORTED_RVA: 0x456156c
        private void OnLeaveLocation(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4561640
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45616c4
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            Context.Player.Transport.SetCurrent(TransportModel);
            CallDelayCompleted();
            LocationActionDescriptionBase actionDescr = Context.References.LocationActions["drive_bike"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>("drive_bike", actionDescr, Context, TransportModel);
            Context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4561900
        private void CallDelayCompleted()
        {
            OnDelayCompleted?.Invoke();
        }

        // PORTED_RVA: 0x456191c
        protected override void Disposed()
        {
            _leaveLocationState.Changed -= OnLeaveLocation;
            base.Disposed();
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StartBikePushingLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StartBikePushingLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        private ILocationObject _targetObject;
        private IState _leaveLocationState;

        // PORTED_RVA: 0x45aa52c
        // PORTED_RVA: 0x45aa5c8
        public event Action OnDelayCompleted;

        public BattleContext Context
        {
            // PORTED_RVA: 0x45aa50c
            get;
            // PORTED_RVA: 0x45aa514
            private set;
        }

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45aa51c
            get;
            // PORTED_RVA: 0x45aa524
            private set;
        }

        // PORTED_RVA: 0x45aa664
        public StartBikePushingLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _targetObject = target;
            Context = context;
            TransportModel = (TransportModel)target;
        }

        // PORTED_RVA: 0x45aa758
        protected override void OnInit()
        {
            base.OnInit();
            _character.States.Activate("busy");
            _character.States.Activate("push_bike");
            _character.States.Deactivate("default");
            TransportModel.SetDriver(_character);
        }

        // PORTED_RVA: 0x45aa978
        protected override void OnStart()
        {
            _leaveLocationState = _character.States["leave_location"];
            _leaveLocationState.Changed += OnLeaveLocation;
            base.OnStart();
        }

        // PORTED_RVA: 0x45aab44
        private void OnLeaveLocation(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45aac18
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45aac9c
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            CallDelayCompleted();
            LocationActionDescriptionBase descr = Context.References.LocationActions["push_bike"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, Context, TransportModel, _targetObject });
            Context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45aaef0
        private void CallDelayCompleted()
        {
            OnDelayCompleted?.Invoke();
        }

        // PORTED_RVA: 0x45aaf0c
        protected override void Disposed()
        {
            _leaveLocationState.Changed -= OnLeaveLocation;
        }
    }
}

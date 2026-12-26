// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.InstantGetOffTransportLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class InstantGetOffTransportLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const string ResetAtvHarpoonEvent = "ResetAtvHarpoon";
        private const string Pressed = "pressed";
        private const string IndirectTransportControl = "indirect_transport_control";
        private readonly List<ILocationAction> _driveActions = new List<ILocationAction>();
        private readonly List<ILocationAction> _pendingActions = new List<ILocationAction>();
        private LocationEntityActions _actions;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4569b10
            get;
        }

        public TransportModel Transport
        {
            // PORTED_RVA: 0x4569b18
            get;
        }

        public bool IsAtv
        {
            // PORTED_RVA: 0x4569b20
            get;
        }

        public bool IsPushing
        {
            // PORTED_RVA: 0x4569b28
            get;
        }

        // PORTED_RVA: 0x4569b30
        public InstantGetOffTransportLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            Transport = target as TransportModel ?? Character.Transport;
            IsAtv = Transport != null && Transport.TransportType == "atv";
            IsPushing = Character.States["push_bike"].Activated;
        }

        // PORTED_RVA: 0x4569e38
        protected override void OnInit()
        {
            _actions = Context.LocationModel.Actions;
            CollectTransportActions();
            if (IsAtv)
            {
                Context.ManagerModelView.GameEventsManager.TriggerEvent(ResetAtvHarpoonEvent);
            }

            DeactivateState("nitro");
            DeactivateState(Pressed);
            Character.States.Deactivate("drive");
            Character.States.Deactivate("drive_atv");
            Character.States.Deactivate("drive_motorcycle");
            Character.ResetHitProxy();
        }

        // PORTED_RVA: 0x456a668
        protected override void OnStart()
        {
            foreach (ILocationAction pendingAction in _pendingActions)
            {
                pendingAction.Dispose();
            }

            if (_driveActions.Count == 0)
            {
                Complete();
            }
            else
            {
                _actions.OnRemoveAction += OnActionRemoved;
            }
        }

        // PORTED_RVA: 0x456a8bc
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x456a8c0
        protected override void Completed()
        {
            Unsubscribe();
            Character.States.Deactivate("stun_resist");
            Character.States.Deactivate("busy");
            Character.States.Deactivate("push_bike");
            Character.States.Deactivate("get_off_transport");
            DeactivateState(IndirectTransportControl);
            Character.States.Activate("default");
            if (Transport != null)
            {
                Transport.ResetDriver();
            }
            Character.ChangeSpeed(0f);
        }

        // PORTED_RVA: 0x456ac8c
        protected override void Disposed()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x456a0dc
        private void CollectTransportActions()
        {
            foreach (ILocationAction action in _actions)
            {
                if (action.Owner == Transport && IsDriveAction(action))
                {
                    _driveActions.Add(action);
                }
                else if (action.Owner == Character && IsTransitionAction(action))
                {
                    _pendingActions.Add(action);
                }
            }
        }

        // PORTED_RVA: 0x456ac90
        private static bool IsDriveAction(ILocationAction action)
        {
            return action is DriveAtvLocationAction || action is DriveBikeLocationAction || action is PushBikeLocationAction;
        }

        // PORTED_RVA: 0x456ad68
        private static bool IsTransitionAction(ILocationAction action)
        {
            return action is GetOnAtvLocationAction ||
                action is GetOnBikeLocationAction ||
                action is StartBikePushingLocationAction ||
                action is GetOffTransportLocationAction ||
                action is StopBikePushingLocationAction;
        }

        // PORTED_RVA: 0x456aec8
        private void OnActionRemoved(ILocationAction action)
        {
            if (_driveActions.Remove(action) && _driveActions.Count < 1)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x456a528
        private void DeactivateState(string stateId)
        {
            if (Character.States.ContainsKey(stateId))
            {
                Character.States.Deactivate(stateId);
            }
        }

        // PORTED_RVA: 0x456abfc
        private void Unsubscribe()
        {
            if (_actions != null)
            {
                _actions.OnRemoveAction -= OnActionRemoved;
            }
        }
    }
}

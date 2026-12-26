// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcThrowItemLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NpcThrowItemLocationAction : LocationObjectAction<NpcThrowItemLocationActionDescription>
    {
        private double _elapsedTime;
        private bool _isReadyToThrowEventSent;
        private bool _isThrowEventSent;
        private bool _isThrowCompleted;
        private readonly IState _cancelState;
        private bool _isCharacterBusy;
        private Vector3 _targetPointOnInitAction;

        // PORTED_RVA: 0x457ce2c
        public event Action OnReadyToThrow;

        // PORTED_RVA: 0x457cf64
        public event Action OnThrowItem;

        // PORTED_RVA: 0x457d09c
        public event Action OnThrowCompleted;

        // PORTED_RVA: 0x457d1d4
        public event Action OnCancelPreparingToThrow;

        // PORTED_RVA: 0x457d30c
        public event Action ItemGrounded;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x457d444
            get;
        }

        public ThrowableItem Item
        {
            // PORTED_RVA: 0x457d44c
            get;
        }

        public bool IsPreparing
        {
            // PORTED_RVA: 0x457d454
            get => !_isReadyToThrowEventSent;
        }

        public float CurrentTimeToThrowRelease
        {
            // PORTED_RVA: 0x457d464
            get;
            // PORTED_RVA: 0x457d46c
            private set;
        }

        public Vector3 FinishPosition
        {
            // PORTED_RVA: 0x457d474
            get;
            // PORTED_RVA: 0x457d480
            private set;
        }

        // PORTED_RVA: 0x457d48c
        public NpcThrowItemLocationAction(NpcThrowItemLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            CharacterModel = (CharacterModel)owner;
            LocationObjectDescription objectDescription = _context.References.LocationObjectDescriptions[Description.LocationObjectForThrowId];
            Item = new ThrowableItem(Description.LocationObjectForThrowId, _context.Player.Context, CharacterModel, objectDescription);
            _cancelState = CharacterModel.States["cancel_action"];
            CurrentTimeToThrowRelease = Description.TimeToThrowRelease;
        }

        // PORTED_RVA: 0x457d6dc
        protected override void OnInit()
        {
            SwitchCharacterBusyState(true);
            _targetPointOnInitAction = Description.TargetPoint.Generate(CharacterModel.Context.Player, _context.LocationModel, CharacterModel, CharacterModel.Context.Arguments);
            Attach();
        }

        // PORTED_RVA: 0x457d854
        private void Attach()
        {
            Item.OnItemGrounded += OnItemGrounded;
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x457d9a0
        private void Detach()
        {
            Item.OnItemGrounded -= OnItemGrounded;
            _cancelState.Changed -= OnCancelChanged;
        }

        // PORTED_RVA: 0x457d82c
        private void SwitchCharacterBusyState(bool isBusy)
        {
            if (_isCharacterBusy != isBusy)
            {
                _isCharacterBusy = isBusy;
                AttackHelper.SwitchCharacterBusyState(CharacterModel, isBusy);
            }
        }

        // PORTED_RVA: 0x457daf0
        protected override void OnStart()
        {
            _elapsedTime = 0.0;
            Vector3 direction = (_targetPointOnInitAction - CharacterModel.Position).normalized;
            if (direction != Vector3.zero)
            {
                CharacterModel.SetRotation(direction.RotationVector());
            }
        }

        // PORTED_RVA: 0x457db0c
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            if (_elapsedTime < Description.PrepareThrowTime)
            {
                Vector3 direction = (CalcTargetPoint() - CharacterModel.Position).normalized;
                if (direction != Vector3.zero)
                {
                    CharacterModel.SetRotation(direction.RotationVector());
                }

                return;
            }

            ReadyToThrow();
            if (_elapsedTime >= Description.PrepareThrowTime + CurrentTimeToThrowRelease)
            {
                ReleaseThrow();
            }

            if (_elapsedTime >= Description.PrepareThrowTime + Description.TimeToThrowComplete)
            {
                CompleteThrow();
            }
        }

        // PORTED_RVA: 0x457de98
        public bool CheckSneakThrow()
        {
            return (CalcTargetPoint() - CharacterModel.Position).sqrMagnitude <= Description.MaxSneakThrowSqrDistance;
        }

        // PORTED_RVA: 0x457dd68
        public Vector3 CalcTargetPoint()
        {
            if (!Description.FollowTargetPoint)
            {
                return _targetPointOnInitAction;
            }

            return Description.TargetPoint.Generate(CharacterModel.Context.Player, _context.LocationModel, CharacterModel, CharacterModel.Context.Arguments);
        }

        // PORTED_RVA: 0x457dc30
        private void ReadyToThrow()
        {
            if (!_isReadyToThrowEventSent)
            {
                CurrentTimeToThrowRelease = CheckSneakThrow()
                    ? Description.TimeToSneakThrowRelease
                    : Description.TimeToThrowRelease;
                _isReadyToThrowEventSent = true;
                OnReadyToThrow?.Invoke();
            }
        }

        // PORTED_RVA: 0x457dcc8
        private void ReleaseThrow()
        {
            if (!_isThrowEventSent)
            {
                _isThrowEventSent = true;
                FinishPosition = CalcTargetPoint();
                OnThrowItem?.Invoke();
            }
        }

        // PORTED_RVA: 0x457dd10
        private void CompleteThrow()
        {
            if (!_isThrowCompleted)
            {
                _isThrowCompleted = true;
                SwitchCharacterBusyState(false);
                OnThrowCompleted?.Invoke();
            }
        }

        // PORTED_RVA: 0x457df44
        protected override void Completed()
        {
            SwitchCharacterBusyState(false);
        }

        // PORTED_RVA: 0x457df68
        private void OnItemGrounded(ThrowableItem _)
        {
            if (Description.AdjustOnLanding)
            {
                Item.GetProperty<Vector3Property>("position").Value = FinishPosition;
            }

            Item.CallUse(_owner);
            ItemGrounded?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x457e050
        private void OnCancelChanged(IState state)
        {
            OnCancelPreparingToThrow?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x457e0b0
        protected override void Disposed()
        {
            Detach();
            SwitchCharacterBusyState(false);
        }
    }
}

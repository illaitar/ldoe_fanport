// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcMultipleThrowItemsLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class NpcMultipleThrowItemsLocationAction : LocationObjectAction<NpcMultipleThrowItemsLocationActionDescription>
    {
        private readonly IState _cancelState;
        private bool _isCharacterBusy;
        private double _elapsedTime;
        private bool _isThrowCompleted;
        private bool _isReadyToThrowEventSent;

        // PORTED_RVA: 0x457bb94
        public event Action OnReadyToThrow;

        // PORTED_RVA: 0x457bccc
        public event Action<ThrowableItem> ItemGrounded;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x457be2c
            get;
        }

        public Dictionary<ThrowableItem, ValueTuple<Vector3, string>> ThrowableItems
        {
            // PORTED_RVA: 0x457be34
            get;
        }

        public bool IsPreparing
        {
            // PORTED_RVA: 0x457be3c
            get => !_isReadyToThrowEventSent;
        }

        // PORTED_RVA: 0x457be4c
        public NpcMultipleThrowItemsLocationAction(NpcMultipleThrowItemsLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            CharacterModel = (CharacterModel)owner;
            _cancelState = CharacterModel.States["cancel_action"];
            ThrowableItems = new Dictionary<ThrowableItem, ValueTuple<Vector3, string>>(Description.ThrowItems.Count);
            foreach (ThrowItemDescription throwItem in Description.ThrowItems)
            {
                Vector3 targetPosition = throwItem.TargetPoint.Generate(CharacterModel.Context.Player, _context.LocationModel, CharacterModel, CharacterModel.Context.Arguments);
                LocationObjectDescription objectDescription = _context.References.LocationObjectDescriptions[throwItem.LocationObjectForThrowId];
                ThrowableItem item = new ThrowableItem(throwItem.LocationObjectForThrowId, _context.Player.Context, CharacterModel, objectDescription);
                ThrowableItems.Add(item, new ValueTuple<Vector3, string>(targetPosition, throwItem.PoolItemId));
            }
        }

        // PORTED_RVA: 0x457c3ec
        protected override void OnInit()
        {
            if (!Description.KeepDefault)
            {
                SwitchCharacterBusyState(true);
            }

            Attach();
        }

        // PORTED_RVA: 0x457c484
        private void Attach()
        {
            foreach (ThrowableItem item in ThrowableItems.Keys)
            {
                item.OnItemGrounded += OnItemGrounded;
            }

            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x457c6fc
        private void Detach()
        {
            foreach (ThrowableItem item in ThrowableItems.Keys)
            {
                item.OnItemGrounded -= OnItemGrounded;
            }

            _cancelState.Changed -= OnCancelChanged;
        }

        // PORTED_RVA: 0x457c45c
        private void SwitchCharacterBusyState(bool isBusy)
        {
            if (_isCharacterBusy != isBusy)
            {
                _isCharacterBusy = isBusy;
                AttackHelper.SwitchCharacterBusyState(CharacterModel, isBusy);
            }
        }

        // PORTED_RVA: 0x457c978
        protected override void OnStart()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x457c980
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            if (_elapsedTime < Description.PrepareThrowTime + Description.TimeToThrowComplete)
            {
                if (_elapsedTime >= Description.PrepareThrowTime)
                {
                    ReadyToThrow();
                }

                return;
            }

            CompleteThrow();
        }

        // PORTED_RVA: 0x457ca6c
        private void CompleteThrow()
        {
            if (!_isThrowCompleted)
            {
                _isThrowCompleted = true;
                SwitchCharacterBusyState(false);
            }
        }

        // PORTED_RVA: 0x457caa0
        private void ReadyToThrow()
        {
            if (!_isReadyToThrowEventSent)
            {
                _isReadyToThrowEventSent = true;
                OnReadyToThrow?.Invoke();
            }
        }

        // PORTED_RVA: 0x457cacc
        private void OnItemGrounded(ThrowableItem item)
        {
            ThrowableItems.Remove(item);
            item.OnItemGrounded -= OnItemGrounded;
            item.CallUse(_owner);
            ItemGrounded?.Invoke(item);
            if (ThrowableItems.Count == 0)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x457cc08
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x457cc50
        public Vector3 GetStartPosition()
        {
            return CharacterModel.Position + Vector3.up * Description.AdditionalHeight;
        }

        // PORTED_RVA: 0x457cd1c
        public float CalcFlightTime(Vector3 startPosition, Vector3 finishPosition)
        {
            float flightTime = Description.FlightTime;
            if (flightTime <= 0f)
            {
                flightTime = AttackHelper.CalculateFlightTime(startPosition, finishPosition, 9.81f) / Description.SpeedCoeff;
            }

            return flightTime;
        }

        // PORTED_RVA: 0x457cdd4
        protected override void Completed()
        {
            SwitchCharacterBusyState(false);
        }

        // PORTED_RVA: 0x457cdf8
        protected override void Disposed()
        {
            Detach();
            SwitchCharacterBusyState(false);
        }
    }
}

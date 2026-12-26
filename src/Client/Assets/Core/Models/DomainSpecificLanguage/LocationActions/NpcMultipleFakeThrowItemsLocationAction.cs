// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.NpcMultipleFakeThrowItemsLocationAction
using System.Collections.Generic;
using Assets.Core.Factory;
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
    public class NpcMultipleFakeThrowItemsLocationAction : LocationObjectAction<NpcMultipleFakeThrowItemsLocationActionDescription>
    {
        private readonly struct PendingThrowItem
        {
            public ThrowableItem Item
            {
                // PORTED_RVA: 0x457bb70
                get;
            }

            public Vector3 TargetPosition
            {
                // PORTED_RVA: 0x457bb78
                get;
            }

            public string PoolItemId
            {
                // PORTED_RVA: 0x457bb84
                get;
            }

            public double StartTime
            {
                // PORTED_RVA: 0x457bb8c
                get;
            }

            // PORTED_RVA: 0x457af64
            public PendingThrowItem(ThrowableItem item, Vector3 targetPosition, string poolItemId, double startTime)
            {
                Item = item;
                TargetPosition = targetPosition;
                PoolItemId = poolItemId;
                StartTime = startTime;
            }
        }

        private readonly IState _cancelState;
        private readonly NpcFakeThrowItemFlightLocationActionDescription _flightDescription;
        private readonly Queue<PendingThrowItem> _pendingItems = new Queue<PendingThrowItem>();
        private readonly List<NpcFakeThrowItemFlightLocationAction> _flightActions = new List<NpcFakeThrowItemFlightLocationAction>();
        private readonly HashSet<CharacterModel> _damagedCharacters = new HashSet<CharacterModel>();
        private bool _isCharacterBusy;
        private double _elapsedTime;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x457a984
            get;
        }

        // PORTED_RVA: 0x457a98c
        public NpcMultipleFakeThrowItemsLocationAction(NpcMultipleFakeThrowItemsLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            CharacterModel = (CharacterModel)owner;
            _cancelState = CharacterModel.States["cancel_action"];
            _flightDescription = (NpcFakeThrowItemFlightLocationActionDescription)_context.References.LocationActions["npc_fake_throw_item_flight"];

            for (int i = 0; i < Description.ThrowItems.Count; i++)
            {
                ThrowItemDescription throwItem = Description.ThrowItems[i];
                Vector3 targetPosition = throwItem.TargetPoint.Generate(CharacterModel.Context.Player, _context.LocationModel, CharacterModel, CharacterModel.Context.Arguments);
                LocationObjectDescription objectDescription = _context.References.LocationObjectDescriptions[throwItem.LocationObjectForThrowId];
                ThrowableItem item = new ThrowableItem(throwItem.LocationObjectForThrowId, _context.Player.Context, CharacterModel, objectDescription);
                _pendingItems.Enqueue(new PendingThrowItem(item, targetPosition, throwItem.PoolItemId, Description.ThrowDelay * i));
            }
        }

        // PORTED_RVA: 0x457afc4
        protected override void OnInit()
        {
            if (Description.RotateToTarget)
            {
                RotateToTarget();
            }

            if (!Description.KeepDefault)
            {
                SwitchCharacterBusyState(true);
            }

            Attach();
        }

        // PORTED_RVA: 0x457b04c
        private void RotateToTarget()
        {
            if (!TryGetTargetPosition(out Vector3 position))
            {
                return;
            }

            Vector3 direction = (position - CharacterModel.Position).normalized;
            if (direction == Vector3.zero)
            {
                return;
            }

            CharacterModel.SetRotation(direction.RotationVector());

            // PORTED_RVA: 0x457b1ac
            bool TryGetTargetPosition(out Vector3 pos)
            {
                if (_target != null && _target.TryGetProperty<IPrimitiveProperty<Vector3>>("position", out IPrimitiveProperty<Vector3> targetPos))
                {
                    pos = targetPos.Value;
                    return true;
                }

                if (CharacterModel.EnemyTarget.Item != null && CharacterModel.EnemyTarget.Item.TryGetProperty<IPrimitiveProperty<Vector3>>("position", out IPrimitiveProperty<Vector3> enemyPos))
                {
                    pos = enemyPos.Value;
                    return true;
                }

                pos = Vector3.zero;
                return false;
            }
        }

        // PORTED_RVA: 0x457b0bc
        private void Attach()
        {
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x457b454
        private void Detach()
        {
            _cancelState.Changed -= OnCancelChanged;
        }

        // PORTED_RVA: 0x457b094
        private void SwitchCharacterBusyState(bool isBusy)
        {
            if (_isCharacterBusy != isBusy)
            {
                _isCharacterBusy = isBusy;
                AttackHelper.SwitchCharacterBusyState(CharacterModel, isBusy);
            }
        }

        // PORTED_RVA: 0x457b548
        protected override void OnStart()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x457b550
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            TryStartFlightActions();
            if (_pendingItems.Count == 0 && _elapsedTime >= Description.PrepareThrowTime + Description.TimeToThrowComplete)
            {
                Complete();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x457b628
        private void TryStartFlightActions()
        {
            while (_pendingItems.Count > 0 && _elapsedTime >= _pendingItems.Peek().StartTime)
            {
                PendingThrowItem pending = _pendingItems.Dequeue();
                NpcFakeThrowItemFlightLocationAction flightAction = (NpcFakeThrowItemFlightLocationAction)FactoryManager.Factory.Build<ILocationAction>(_flightDescription.Type, new object[]
                {
                    _flightDescription,
                    _context,
                    pending.Item,
                });
                flightAction.Bind(Description, CharacterModel, pending.TargetPosition, pending.PoolItemId, _damagedCharacters);
                _flightActions.Add(flightAction);
                _context.LocationModel.Actions.AddAction(flightAction);
            }
        }

        // PORTED_RVA: 0x457b978
        private void OnCancelChanged(IState state)
        {
            CancelFlight();
            Complete();
        }

        // PORTED_RVA: 0x457b9c8
        private void CancelFlight()
        {
            _pendingItems.Clear();
            foreach (NpcFakeThrowItemFlightLocationAction action in _flightActions)
            {
                action.TryCancel();
            }
        }

        // PORTED_RVA: 0x457bb18
        protected override void Completed()
        {
            SwitchCharacterBusyState(false);
        }

        // PORTED_RVA: 0x457bb3c
        protected override void Disposed()
        {
            Detach();
            SwitchCharacterBusyState(false);
        }
    }
}

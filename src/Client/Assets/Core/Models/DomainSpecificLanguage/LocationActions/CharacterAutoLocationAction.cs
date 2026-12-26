// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterAutoLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterAutoLocationAction : LocationActionBase<CharacterAutoLocationActionDescription>
    {
        private readonly BattleContext _battleContext;
        private readonly IPlayerPerkSlot _playerPerkSlotLeft;
        private readonly IPlayerPerkSlot _playerPerkSlotRight;
        private readonly IState _disableActionsState;
        private readonly CharacterModel _characterModel;
        private readonly ILocationObject _owner;
        private readonly IState _defaultState;
        private readonly IState _stateAuto;
        private readonly IState _freezeState;
        private readonly IState _stunState;
        private readonly IStates _states;
        private readonly IState _hasTargetState;
        private readonly List<IGatheredObject> _ignoreResource = new List<IGatheredObject>();
        private IGatheredObject _resourceModel;
        private Reasoner _reasoner;
        private ConsumableResource _defecateResource;

        // PORTED_RVA: 0x45322cc
        // PORTED_RVA: 0x4532368
        public event Action OnQuietUseTargetSelected;

        // PORTED_RVA: 0x4532404
        // PORTED_RVA: 0x45324b4
        public event Action<IGatheredObject> OnVisibleTargetSelected;

        // PORTED_RVA: 0x4532564
        // PORTED_RVA: 0x4532578
        public event Action<byte> OnResourceUnavailable;

        // PORTED_RVA: 0x453258c
        // PORTED_RVA: 0x453263c
        public event Action<Reasoner> OnReasonerFailed;

        // PORTED_RVA: 0x45326ec
        public IGatheredObject ResourceModel => _resourceModel;

        // PORTED_RVA: 0x45326f4
        public CharacterModel CharacterModel => _characterModel;

        // PORTED_RVA: 0x45326fc
        public CharacterAutoLocationAction(
            CharacterAutoLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _owner = owner;
            _characterModel = (CharacterModel)owner;
            _playerPerkSlotLeft = context.Player.PerkSlots["left"];
            _playerPerkSlotRight = context.Player.PerkSlots["right"];
            _states = _characterModel.States;
            _disableActionsState = _states["disable_actions"];
            _stateAuto = _states["auto"];
            _defaultState = _states["default"];
            _freezeState = _states["freezing"];
            _hasTargetState = _states["has_target"];
            _stunState = _states["stun"];
            _defecateResource = _characterModel.Stats.Get<ConsumableResource>("defecate");
            _reasoner = new Reasoner();
        }

        // PORTED_RVA: 0x4532d70
        protected override void OnInit()
        {
            _stateAuto.Activate(_characterModel);
            _states.Deactivate("player_stealth");
            _stateAuto.Changed += OnAutoChanged;
            _playerPerkSlotLeft.Used += OnPerkChanged;
            _playerPerkSlotRight.Used += OnPerkChanged;
            _disableActionsState.Changed += OnDisableActionChanged;
            _freezeState.Changed += OnFreezeChanged;
            _defecateResource.AmountChanged += OnDefecateChanged;
            _characterModel.EnemyTarget.Selected += OnEnemyTargetSelected;
            _ignoreResource.Clear();
        }

        // PORTED_RVA: 0x4533314
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4533318
        private void OnDefecateChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (IsTimeToDefecate())
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4533378
        public bool IsTimeToDefecate()
        {
            return Math.Abs(_defecateResource.GetAmount() - _defecateResource.Maximum) < 0.001;
        }

        // PORTED_RVA: 0x453341c
        private void OnEnemyTargetSelected(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            if (newitem == null)
            {
                if (_hasTargetState.Activated)
                {
                    _hasTargetState.Deactivate(_characterModel);
                }
            }
            else
            {
                if (!_hasTargetState.Activated)
                {
                    _hasTargetState.Activate(_characterModel);
                }
            }

            _states.Deactivate("attack_pressed");
        }

        // PORTED_RVA: 0x453368c
        private void CallCancelAction()
        {
            CharacterStateChangeLocationActionDescription description = (CharacterStateChangeLocationActionDescription)_battleContext.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction action = new CharacterStateActivateLocationAction(description, _battleContext, _owner, _characterModel.CurrentTarget.Item);
            _battleContext.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4533918
        private void OnDisableActionChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4533960
        private void OnAutoChanged(IState state)
        {
            if (!state.Activated)
            {
                CallCancelAction();
                Complete();
            }
        }

        // PORTED_RVA: 0x4533a3c
        private void OnPerkChanged(IPlayerPerkSlot playerPerkSlot)
        {
            Complete();
        }

        // PORTED_RVA: 0x4533a84
        public override void Update(double deltaTime)
        {
            if (!_stunState.Activated)
            {
                if (_defaultState.Activated)
                {
                    CallQuietUseTargetSelected();
                    if (!HasAggressiveEnemy())
                    {
                        CreateGatheringAction();
                    }
                    else
                    {
                        CreateAttackAction();
                    }
                }

                if (_resourceModel != null && !_resourceModel.CanUse(_battleContext, _characterModel))
                {
                    CallQuietUseTargetSelected();
                }
            }
        }

        // PORTED_RVA: 0x4533ea8
        private void CreateGatheringAction()
        {
            byte result = _battleContext.LocationModel.FindNearResource(
                out _resourceModel,
                Description.Items,
                _characterModel.Position,
                _characterModel,
                _ignoreResource);
            _freezeState.Changed -= OnFreezeChanged;
            if (_resourceModel == null)
            {
                CallQuietUseTargetSelected();
                CallResourceUnavailable(result);
            }
            else if (!CheckUseResolvers(_resourceModel))
            {
                CallResolveFailed(_reasoner);
            }
            else
            {
                CallVisibleTargetSelected();
                _resourceModel.CallUse(_characterModel);
            }
        }

        // PORTED_RVA: 0x4534138
        private bool CheckUseResolvers(ILocationObject locationObject)
        {
            LocationObjectDescription locationObjectDescription = _battleContext.References.LocationObjectDescriptions[locationObject.LocationObjectId];
            List<string> resolverIds = ProducerInteractionUse.UseResolverIds(_battleContext, locationObject, locationObjectDescription);
            _reasoner.Clear();
            foreach (string resolverId in resolverIds)
            {
                if (_battleContext.References.LocationActionResolversDescriptions[resolverId].Check(_battleContext, _owner, locationObject, _reasoner))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x45344b0
        private void OnFreezeChanged(IState state)
        {
            if (state.Activated)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4533dd8
        private void CreateAttackAction()
        {
            _characterModel.EnemyTarget.Item?.CallAttack(_characterModel);
        }

        // PORTED_RVA: 0x4533ca4
        private bool HasAggressiveEnemy()
        {
            if (_characterModel.EnemyTarget.Item != null)
            {
                CharacterModel target = (CharacterModel)_characterModel.EnemyTarget.Item;
                if (target.Attitude == Attitude.Aggressive)
                {
                    Vector3 targetPos = target.Position;
                    return RaycastToTarget(targetPos, _characterModel.Position - targetPos);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4534584
        private bool RaycastToTarget(Vector3 sourcePosition, Vector3 direction)
        {
            int mask = LayerMask.GetMask("AttackCollider");
            Physics.Raycast(sourcePosition + Vector3.up * 0.6f, direction.normalized, out RaycastHit hit, direction.magnitude, mask);
            return hit.collider == null;
        }

        // PORTED_RVA: 0x4534494
        private void CallResolveFailed(Reasoner reasoner)
        {
            OnReasonerFailed?.Invoke(reasoner);
        }

        // PORTED_RVA: 0x453411c
        private void CallResourceUnavailable(byte result)
        {
            OnResourceUnavailable?.Invoke(result);
        }

        // PORTED_RVA: 0x4534474
        private void CallVisibleTargetSelected()
        {
            OnVisibleTargetSelected?.Invoke(_resourceModel);
        }

        // PORTED_RVA: 0x4533c88
        private void CallQuietUseTargetSelected()
        {
            OnQuietUseTargetSelected?.Invoke();
        }

        // PORTED_RVA: 0x453480c
        protected override void Completed()
        {
            base.Completed();
            _stateAuto.Changed -= OnAutoChanged;
            _playerPerkSlotLeft.Used -= OnPerkChanged;
            _playerPerkSlotRight.Used -= OnPerkChanged;
            _stateAuto.Deactivate(_characterModel);
            _freezeState.Changed -= OnFreezeChanged;
            _disableActionsState.Changed -= OnDisableActionChanged;
            _characterModel.EnemyTarget.Selected -= OnEnemyTargetSelected;
            _defecateResource.AmountChanged -= OnDefecateChanged;
            _ignoreResource.Clear();
        }

        // PORTED_RVA: 0x4534d48
        protected override void Disposed()
        {
        }
    }
}

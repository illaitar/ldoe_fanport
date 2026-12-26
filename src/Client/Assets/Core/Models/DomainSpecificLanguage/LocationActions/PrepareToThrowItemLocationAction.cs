// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PrepareToThrowItemLocationAction
using System;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PrepareToThrowItemLocationAction : LocationObjectAction<PrepareToThrowItemLocationActionDescription>
    {
        private readonly DpadModelView _dpadModelView;
        private readonly IStates _states;
        private readonly IState _startDpadActionState;
        private readonly IState _manualMoveState;
        private double _elapsedTime;
        private double _startThrowingTime;
        private bool _isStandardThrowingStarted;
        private IState _stunState;
        private ConsumableResource _defecateResource;

        // PORTED_RVA: 0x458dd20, 0x458ddbc
        public event Action OnCancelPreparingToThrow;

        // PORTED_RVA: 0x458de58, 0x458def4
        public event Action OnStartStandardThrowing;

        // PORTED_RVA: 0x458df90, 0x458e02c
        public event Action OnReadyToThrow;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x458e0c8
            get;
            // PORTED_RVA: 0x458e0d0
            private set;
        }

        public InventoryStackDescription InventoryStackDescription
        {
            // PORTED_RVA: 0x458e0d8
            get;
            // PORTED_RVA: 0x458e0e0
            private set;
        }

        public Vector3 Direction
        {
            // PORTED_RVA: 0x458e0e8
            get;
            // PORTED_RVA: 0x458e0f4
            private set;
        }

        public float Speed
        {
            // PORTED_RVA: 0x458e100
            get;
            // PORTED_RVA: 0x458e108
            private set;
        }

        public bool IsWorkWithDpadComplete
        {
            // PORTED_RVA: 0x458e110
            get;
            // PORTED_RVA: 0x458e118
            private set;
        }

        private bool IsSneakThrow
        {
            // PORTED_RVA: 0x458f61c
            get => Speed < 0.1f && Description.IsSneakThrowSupported && _elapsedTime < Description.SneakThrowBoundTime;
        }

        // PORTED_RVA: 0x458e120
        public PrepareToThrowItemLocationAction(PrepareToThrowItemLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _dpadModelView = _context.ManagerModelView.GetQuickButtonDpadModelView(description.ItemSlot);
            _dpadModelView.SetInversion(description.Inverted);
            CharacterModel = (CharacterModel)owner;
            InventoryStackDescription = CharacterModel.TaggedEquip[description.ItemSlot].Stack.GetDescription();
            _states = owner.GetProperty<IStates>("states");
            _startDpadActionState = _states["start_quick_dpad_action"];
            _manualMoveState = _states["manual_move"];
        }

        // PORTED_RVA: 0x458e4d0
        protected override void OnInit()
        {
            _states.Deactivate("ready_to_throw");
            _states.Deactivate("sneak_throw");
            _states.Activate(Description.ActivateState);
            _states.Activate("cancel_action");
        }

        // PORTED_RVA: 0x458e718
        protected override void OnStart()
        {
            FillDirections();
            if (_states.ContainsKey("player_stealth"))
            {
                _states.Deactivate("player_stealth");
            }

            _defecateResource = CharacterModel.Stats.Get<ConsumableResource>("defecate");
            IsWorkWithDpadComplete = false;
            _elapsedTime = 0.0;
            _startThrowingTime = 0.0;
            _isStandardThrowingStarted = false;
            Attach();
        }

        // PORTED_RVA: 0x458ec54
        private bool IsTimeToDefecate()
        {
            return Math.Abs(_defecateResource.GetAmount() - _defecateResource.Maximum) < 0.001;
        }

        // PORTED_RVA: 0x458ecf8
        private void AttachStun()
        {
            _stunState = CharacterModel.States["stun"];
            _stunState.Changed += OnStunChanged;
        }

        // PORTED_RVA: 0x458ee98
        private void OnStunChanged(IState state)
        {
            if (state.Activated)
            {
                CancelPreparingToThrow();
            }
        }

        // PORTED_RVA: 0x458f054
        private void DetachStun()
        {
            _stunState.Changed -= OnStunChanged;
        }

        // PORTED_RVA: 0x458e970
        private void Attach()
        {
            _manualMoveState.Changed += OnManualMoveStateChanged;
            _startDpadActionState.Changed += OnStartDpadAction;
            _context.ManagerModelView.DialogsModel.Dialogs.OnDialogShow += OnDialogShow;
            _context.ManagerModelView.BuilderModeModelView.OnOpenBuilderMode += OnOpenBuilderMode;
            _defecateResource.AmountChanged += OnDefecateChanged;
            AttachStun();
        }

        // PORTED_RVA: 0x458f148
        private void OnDefecateChanged(IResource resource, double oldValue, double newValue)
        {
            if (IsTimeToDefecate())
            {
                CancelPreparingToThrow();
            }
        }

        // PORTED_RVA: 0x458f16c
        private void Detach()
        {
            _manualMoveState.Changed -= OnManualMoveStateChanged;
            _startDpadActionState.Changed -= OnStartDpadAction;
            _context.ManagerModelView.DialogsModel.Dialogs.OnDialogShow -= OnDialogShow;
            _context.ManagerModelView.BuilderModeModelView.OnOpenBuilderMode -= OnOpenBuilderMode;
            _defecateResource.AmountChanged -= OnDefecateChanged;
            DetachStun();
        }

        // PORTED_RVA: 0x458f458
        private void OnDialogShow(string dialogId)
        {
            CancelPreparingToThrow();
        }

        // PORTED_RVA: 0x458f45c
        private void OnManualMoveStateChanged(IState state)
        {
            if (state.Activated)
            {
                CancelPreparingToThrow();
            }
        }

        // PORTED_RVA: 0x458f518
        private void OnOpenBuilderMode()
        {
            CancelPreparingToThrow();
        }

        // PORTED_RVA: 0x458ef54
        private void CancelPreparingToThrow()
        {
            OnCancelPreparingToThrow?.Invoke();
            _states.Deactivate("ready_to_throw");
            Complete();
        }

        // PORTED_RVA: 0x458f51c
        private void OnStartDpadAction(IState state)
        {
            IsWorkWithDpadComplete = true;
            if (IsSneakThrow)
            {
                _states.Activate("sneak_throw");
                Complete();
            }
        }

        // PORTED_RVA: 0x458f6a8
        protected override void Completed()
        {
            _states.Deactivate(Description.ActivateState);
            Detach();
        }

        // PORTED_RVA: 0x458f770
        public override void Update(double deltaTime)
        {
            FillDirections();
            if (Speed > 0.1f)
            {
                CharacterModel.SetRotation(Direction.normalized.RotationVector());
            }

            _elapsedTime += deltaTime;
            if (IsSneakThrow)
            {
                return;
            }

            CallOnUpdate(deltaTime);
            CheckStartStandardThrowing();
            CheckReadyToStandardThrow();
        }

        // PORTED_RVA: 0x458e944
        private void FillDirections()
        {
            Direction = _dpadModelView.Direction;
            Speed = _dpadModelView.Speed;
        }

        // PORTED_RVA: 0x458f934
        private void CheckStartStandardThrowing()
        {
            if (!_isStandardThrowingStarted)
            {
                _isStandardThrowingStarted = true;
                _startThrowingTime = _elapsedTime;
                OnStartStandardThrowing?.Invoke();
            }
        }

        // PORTED_RVA: 0x458f968
        private void CheckReadyToStandardThrow()
        {
            if (_elapsedTime >= _startThrowingTime + InventoryStackDescription.ThrowData.PrepareThrowTime)
            {
                OnReadyToThrow?.Invoke();
                _states.Activate("ready_to_throw");
                if (IsWorkWithDpadComplete)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x458fa9c
        protected override void Disposed()
        {
            _states.Deactivate(Description.ActivateState);
            Detach();
        }
    }
}

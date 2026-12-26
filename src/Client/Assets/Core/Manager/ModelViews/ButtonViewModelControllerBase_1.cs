// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonViewModelControllerBase`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.Triggers.Model;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class ButtonViewModelControllerBase<TViewModel> where TViewModel : IButtonViewModel
    {
        protected readonly TViewModel _viewModel;
        protected readonly BattleContext _context;
        protected readonly CharacterModel _characterModel;
        private readonly PushButtonContainer _container;
        private readonly BattleController _battleController;
        private readonly HashSet<ITrigger> _triggers;
        private readonly BattleUiController _battleControllerBattleUiController;
        private IButtonStateController _currentStateController;
        private bool _isPressed;
        private bool _stateControllerIsInitializing;
        private bool _changed;

        // PORTED_RVA: 0x8115934
        protected ButtonViewModelControllerBase(TViewModel viewModel, PushButtonContainer container, BattleContext context, BattleController battleController, CharacterModel character)
        {
            _context = context;
            _battleController = battleController;
            _characterModel = character;
            _container = container;
            _viewModel = viewModel;
            _viewModel.OnDown += OnDown;
            _viewModel.OnUp += OnUp;
            _viewModel.OnCancel += OnCancel;
            _viewModel.OnUpdate += OnUpdate;
            _viewModel.OnChangeState += ChangeState;
            _viewModel.CurrentState.Selected += OnSelected;
            ChangeState();
            ChangeStateController(_viewModel.CurrentState.Item);
            _triggers = new HashSet<ITrigger>();
            foreach (var triggerDescription in _viewModel.Description.Triggers.Values)
            {
                var trigger = FactoryManager.Factory.Build<ITrigger>(triggerDescription.Type, triggerDescription, _characterModel);
                trigger.Triggered += OnTriggered;
                trigger.Attach();
                _triggers.Add(trigger);
            }

            _battleControllerBattleUiController = _battleController.BattleUiController;
            _battleControllerBattleUiController.UiEnableChanged += OnContainerEnableChanged;
        }

        // PORTED_RVA: 0x8116350
        private void OnContainerEnableChanged(bool enable)
        {
            _changed = true;
        }

        protected abstract void ChangeState();

        // PORTED_RVA: 0x811635c
        private void OnTriggered(ITrigger trigger)
        {
            _viewModel.CallChangeState();
        }

        // PORTED_RVA: 0x8116400
        private void OnUpdate()
        {
            if (_changed)
            {
                _changed = false;
                var prevState = _viewModel.CurrentState.Item;
                ChangeState();
                if (prevState == _viewModel.CurrentState.Item)
                {
                    ChangeStateController(_viewModel.CurrentState.Item);
                }
            }

            _currentStateController?.Update(_context, _characterModel);
        }

        // PORTED_RVA: 0x8116658
        private void OnUp()
        {
            _isPressed = false;
            _currentStateController?.OnUp(_context, _characterModel);
        }

        // PORTED_RVA: 0x8116714
        private void OnCancel()
        {
            _isPressed = false;
            _currentStateController?.Cancel(_context, _characterModel);
        }

        // PORTED_RVA: 0x81167d0
        private void OnDown()
        {
            _isPressed = true;
            _currentStateController?.OnPush(_context, _characterModel);
        }

        // PORTED_RVA: 0x8116890
        private void OnSelected(Selection<ButtonModelState> self, ButtonModelState olditem, ButtonModelState newitem)
        {
            ChangeStateController(newitem);
        }

        // PORTED_RVA: 0x8116898
        private void ChangeStateController(ButtonModelState state)
        {
            if (_stateControllerIsInitializing)
            {
                return;
            }

            _stateControllerIsInitializing = true;
            _currentStateController?.Dispose();
            if (state != null)
            {
                _currentStateController = FactoryManager.Factory.Build<IButtonStateController>(state.Type, state, _container, _context, _characterModel, _battleController);
                _currentStateController.Init();
            }

            _stateControllerIsInitializing = false;
        }

        // PORTED_RVA: 0x8116b94
        public void Dispose()
        {
            if (_isPressed)
            {
                OnCancel();
            }

            _changed = false;
            _viewModel.CurrentState.Selected -= OnSelected;
            _viewModel.OnDown -= OnDown;
            _viewModel.OnUp -= OnUp;
            _viewModel.OnCancel -= OnCancel;
            _viewModel.OnUpdate -= OnUpdate;
            _viewModel.OnChangeState -= ChangeState;
            foreach (var trigger in _triggers)
            {
                trigger.Triggered -= OnTriggered;
                trigger.Detach();
            }

            _triggers.Clear();
            _battleControllerBattleUiController.UiEnableChanged -= OnContainerEnableChanged;
            _currentStateController?.Dispose();
        }
    }
}

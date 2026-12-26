// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.InputStateMachine
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public sealed class InputStateMachine : global::System.IDisposable
    {
        private readonly global::Models.BehaviourStateMachine.StateMachine<global::Assets.Core.Game.Battle.InputModule.InputState, global::Assets.Core.Game.Battle.InputModule.InputModel> _machine;
        private readonly global::Assets.Core.Game.Battle.InputModule.PlayerInputControls _controls;
        private readonly global::Assets.Core.Game.Battle.InputModule.InputController _inputController;
        private readonly global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource _inputSource;
        private readonly global::System.Collections.Generic.Stack<global::Assets.Core.Game.Battle.InputModule.InputState> _statesStack = new global::System.Collections.Generic.Stack<global::Assets.Core.Game.Battle.InputModule.InputState>();

        // PORTED_RVA: 0x4a9915c
        // PORTED_RVA: 0x4a991f8
        public event global::System.Action Changed;

        // PORTED_RVA: 0x4a978b4
        public global::Assets.Core.Game.Battle.InputModule.InputState State => _machine.CurrentStateId;

        // PORTED_RVA: 0x4a99294
        // PORTED_RVA: 0x4a9929c
        public bool ManualCursor { get; private set; }

        // PORTED_RVA: 0x4a992a4
        public bool UsesCursor
        {
            get
            {
                if (ManualCursor)
                {
                    return true;
                }

                var state = State;
                return state == global::Assets.Core.Game.Battle.InputModule.InputState.Inventory ||
                       state == global::Assets.Core.Game.Battle.InputModule.InputState.GeneralUI ||
                       state == global::Assets.Core.Game.Battle.InputModule.InputState.Building ||
                       state == global::Assets.Core.Game.Battle.InputModule.InputState.GlobalMap;
            }
        }

        // PORTED_RVA: 0x4a992e8
        public InputStateMachine(global::Assets.Core.Game.Battle.InputModule.PlayerInputControls controls, global::Assets.Core.Game.Battle.InputModule.InputController inputController, global::Assets.Core.Game.Battle.InputModule.UnifiedInputSource inputSource)
        {
            _controls = controls;
            _inputController = inputController;
            _inputSource = inputSource;
            _machine = new global::Models.BehaviourStateMachine.StateMachine<global::Assets.Core.Game.Battle.InputModule.InputState, global::Assets.Core.Game.Battle.InputModule.InputModel>("PlayerInput", new global::LdoeClient.Utils.EmptyLogger());

            Add(global::Assets.Core.Game.Battle.InputModule.InputState.Battle, () =>
            {
                controls.Battle.Enable();
                controls.General.Enable();
            });
            Add(global::Assets.Core.Game.Battle.InputModule.InputState.Transport, () =>
            {
                controls.Transport.Enable();
                controls.General.Enable();
            });
            Add(global::Assets.Core.Game.Battle.InputModule.InputState.GlobalMap, () =>
            {
                controls.GlobalMap.Enable();
                controls.General.Enable();
                controls.GeneralUI.CursorMove.Enable();
                controls.GeneralUI.PointerClick.Enable();
            });
            Add(global::Assets.Core.Game.Battle.InputModule.InputState.Inventory, () =>
            {
                controls.Inventory.Enable();
                controls.GeneralUI.Enable();
            });
            Add(global::Assets.Core.Game.Battle.InputModule.InputState.Building, () =>
            {
                controls.Building.Enable();
                controls.GeneralUI.Enable();
                controls.GlobalMap.Pan.Enable();
                controls.GlobalMap.Zoom.Enable();
                controls.GeneralUI.CursorScroll.Disable();
            });
            Add(global::Assets.Core.Game.Battle.InputModule.InputState.GeneralUI, () =>
            {
                controls.GeneralUI.Enable();
            });

            _inputController.InputAvailabilityChanged += Refresh;
            Reset();
        }

        // PORTED_RVA: 0x4a9967c
        private void Add(global::Assets.Core.Game.Battle.InputModule.InputState state, global::System.Action enableActions)
        {
            _machine.AddState(state).AddStartAction(() => Enter(enableActions));
        }

        // PORTED_RVA: 0x4a99840
        private void Enter(global::System.Action enableActions)
        {
            Reset();
            if (!_inputController.IsApplicationInputActive || _inputController.PcInputSettings.InputRebinder.IsRebinding)
            {
                return;
            }

            if (!_inputController.CanProcessExternalInput)
            {
                if (State == global::Assets.Core.Game.Battle.InputModule.InputState.Battle ||
                    State == global::Assets.Core.Game.Battle.InputModule.InputState.GlobalMap ||
                    State == global::Assets.Core.Game.Battle.InputModule.InputState.Transport)
                {
                    _controls.General.Settings.Enable();
                }
                else
                {
                    _controls.GeneralUI.Back.Enable();
                }

                return;
            }

            if (ManualCursor &&
                (State == global::Assets.Core.Game.Battle.InputModule.InputState.Battle ||
                 State == global::Assets.Core.Game.Battle.InputModule.InputState.Transport))
            {
                _controls.GeneralUI.Enable();
                return;
            }

            enableActions();
        }

        // PORTED_RVA: 0x4a99978
        public void SetState(global::Assets.Core.Game.Battle.InputModule.InputState newState)
        {
            if (!_machine.ContainsKey(newState))
            {
                throw new global::System.ArgumentOutOfRangeException("newState");
            }

            if (newState == global::Assets.Core.Game.Battle.InputModule.InputState.Battle ||
                newState == global::Assets.Core.Game.Battle.InputModule.InputState.GlobalMap)
            {
                ManualCursor = false;
                _statesStack.Clear();
            }

            _statesStack.Push(newState);
            Transition(newState);
        }

        // PORTED_RVA: 0x4a99b0c
        public void SetPreviousState()
        {
            if (_statesStack.Count < 2)
            {
                return;
            }

            _statesStack.Pop();
            Transition(_statesStack.Peek());
        }

        // PORTED_RVA: 0x4a99a80
        private void Transition(global::Assets.Core.Game.Battle.InputModule.InputState state)
        {
            _machine.SetState(state, _inputController.InputModel, null);
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4a99bb0
        public void ToggleCursor()
        {
            if (State != global::Assets.Core.Game.Battle.InputModule.InputState.Battle &&
                State != global::Assets.Core.Game.Battle.InputModule.InputState.Transport)
            {
                return;
            }

            ManualCursor = !ManualCursor;
            Refresh();
        }

        // PORTED_RVA: 0x4a997f0
        private void Reset()
        {
            _inputController.Gamepad?.RequireNeutral();
            _inputSource.CancelAllActions();
            foreach (var actionMap in _controls.asset.actionMaps)
            {
                actionMap.Disable();
            }
        }

        // PORTED_RVA: 0x4a99be8
        public void Refresh()
        {
            if (_statesStack.Count < 1)
            {
                Reset();
                Changed?.Invoke();
                return;
            }

            Transition(State);
        }

        // PORTED_RVA: 0x4a99c78
        public void Dispose()
        {
            _inputController.InputAvailabilityChanged -= Refresh;
        }
    }
}

// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonViewModelBase`1
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Client.Models.References;

namespace Assets.Core.Manager.ModelViews
{
    public class ButtonViewModelBase<TState> : IButtonViewModel where TState : ButtonModelState
    {
        private readonly Selection<ButtonModelState> _currentState = new Selection<ButtonModelState>();
        protected readonly List<TState> _buttonModelStates = new List<TState>();
        protected readonly ButtonViewModelDescription _description;

        // PORTED_RVA: 0x80fbb48
        public event Action OnUpdate;

        // PORTED_RVA: 0x80fbc80
        public event Action OnUp;

        // PORTED_RVA: 0x80fbdb8
        public event Action OnCancel;

        // PORTED_RVA: 0x80fbef0
        public event Action OnDown;

        // PORTED_RVA: 0x80fc028
        public event Action OnChangeState;

        // PORTED_RVA: 0x80fc160
        public Selection<ButtonModelState> CurrentState => _currentState;

        // PORTED_RVA: 0x80fc168
        public ButtonViewModelDescription Description => _description;

        // PORTED_RVA: 0x80fc170
        public ButtonViewModelBase(References references, ButtonViewModelDescription description)
        {
            _description = description;
            foreach (var stateId in _description.StateDescriptionIds)
            {
                _buttonModelStates.Add(references.ButtonModelStates.Get<TState>(stateId));
            }
        }

        // PORTED_RVA: 0x80fc40c
        public void CallChangeState()
        {
            OnChangeState?.Invoke();
        }

        // PORTED_RVA: 0x80fc428
        public void SetNewState(TState modelState)
        {
            _currentState.Item = modelState;
        }

        // PORTED_RVA: 0x80fc480
        public void CallUpdate()
        {
            OnUpdate?.Invoke();
        }

        // PORTED_RVA: 0x80fc49c
        public void CallUp()
        {
            OnUp?.Invoke();
        }

        // PORTED_RVA: 0x80fc4b8
        public void CallCancel()
        {
            OnCancel?.Invoke();
        }

        // PORTED_RVA: 0x80fc4d4
        public void CallDown()
        {
            OnDown?.Invoke();
        }
    }
}

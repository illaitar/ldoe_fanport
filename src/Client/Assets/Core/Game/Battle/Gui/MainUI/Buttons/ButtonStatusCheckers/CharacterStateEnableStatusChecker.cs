// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterStateEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.State;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CharacterStateEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterStateEnableStatusDescription>
    {
        private global::Assets.Core.Models.State.IState _state;
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Models.State.IState> _exceptStates;
        private bool _exceptStateActivated;

        // PORTED_RVA: 0x4d1836c
        protected override void OnInit()
        {
            CharacterModel character = Manager.Player.Character;
            _state = character.States[Description.State];
            _state.Changed += OnStateChanged;
            foreach (string stateId in Description.ExceptStates)
            {
                IState state = character.States[stateId];
                state.Changed += OnExceptStateChanged;
                _exceptStates.Add(state);
            }
        }

        // PORTED_RVA: 0x4d187d8
        private void OnExceptStateChanged(global::Assets.Core.Models.State.IState state)
        {
            _exceptStateActivated = state.Activated || CheckExceptStates();
        }

        // PORTED_RVA: 0x4d18a68
        private void OnStateChanged(global::Assets.Core.Models.State.IState state)
        {
            UpdateStatus();
        }

        // PORTED_RVA: 0x4d18a6c
        private void UpdateStatus()
        {
            bool flag = _state.Activated && !_exceptStateActivated;
            Enabled = flag == Description.RequirementState;
        }

        // PORTED_RVA: 0x4d188a0
        private bool CheckExceptStates()
        {
            bool activated = false;
            for (int i = 0; i < _exceptStates.Count; i++)
            {
                activated |= _exceptStates[i].Activated;
            }
            return activated;
        }

        // PORTED_RVA: 0x4d18b98
        public override void Dispose()
        {
            _state.Changed -= OnStateChanged;
            foreach (IState state in _exceptStates)
            {
                state.Changed -= OnExceptStateChanged;
            }
            _exceptStates.Clear();
        }

        // PORTED_RVA: 0x4d1901c
        public override void CheckStatus()
        {
            UpdateStatus();
        }

        // PORTED_RVA: 0x4d19020
        public CharacterStateEnableStatusChecker()
        {
            _exceptStates = new List<IState>();
        }
    }
}

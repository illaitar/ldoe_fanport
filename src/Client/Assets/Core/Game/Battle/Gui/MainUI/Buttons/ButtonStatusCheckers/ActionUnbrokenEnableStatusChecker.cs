// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.ActionUnbrokenEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.State;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class ActionUnbrokenEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.UnbrokenCharacterActionEnableStatusDescription>
    {
        private global::Assets.Core.Models.State.IState _busyState;
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Models.State.IState> _exceptStates;
        private bool _exceptStateActivated;

        // PORTED_RVA: 0x4d17218
        protected override void OnInit()
        {
            var states = Manager.Player.Character.States;
            _busyState = states["busy"];
            foreach (string stateId in Description.ExceptStates)
            {
                IState state = states[stateId];
                state.Changed += OnStateChanged;
                _exceptStates.Add(state);
            }
        }

        // PORTED_RVA: 0x4d175ec
        private void OnStateChanged(global::Assets.Core.Models.State.IState state)
        {
            _exceptStateActivated = state.Activated || CheckExceptStates();
        }

        // PORTED_RVA: 0x4d1787c
        public override void Dispose()
        {
            foreach (IState state in _exceptStates)
            {
                state.Changed -= OnStateChanged;
            }
            _exceptStates.Clear();
        }

        // PORTED_RVA: 0x4d17c68
        public override void CheckStatus()
        {
            bool flag = _busyState.Activated && !_exceptStateActivated;
            Enabled = flag == Description.RequirementState;
        }

        // PORTED_RVA: 0x4d176b4
        private bool CheckExceptStates()
        {
            bool activated = false;
            for (int i = 0; i < _exceptStates.Count; i++)
            {
                activated |= _exceptStates[i].Activated;
            }
            return activated;
        }

        // PORTED_RVA: 0x4d17d94
        public ActionUnbrokenEnableStatusChecker()
        {
            _exceptStates = new List<IState>();
        }
    }
}

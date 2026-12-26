// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.SimpleRadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class SimpleRadioState : RadioState
    {
        // PORTED_RVA: 0x4ed653c
        public override void Set()
        {
            base.Set();
            PlaySound();
            UpdateMarker(true);
            _isAvailable = _action.Check(_manager.Player, _arguments);
            if (!_isConfirmButtonAvailable)
            {
                _radioDialogContainer.RadioDialogMessages.ShowNext(_manager);
            }
        }

        // PORTED_RVA: 0x4ed665c
        protected override void OnConfirmClick()
        {
            if (_action.Check(_manager.Player, _arguments))
            {
                _action.Make(_manager.Player, _arguments);
                RefreshConfirmButtonState();
                _radioDialogContainer.RadioDialogMessages.ShowNext(_manager);
                Refresh();
            }
        }

        // PORTED_RVA: 0x4ece5dc
        public SimpleRadioState()
        {
        }
    }
}

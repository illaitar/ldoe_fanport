// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.BunkerARadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Text;
using Assets.Core.Models.CodeLocations;
using Utils;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class BunkerARadioState : RadioState
    {
        private string _code;

        // PORTED_RVA: 0x4ed2c80
        public override void Refresh()
        {
            base.Refresh();
            UpdateBunkerCode();
        }

        // PORTED_RVA: 0x4ed2e94
        public override void Set()
        {
            base.Set();
            PlaySound();
            UpdateMarker(true);
            _isAvailable = _action.Check(_manager.Player, _arguments);
            _radioDialogContainer.RadioDialogMessages.ShowNext(_manager);
            _radioDialogContainer.RadioDialogMessages.Messages[1].DescriptionLabel.text = _code;
        }

        // PORTED_RVA: 0x4ed2dac
        private void UpdateBunkerCode()
        {
            _code = GetBunkerCode();
            if (LdoePlayerPrefs.GetString("actual_bunker_code", string.Empty) != _code)
            {
                LdoePlayerPrefs.SetString("actual_bunker_code", _code);
            }
        }

        // PORTED_RVA: 0x4ed2fec
        private string GetBunkerCode()
        {
            foreach (KeyValuePair<string, CodeLocation> pair in _manager.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary)
            {
                if (pair.Value.CheckReceiver(_manager.Player))
                {
                    return ReadCode(pair.Value);
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x4ed31b4
        private string ReadCode(CodeLocation codeLocation)
        {
            List<int> code = codeLocation.GetActualCode();
            StringBuilder stringBuilder = new StringBuilder();
            foreach (int digit in code)
            {
                stringBuilder.Append(digit);
            }

            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x4ece5bc
        public BunkerARadioState()
        {
        }
    }
}

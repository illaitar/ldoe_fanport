// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioEventsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;

namespace Assets.Core.Game.Dialogs.Radio
{
    public sealed class RadioEventsModel
    {
        private readonly GameManager _gameManager;
        private readonly RadioDialogViewDescription _viewDescription;

        // PORTED_RVA: 0x4ecff88
        public RadioEventsModel(GameManager gameManager, RadioDialogViewDescription viewDescription)
        {
            _gameManager = gameManager;
            _viewDescription = viewDescription;
        }

        // PORTED_RVA: 0x4ecffcc
        private int GetNotifyCount(RadioStateViewDescription stateDescription, IArguments arguments)
        {
            if (string.IsNullOrEmpty(stateDescription.ActionId))
            {
                return 0;
            }

            if (!_gameManager.References.Actions.TryGetValue(stateDescription.ActionId, out IActionDescription action))
            {
                return 0;
            }

            return action.Requirement.Check(_gameManager.Player, arguments) ? 1 : 0;
        }

        // PORTED_RVA: 0x4ed017c
        public int GetNotifyCounts(IArguments arguments)
        {
            return _viewDescription.States.Values.Sum(item => GetNotifyCount(item, arguments));
        }
    }
}

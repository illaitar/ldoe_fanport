// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.TraderRadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Trader;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public class TraderRadioState : RadioState
    {
        private const string StackInfoStr = "{0} (<color=#00ffffff>{1}</color>)";

        // PORTED_RVA: 0x4ed67f0
        public override void Set()
        {
            base.Set();
            UpdateMarker(true);
            PlaySound();
            if (!_isConfirmButtonAvailable)
            {
                _radioDialogContainer.RadioDialogMessages.ShowNextImmediate(_manager);
                var text = _radioDialogContainer.RadioDialogMessages.Messages[2].DescriptionLabel;
                text.text += TraderPriceString();
            }
        }

        // PORTED_RVA: 0x4ed6c28
        protected override void OnConfirmClick()
        {
            if (_action.Check(_manager.Player, _arguments))
            {
                _action.Make(_manager.Player, _arguments);
                RefreshConfirmButtonState();
                _radioDialogContainer.RadioDialogMessages.ShowNext(_manager);
                var text = _radioDialogContainer.RadioDialogMessages.Messages[2].DescriptionLabel;
                text.text += TraderPriceString();
                Refresh();
            }
        }

        // PORTED_RVA: 0x4ed68d4
        private string TraderPriceString()
        {
            string result = " ";
            var list = _manager.Player.PlayerTraderModels.GetTrader(_viewDescription.TraderName).RecipeDescriptionList;
            for (int i = 0; i < list.Count;)
            {
                ITraderRecipeDescription recipe = list[i];
                i++;
                for (int j = 0; j < recipe.PriceItems.Length; j++)
                {
                    var stack = recipe.PriceItems[j];
                    string name = LocalizationManager.GetTermTranslation(_manager.References.InventoryStackViews[stack.StackId].Name, true);
                    result += string.Format(StackInfoStr, name, stack.Amount);
                    if (i < list.Count)
                    {
                        result += ", ";
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4ece5c4
        public TraderRadioState()
        {
        }
    }
}

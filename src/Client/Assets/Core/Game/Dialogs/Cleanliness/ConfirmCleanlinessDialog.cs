// PORTED_CLASS: Assets.Core.Game.Dialogs.Cleanliness.ConfirmCleanlinessDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;
using TMPro;

namespace Assets.Core.Game.Dialogs.Cleanliness
{
    public class ConfirmCleanlinessDialog : YesNowNotifyDialog
    {
        public CustomText ProgressText;
        protected const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";

        // PORTED_RVA: 0x526f084
        public virtual void SetAmount(CharacterModel character, IActionDescription actionDescription, string stackId)
        {
            int has = character.Inventories.GetStackAmount(stackId) + character.Equip.GetStackAmount(stackId);
            int need = 0;
            foreach (KeyValuePair<string, IntPrivate> pair in ((InventoryStacksPrice)actionDescription.Price).Stacks)
            {
                if (pair.Key == stackId)
                {
                    need += pair.Value.GetValue();
                }
            }

            ProgressText.text = string.Format(has < need ? "<color=#c83223>{0}</color>/{1}" : EnoughStr, has, need);
            ConfirmButton.interactable = need <= has;
        }

        // PORTED_RVA: 0x526f5c4
        public ConfirmCleanlinessDialog()
        {
        }
    }
}

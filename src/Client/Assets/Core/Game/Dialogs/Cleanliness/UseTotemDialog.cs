// PORTED_CLASS: Assets.Core.Game.Dialogs.Cleanliness.UseTotemDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;
using TMPro;

namespace Assets.Core.Game.Dialogs.Cleanliness
{
    public class UseTotemDialog : YesNowNotifyDialog
    {
        public CustomText ProgressText;
        private const string EnoughStr = "<color=#FFFFFF>{0}</color>/{1}";

        // PORTED_RVA: 0x526f5cc
        public void SetAmount(CharacterModel character, InventoryStacksPrice actionDescription)
        {
            string stackId = string.Empty;
            int need = 0;
            foreach (KeyValuePair<string, IntPrivate> pair in actionDescription.Stacks)
            {
                stackId = pair.Key;
                need += pair.Value.GetValue();
            }

            int has = character.Inventories.GetStackAmount(stackId) + character.Equip.GetStackAmount(stackId);
            ProgressText.text = string.Format(need <= has ? EnoughStr : "<color=#c83223>{0}</color>/{1}", has, need);
        }

        // PORTED_RVA: 0x526fa68
        public UseTotemDialog()
        {
        }
    }
}

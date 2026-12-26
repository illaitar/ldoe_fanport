// PORTED_CLASS: Assets.Core.Game.Dialogs.Campfire.CampfireDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cleanliness;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.Models.References;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Campfire
{
    public class CampfireDialog : ConfirmCleanlinessDialog
    {
        [Space]
        public Image Image;

        // PORTED_RVA: 0x52941f0
        public void SetPrice(References references, CharacterModel character, IPrice price)
        {
            InventoryStacksPrice inventoryStacksPrice = (InventoryStacksPrice)price;
            foreach (KeyValuePair<string, IntPrivate> stack in inventoryStacksPrice.Stacks)
            {
                InventoryStackView stackView = references.InventoryStackViews[stack.Key];
                Image.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                Image.SetNativeSize();
                int currentAmount = character.Inventories.GetStackAmount(stack.Key) + character.Equip.GetStackAmount(stack.Key);
                int requiredAmount = stack.Value.GetValue();
                ProgressText.text = string.Format(currentAmount >= requiredAmount ? EnoughStr : "<color=#c83223>{0}</color>/{1}", currentAmount, requiredAmount);
                break;
            }
        }

        // PORTED_RVA: 0x5294778
        public CampfireDialog()
        {
        }
    }
}

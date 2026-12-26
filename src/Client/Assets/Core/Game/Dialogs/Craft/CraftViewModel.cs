// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.CraftViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Dialogs.Craft
{
    public class CraftViewModel
    {
        public Action<RecipeDescription> AnimateSelection;
        public readonly Selection<RecipeDescription> RecipeSelection = new Selection<RecipeDescription>();
        public readonly Selection<string> Notify = new Selection<string>();

        // PORTED_RVA: 0x5217ba4
        // PORTED_RVA: 0x5217c54
        public event Action<string> RecipeCrafted;

        // PORTED_RVA: 0x5217d04
        // PORTED_RVA: 0x5217db4
        public event Action<int> OnAmountChanged;

        public IList<RecipeCategoryDescription> CategoryDescriptions
        {
            // PORTED_RVA: 0x5217e64
            get;
        }

        public IReward CraftReward
        {
            // PORTED_RVA: 0x5217e6c
            get;
        }

        public int CraftAmount
        {
            // PORTED_RVA: 0x5217e74
            get;
            // PORTED_RVA: 0x5217e7c
            private set;
        }

        // PORTED_RVA: 0x5217e84
        public CraftViewModel(GameManager manager)
        {
            var dialogDescr = manager.References.Dialogs["craft"];
            var craftDescr = new CraftDialogDescription(dialogDescr.Params);
            CategoryDescriptions = craftDescr.CategoryDescriptions;
            CraftReward = manager.References.Rewards[craftDescr.CraftRewardId].Reward;
        }

        // PORTED_RVA: 0x52180b8
        public void CallRecipeCrafted(string recipeId)
        {
            RecipeCrafted?.Invoke(recipeId);
        }

        // PORTED_RVA: 0x52180d4
        public void SetAmount(int amount, bool callUpdate = true)
        {
            CraftAmount = amount;
            if (callUpdate)
            {
                OnAmountChanged?.Invoke(amount);
            }
        }
    }
}

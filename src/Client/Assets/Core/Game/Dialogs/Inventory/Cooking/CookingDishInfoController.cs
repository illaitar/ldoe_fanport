// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishInfoController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishInfoController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private readonly Selection<InventoryStackView> _spiceSelection;
        private readonly CookingDishContainer _container;
        private readonly FoodEffectViewDescriptions _foodEffectsView;
        private readonly Dictionary<string, (IAmount, bool)> _spiceData;
        private readonly KitchenWorkbenchViewDescription _dialogView;

        // PORTED_RVA: 0x50fb6f4
        public CookingDishInfoController(
            GameManager manager,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            Selection<InventoryStackView> spiceSelection,
            CookingDishContainer container)
        {
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _spiceSelection = spiceSelection;
            _container = container;
            _foodEffectsView = new FoodEffectViewDescriptions(_manager.References.ContentViews["food_effects"].ParamsNode);
            _dialogView = new KitchenWorkbenchViewDescription(_manager.References.ContentViews["kitchen_workbench_dialog"].ParamsNode);
            _spiceData = new Dictionary<string, (IAmount, bool)>();
            foreach ((string stackId, IAmount chance, bool isPremium) in _kitchenWorkbench.Description.CookingSpices)
            {
                _spiceData[stackId] = (chance, isPremium);
            }
        }

        // PORTED_RVA: 0x50fca20
        protected override void OnActivate()
        {
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50fca60
        private void Attach()
        {
            _recipeSelection.Selected += OnRecipeSelected;
        }

        // PORTED_RVA: 0x50fcb74
        private void Detach()
        {
            _recipeSelection.Selected -= OnRecipeSelected;
        }

        // PORTED_RVA: 0x50fcc88
        private void OnSpiceSelected(Selection<InventoryStackView> self, InventoryStackView olditem, InventoryStackView newitem)
        {
            UpdateSuccessChanceInfo();
        }

        // PORTED_RVA: 0x50fcd8c
        private void OnRecipeSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription olditem, KitchenWorkbenchRecipeDescription newitem)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50fca38
        private void UpdateView()
        {
            UpdateSuccessChanceInfo();
            UpdateRecipeTitle();
            UpdateCookingTime();
            UpdateUnlockInfo();
        }

        // PORTED_RVA: 0x50fd228
        private void UpdateUnlockInfo()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                return;
            }

            _container.UnlockTip.text = LocalizationManager.GetTermTranslation(recipe.UnlockTip);
            UpdateUnlockStackImage(recipe.UnlockStackId);
        }

        // PORTED_RVA: 0x50fd314
        private void UpdateUnlockStackImage(string unlockStackId)
        {
            bool hasStack = !string.IsNullOrEmpty(unlockStackId);
            _container.UnlockStackImage.gameObject.SetSafeActive(hasStack);
            if (!hasStack)
            {
                return;
            }

            InventoryStackView stackView = _manager.References.InventoryStackViews[unlockStackId];
            _container.UnlockStackImage.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x50fcd90
        private void UpdateRecipeTitle()
        {
            KitchenWorkbenchRecipeDescription recipeItem = _recipeSelection.Item;
            if (recipeItem != null && _manager.References.WorkbenchRecipes.TryGetValue(recipeItem.Id, out IWorkbenchRecipeDescription recipe))
            {
                _container.RecipeName.gameObject.SetSafeActive(true);
                _container.FoodDescriptionLabel.gameObject.SetSafeActive(true);
                InventoryStackView stackView = _manager.References.InventoryStackViews[recipe.RewardStack.Item1];
                _container.RecipeName.text = LocalizationManager.GetTermTranslation(stackView.Name);
                FillEffectDescription(stackView);
                return;
            }

            _container.RecipeName.gameObject.SetSafeActive(false);
            _container.FoodDescriptionLabel.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x50fd014
        private void UpdateCookingTime()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                return;
            }

            if (_kitchenWorkbench.Description.Recipes.TryGetValue(recipe.Id, out IAmount amount))
            {
                double seconds = amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
                _container.Timer.text = TextHelper.ParsTimeFull(seconds);
            }
        }

        // PORTED_RVA: 0x50fd418
        private void FillEffectDescription(InventoryStackView stackView)
        {
            if (!_foodEffectsView.TryGetValue(stackView.Id, out FoodEffectViewDescription effectView))
            {
                _container.FoodDescriptionLabel.text = string.Empty;
                return;
            }

            string effectDesc = LocalizationManager.GetTermTranslation(effectView.Description);
            string formattedEffect = string.Format(effectDesc, effectView.Arguments);
            string template = LocalizationManager.GetTermTranslation(_dialogView.FoodEffectTerm);
            _container.FoodDescriptionLabel.text = string.Format(template, formattedEffect);
        }

        // PORTED_RVA: 0x50fcc8c
        private void UpdateSuccessChanceInfo()
        {
            if (_recipeSelection.Item == null)
            {
                return;
            }

            int chance = GetSuccessChance();
            string format = LocalizationManager.GetTermTranslation(_dialogView.SuccessChanceTerm);
            _container.SuccessChanceLabel.text = string.Format(format, chance);
        }

        // PORTED_RVA: 0x50fd57c
        private int GetSuccessChance()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                return 0;
            }

            double chance = recipe.SuccessChance.Generate(_manager.Player, _manager.EntityContext.Arguments);
            InventoryStackView spice = _spiceSelection.Item;
            if (spice != null && _spiceData.TryGetValue(spice.Id, out (IAmount, bool) spiceInfo))
            {
                chance += spiceInfo.Item1.Generate(_manager.Player, _manager.EntityContext.Arguments);
            }

            return (int)chance;
        }

        // PORTED_RVA: 0x50fd7ac
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}

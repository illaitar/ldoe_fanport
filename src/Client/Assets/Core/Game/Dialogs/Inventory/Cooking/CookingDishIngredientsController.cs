// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishIngredientsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishIngredientsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private readonly Selection<InventoryStackView> _spiceSelection;
        private readonly CookingDishContainer _container;

        // PORTED_RVA: 0x50fb538
        public CookingDishIngredientsController(
            GameManager manager,
            KitchenWorkbench kitchenWorkbench,
            CookingDishContainer container,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            Selection<InventoryStackView> spiceSelection)
        {
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _spiceSelection = spiceSelection;
            _container = container;
        }

        // PORTED_RVA: 0x50fd7b0
        protected override void OnActivate()
        {
            _spiceSelection.Item = null;
            InitControllers();
            UpdateRecipePrice();
            _recipeSelection.Selected += OnRecipeSelected;
        }

        // PORTED_RVA: 0x50fd88c
        private void InitControllers()
        {
            foreach (CookingRecipeItemController item in _container.PriceItems)
            {
                item.Init(_manager, _kitchenWorkbench);
            }

            List<(string, IAmount, bool)> spices = _kitchenWorkbench.Description.CookingSpices;
            for (int i = 0; i < spices.Count && i < _container.SpiceItems.Count; i++)
            {
                (string stackId, IAmount _, bool isPremium) = spices[i];
                _container.SpiceItems[i].Init(_manager, _kitchenWorkbench, stackId, _spiceSelection, isPremium);
            }
        }

        // PORTED_RVA: 0x50fde88
        private void DisposeControllers()
        {
            foreach (CookingRecipeItemController item in _container.PriceItems)
            {
                item.Dispose();
            }

            foreach (CookingRecipeSpiceController spice in _container.SpiceItems)
            {
                spice.Dispose();
            }
        }

        // PORTED_RVA: 0x50fe0e0
        private void OnRecipeSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription olditem, KitchenWorkbenchRecipeDescription newitem)
        {
            _spiceSelection.Item = null;
            UpdateRecipePrice();
        }

        // PORTED_RVA: 0x50fdacc
        private void UpdateRecipePrice()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                return;
            }

            List<(string, IntPrivate)> price = recipe.Price;
            for (int i = 0; i < price.Count && i < _container.PriceItems.Count; i++)
            {
                (string stackId, IntPrivate amount) = price[i];
                _container.PriceItems[i].UpdatePrice(stackId, amount.GetValue());
            }

            _container.PriceCountState.State = price.Count - 1;
        }

        // PORTED_RVA: 0x50fe1e0
        protected override void OnDeactivate()
        {
            _recipeSelection.Selected -= OnRecipeSelected;
            DisposeControllers();
        }
    }
}

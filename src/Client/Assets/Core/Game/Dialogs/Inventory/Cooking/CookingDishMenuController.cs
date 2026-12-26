// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishMenuController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishMenuController : BaseCoreController
    {
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private readonly Dictionary<KitchenWorkbenchRecipeDescription, CookingDishMenuItemController> _menuItemControllers = new Dictionary<KitchenWorkbenchRecipeDescription, CookingDishMenuItemController>();
        private readonly GameManager _gameManager;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly CookingDishDialogContainer _container;
        private const string MenuItemPrefabName = "prefab_DishMenuItem";

        // PORTED_RVA: 0x50fc3bc
        public CookingDishMenuController(
            GameManager manager,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            CookingDishDialogContainer container)
        {
            _gameManager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _container = container;
        }

        // PORTED_RVA: 0x50fe28c
        protected override void OnActivate()
        {
            List<string> secondaryRecipes = new List<string>();
            foreach (string recipeId in _kitchenWorkbench.Description.CookingRecipes)
            {
                KitchenWorkbenchRecipeDescription recipe = (KitchenWorkbenchRecipeDescription)_gameManager.References.WorkbenchRecipes[recipeId];
                if (!recipe.CheckVisibility(_gameManager.Player))
                {
                    continue;
                }

                if (string.IsNullOrEmpty(recipe.ParentRecipeId))
                {
                    CookingDishMenuItemController controller = CreateMenuItemController(_gameManager, _container, recipe, _kitchenWorkbench, _recipeSelection);
                    controller.Activate();
                    _menuItemControllers.Add(recipe, controller);
                }
                else
                {
                    secondaryRecipes.Add(recipeId);
                }
            }

            SetupSecondaryRecipes(secondaryRecipes);
            Attach();
        }

        // PORTED_RVA: 0x50fe798
        private void SetupSecondaryRecipes(List<string> secondaryRecipes)
        {
            foreach (string recipeId in secondaryRecipes)
            {
                KitchenWorkbenchRecipeDescription recipe = (KitchenWorkbenchRecipeDescription)_gameManager.References.WorkbenchRecipes[recipeId];
                KitchenWorkbenchRecipeDescription parentRecipe = (KitchenWorkbenchRecipeDescription)_gameManager.References.WorkbenchRecipes[recipe.ParentRecipeId];
                if (parentRecipe.CheckVisibility(_gameManager.Player) && recipe.CheckVisibility(_gameManager.Player))
                {
                    CookingDishMenuItemController parentController = _menuItemControllers[parentRecipe];
                    parentController.SetupSecondaryRecipe(recipe);
                    _menuItemControllers[recipe] = parentController;
                }
            }
        }

        // PORTED_RVA: 0x50feb34
        private void Attach()
        {
            foreach (CookingDishMenuItemController controller in _menuItemControllers.Values)
            {
                controller.OnClick += ItemClicked;
            }
        }

        // PORTED_RVA: 0x50feeb4
        private void ItemClicked(CookingDishMenuItemController clickedItem, IWorkbenchRecipeDescription recipeDescription)
        {
            _recipeSelection.Item = (KitchenWorkbenchRecipeDescription)recipeDescription;
        }

        // PORTED_RVA: 0x50fef58
        private void Detach()
        {
            foreach (CookingDishMenuItemController controller in _menuItemControllers.Values)
            {
                controller.OnClick -= ItemClicked;
            }
        }

        // PORTED_RVA: 0x50ff1b0
        protected override void OnDeactivate()
        {
            Detach();
            foreach (CookingDishMenuItemController controller in _menuItemControllers.Values)
            {
                controller.Deactivate();
            }
        }

        // PORTED_RVA: 0x50fe638
        private static CookingDishMenuItemController CreateMenuItemController(
            GameManager manager,
            CookingDishDialogContainer container,
            KitchenWorkbenchRecipeDescription recipeDescription,
            KitchenWorkbench workbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection)
        {
            CookingDishMenuItemContainer prefab = manager.LoadManager
                .GetLoader(LoaderType.Other)
                .Get<GameObject>(MenuItemPrefabName)
                .GetComponent<CookingDishMenuItemContainer>();
            CookingDishMenuItemContainer instance = Object.Instantiate(prefab, container.MenuScrollRect);
            return new CookingDishMenuItemController(manager, recipeDescription, instance, workbench, recipeSelection);
        }
    }
}

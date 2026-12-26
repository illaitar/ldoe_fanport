// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishController
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CookingDishContainer _container;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private readonly Selection<InventoryStackView> _spiceSelection = new Selection<InventoryStackView>();
        private readonly CookingDishIngredientsController _ingredientsController;
        private readonly CookingDishProcessController _processController;
        private readonly CookingDishButtonsController _buttonsController;
        private readonly CookingDishInfoController _infoController;
        private const int CookingStatePickRecipe = 3;
        private const int CookingStateUnlockRecipe = 2;
        private const int CookingStateSaucepan = 1;
        private const int CookingStateIngredients = 0;

        // PORTED_RVA: 0x50fb2d0
        public CookingDishController(
            GameManager manager,
            CookingDishContainer container,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            string buildingId,
            string locationId)
        {
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _container = container;
            _ingredientsController = new CookingDishIngredientsController(_manager, _kitchenWorkbench, _container, _recipeSelection, _spiceSelection);
            _processController = new CookingDishProcessController(_manager, _kitchenWorkbench, _recipeSelection, _container);
            _buttonsController = new CookingDishButtonsController(_manager, _kitchenWorkbench, _recipeSelection, _spiceSelection, _container, buildingId, locationId);
            _infoController = new CookingDishInfoController(_manager, _kitchenWorkbench, _recipeSelection, _spiceSelection, _container);
        }

        // PORTED_RVA: 0x50fba7c
        protected override void OnActivate()
        {
            InitControllers();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50fbaf0
        private void Attach()
        {
            _kitchenWorkbench.Changed += OnWorkbenchChanged;
            _recipeSelection.Selected += OnRecipeSelected;
        }

        // PORTED_RVA: 0x50fbc04
        private void Detach()
        {
            _kitchenWorkbench.Changed -= OnWorkbenchChanged;
            _recipeSelection.Selected -= OnRecipeSelected;
        }

        // PORTED_RVA: 0x50fba9c
        private void InitControllers()
        {
            _ingredientsController.Activate();
            _processController.Activate();
            _buttonsController.Activate();
            _infoController.Activate();
        }

        // PORTED_RVA: 0x50fbd18
        private void DisposeControllers()
        {
            _ingredientsController.Deactivate();
            _processController.Deactivate();
            _buttonsController.Deactivate();
            _infoController.Deactivate();
        }

        // PORTED_RVA: 0x50fbd68
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateCookingState();
        }

        // PORTED_RVA: 0x50fbd6c
        private void OnRecipeSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription olditem, KitchenWorkbenchRecipeDescription newitem)
        {
            UpdateCookingState();
        }

        // PORTED_RVA: 0x50fbaec
        private void UpdateView()
        {
            UpdateCookingState();
        }

        // PORTED_RVA: 0x50fbd70
        private void UpdateCookingState()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                _container.CookingStateGroup.State = CookingStatePickRecipe;
                return;
            }

            if (!recipe.CheckToWork(_manager.Player))
            {
                _container.CookingStateGroup.State = CookingStateUnlockRecipe;
                return;
            }

            if (IsCooking() || CanConsume())
            {
                _container.CookingStateGroup.State = _kitchenWorkbench.LastRecipeId == recipe.Id
                    ? CookingStateSaucepan
                    : CookingStateIngredients;
                return;
            }

            _container.CookingStateGroup.State = CookingStateIngredients;
        }

        // PORTED_RVA: 0x50fbe90
        private bool IsCooking()
        {
            return _kitchenWorkbench.Working;
        }

        // PORTED_RVA: 0x50fbed8
        private bool CanConsume()
        {
            return !IsCooking() && !_kitchenWorkbench.OutputInventories.IsEmpty();
        }

        // PORTED_RVA: 0x50fbfb0
        protected override void OnDeactivate()
        {
            Detach();
            DisposeControllers();
        }
    }
}

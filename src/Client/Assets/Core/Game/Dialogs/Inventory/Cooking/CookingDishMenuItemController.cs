// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishMenuItemController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishMenuItemController : BaseCoreController
    {
        private readonly List<IWorkbenchRecipeDescription> _recipes = new List<IWorkbenchRecipeDescription>();
        private readonly GameManager _gameManager;
        private readonly IWorkbenchRecipeDescription _recipeDescription;
        private readonly CookingDishMenuItemContainer _cookingDishContainer;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private const int DeselectRecipeState = 0;
        private const int SelectSingleRecipeState = 1;
        private const int SelectPrimaryRecipeState = 2;
        private const int SelectSecondaryRecipeState = 3;

        // PORTED_RVA: 0x50fee04
        // PORTED_RVA: 0x50ff100
        public event Action<CookingDishMenuItemController, IWorkbenchRecipeDescription> OnClick;

        // PORTED_RVA: 0x50ff308
        public CookingDishMenuItemController(
            GameManager gameManager,
            IWorkbenchRecipeDescription recipe,
            CookingDishMenuItemContainer container,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection)
        {
            _gameManager = gameManager;
            _recipeDescription = recipe;
            _cookingDishContainer = container;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
        }

        // PORTED_RVA: 0x50ff40c
        protected override void OnActivate()
        {
            SetupPrimaryRecipe(_recipeDescription);
            UpdateProgressBar();
            if (_kitchenWorkbench.Working)
            {
                OnWorkbenchStart(_kitchenWorkbench);
            }

            Attach();
        }

        // PORTED_RVA: 0x50ffae4
        private void UpdateRecipeFinished()
        {
            if (_kitchenWorkbench.OutputInventories.IsEmpty())
            {
                return;
            }

            KitchenWorkbenchRecipeDescription recipe = (KitchenWorkbenchRecipeDescription)_gameManager.References.WorkbenchRecipes[_kitchenWorkbench.LastRecipeId];
            if (_recipes.Contains(recipe))
            {
                FinishRecipe(recipe);
            }
        }

        // PORTED_RVA: 0x50ff7a4
        private void Attach()
        {
            _cookingDishContainer.CookingItems[0].Button.onClick.AddListener(OnPrimaryButtonClick);
            _cookingDishContainer.CookingItems[1].Button.onClick.AddListener(OnSecondaryButtonClick);
            _gameManager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _kitchenWorkbench.Started += OnWorkbenchStart;
            _kitchenWorkbench.Stopped += OnWorkbenchStopped;
            _kitchenWorkbench.Changed += OnWorkbenchChanged;
            _recipeSelection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x50ffd4c
        private void Detach()
        {
            _cookingDishContainer.CookingItems[0].Button.onClick.RemoveAllListeners();
            _cookingDishContainer.CookingItems[1].Button.onClick.RemoveAllListeners();
            _gameManager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _kitchenWorkbench.Started -= OnWorkbenchStart;
            _kitchenWorkbench.Stopped -= OnWorkbenchStopped;
            _kitchenWorkbench.Changed -= OnWorkbenchChanged;
            _recipeSelection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x5100008
        private void OnSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription oldItem, KitchenWorkbenchRecipeDescription newItem)
        {
            Deselect();
        }

        // PORTED_RVA: 0x5100038
        private void OnPrimaryButtonClick()
        {
            OnClick?.Invoke(this, _recipes[0]);
            UpdateSelected(0);
        }

        // PORTED_RVA: 0x510014c
        private void OnSecondaryButtonClick()
        {
            OnClick?.Invoke(this, _recipes[1]);
            UpdateSelected(1);
        }

        // PORTED_RVA: 0x51001d0
        private void OnSecondsRateTick()
        {
            if (string.IsNullOrEmpty(_kitchenWorkbench.CurrentRecipeId))
            {
                return;
            }

            UpdateProgressBar();
        }

        // PORTED_RVA: 0x50ff478
        private void SetupPrimaryRecipe(IWorkbenchRecipeDescription recipe)
        {
            _recipes.Add(recipe);
            (Sprite sprite, string name, bool isLocked) = GetRecipeInfo(recipe);
            _cookingDishContainer.CookingItems[0].Setup(sprite, name, isLocked);
            UpdateRecipeFinished();
        }

        // PORTED_RVA: 0x50fecdc
        public void SetupSecondaryRecipe(IWorkbenchRecipeDescription recipe)
        {
            _recipes.Add(recipe);
            (Sprite sprite, string name, bool isLocked) = GetRecipeInfo(recipe);
            _cookingDishContainer.CookingItems[1].Setup(sprite, name, isLocked);
            UpdateRecipeFinished();
            UpdateProgressBar();
        }

        // PORTED_RVA: 0x50ff6c4
        private void OnWorkbenchStart(IWorkbench workbench)
        {
            KitchenWorkbenchRecipeDescription current = GetCurrentRecipe();
            if (!_recipes.Contains(current))
            {
                return;
            }

            _cookingDishContainer.CookingItems[_recipes.IndexOf(current)].ProgressBarContainer.Prepare();
        }

        // PORTED_RVA: 0x5100610
        private void OnWorkbenchStopped(IWorkbench workbench)
        {
            FinishRecipe(GetCurrentRecipe());
        }

        // PORTED_RVA: 0x510062c
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            if (workbench.OutputInventories.IsEmpty() && string.IsNullOrEmpty(workbench.CurrentRecipeId))
            {
                DisableNotification();
            }
        }

        // PORTED_RVA: 0x50ff598
        private void UpdateProgressBar()
        {
            if (string.IsNullOrEmpty(_kitchenWorkbench.CurrentRecipeId))
            {
                return;
            }

            KitchenWorkbenchRecipeDescription current = GetCurrentRecipe();
            if (!_recipes.Contains(current))
            {
                return;
            }

            double progress = CalculateProgress();
            _cookingDishContainer.CookingItems[_recipes.IndexOf(current)].ProgressBarContainer.UpdateProgressFill(progress);
        }

        // PORTED_RVA: 0x51004e0
        private KitchenWorkbenchRecipeDescription GetCurrentRecipe()
        {
            return (KitchenWorkbenchRecipeDescription)_gameManager.References.WorkbenchRecipes[_kitchenWorkbench.CurrentRecipeId];
        }

        // PORTED_RVA: 0x5100918
        private double CalculateProgress()
        {
            double remaining = Math.Max(0.0, _kitchenWorkbench.CookingEndTs - _gameManager.TsNow.Now);
            return 1f - (float)(remaining / _kitchenWorkbench.CookingTime);
        }

        // PORTED_RVA: 0x5100240
        private (Sprite, string, bool) GetRecipeInfo(IWorkbenchRecipeDescription recipe)
        {
            InventoryStackView stackView = _gameManager.References.InventoryStackViews[recipe.RewardStack.Item1];
            Sprite sprite = _gameManager.LoadManager.GetSprite(stackView.Sprite);
            string title = LocalizationManager.GetTermTranslation(stackView.Name);
            bool locked = !recipe.CheckToWork(_gameManager.Player);
            return (sprite, title, locked);
        }

        // PORTED_RVA: 0x50ffc78
        private void FinishRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (!_recipes.Contains(recipe))
            {
                return;
            }

            _cookingDishContainer.CookingItems[_recipes.IndexOf(recipe)].ProgressBarContainer.FinishRecipe();
        }

        // PORTED_RVA: 0x51007d4
        private void DisableNotification()
        {
            foreach (CookingDishMenuItemEntryContainer entry in _cookingDishContainer.CookingItems)
            {
                entry.ProgressBarContainer.SetDisable();
            }
        }

        // PORTED_RVA: 0x510000c
        public void Deselect()
        {
            _cookingDishContainer.SelectionStateGroup.State = DeselectRecipeState;
        }

        // PORTED_RVA: 0x51000bc
        private void UpdateSelected(int selectedIndex)
        {
            if (_recipes.Count == 1)
            {
                _cookingDishContainer.SelectionStateGroup.State = SelectSingleRecipeState;
                return;
            }

            _cookingDishContainer.SelectionStateGroup.State = selectedIndex == 0
                ? SelectPrimaryRecipeState
                : SelectSecondaryRecipeState;
        }

        // PORTED_RVA: 0x5100b08
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}

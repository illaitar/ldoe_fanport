// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.RecipeCategoryFilterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Models.Description;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class RecipeCategoryFilterController : ControllerBase
    {
        [SerializeField]
        private RecipeCategoryFilterContainer _container;
        private GameManager _manager;
        private Descriptions<RecipeViewDescription> _recipesView;
        private Descriptions<ResearchDescription> _researchDescription;
        private HashSet<string> _categoriesFilter;
        private List<RecipeCategoryButtonController> _categoryButtonControllers;

        // PORTED_RVA: 0x52154c4
        // PORTED_RVA: 0x5216b34
        public event Action FilterChanged = () => { };

        // PORTED_RVA: 0x5214e08
        public void Init(GameManager manager, CraftViewModel craftViewModel)
        {
            _manager = manager;
            _recipesView = manager.References.RecipesView;
            _researchDescription = manager.References.Researches;
            _categoriesFilter = new HashSet<string>();
            _categoryButtonControllers = new List<RecipeCategoryButtonController>(craftViewModel.CategoryDescriptions.Count);
            foreach (var categoryDescr in craftViewModel.CategoryDescriptions)
            {
                var buttonController = _container.CreateCategory();
                buttonController.Init(manager, categoryDescr);
                buttonController.Selected += OnCategorySelected;
                _categoryButtonControllers.Add(buttonController);
            }
            ResetFilter();
        }

        // PORTED_RVA: 0x5214af4
        public IEnumerable<RecipeDescription> GetFilteredRecipes(IReadOnlyCollection<RecipeDescription> recipes)
        {
            return recipes.Where(IsShowedRecipe);
        }

        // PORTED_RVA: 0x5215780
        public bool IsFilteredRecipe(RecipeDescription recipe)
        {
            if (_categoriesFilter.Count == 0)
            {
                return true;
            }
            return IsFilterContainedRecipeCategory(recipe);
        }

        // PORTED_RVA: 0x521f868
        private bool IsFilterContainedRecipeCategory(RecipeDescription recipe)
        {
            if (_categoriesFilter.Count == 0)
            {
                return true;
            }
            return _recipesView[recipe.Id].Categories.Any(category => _categoriesFilter.Contains(category));
        }

        // PORTED_RVA: 0x521f96c
        private bool IsShowedRecipe(RecipeDescription recipe)
        {
            var researchDescr = _researchDescription[recipe.Research];
            var player = _manager.Player;
            if (researchDescr.StartShowTs < 0)
            {
                return true;
            }
            double now = player.TsNow.Now;
            return now > researchDescr.StartShowTs && now < researchDescr.EndShowTs;
        }

        // PORTED_RVA: 0x521f9f4
        private void OnCategorySelected(RecipeCategoryButtonController categoryController)
        {
            if (categoryController.Description.General)
            {
                ResetFilter();
            }
            else
            {
                UpdateFilterFor(categoryController.Description.Category);
                UpdateCategoryButtonsView();
            }
            FilterChanged();
        }

        // PORTED_RVA: 0x521fa50
        private void UpdateFilterFor(string selectedCategory)
        {
            bool wasContained = _categoriesFilter.Contains(selectedCategory);
            _categoriesFilter.Clear();
            if (!wasContained)
            {
                _categoriesFilter.Add(selectedCategory);
            }
        }

        // PORTED_RVA: 0x521f810
        private void ResetFilter()
        {
            _categoriesFilter.Clear();
            UpdateCategoryButtonsView();
        }

        // PORTED_RVA: 0x52160dc
        public void ResetCategory()
        {
            var generalCategory = _categoryButtonControllers.FirstOrDefault(category => category.Description.General);
            OnCategorySelected(generalCategory);
        }

        // PORTED_RVA: 0x521fb0c
        private void UpdateCategoryButtonsView()
        {
            bool anyEnabled = false;
            RecipeCategoryButtonController generalController = null;
            foreach (var buttonController in _categoryButtonControllers)
            {
                if (buttonController.Description.General)
                {
                    generalController = buttonController;
                }
                else
                {
                    bool enabled = _categoriesFilter.Contains(buttonController.Description.Category);
                    anyEnabled |= enabled;
                    buttonController.SetEnabledState(enabled);
                }
            }
            generalController.SetEnabledState(!anyEnabled);
        }

        // PORTED_RVA: 0x521fcd4
        public override void Dispose()
        {
            _categoriesFilter.Clear();
            foreach (var controller in _categoryButtonControllers)
            {
                controller.Selected -= OnCategorySelected;
                controller.Dispose();
            }
            _categoryButtonControllers.Clear();
            _container.ClearCategories();
        }

        // PORTED_RVA: 0x522019c
        public RecipeCategoryFilterController()
        {
        }
    }
}

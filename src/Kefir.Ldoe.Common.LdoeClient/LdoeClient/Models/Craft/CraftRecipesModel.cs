// PORTED_CLASS: LdoeClient.Models.Craft.CraftRecipesModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.References;
using LdoeClient.Models.Battle.Business;
using Models.Model.Business;
using Models.Model.CraftRecipeBook;
using Models.Model.CraftRecipeDescription;

namespace LdoeClient.Models.Craft
{
    public class CraftRecipesModel : ICraftRecipesModel
    {
        private readonly ICraftRecipeBook _recipeBook;
        private readonly IBusinessModel _business;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<ICraftRecipeDescription> _recipeDescriptions;
        private readonly HashSet<ICraftRecipeDescription> _availableRecipes;
        private readonly HashSet<ICraftRecipeDescription> _viewedRecipes;
        private readonly IEnumerable<int> _craftGrades;

        // PORTED_RVA: 0x89c0ca8
        // PORTED_RVA: 0x89c0d44
        public event Action ViewedRecipesChanged;

        // PORTED_RVA: 0x89c2208
        public int EmptySlotsCount => _recipeBook.Description.Slots - _recipeBook.Recipes.Count();

        // PORTED_RVA: 0x89c23c0
        public int NewRecipesCount => _availableRecipes.Count - _viewedRecipes.Count;

        // PORTED_RVA: 0x89c2418
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<ICraftRecipeDescription> Recipes => _recipeDescriptions;

        // PORTED_RVA: 0x89c2420
        public IEnumerable<ICraftRecipeDescription> AvailableRecipes => _availableRecipes;

        // PORTED_RVA: 0x89c2428
        public IEnumerable<ICraftRecipeDescription> ViewedRecipes => _viewedRecipes;

        // PORTED_RVA: 0x89c2430
        public List<int> BusinessGrades => _craftGrades.Select(grade => _business.CalculateBusinessLevelThatUnlocksGrade(grade)).ToList();

        // PORTED_RVA: 0x89c0de0
        public CraftRecipesModel(ICraftRecipeBook recipeBook, IBusinessModel business, IReferences references)
        {
            _recipeBook = recipeBook;
            _business = business;
            _recipeDescriptions = references.Get<ICraftRecipeDescription>("craft_recipes");
            var grades = references.Get<IBusinessDescription>("businesses")["0"].Grades;
            _availableRecipes = new HashSet<ICraftRecipeDescription>(recipeBook.Description.DefaultRecipes);
            _viewedRecipes = new HashSet<ICraftRecipeDescription>(recipeBook.Description.DefaultRecipes);
            _craftGrades = Enumerable.Repeat(0, recipeBook.Description.DefaultRecipes.Count)
                .Concat(grades
                    .Select((description, i) => (description, i))
                    .Where(tuple => tuple.description.HasRecipeReward)
                    .Select(tuple => tuple.i))
                .ToList();
        }

        // PORTED_RVA: 0x89c16dc
        private void UpdateRecipes()
        {
            _availableRecipes.Clear();
            _availableRecipes.UnionWith(_recipeBook.Description.DefaultRecipes);
            _availableRecipes.UnionWith(_recipeBook.Recipes);
        }

        // PORTED_RVA: 0x89c18d0
        private void OnRecipesChange()
        {
            UpdateRecipes();
            var toRemove = new List<ICraftRecipeDescription>();
            foreach (var recipe in _viewedRecipes)
            {
                if (!_availableRecipes.Contains(recipe))
                {
                    toRemove.Add(recipe);
                }
            }
            foreach (var recipe in toRemove)
            {
                _viewedRecipes.Remove(recipe);
            }
            ViewedRecipesChanged?.Invoke();
        }

        // PORTED_RVA: 0x89c1c2c
        public void SetViewedRecipes(IEnumerable<ICraftRecipeDescription> recipeDescriptions)
        {
            _viewedRecipes.Clear();
            foreach (var recipe in recipeDescriptions)
            {
                _viewedRecipes.Add(recipe);
            }
        }

        // PORTED_RVA: 0x89c1f1c
        public bool IsViewedRecipe(ICraftRecipeDescription recipeDescription)
        {
            return _viewedRecipes.Contains(recipeDescription);
        }

        // PORTED_RVA: 0x89c1f74
        public void MarkRecipeAsViewed(ICraftRecipeDescription recipeDescription)
        {
            if (!_viewedRecipes.Contains(recipeDescription))
            {
                _viewedRecipes.Add(recipeDescription);
                ViewedRecipesChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89c201c
        public void AddListeners()
        {
            UpdateRecipes();
            _recipeBook.RecipesChanged += OnRecipesChange;
        }

        // PORTED_RVA: 0x89c2114
        public void RemoveListeners()
        {
            _recipeBook.RecipesChanged -= OnRecipesChange;
        }
    }
}

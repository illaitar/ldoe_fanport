// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.ConversionRecipesDialog
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class ConversionRecipesDialog : ModalDialogController
    {
        private const int FavoriteTabIndex = 0;
        private const int AllTabIndex = 1;
        private const int FirstFilterTabIndex = 2;
        [SpaceAttribute]
        public ConversionRecipesContainer Container;
        private readonly Selection<IWorkbenchRecipeDescription> _selection;
        private readonly List<IInventories> _attachedInventories;
        private readonly List<(IWorkbenchRecipeDescription, int)> _allDrawableRecipes;
        private IWorkbench _workbench;
        private IInventoriesGetter _inventoriesGetter;
        private RecipeFillCalculator _calculator;
        private bool _hasRecipeMaterials;
        private bool _hasConflictingRecipe;
        private PlayerStorageModel _recipeBookStorage;
        private int _activeFilterIndex;
        private bool _filtersEnabled;
        private HashSet<string> _favorites;
        private HashSet<string> _seen;
        private HashSet<string> _trackedFavorites;
        private Action _onUpgrade;

        // PORTED_RVA: 0x513666c
        public void Setup(List<string> recipes, IWorkbench workbench, IInventoriesGetter inventoriesGetter, bool showFirstItemAsResult = false, Action onUpgrade = null)
        {
            if (IsShow || IsAnimate)
            {
                return;
            }

            _selection.Item = null;
            _workbench = workbench;
            _inventoriesGetter = inventoriesGetter;
            _calculator = new RecipeFillCalculator(workbench, inventoriesGetter, _manager.Player, _manager.References, showFirstItemAsResult ? 1 : 0, recipes);
            _hasRecipeMaterials = false;
            _onUpgrade = onUpgrade;
            Container.TipTerm.gameObject.SetActive(_workbench.Description.RecipeSelectEnabled);
            InitRecipeBook();
            CollectDrawableRecipes(recipes);
            InitRecipeItems();
            SetupFilterTabs();
            UpdateFilterTabNewBadges();
            AttachListeners();
            SelectFilter(AllTabIndex);
        }

        // PORTED_RVA: 0x51369d0
        private void InitRecipeBook()
        {
            _recipeBookStorage = _manager.Player.PlayerStorages.GetModel("recipe_book");
            _seen = GetStorageSet("seen");
            if (_workbench.Description.RecipeFavoritesEnabled)
            {
                _favorites = GetStorageSet("favorites");
                _trackedFavorites = GetStorageSet("favorites_tracked");
            }
        }

        // PORTED_RVA: 0x5136bd8
        private void CollectDrawableRecipes(List<string> recipes)
        {
            _allDrawableRecipes.Clear();
            for (int i = 0; i < recipes.Count; i++)
            {
                IWorkbenchRecipeDescription recipe = _manager.References.WorkbenchRecipes[recipes[i]];
                if (recipe.DrawRecipeRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    if (string.IsNullOrEmpty(recipe.CalendarEventId) || (_manager.Player.EventCalendar.TryGetModel(recipe.CalendarEventId, out IEventCalendarItemModel calendarItem) && calendarItem.IsActive()))
                    {
                        _allDrawableRecipes.Add((recipe, 0));
                    }
                }
            }
        }

        // PORTED_RVA: 0x51380b8
        private void AttachListeners()
        {
            _selection.Selected += OnSelectionChanged;
            Container.ApplyRecipeButton.onClick.AddListener(OnApplyRecipeClick);
            Container.ShopButton.onClick.AddListener(OnShopButtonClick);
            Container.UpgradeButton.onClick.AddListener(OnUpgradeButtonClick);
            Container.Scroll.onValueChanged.AddListener(OnScrollChanged);
            if (_workbench.Description.RecipeFavoritesEnabled)
            {
                Container.AllRecipesButton.onClick.AddListener(OnAllRecipesButtonClick);
            }

            if (_filtersEnabled)
            {
                for (int i = 0; i < Container.FilterTabButtons.Count; i++)
                {
                    int tabIndex = i;
                    Container.FilterTabButtons[i].onClick.AddListener(() =>
                    {
                        if (_activeFilterIndex == tabIndex)
                        {
                            return;
                        }
                        if (_manager.SoundManager != null)
                        {
                            _manager.SoundManager.PlaySound("sounds/interface/dialog_window");
                        }
                        SelectFilter(tabIndex);
                    });
                }
            }

            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(_manager.Player))
            {
                if (context.Inventories != null)
                {
                    context.Inventories.InventoryChanged += OnInventoryChanged;
                    _attachedInventories.Add(context.Inventories);
                }
            }
        }

        // PORTED_RVA: 0x5138f94
        private void DetachListeners()
        {
            _selection.Selected -= OnSelectionChanged;
            Container.ApplyRecipeButton.onClick.RemoveListener(OnApplyRecipeClick);
            Container.ShopButton.onClick.RemoveListener(OnShopButtonClick);
            Container.UpgradeButton.onClick.RemoveListener(OnUpgradeButtonClick);
            Container.Scroll.onValueChanged.RemoveListener(OnScrollChanged);
            if (_workbench.Description.RecipeFavoritesEnabled)
            {
                Container.AllRecipesButton.onClick.RemoveListener(OnAllRecipesButtonClick);
            }

            if (_filtersEnabled)
            {
                foreach (UnityEngine.UI.Button button in Container.FilterTabButtons)
                {
                    button.onClick.RemoveAllListeners();
                }
            }

            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }
            _attachedInventories.Clear();
        }

        // PORTED_RVA: 0x51374fc
        private void SetupFilterTabs()
        {
            if (!_workbench.Description.RecipeFavoritesEnabled || Container.FilterTabButtons == null || Container.FilterTabButtons.Count <= 0)
            {
                _filtersEnabled = false;
                if (Container.TabGroupState != null)
                {
                    Container.TabGroupState.State = 0;
                }
                return;
            }

            _filtersEnabled = true;
            if (Container.TabGroupState != null)
            {
                Container.TabGroupState.State = 1;
            }

            IList<RecipeFilterDescription> filters = _workbench.Description.RecipeFilters;
            if (Container.AllTabLabel != null)
            {
                Container.AllTabLabel.text = LocalizationManager.GetTermTranslation("ui_recipes_tab_all");
            }

            for (int i = FirstFilterTabIndex; i < Container.FilterTabButtons.Count; i++)
            {
                int filterIndex = i - FirstFilterTabIndex;
                bool active = filterIndex < filters.Count;
                Container.FilterTabButtons[i].gameObject.SetActive(active);
                if (active && Container.FilterTabLabels != null && filterIndex < Container.FilterTabLabels.Count && Container.FilterTabLabels[filterIndex] != null)
                {
                    Container.FilterTabLabels[filterIndex].text = LocalizationManager.GetTermTranslation(filters[filterIndex].Term);
                }
            }
        }

        // PORTED_RVA: 0x5139640
        protected override void OnHide()
        {
            base.OnHide();
            DetachListeners();
            foreach (RecipeItemController item in Container.RecipeItems)
            {
                item.Dispose();
            }
            _allDrawableRecipes.Clear();
            _workbench = null;
            _inventoriesGetter = null;
            _calculator = null;
            _onUpgrade = null;
            _recipeBookStorage = null;
            _favorites = null;
            _seen = null;
            _trackedFavorites = null;
            _filtersEnabled = false;
            _activeFilterIndex = -1;
        }

        // PORTED_RVA: 0x513898c
        private void SelectFilter(int index)
        {
            if (_activeFilterIndex == index)
            {
                return;
            }

            _activeFilterIndex = index;
            if (_filtersEnabled)
            {
                for (int i = 0; i < Container.FilterTabStates.Count; i++)
                {
                    Container.FilterTabStates[i].State = i == index ? 1 : 0;
                }
            }

            ApplyFilter();
            if (!string.IsNullOrEmpty(_workbench.Description.RecipesListDialogAnalyticsCategory))
            {
                _manager.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    _workbench.Description.RecipesListDialogAnalyticsCategory,
                    "recipe_list_open",
                    _workbench.Description.Id,
                    1,
                    GetActiveFilterSublabel());
            }
        }

        // PORTED_RVA: 0x513a020
        private string GetActiveTag()
        {
            IList<RecipeFilterDescription> filters = _workbench.Description.RecipeFilters;
            if (filters == null)
            {
                return null;
            }

            int index = _activeFilterIndex - FirstFilterTabIndex;
            if (index >= 0 && index < filters.Count)
            {
                return filters[index].Tag;
            }
            return null;
        }

        // PORTED_RVA: 0x5139f88
        private string GetActiveFilterSublabel()
        {
            if (_activeFilterIndex == AllTabIndex)
            {
                return "all";
            }
            if (_activeFilterIndex == FavoriteTabIndex)
            {
                return "favorites";
            }
            return GetActiveTag() ?? string.Empty;
        }

        // PORTED_RVA: 0x513a24c
        private bool PassesFilter(RecipeItemController item, string activeTag)
        {
            if (_activeFilterIndex == FavoriteTabIndex)
            {
                return _favorites != null && _favorites.Contains(item.RecipeId);
            }
            if (activeTag == null)
            {
                return true;
            }
            return item.RecipeTag == activeTag;
        }

        // PORTED_RVA: 0x5137054
        private void InitRecipeItems()
        {
            bool favoritesEnabled = _workbench.Description.RecipeFavoritesEnabled;
            SortRecipes();
            int index = 0;
            foreach ((IWorkbenchRecipeDescription recipe, int rank) in _allDrawableRecipes)
            {
                bool isFavorite = favoritesEnabled && _favorites != null && _favorites.Contains(recipe.Id);
                Container.RecipeItems[index].Init(
                    _manager,
                    recipe,
                    _selection,
                    _inventoriesGetter,
                    _workbench,
                    _calculator.ShowFirstItemAsResult,
                    rank == 0,
                    isFavorite,
                    favoritesEnabled ? OnFavoriteToggle : null);
                index++;
            }

            while (index < Container.RecipeItems.Count)
            {
                Container.RecipeItems[index].Dispose();
                index++;
            }
        }

        // PORTED_RVA: 0x513a468
        private void SortRecipes()
        {
            List<(IWorkbenchRecipeDescription, int)> sorted = _allDrawableRecipes
                .Select(x => (x.Item1, GetSortRank(x.Item1)))
                .OrderBy(x => x.Item2)
                .ToList();
            _allDrawableRecipes.Clear();
            _allDrawableRecipes.AddRange(sorted);
        }

        // PORTED_RVA: 0x513ac24
        private int GetSortRank(IWorkbenchRecipeDescription recipe)
        {
            if (!recipe.CheckVisibility(_manager.Player))
            {
                return 3;
            }
            if (IsNewRecipe(recipe))
            {
                return 0;
            }
            return string.IsNullOrEmpty(recipe.CalendarEventId) ? 2 : 1;
        }

        // PORTED_RVA: 0x513ad80
        private bool IsNewRecipe(IWorkbenchRecipeDescription recipe)
        {
            return _seen != null && !_seen.Contains(recipe.Id);
        }

        // PORTED_RVA: 0x513985c
        private void ApplyFilter()
        {
            _selection.Item = null;
            string activeTag = GetActiveTag();
            IWorkbenchRecipeDescription currentInputRecipe = _calculator.FindCurrentInputRecipe();
            int visibleCount = 0;
            IWorkbenchRecipeDescription firstVisibleRecipe = null;
            bool currentInputVisible = false;

            foreach (RecipeItemController item in Container.RecipeItems)
            {
                if (!item.IsInitialized)
                {
                    break;
                }

                bool visible = PassesFilter(item, activeTag);
                item.Container.Root.SetActive(visible);
                if (visible)
                {
                    visibleCount++;
                    if (firstVisibleRecipe == null)
                    {
                        if (item.RecipeId != null)
                        {
                            IWorkbenchRecipeDescription candidate = _manager.References.WorkbenchRecipes[item.RecipeId];
                            if (candidate.CheckVisibility(_manager.Player))
                            {
                                firstVisibleRecipe = candidate;
                            }
                        }
                    }

                    if (currentInputRecipe != null && item.RecipeId == currentInputRecipe.Id && currentInputRecipe.CheckVisibility(_manager.Player))
                    {
                        currentInputVisible = true;
                    }
                }
            }

            if (Container.FavoritesEmptyState != null)
            {
                Container.FavoritesEmptyState.State = (_activeFilterIndex == FavoriteTabIndex && visibleCount == 0) ? 1 : 0;
            }

            Container.Scroll.verticalNormalizedPosition = 1f;
            _selection.Item = _workbench.Description.RecipeSelectEnabled
                ? (currentInputVisible ? currentInputRecipe : firstVisibleRecipe)
                : null;

            if (_activeFilterIndex == FavoriteTabIndex && visibleCount == 0)
            {
                Container.ActionButtonState.State = 3;
            }

            if (_workbench.Description.RecipeFavoritesEnabled)
            {
                CheckNewRecipesVisibility();
            }
        }

        // PORTED_RVA: 0x5137b2c
        private void UpdateFilterTabNewBadges()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            int totalNew = 0;
            foreach (RecipeItemController item in Container.RecipeItems)
            {
                if (!item.IsInitialized)
                {
                    break;
                }

                if (item.IsNew)
                {
                    totalNew++;
                    string tag = item.RecipeTag;
                    if (tag != null)
                    {
                        counts[tag] = counts.GetValueOrDefault(tag) + 1;
                    }
                }
            }

            if (Container.AllTabNewBadge != null)
            {
                SetBadge(Container.AllTabNewBadge, Container.AllTabNewCount, totalNew);
            }

            if (Container.FilterTabNewBadges == null || Container.FilterTabNewCounts == null)
            {
                return;
            }

            IList<RecipeFilterDescription> filters = _workbench.Description.RecipeFilters;
            for (int i = 0; i < Container.FilterTabNewBadges.Count; i++)
            {
                if (i < filters.Count)
                {
                    RecipeFilterDescription filter = filters[i];
                    int count = filter.Tag == null ? totalNew : counts.GetValueOrDefault(filter.Tag);
                    CustomText label = i < Container.FilterTabNewCounts.Count ? Container.FilterTabNewCounts[i] : null;
                    SetBadge(Container.FilterTabNewBadges[i], label, count);
                }
                else
                {
                    Container.FilterTabNewBadges[i].SetActive(false);
                }
            }
        }

        // PORTED_RVA: 0x513bcd4
        private void SetBadge(GameObject badge, CustomText label, int count)
        {
            badge.SetActive(count > 0);
            if (count > 0 && label != null)
            {
                label.text = count.ToString();
            }
        }

        // PORTED_RVA: 0x513bd90
        private void OnScrollChanged(Vector2 position)
        {
            CheckNewRecipesVisibility();
        }

        // PORTED_RVA: 0x513b868
        private void CheckNewRecipesVisibility()
        {
            if (_recipeBookStorage == null)
            {
                return;
            }

            Vector3[] viewportCorners = new Vector3[4];
            Container.Scroll.viewport.GetWorldCorners(viewportCorners);
            Rect viewportRect = new Rect(
                viewportCorners[0].x,
                viewportCorners[0].y,
                viewportCorners[2].x - viewportCorners[0].x,
                viewportCorners[2].y - viewportCorners[0].y);

            Vector3[] itemCorners = new Vector3[4];
            HashSet<string> updatedSeen = null;
            foreach (RecipeItemController item in Container.RecipeItems)
            {
                if (item.RecipeId == null || !item.IsNew || item.IsSeen)
                {
                    continue;
                }

                ((RectTransform)item.Container.Root.transform).GetWorldCorners(itemCorners);
                Rect itemRect = new Rect(
                    itemCorners[0].x,
                    itemCorners[0].y,
                    itemCorners[2].x - itemCorners[0].x,
                    itemCorners[2].y - itemCorners[0].y);

                if (viewportRect.Overlaps(itemRect))
                {
                    item.IsSeen = true;
                    updatedSeen ??= GetStorageSet("seen");
                    updatedSeen.Add(item.RecipeId);
                    _seen?.Add(item.RecipeId);
                }
            }

            if (updatedSeen != null)
            {
                SaveStorageSet("seen", updatedSeen);
            }
        }

        // PORTED_RVA: 0x513be48
        private void OnFavoriteToggle(string recipeId)
        {
            if (_recipeBookStorage == null)
            {
                return;
            }

            _favorites ??= GetStorageSet("favorites");
            if (_favorites.Add(recipeId))
            {
                SaveStorageSet("favorites", new HashSet<string>(_favorites));
                if (_trackedFavorites.Add(recipeId))
                {
                    SaveStorageSet("favorites_tracked", _trackedFavorites);
                    _manager.AnalyticsManager.CustomTrack(true, true, "workbench", "favorites", _workbench.Description.Id, 1, recipeId);
                }
            }
            else
            {
                _favorites.Remove(recipeId);
                SaveStorageSet("favorites", new HashSet<string>(_favorites));
            }

            if (_activeFilterIndex == FavoriteTabIndex)
            {
                ApplyFilter();
            }
        }

        // PORTED_RVA: 0x5138d58
        private HashSet<string> GetStorageSet(string key)
        {
            HashSet<string> result = new HashSet<string>();
            if (_recipeBookStorage.PropertiesNode.TryGetValue(key, out object value) && value is List<object> list)
            {
                foreach (object item in list)
                {
                    result.Add(item.ToString());
                }
            }
            return result;
        }

        // PORTED_RVA: 0x513bd94
        private void SaveStorageSet(string key, HashSet<string> set)
        {
            _recipeBookStorage.SetProperty(key, new List<object>(set));
        }

        // PORTED_RVA: 0x513c164
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateHasRecipeMaterials();
        }

        // PORTED_RVA: 0x513c890
        private void OnSelectionChanged(Selection<IWorkbenchRecipeDescription> self, IWorkbenchRecipeDescription oldItem, IWorkbenchRecipeDescription newItem)
        {
            UpdateHasRecipeMaterials();
        }

        // PORTED_RVA: 0x513c168
        private void UpdateHasRecipeMaterials()
        {
            IWorkbenchRecipeDescription currentInputRecipe = _calculator.FindCurrentInputRecipe();
            UpdateInputFilledStates(currentInputRecipe);

            if (!_workbench.Description.RecipeSelectEnabled)
            {
                _hasRecipeMaterials = false;
                _hasConflictingRecipe = false;
                Container.ApplyButtonTermState.State = 3;
                Container.ActionButtonState.State = 0;
            }
            else if (_selection.Item == null)
            {
                _hasRecipeMaterials = false;
                _hasConflictingRecipe = false;
                Container.TipTerm.gameObject.SetActive(false);
                Container.ApplyRecipeButton.interactable = false;
                Container.ActionButtonState.State = _activeFilterIndex == FavoriteTabIndex ? 3 : 0;
            }
            else if (!_selection.Item.CheckVisibility(_manager.Player))
            {
                _hasRecipeMaterials = false;
                _hasConflictingRecipe = false;
                Container.TipTerm.gameObject.SetActive(_workbench.Description.RecipeSelectEnabled);
                Container.TipTerm.Term = _selection.Item.LockedRecipeTerm.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
                UpdateActionButtonForLockedRecipe(_selection.Item);
            }
            else
            {
                Container.TipTerm.gameObject.SetActive(_workbench.Description.RecipeSelectEnabled);
                Container.ActionButtonState.State = 0;
                _hasConflictingRecipe = currentInputRecipe != null && currentInputRecipe != _selection.Item && !HasSameIngredientTypes(currentInputRecipe, _selection.Item);
                bool hasMaterials = _calculator.CanFillNextRecipe(_selection.Item);
                bool hasSpace = _calculator.CheckInputHasSpace(_selection.Item);
                _hasRecipeMaterials = hasMaterials && hasSpace && !_hasConflictingRecipe;
                int minSets = _calculator.GetMinCompletedSets(_selection.Item);
                Container.ApplyButtonTermState.State = minSets > 0 ? 2 : 0;
                Container.TipTerm.Term = GetTipTerm(_selection.Item, hasSpace, hasMaterials, currentInputRecipe == _selection.Item);
                Container.ApplyRecipeButton.interactable = hasMaterials && hasSpace;
            }

            UpdateNotificationForCurrentRecipe(currentInputRecipe);
        }

        // PORTED_RVA: 0x513c894
        private void UpdateInputFilledStates(IWorkbenchRecipeDescription currentInputRecipe)
        {
            foreach (RecipeItemController item in Container.RecipeItems)
            {
                if (!item.IsInitialized)
                {
                    break;
                }
                item.UpdateInputFilledState(currentInputRecipe);
                item.UpdateMaterialCounts();
            }
        }

        // PORTED_RVA: 0x513c9f0
        private void UpdateNotificationForCurrentRecipe(IWorkbenchRecipeDescription currentInputRecipe)
        {
            if (currentInputRecipe != null && _selection.Item == currentInputRecipe)
            {
                int minSets = _calculator.GetMinCompletedSets(currentInputRecipe);
                int maxCycles = _calculator.GetMaxCycles(currentInputRecipe);
                string term = LocalizationManager.GetTermTranslation("ui_recipes_added_to_panel");
                Container.NotificationLabel.text = string.Format(term, string.Format("{0}/{1}", minSets, maxCycles));
                Container.NotificationCanvasGroup.alpha = 1f;
            }
            else
            {
                Container.NotificationCanvasGroup.alpha = 0f;
            }
        }

        // PORTED_RVA: 0x513d948
        private string GetTipTerm(IWorkbenchRecipeDescription recipe, bool hasSpace, bool hasMaterials, bool sameRecipeInInput)
        {
            if (!hasSpace)
            {
                return "ui_recipes_tip_full";
            }
            if (!hasMaterials)
            {
                return _calculator.CheckInputHasFullPrice(recipe) ? "ui_recipes_tip_resources" : "ui_recipes_tip_missing";
            }
            return sameRecipeInInput ? "ui_recipes_tip_add" : "ui_recipes_tip_start";
        }

        // PORTED_RVA: 0x513e678
        private void OnApplyRecipeClick()
        {
            if (!_workbench.Description.RecipeSelectEnabled)
            {
                PlayClickSound();
                Hide();
                return;
            }

            if (_selection.Item == null)
            {
                return;
            }

            PlayClickSound();
            if (_hasConflictingRecipe)
            {
                ShowNotification(LocalizationManager.GetTermTranslation("ui_recipes_panel_is_full"), true);
                return;
            }

            if (_hasRecipeMaterials)
            {
                _calculator.FillWorkbenchInput(_selection.Item);
                int minSets = _calculator.GetMinCompletedSets(_selection.Item);
                int maxCycles = _calculator.GetMaxCycles(_selection.Item);
                string text = string.Format(LocalizationManager.GetTermTranslation("ui_recipes_added_to_panel"), string.Format("{0}/{1}", minSets, maxCycles));
                ShowNotification(text, false);
                _manager.AnalyticsManager.CustomTrack(true, true, "workbench", "select_recipe", _workbench.Description.Id, 1, _selection.Item.Id);
            }
        }

        // PORTED_RVA: 0x513ce20
        private bool HasSameIngredientTypes(IWorkbenchRecipeDescription subset, IWorkbenchRecipeDescription superset)
        {
            int startIndex = _calculator.ShowFirstItemAsResult ? 1 : 0;
            for (int i = startIndex; i < subset.Price.Count; i++)
            {
                string id = subset.Price[i].Item1;
                bool found = false;
                for (int j = startIndex; j < superset.Price.Count; j++)
                {
                    if (superset.Price[j].Item1 == id)
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x513eb64
        private void ShowNotification(string text, bool playAnimation)
        {
            Container.NotificationLabel.text = text;
            if (playAnimation)
            {
                Container.NotificationAnimation.Play();
            }
        }

        // PORTED_RVA: 0x513cbc4
        private void UpdateActionButtonForLockedRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (_workbench.Description.LockedRecipeShopRedirect.HasRedirect)
            {
                Container.ActionButtonState.State = 1;
            }
            else if (_workbench.Description.UpgradeOnLocked && _onUpgrade != null)
            {
                Container.ActionButtonState.State = 2;
            }
            else
            {
                Container.ActionButtonState.State = 0;
            }
        }

        // PORTED_RVA: 0x513ee00
        private void OnShopButtonClick()
        {
            Models.Shop.ShopRedirect.ShopRedirectDescription redirect = _workbench.Description.LockedRecipeShopRedirect;
            if (!redirect.HasRedirect)
            {
                return;
            }

            PlayClickSound();
            Hide();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", redirect.GetShopDialogParams());
        }

        // PORTED_RVA: 0x513efa8
        private void OnAllRecipesButtonClick()
        {
            PlayClickSound();
            SelectFilter(AllTabIndex);
        }

        // PORTED_RVA: 0x513efc8
        private void OnUpgradeButtonClick()
        {
            if (_onUpgrade == null)
            {
                return;
            }

            _onUpgrade.Invoke();
            Hide();
        }

        // PORTED_RVA: 0x513effc
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x513f00c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x513f0a0
        public ConversionRecipesDialog()
        {
            _selection = new Selection<IWorkbenchRecipeDescription>();
            _attachedInventories = new List<IInventories>();
            _allDrawableRecipes = new List<(IWorkbenchRecipeDescription, int)>();
            _activeFilterIndex = -1;
        }
    }
}

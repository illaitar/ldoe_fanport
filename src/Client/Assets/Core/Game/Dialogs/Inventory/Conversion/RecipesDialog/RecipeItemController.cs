// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.RecipeItemController
using System;
using System.Linq;
using Assets.Core.Game;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using Framework.Legacy.Core.Either;
using I2.Loc;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class RecipeItemController : ControllerBase
    {
        public RecipeItemContainer Container;
        private GameManager _manager;
        private IWorkbenchRecipeDescription _recipe;
        private Selection<IWorkbenchRecipeDescription> _selection;
        private IInventoriesGetter _inventoriesGetter;
        private IWorkbench _workbench;
        private Action<string> _onFavoriteToggle;
        private bool _showFirstItemAsResult;

        // PORTED_RVA: 0x51405f0
        // PORTED_RVA: 0x51405f8
        public bool IsNew { get; private set; }

        // PORTED_RVA: 0x5140600
        // PORTED_RVA: 0x5140608
        public bool IsSeen { get; set; }

        public bool IsInitialized
        {
            // PORTED_RVA: 0x513b858
            get => _recipe != null;
        }

        public string RecipeId
        {
            // PORTED_RVA: 0x513a30c
            get => _recipe?.Id;
        }

        public string RecipeTag
        {
            // PORTED_RVA: 0x513a3b8
            get => _recipe?.RecipeTag;
        }

        private string TutorialSelectedTrigger
        {
            // PORTED_RVA: 0x5140610
            get => "tutorial_recipes_selected_" + _recipe.Id;
        }

        // PORTED_RVA: 0x513a678
        public void Init(
            GameManager manager,
            IWorkbenchRecipeDescription recipe,
            Selection<IWorkbenchRecipeDescription> selection,
            IInventoriesGetter inventoriesGetter,
            IWorkbench workbench,
            bool showFirstItemAsResult = false,
            bool isNew = false,
            bool isFavorite = false,
            Action<string> onFavoriteToggle = null)
        {
            Container.Root.SetActive(true);
            if (Container.UIElementObject != null)
            {
                Container.UIElementObject.ChangeUIId("tutorial_recipe_" + recipe.Id);
            }

            _manager = manager;
            _recipe = recipe;
            _selection = selection;
            _inventoriesGetter = inventoriesGetter;
            _workbench = workbench;
            _onFavoriteToggle = onFavoriteToggle;
            _showFirstItemAsResult = showFirstItemAsResult;
            Container.ResultArrowState.State = showFirstItemAsResult ? 1 : 0;
            IsNew = isNew;
            Container.NewMarkState.State = isNew ? 1 : 0;
            if (Container.CalendarEventState != null)
            {
                Container.CalendarEventState.State = !string.IsNullOrEmpty(recipe.CalendarEventId) ? 1 : 0;
            }

            if (onFavoriteToggle == null)
            {
                Container.FavoriteState.State = 0;
            }
            else if (!recipe.CheckVisibility(manager.Player))
            {
                Container.FavoriteState.State = 1;
            }
            else
            {
                Container.FavoriteState.State = isFavorite ? 3 : 2;
            }

            if (recipe.CheckVisibility(manager.Player))
            {
                DrawAvailableRecipe(manager, recipe, _showFirstItemAsResult);
                Container.SelectButton.interactable = _workbench.Description.RecipeSelectEnabled;
            }
            else
            {
                DrawUnavailableRecipe(manager, recipe, _showFirstItemAsResult);
            }

            Attach();
        }

        // PORTED_RVA: 0x514189c
        private void Attach()
        {
            _selection.Selected += OnSelectionChanged;
            Container.SelectButton.onClick.AddListener(OnSelectButtonClicked);
            if (_onFavoriteToggle != null)
            {
                Container.FavoriteButton.onClick.AddListener(OnFavoriteButtonClicked);
            }

            foreach (RecipeMaterialContainer material in Container.Materials)
            {
                material.OnPointDown += OnItemPointDown;
                material.OnPointUp += HideTooltip;
            }

            Container.Result.OnPointDown += OnResultPointDown;
            Container.Result.OnPointUp += HideTooltip;
        }

        // PORTED_RVA: 0x5141da4
        private void Detach()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelectionChanged;
            }
            Container.SelectButton.onClick.RemoveListener(OnSelectButtonClicked);
            Container.FavoriteButton.onClick.RemoveListener(OnFavoriteButtonClicked);
            foreach (RecipeMaterialContainer material in Container.Materials)
            {
                material.OnPointDown -= OnItemPointDown;
                material.OnPointUp -= HideTooltip;
            }

            Container.Result.OnPointDown -= OnResultPointDown;
            Container.Result.OnPointUp -= HideTooltip;
        }

        // PORTED_RVA: 0x51412b4
        private void DrawUnavailableRecipe(GameManager manager, IWorkbenchRecipeDescription recipe, bool showFirstItemAsResult)
        {
            string stackId = showFirstItemAsResult ? recipe.Price[0].Item1 : recipe.RewardStack.Item1;
            InventoryStackView stackView = manager.References.InventoryStackViews[stackId];
            string lockLabel = recipe.LockTerm.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            Container.ItemResult.enabled = true;
            Container.ItemResultUnknown.enabled = false;
            Container.ItemResult.sprite = manager.LoadManager.GetSprite(stackView.Sprite);
            Container.ItemResultName.text = LocalizationManager.GetTermTranslation(stackView.Name);
            Container.ItemResultCount.text = string.Empty;
            Container.CountGo.SetSafeActive(false);
            Container.ResultLockState.State = 1;
            Container.LockState.State = 0;
            if (!string.IsNullOrEmpty(lockLabel))
            {
                Container.LockText.text = lockLabel;
            }

            int inputCells = _workbench.InputInventories.CellsCount() - (showFirstItemAsResult ? 1 : 0);
            for (int i = 0; i < Container.Materials.Count; i++)
            {
                RecipeMaterialContainer material = Container.Materials[i];
                if (i < inputCells)
                {
                    material.Root.SetSafeActive(true);
                    material.MaterialState.State = 2;
                    material.SetCountEnabled(false);
                }
                else
                {
                    material.Root.SetSafeActive(false);
                }
            }
        }

        // PORTED_RVA: 0x51406d8
        private void DrawAvailableRecipe(GameManager manager, IWorkbenchRecipeDescription recipe, bool showFirstItemAsResult)
        {
            IEither<Unit, IInventoryStack> rewardStack = recipe.GetRecipeRewardStack(manager.References);
            string stackId = showFirstItemAsResult ? recipe.Price[0].Item1 : recipe.RewardStack.Item1;
            int count = (showFirstItemAsResult ? recipe.Price[0].Item2 : recipe.RewardStack.Item2).GetValue();
            InventoryStackView stackView = manager.References.InventoryStackViews[stackId];
            Container.ItemResult.enabled = true;
            Container.ItemResultUnknown.enabled = false;
            Container.ItemResult.sprite = manager.LoadManager.GetSprite(stackView.Sprite);
            Container.ItemResultName.text = LocalizationManager.GetTermTranslation(stackView.Name);
            Container.ItemResultCount.text = count.ToString();
            Container.ResultLockState.State = 0;
            Container.LockState.State = 1;
            Container.CountGo.SetSafeActive(count > 1 && recipe.ShowItemsCount);
            if (rewardStack.IsRight)
            {
                WeaponStackSlotsHelper.GetElementalAttackViewDescription(manager.References, rewardStack.AsRight)
                    .Draw(Container.Result, manager.LoadManager.GetSprite);
            }

            int inputCells = _workbench.InputInventories.CellsCount() - (showFirstItemAsResult ? 1 : 0);
            int priceCount = showFirstItemAsResult ? recipe.Price.Count - 1 : recipe.Price.Count;
            for (int i = 0; i < Container.Materials.Count; i++)
            {
                RecipeMaterialContainer material = Container.Materials[i];
                if (i < inputCells)
                {
                    material.Root.SetSafeActive(true);
                    if (i < priceCount)
                    {
                        material.MaterialState.State = 0;
                        (string itemId, IntPrivate itemCount) = recipe.Price[showFirstItemAsResult ? i + 1 : i];
                        InventoryStackView itemView = manager.References.InventoryStackViews[itemId];
                        WeaponStackSlotsHelper.GetElementalAttackViewDescription(manager.References, itemId)
                            .Draw(material, manager.LoadManager.GetSprite);
                        material.Item.sprite = manager.LoadManager.GetSprite(itemView.Sprite);
                        UpdateMaterialCount(material, itemId, itemCount.GetValue());
                        material.SetCountEnabled(recipe.ShowItemsCount);
                    }
                    else
                    {
                        material.MaterialState.State = 1;
                    }
                }
                else
                {
                    material.Root.SetSafeActive(false);
                }
            }
        }

        // PORTED_RVA: 0x51423a0
        private void HideTooltip(RecipeMaterialContainer container)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51423cc
        private void OnResultPointDown(RecipeMaterialContainer container)
        {
            PlaySelectSound();
            TrySelectRecipe();
            string stackId = _showFirstItemAsResult ? _recipe.Price[0].Item1 : _recipe.RewardStack.Item1;
            OnStackPointDown(stackId, container);
        }

        // PORTED_RVA: 0x514287c
        private void OnItemPointDown(RecipeMaterialContainer container)
        {
            PlaySelectSound();
            TrySelectRecipe();
            if (!_recipe.CheckVisibility(_manager.Player))
            {
                return;
            }

            int index = Container.Materials.IndexOf(container) + (_showFirstItemAsResult ? 1 : 0);
            if (index >= _recipe.Price.Count)
            {
                return;
            }

            string stackId = _recipe.Price[index].Item1;
            OnStackPointDown(stackId, container);
        }

        // PORTED_RVA: 0x5142754
        private void OnStackPointDown(string stackId, RecipeMaterialContainer container)
        {
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                stackId,
                container.RootTransform.position,
                Vector3.up * container.RootTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x5142ac0
        private int GetAvailableAmount(string itemId)
        {
            int total = _workbench.InputInventories.GetStackAmount(itemId);
            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(_manager.Player))
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                foreach (IInventoryStack stack in context.Inventories.GetStacksById(itemId))
                {
                    if (_recipe.CheckInput(_manager.References, stack))
                    {
                        total += stack.GetAmount();
                    }
                }
            }
            return total;
        }

        // PORTED_RVA: 0x51432e4
        private void OnSelectButtonClicked()
        {
            PlaySelectSound();
            TrySelectRecipe();
        }

        // PORTED_RVA: 0x5142528
        private void PlaySelectSound()
        {
            if (_selection.Item == _recipe)
            {
                return;
            }

            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_dialog_window");
            }
        }

        // PORTED_RVA: 0x5142600
        private void TrySelectRecipe()
        {
            if (!_workbench.Description.RecipeSelectEnabled)
            {
                return;
            }
            _selection.Item = _recipe;
        }

        // PORTED_RVA: 0x51432fc
        private void OnFavoriteButtonClicked()
        {
            TrySelectRecipe();
            if (!_recipe.CheckVisibility(_manager.Player))
            {
                return;
            }

            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            _onFavoriteToggle?.Invoke(_recipe.Id);
            Container.FavoriteState.State = Container.FavoriteState.State == 3 ? 2 : 3;
        }

        // PORTED_RVA: 0x514351c
        private void OnSelectionChanged(Selection<IWorkbenchRecipeDescription> self, IWorkbenchRecipeDescription oldItem, IWorkbenchRecipeDescription newItem)
        {
            Container.SelectionState.State = _recipe == newItem ? 1 : 0;
            if (oldItem == newItem)
            {
                return;
            }

            if (_recipe == newItem)
            {
                _manager.Player.AddStateTrigger(TutorialSelectedTrigger);
            }
            else if (_recipe == oldItem)
            {
                _manager.Player.RemoveStateTrigger(TutorialSelectedTrigger);
            }
        }

        // PORTED_RVA: 0x513da2c
        public void UpdateInputFilledState(IWorkbenchRecipeDescription currentInputRecipe)
        {
            Container.InputFilledState.State = _recipe == currentInputRecipe && currentInputRecipe.CheckVisibility(_manager.Player) ? 1 : 0;
        }

        // PORTED_RVA: 0x513db2c
        public void UpdateMaterialCounts()
        {
            if (_recipe == null || !_recipe.CheckVisibility(_manager.Player))
            {
                return;
            }

            for (int i = 0; i < Container.Materials.Count; i++)
            {
                int priceIndex = i + (_showFirstItemAsResult ? 1 : 0);
                if (priceIndex >= _recipe.Price.Count)
                {
                    return;
                }

                (string itemId, IntPrivate itemCount) = _recipe.Price[priceIndex];
                UpdateMaterialCount(Container.Materials[i], itemId, itemCount.GetValue());
            }
        }

        // PORTED_RVA: 0x51422a4
        private void UpdateMaterialCount(RecipeMaterialContainer material, string stackId, int count)
        {
            int available = GetAvailableAmount(stackId);
            string color = available < count ? material.NotEnoughAmountColor : material.CurrentAmountColor;
            material.Count.text = string.Format("<color={0}>{1}</color>/{2}", color, available, count);
        }

        // PORTED_RVA: 0x51435f4
        public override void Dispose()
        {
            if (_recipe != null && _manager != null)
            {
                _manager.Player.RemoveStateTrigger(TutorialSelectedTrigger);
            }

            Detach();
            _manager = null;
            _recipe = null;
            _selection = null;
            _inventoriesGetter = null;
            _workbench = null;
            _onFavoriteToggle = null;
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x514371c
        public RecipeItemController()
        {
        }
    }
}

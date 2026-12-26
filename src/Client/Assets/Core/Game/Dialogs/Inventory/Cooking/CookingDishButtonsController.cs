// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishButtonsController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishButtonsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly KitchenWorkbench _kitchenWorkbench;
        private readonly Selection<KitchenWorkbenchRecipeDescription> _recipeSelection;
        private readonly Selection<InventoryStackView> _spiceSelection;
        private readonly IServerCommandModel _commandModel;
        private readonly CookingDishContainer _container;
        private readonly string _buildingId;
        private readonly string _locationId;
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly List<IInventories> _cachedInventories = new List<IInventories>();
        private readonly KitchenWorkbenchViewDescription _dialogView;
        private readonly AdsButtonController _adsButtonController;
        private const string NotEnoughSpaceString = "ui_notify_inventory_is_full";
        private const int ButtonReadyToCookState = 0;
        private const int ButtonSkipState = 1;
        private const int ButtonEatOrTakeState = 2;
        private const int ButtonMessageState = 3;
        private const int MessageRedState = 0;
        private const int MessageWhiteState = 1;

        // PORTED_RVA: 0x50f7408
        public CookingDishButtonsController(
            GameManager manager,
            KitchenWorkbench kitchenWorkbench,
            Selection<KitchenWorkbenchRecipeDescription> recipeSelection,
            Selection<InventoryStackView> spiceSelection,
            CookingDishContainer container,
            string buildingId,
            string locationId)
        {
            _manager = manager;
            _kitchenWorkbench = kitchenWorkbench;
            _recipeSelection = recipeSelection;
            _spiceSelection = spiceSelection;
            _commandModel = _manager.Player.ServerCommandModel;
            _container = container;
            _buildingId = buildingId;
            _locationId = locationId;
            _inventoriesGetter = _manager.References.InventoriesGetters[_kitchenWorkbench.Description.InventoriesGetterId].InventoriesGetter;
            _adsButtonController = new AdsButtonController(_manager, _container.AdsButton, "skip_workbenches");
            _dialogView = new KitchenWorkbenchViewDescription(_manager.References.ContentViews["kitchen_workbench_dialog"].ParamsNode);
        }

        // PORTED_RVA: 0x50f796c
        protected override void OnActivate()
        {
            UpdateButtons();
            SetAndAttachInventories();
            _adsButtonController.Activate();
            Attach();
        }

        // PORTED_RVA: 0x50f79e4
        private void SetAndAttachInventories()
        {
            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(_manager.Player))
            {
                context.Inventories.InventoryChanged += OnInventoryChanged;
                _cachedInventories.Add(context.Inventories);
            }
        }

        // PORTED_RVA: 0x50f81ac
        private void ClearAndDetachCachedInventories()
        {
            foreach (IInventories inventories in _cachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }

            _cachedInventories.Clear();
        }

        // PORTED_RVA: 0x50f7e68
        private void Attach()
        {
            _container.TakeButton.onClick.AddListener(OnTakeClick);
            _container.UseButton.onClick.AddListener(OnConsumeClick);
            _container.SkipButton.onClick.AddListener(OnSkipClick);
            _container.StartButton.onClick.AddListener(OnStartClick);
            _kitchenWorkbench.Changed += OnWorkbenchChanged;
            _recipeSelection.Selected += OnRecipeSelected;
            _adsButtonController.Clicked += OnSkipByAdsButtonClick;
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x50f83dc
        private void Detach()
        {
            _container.TakeButton.onClick.RemoveListener(OnTakeClick);
            _container.UseButton.onClick.RemoveListener(OnConsumeClick);
            _container.SkipButton.onClick.RemoveListener(OnSkipClick);
            _container.StartButton.onClick.RemoveListener(OnStartClick);
            _kitchenWorkbench.Changed -= OnWorkbenchChanged;
            _recipeSelection.Selected -= OnRecipeSelected;
            _adsButtonController.Clicked -= OnSkipByAdsButtonClick;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x50f8720
        private void OnSecondRateTick()
        {
            UpdateAdsButton();
        }

        // PORTED_RVA: 0x50f8724
        private async void UpdateAdsButton()
        {
            if (_recipeSelection.Item == null || !_kitchenWorkbench.Working || !_kitchenWorkbench.IsEnabled || _kitchenWorkbench.LastRecipeId != _recipeSelection.Item.Id)
            {
                return;
            }

            WorkbenchSkipAvailabilityData skipData = await _kitchenWorkbench.CheckSkip();
            _adsButtonController.SetVisibility(_kitchenWorkbench.Description.SkipByAdsPossibility);
            _adsButtonController.SetInteractable(skipData.SkipByAdsAvailable && IsSkipButtonInteractable(_commandModel, _kitchenWorkbench));
        }

        // PORTED_RVA: 0x50f87cc
        private bool IsSkipButtonInteractable(IServerCommandModel commandModel, IWorkbench workbench)
        {
            return commandModel.IsEmpty
                && workbench.Working
                && workbench.IsEnabled
                && !_kitchenWorkbench.IsSkipping
                && workbench.SkipPriceAmount() > 0
                && workbench.Progress <= workbench.GetRecipeTime();
        }

        // PORTED_RVA: 0x50f8ab0
        private async void OnSkipByAdsButtonClick()
        {
            WorkbenchSkipAvailabilityData skipData = await _kitchenWorkbench.CheckSkip();
            if (skipData.SkipByAdsAvailable)
            {
                await _kitchenWorkbench.SkipByAds();
            }
        }

        // PORTED_RVA: 0x50f8b58
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x50f8b5c
        private void OnRecipeSelected(Selection<KitchenWorkbenchRecipeDescription> self, KitchenWorkbenchRecipeDescription olditem, KitchenWorkbenchRecipeDescription newitem)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x50f8b60
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x50f79a0
        private void UpdateButtons()
        {
            _container.StartButton.interactable = CheckToStart();
            UpdateButtonsState();
        }

        // PORTED_RVA: 0x50f8c04
        private void UpdateButtonsState()
        {
            KitchenWorkbenchRecipeDescription recipe = _recipeSelection.Item;
            if (recipe == null)
            {
                SetMessage(MessageWhiteState, _dialogView.PickRecipeTerm);
                return;
            }

            if (!recipe.CheckToWork(_manager.Player))
            {
                SetMessage(MessageWhiteState, _dialogView.RecipeLockedTerm);
                return;
            }

            bool matchesCurrent = !IsCooking() && !CanConsume() || _kitchenWorkbench.LastRecipeId == recipe.Id;
            if (!_kitchenWorkbench.Working)
            {
                if (_kitchenWorkbench.OutputInventories.IsEmpty())
                {
                    _container.ButtonsState.State = ButtonReadyToCookState;
                    return;
                }

                if (matchesCurrent)
                {
                    _container.ButtonsState.State = ButtonEatOrTakeState;
                    return;
                }
            }
            else if (matchesCurrent)
            {
                _container.ButtonsState.State = ButtonSkipState;
                return;
            }

            SetMessage(MessageRedState, _dialogView.WorkbenchInProcessTerm);
        }

        // PORTED_RVA: 0x50f8e08
        private void SetMessage(int messageState, string term)
        {
            _container.MessageState.State = messageState;
            _container.MessageText.text = LocalizationManager.GetTermTranslation(term);
            _container.ButtonsState.State = ButtonMessageState;
        }

        // PORTED_RVA: 0x50f8ef8
        private bool IsCooking()
        {
            return _kitchenWorkbench.Working;
        }

        // PORTED_RVA: 0x50f8f40
        private bool CanConsume()
        {
            return !IsCooking() && !_kitchenWorkbench.OutputInventories.IsEmpty();
        }

        // PORTED_RVA: 0x50f9018
        private void OnTakeClick()
        {
            IInventoryStack stack = _kitchenWorkbench.OutputInventories.InventoryParts[0].Cells[0].Stack;
            int amount = stack.GetAmount();
            int neededCells = InventoriesHelper.GetCountNecessaryFreeCellsForStack(_manager.Player, _manager.Player.Character.Inventories, stack.Id, amount);
            if (_manager.Player.Character.Inventories.FreeCellsCount() < neededCells)
            {
                _container.Notify.Show(LocalizationManager.GetTermTranslation(NotEnoughSpaceString));
                return;
            }

            _manager.Player.Character.Inventories.Add(stack);
            _kitchenWorkbench.ClearKitchen();
        }

        // PORTED_RVA: 0x50f9524
        private void OnConsumeClick()
        {
            IInventoryStack stack = _kitchenWorkbench.OutputInventories.InventoryParts[0].Cells[0].Stack;
            Arguments arguments = new Arguments();
            arguments.AddEntity("character", _manager.Player.Character);
            if (stack.GetDescription().Useable && stack.GetDescription().UseBehaviour.Check(_manager.Player, arguments))
            {
                stack.GetDescription().UseBehaviour.Use(
                    _manager.Player,
                    _manager.LocationsManager.Current,
                    _manager.Player.Character,
                    _kitchenWorkbench.OutputInventories,
                    _manager.References,
                    stack);
                InventoryStackView stackView = _manager.References.InventoryStackViews[stack.Id];
                if (!string.IsNullOrEmpty(stackView.SoundUse))
                {
                    _manager.SoundManager.PlaySound(stackView.SoundUse);
                }
            }

            _kitchenWorkbench.ClearKitchen();
        }

        // PORTED_RVA: 0x50f9b44
        private async void OnStartClick()
        {
            if (!CheckToStart())
            {
                return;
            }

            string spiceId = _spiceSelection.Item != null ? _spiceSelection.Item.Id : string.Empty;
            await _kitchenWorkbench.StartCook(_manager, _recipeSelection.Item, _inventoriesGetter, spiceId);
            _spiceSelection.Item = null;
        }

        // PORTED_RVA: 0x50f8b64
        private bool CheckToStart()
        {
            if (_recipeSelection.Item == null || !_recipeSelection.Item.CheckToWork(_manager.Player))
            {
                return false;
            }

            return _kitchenWorkbench.CheckToStart(_manager, _recipeSelection.Item, _inventoriesGetter);
        }

        // PORTED_RVA: 0x50f9bec
        private async void OnSkipClick()
        {
            if (!_commandModel.IsEmpty)
            {
                return;
            }

            WorkbenchSkipAvailabilityData skipData = await _kitchenWorkbench.CheckSkip();
            if (!skipData.PaidSkipAvailable.Item2)
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
                return;
            }

            if (!skipData.PaidSkipAvailable.Item1)
            {
                return;
            }

            int skipPrice = _kitchenWorkbench.SkipPriceAmount();
            _manager.AnalyticsManager.SendWorkbench(
                _kitchenWorkbench.Description.AnalyticsCategory,
                _kitchenWorkbench.Description.AnalyticsSkipAction,
                _kitchenWorkbench.Description.Id,
                skipPrice);

            if (skipPrice != 0)
            {
                SkipWorkbenchCommand command = new SkipWorkbenchCommand(
                    "skip_workbench",
                    _kitchenWorkbench,
                    _manager.Player,
                    skipPrice,
                    _locationId,
                    _buildingId);
                _commandModel.AddAction(command);
                return;
            }

            if (_kitchenWorkbench.CheckAward())
            {
                await _kitchenWorkbench.Skip();
            }
        }

        // PORTED_RVA: 0x50f9c94
        protected override void OnDeactivate()
        {
            ClearAndDetachCachedInventories();
            Detach();
            _adsButtonController.Deactivate();
        }
    }
}

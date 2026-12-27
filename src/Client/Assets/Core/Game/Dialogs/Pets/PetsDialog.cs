// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoriesSorters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Client.Helpers;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsDialog : DialogController, IWorkbenchDialog
    {
        public PetsDialogContainer Container;

        private IResource _lastFoodResource;
        private PetsDialogViewDescription _view;
        private Arguments _arguments;
        private PetWorkbench _workbench;
        private InventoryViewModel _inventoryViewModel;
        private InventoryHandler _inventoryHandler;
        private IInventories _walkAroundInventories;
        private IInventories _withYouInventories;
        private IInventories _workbenchOutputInventories;
        private string _locationId;
        private string _buildingId;
        private UpgradeBuildingProvider _upgradeBuildingProvider;
        private long _lastTs;
        private IBuilding _buildingModel;
        private IBuilderModel _builderModel;

        // PORTED_RVA: 0x4ee5dbc
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x4ee5dc4
        public override string DialogId => "pets";

        // PORTED_RVA: 0x4ee5e04
        protected override void OnInit()
        {
            _inventoryViewModel = new InventoryViewModel();
            var playerResources = Player.Resources;
            var feedingDialog = Manager.References.Dialogs["feeding"];
            string lastFoodResourceId = feedingDialog.Params.GetString("last_food_resource", string.Empty);
            _lastFoodResource = playerResources[lastFoodResourceId];
            _view = new PetsDialogViewDescription(DialogDescription.Params);
            _arguments = new Arguments();
            _arguments.AddEntity("player", Manager.Player);
            _arguments.AddEntity("location", Manager.LocationsManager.Current);
            Container.PetsSortDropdown.Init(_view);
            Container.PetsSortDropdown.InventoriesSorterSelected += OnPetsInventoriesSorterSelected;
            Container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x4ee679c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ee67b4
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _workbench = GetDialogParam<PetWorkbench>("workbench");
            _locationId = GetDialogParam<string>("location");
            _buildingId = GetDialogParam<string>("building");
            _upgradeBuildingProvider = new UpgradeBuildingProvider("PetsDialog", Manager, _locationId, _buildingId);
            Container.PetInfo.Init(Manager, _view, _workbench, _inventoryViewModel, _locationId, _buildingId, _param);
            _workbenchOutputInventories = _workbench == null
                ? new Inventories(null, true, new Dictionary<string, object>())
                : _workbench.OutputInventories;
            Container.AllSlots.Init(Manager, _workbenchOutputInventories, _inventoryViewModel, 8);
            _walkAroundInventories = Player.PlayerInventories.Get(_view.PetsWalkAroundInventory);
            Container.WalkAroundSlots.Init(Manager, _walkAroundInventories, _inventoryViewModel, 25);
            _withYouInventories = Player.PlayerInventories.Get(_view.PetsWithYouInventory);
            Container.WithYouSlots.Init(Manager, _withYouInventories, _inventoryViewModel, 25);

            var builderInfo = UpgradeBuildingHelper.GetBuilderModelAndBuilding(Manager, _locationId, _buildingId);
            _builderModel = builderInfo.Item2;
            _buildingModel = builderInfo.Item3;
            bool hasUpgrader = UpgradeBuildingHelper.GetBuildingUpgrader(Manager, _locationId, _buildingId).Item1;
            Container.UpgradeButton.Root.SetSafeActive(hasUpgrader);
            UpdatePetsSortDropdown(_workbenchOutputInventories);
            UpdateWalkAroundLabel(_walkAroundInventories);

            _inventoryHandler = new InventoryHandler(
                Manager,
                SceneController,
                _inventoryViewModel,
                Container.DragAndDropCell,
                Container.Scroll,
                Container.RootTransform);

            TryAwardAdditionalPet();
            Attach();
        }

        // PORTED_RVA: 0x4ee7234
        private void Attach()
        {
            _workbenchOutputInventories.InventoryChanged += WorkbenchInventoriesOnInventoryChanged;
            _walkAroundInventories.InventoryChanged += WalkAroundInventoriesOnInventoryChanged;
            _inventoryHandler.ItemDropped += OnItemDropped;
            _inventoryHandler.ItemDropFailed += OnItemDropFailed;
            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
            }

            Container.UpgradeButton.Button.onClick.AddListener(OnUpgradeButtonClick);
        }

        // PORTED_RVA: 0x4ee75cc
        private void Detach()
        {
            _workbenchOutputInventories.InventoryChanged -= WorkbenchInventoriesOnInventoryChanged;
            if (_walkAroundInventories != null)
            {
                _walkAroundInventories.InventoryChanged -= WalkAroundInventoriesOnInventoryChanged;
                _walkAroundInventories = null;
            }

            if (_inventoryHandler != null)
            {
                _inventoryHandler.ItemDropped -= OnItemDropped;
                _inventoryHandler.ItemDropFailed -= OnItemDropFailed;
            }

            if (_builderModel != null)
            {
                _builderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
            }

            Container.UpgradeButton.Button.onClick.RemoveListener(OnUpgradeButtonClick);
        }

        // PORTED_RVA: 0x4ee7978
        private void OnUpgradeButtonClick()
        {
            _upgradeBuildingProvider.ShowUpgradeDialog();
        }

        // PORTED_RVA: 0x4ee7990
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_buildingModel == null || _buildingModel != oldBuilding)
            {
                return;
            }

            var param = new Dictionary<string, object>();
            param.Add("workbench", newBuilding.GetProperty<PetWorkbench>("workbench"));
            param.Add("building", newBuilding.Id);
            param.Add("location", _locationId);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, param));
        }

        // PORTED_RVA: 0x4ee7c48
        private void OnPetsInventoriesSorterSelected(IInventoriesSorter sorter, bool inversed)
        {
            sorter.Sort(_workbenchOutputInventories, inversed);
        }

        // PORTED_RVA: 0x4ee7d00
        private void OnItemDropped(
            IInventories fromInventories,
            IInventories toInventories,
            IInventoryCell cellFrom,
            IInventoryCell cellTo,
            string stackId,
            int amount)
        {
            Container.PetsSortDropdown.ResetSelectedOption();
        }

        // PORTED_RVA: 0x4ee7d2c
        private void OnItemDropFailed(
            IInventories fromInventories,
            IInventories toInventories,
            IInventoryCell cellFrom,
            IInventoryCell cellTo)
        {
            if (_withYouInventories != toInventories)
            {
                return;
            }

            Manager.ModelView.DialogsModel.OverlayDialogs.Get("dog_perk_required").Show();
        }

        // PORTED_RVA: 0x4ee7e2c
        private void WorkbenchInventoriesOnInventoryChanged(IInventories inventories)
        {
            UpdatePetsSortDropdown(inventories);
        }

        // PORTED_RVA: 0x4ee6f40
        private void UpdatePetsSortDropdown(IInventories inventories)
        {
            Container.PetsSortDropdown.SetInteractable(!inventories.IsEmpty());
        }

        // PORTED_RVA: 0x4ee7e4c
        private void WalkAroundInventoriesOnInventoryChanged(IInventories inventories)
        {
            UpdateWalkAroundLabel(inventories);
        }

        // PORTED_RVA: 0x4ee7010
        private void UpdateWalkAroundLabel(IInventories inventories)
        {
            Container.WalkAroundLabel.text = inventories.OccupiedCellsCount().ToString() + "/" + inventories.CellsCount().ToString();
        }

        // PORTED_RVA: 0x4ee718c
        private async void TryAwardAdditionalPet()
        {
            foreach (string actionId in _view.NewPetsTransferActions)
            {
                IActionDescription action = Manager.References.Actions[actionId];
                if (!action.Check(Manager.Player, _arguments))
                {
                    continue;
                }

                var arguments = new Arguments();
                arguments.AddEntity("workbench", _workbench);
                var result = await action.MakeAsync(Manager.Player, arguments);
                CompositeRewardResult compositeResult = (CompositeRewardResult)result.Item2;
                foreach (IRewardResult rewardResult in compositeResult.RewardResults)
                {
                    if (rewardResult is AddPetRewardResult addPetResult)
                    {
                        PetInventoryStack stack = addPetResult.Stack;
                        List<string> names = stack.Gender == 0
                            ? Manager.References.PetNamesView.MaleNames
                            : Manager.References.PetNamesView.FemaleNames;
                        string term = names[Random.Range(0, names.Count)];
                        stack.SetName(LocalizationManager.GetTermTranslation(term, true));

                        PuppyGrownUpDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<PuppyGrownUpDialog>("puppy_grown_up");
                        dialog.SpecialOfferController.OnBought += OnPetBought;
                        dialog.SetPet(stack);
                        dialog.Show();
                        dialog.SetDialogCaption(_view.AdultPetDialogCaption);
                        dialog.AnimationPerkAppearance();
                    }
                }
            }
        }

        // PORTED_RVA: 0x4ee7e50
        private void OnPetBought()
        {
            PuppyGrownUpDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<PuppyGrownUpDialog>("puppy_grown_up");
            dialog.SpecialOfferController.OnBought -= OnPetBought;
            dialog.ForceHide();
            TryAwardAdditionalPet();
        }

        // PORTED_RVA: 0x4ee8000
        protected override void OnHide()
        {
            if (_workbench != null)
            {
                _workbench.CallUpdateView();
            }

            InnerDispose();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ee8270
        private void Update()
        {
            if (!IsShow)
            {
                return;
            }

            long tsNow = (long)Manager.TsNow.Now;
            if (_lastTs == tsNow)
            {
                return;
            }

            _lastTs = tsNow;
            Container.PetInfo.UpdateState();
            int timeLeft = (int)(_lastFoodResource.GetAmount() - tsNow);
            Container.FeedingTimeLabel.text = timeLeft < 1
                ? LocalizationManager.GetTermTranslation(_view.FoodExpiredMessage, true)
                : TextHelper.ParsTime(timeLeft, true);
        }

        // PORTED_RVA: 0x4ee8544
        protected override void OnNativeReturn()
        {
            if (Container.PetInfo.NativeReturn())
            {
                return;
            }

            CloseDialog();
        }

        // PORTED_RVA: 0x4ee8044
        private void InnerDispose()
        {
            Detach();
            if (_inventoryHandler != null)
            {
                _inventoryHandler.Dispose();
                _inventoryHandler = null;
            }

            _withYouInventories = null;
            Manager.ModelView.TooltipModelView.HideTooltip();
            Container.PetInfo.Dispose();
            Container.AllSlots.Dispose();
            Container.WalkAroundSlots.Dispose();
            Container.WithYouSlots.Dispose();
            if (_inventoryViewModel != null)
            {
                _inventoryViewModel.CurrentSelected.Item = null;
            }

            if (Manager.ModelView.DialogsModel.OverlayDialogs.DialogLoaded("puppy_grown_up"))
            {
                Manager.ModelView.DialogsModel.OverlayDialogs.Get<PuppyGrownUpDialog>("puppy_grown_up").SpecialOfferController.OnBought -= OnPetBought;
            }

            Container.PetsSortDropdown.ResetSelectedOption();
        }

        // PORTED_RVA: 0x4ee85a0
        protected override void OnDispose()
        {
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.PetsSortDropdown.InventoriesSorterSelected -= OnPetsInventoriesSorterSelected;
            Container.PetsSortDropdown.Dispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4ee876c
        public PetsDialog()
        {
        }
    }
}

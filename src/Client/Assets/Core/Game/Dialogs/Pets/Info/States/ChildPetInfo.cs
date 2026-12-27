// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.States.ChildPetInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using Utils;
using EcsResource = Framework.Legacy.Ecs.Resource.IResource;

namespace Assets.Core.Game.Dialogs.Pets.Info.States
{
    public class ChildPetInfo : PetInfoBase
    {
        private readonly Player _player;
        private readonly EcsResource _coins;
        private readonly AdsButtonController _adsButtonController;
        private IAmount _amount;
        private ChildPetInventoryStack _petStack;
        private PuppyUiController _petUiController;
        private InventoryCellController _cellController;

        // PORTED_RVA: 0x4ef0528
        public ChildPetInfo(
            GameManager manager,
            PetInfoContainer container,
            PetsDialogViewDescription view,
            PetWorkbench workbench,
            InventoryViewModel inventoryViewModel,
            AdsButtonController adsButtonController)
            : base(manager, container, view, workbench, inventoryViewModel)
        {
            _player = manager.Player;
            _coins = _player.Context.SyncModels.UserModel.Resources["coins"];
            _adsButtonController = adsButtonController;
        }

        // PORTED_RVA: 0x4ef51f8
        public override void Activate(IInventoryCell cell)
        {
            base.Activate(cell);
            Container.InitTimerCache();
            _petStack = (ChildPetInventoryStack)cell.Stack;
            _amount = Manager.References.Amounts[Manager.References.ContentViews[_petStack.Type].ParamsNode.GetString("growth_points_speed_amount_id", string.Empty)].Amount;
            _cellController = InventoryViewModel.Slots[cell];
            Container.PointsCountLabel.text = ((int)_coins.Amount).ToString();

            Attach();

            Container.AdultPanelGo.SetSafeActive(false);
            Container.PuppyPanelGo.SetSafeActive(true);
            Container.EmptyPanelGo.SetSafeActive(false);
            Container.NameGo.SetSafeActive(true);
            Container.PetPlacerGo.SetSafeActive(true);

            Container.PuppyRankLabel.text = string.Format(
                LocalizationManager.GetTermTranslation(View.RankLabel, true),
                TextHelper.ArabicToRoman(_petStack.Rank + 1));

            Container.PetInfoSettings.Init(Manager, PetWorkbench, InventoryViewModel.Slots[cell], View);
            Container.SettingsButtonGo.SetSafeActive(true);

            _petUiController = PetDrawHelper.GetPetUiController<PuppyUiController>(Manager, _petStack, Container.PuppyPetRoot, false);
            UpdateName();
            UpdateState();
        }

        // PORTED_RVA: 0x4ef5bf8
        private void OnCoinsAmountChanged(EcsResource resource, long oldvalue, long newvalue)
        {
            Container.PointsCountLabel.text = ((int)newvalue).ToString();
        }

        // PORTED_RVA: 0x4ef5c44
        private void OnRaiseClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            UpdatePet();
        }

        // PORTED_RVA: 0x4ef5d20
        private void ShowUpgrade(PetInventoryStack stack)
        {
            PuppyGrownUpDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<PuppyGrownUpDialog>("puppy_grown_up");
            dialog.SetPet(stack);
            dialog.Show();
            dialog.AnimationPerkAppearance();
        }

        // PORTED_RVA: 0x4ef5ca8
        private void UpdatePet()
        {
            PetInventoryStack petStack = PetWorkbench.UpgradePet(_player, _cellController.InventoryIndex, _cellController.InventoryCell);
            ShowUpgrade(petStack);
        }

        // PORTED_RVA: 0x4ef5dd0
        private void OnStackChanged(IInventoryStack stack)
        {
            UpdateName();
        }

        // PORTED_RVA: 0x4ef5b9c
        private void UpdateName()
        {
            Container.NameLabel.text = _petStack.Name;
        }

        // PORTED_RVA: 0x4ef5dd4
        public override async void UpdateState()
        {
            bool isGrown = _petStack.CheckGrown();
            Container.TimerGo.SetSafeActive(!isGrown);
            Container.SkipButtonGo.SetSafeActive(!isGrown);
            _adsButtonController.SetVisibility(!isGrown);

            WorkbenchSkipAvailabilityData skipAvailability = await PetWorkbench.CheckSkip();
            _adsButtonController.SetInteractable(skipAvailability.SkipByAdsAvailable);

            Container.RaiseButtonGo.SetSafeActive(isGrown);
            float max = (float)_petStack.GrowthPoints.Maximum;
            double current = _petStack.GrowthPoints.GetAmount();
            double speed = _amount.Generate(_player, null);
            Container.SetTimer(TextHelper.ParsTimeDigitsDaysInHours((max - current) / speed));
            Container.SkipAmountLabel.text = PetWorkbench.GetSkipUpgradeAmount(_player, _cellController.InventoryIndex, _cellController.InventoryCell).ToString();
        }

        // PORTED_RVA: 0x4ef5880
        private void Attach()
        {
            _coins.AmountChanged += OnCoinsAmountChanged;
            Container.RaiseButton.onClick.AddListener(OnRaiseClick);
            _coins.AmountChanged += OnCoinsAmountChanged;
            Cell.Stack.Changed += OnStackChanged;
        }

        // PORTED_RVA: 0x4ef5e78
        private void Detach()
        {
            _coins.AmountChanged -= OnCoinsAmountChanged;
            Container.RaiseButton.onClick.RemoveListener(OnRaiseClick);
            _coins.AmountChanged -= OnCoinsAmountChanged;
            if (Cell != null && !Cell.IsEmpty())
            {
                Cell.Stack.Changed -= OnStackChanged;
            }
            Cell = null;
        }

        // PORTED_RVA: 0x4ef621c
        public override void Deactivate()
        {
            if (_petUiController != null)
            {
                _petUiController.Dispose();
            }
            Detach();
            Container.PetInfoSettings.Dispose();
        }
    }
}

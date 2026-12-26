// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Bioreactor.View;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public sealed class BioreactorDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private BioreactorDialogContainer _dialogContainer;
        private InventoryButtonsHandler _buttonsHandler;
        private BioreactorViewDescription _view;
        private BioreactorUpgradeCollectionController _bioreactorUpgradeCollection;
        private IExperienceResource _bioreactorEnergy;
        private LimitedResource _bioreactorLevel;
        private double _changedEnergyAmount;
        private BioreactorInfoListController _bioreactorInfoListController;
        private string _lastDroppedStackId;

        // PORTED_RVA: 0x5158c28
        public override string DialogId => "bioreactor_dialog";

        // PORTED_RVA: 0x5158c68
        protected override void OnInit()
        {
            _view = Manager.References.BioreactorView;
            _bioreactorInfoListController = new BioreactorInfoListController(_view);
            _bioreactorUpgradeCollection = new BioreactorUpgradeCollectionController(_view, Manager);
        }

        // PORTED_RVA: 0x5158e3c
        protected override GameObject GetRoot()
        {
            return _dialogContainer.Root;
        }

        // PORTED_RVA: 0x5158e54
        protected override void OnShow()
        {
            _dialogContainer = InventoryUiController.Container.Get<BioreactorDialogContainer>("bioreactor_dialog");
            _dialogContainer.Root.SetActive(true);
            InventoryDialogOnShow(InventoryUiController);
            _bioreactorEnergy = Manager.Player.Resources.Get<IExperienceResource>(_view.BioreactorEnergyResource);
            _bioreactorLevel = Manager.Player.Resources.Get<LimitedResource>(_view.BioreactorLevelResource);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _bioreactorInfoListController.Init(_dialogContainer, Manager.LoadManager);
            _dialogContainer.OpenUpgradeButton.gameObject.SetSafeActive(!CheckDoubleEqual(_bioreactorLevel.Maximum, _bioreactorLevel.GetAmount()));
            _dialogContainer.FillWindowText(_view, (int)_bioreactorLevel.GetAmount());
            _dialogContainer.HideUpgradeText();
            InitStackDrop(false);
            SetupUpgradeCollectionPanel();
            DrawItems(false);
            Attach();
        }

        // PORTED_RVA: 0x51594dc
        private static bool CheckDoubleEqual(double firstValue, double secondValue)
        {
            return Math.Abs(firstValue - secondValue) < 0.001;
        }

        // PORTED_RVA: 0x515a158
        private void OnCloseUpgradePanelButtonClick()
        {
            if (_bioreactorUpgradeCollection.IsShown)
            {
                SetUpgradePanelActive(false);
                _bioreactorUpgradeCollection.Hide();
            }
        }

        // PORTED_RVA: 0x515a348
        private void OnShowUpgradePanelButtonClick()
        {
            if (!_bioreactorUpgradeCollection.IsShown)
            {
                SetUpgradePanelActive(true);
                _bioreactorUpgradeCollection.Show();
            }
        }

        // PORTED_RVA: 0x515a3c8
        private void OnUpgradeCollectionComplete(IBuildingCollection collection)
        {
            OnCloseUpgradePanelButtonClick();
            _dialogContainer.ShowUpgradeText((int)_bioreactorLevel.GetAmount(), _view);
            _dialogContainer.FillWindowText(_view, (int)_bioreactorLevel.GetAmount());
            DrawItems(false);
            SetupUpgradeCollectionPanel();
        }

        // PORTED_RVA: 0x5159b04
        private void SetupUpgradeCollectionPanel()
        {
            if (CheckDoubleEqual(_bioreactorLevel.Maximum, _bioreactorLevel.GetAmount()))
            {
                return;
            }
            if (_bioreactorUpgradeCollection.Collection != null)
            {
                _bioreactorUpgradeCollection.Collection.Completed -= OnUpgradeCollectionComplete;
            }
            _bioreactorUpgradeCollection.Dispose();
            _bioreactorUpgradeCollection.Init(
                _dialogContainer.UpgradeCollectionContainer,
                InventoryUiController.InventoryViewModel,
                (int)_bioreactorLevel.GetAmount());
            _bioreactorUpgradeCollection.Collection.Completed += OnUpgradeCollectionComplete;
        }

        // PORTED_RVA: 0x515a194
        private void SetUpgradePanelActive(bool isActive)
        {
            DetachStackDrop();
            _dialogContainer.StackDropController.Dispose();
            InitStackDrop(isActive);
            AttachStackDrop();
            if (!isActive)
            {
                DrawItems(false);
            }
            else
            {
                _dialogContainer.StopAnimation();
            }
            _dialogContainer.ListButton.gameObject.SetSafeActive(!isActive);
            _dialogContainer.ProcessPanelRoot.SetSafeActive(!isActive);
            _dialogContainer.OpenUpgradeButton.gameObject.SetSafeActive(!isActive && !CheckDoubleEqual(_bioreactorLevel.Maximum, _bioreactorLevel.GetAmount()));
            _dialogContainer.BioreactorItemsPanelRoot.SetSafeActive(!isActive);
            _dialogContainer.CloseUpgradeButton.gameObject.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x515984c
        private void InitStackDrop(bool isActive)
        {
            if (isActive)
            {
                _dialogContainer.StackDropController.Init(
                    Manager,
                    InventoryUiController,
                    System.Linq.Enumerable.ToList(_bioreactorUpgradeCollection.Collection.Description.Collections.Keys));
            }
            else
            {
                _dialogContainer.StackDropController.Init(
                    Manager,
                    InventoryUiController,
                    new System.Collections.Generic.List<string>(),
                    CanMakeAction);
            }
        }

        // PORTED_RVA: 0x515bc2c
        private void AttachStackDrop()
        {
            _dialogContainer.StackDropController.OnDropStack += OnStackShifted;
            _dialogContainer.StackDropController.OnDragBegin += OnInventoryItemDrag;
            _dialogContainer.StackDropController.OnDragEnd += OnInventoryItemDragEnd;
        }

        // PORTED_RVA: 0x515bae0
        private void DetachStackDrop()
        {
            _dialogContainer.StackDropController.OnDropStack -= OnStackShifted;
            _dialogContainer.StackDropController.OnDragBegin -= OnInventoryItemDrag;
            _dialogContainer.StackDropController.OnDragEnd -= OnInventoryItemDragEnd;
        }

        // PORTED_RVA: 0x515bdcc
        private void OnBioreactorEnergyAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            _changedEnergyAmount += newvalue - oldvalue;
        }

        // PORTED_RVA: 0x515bde0
        private void OnListButtonUp()
        {
            _bioreactorInfoListController.Hide();
        }

        // PORTED_RVA: 0x515be14
        private void OnInventoryCellDoubleClick(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            if (newItem != null && !newItem.IsEmpty() && CheckStack(newItem.Stack))
            {
                if (_bioreactorUpgradeCollection.IsShown)
                {
                    DropStackToCollection(newItem);
                }
                else
                {
                    DropStackToBioreactor(newItem);
                }
            }
        }

        // PORTED_RVA: 0x515bfbc
        private void OnListButtonDown()
        {
            _bioreactorInfoListController.Show();
        }

        // PORTED_RVA: 0x515bff0
        private void OnInventoryItemDragEnd()
        {
            _dialogContainer.StackDropController.CellBorder.SetAlpha(0f);
        }

        // PORTED_RVA: 0x515c01c
        private void OnInventoryItemDrag(IInventoryCell obj)
        {
            _dialogContainer.StackDropController.CellBorder.SetAlpha(1f);
        }

        // PORTED_RVA: 0x515c048
        private bool CanMakeAction(IInventoryStack stack)
        {
            if (_view != null && Manager != null)
            {
                Player player = Manager.Player;
                if (player == null || !CheckStack(stack))
                {
                    return false;
                }
                if (!stack.GetDescription().Tags.Contains(_view.RequiredItemTag))
                {
                    return false;
                }
                IActionDescription action = GetAction(stack);
                if (action != null)
                {
                    return action.Check(Manager.Player, GetActionArgs(stack));
                }
            }
            return false;
        }

        // PORTED_RVA: 0x515c1f4
        private bool CheckStack(IInventoryStack stack)
        {
            return stack != null && !stack.IsEmpty() && stack.GetAmount() > 0;
        }

        // PORTED_RVA: 0x515bed0
        private void OnStackShifted(IInventoryCell cell)
        {
            if (CheckStack(cell.Stack))
            {
                if (_bioreactorUpgradeCollection.IsShown)
                {
                    DropStackToCollection(cell);
                }
                else
                {
                    DropStackToBioreactor(cell);
                }
            }
        }

        // PORTED_RVA: 0x515c498
        private void DropStackToCollection(IInventoryCell cell)
        {
            _bioreactorUpgradeCollection.AddStack(Manager.Player.Character.Inventories, cell);
        }

        // PORTED_RVA: 0x515c4e8
        private void DropStackToBioreactor(IInventoryCell cell)
        {
            int amount = cell.Stack.GetAmount();
            for (int i = 0; i < amount; i++)
            {
                if (CanMakeAction(cell.Stack))
                {
                    _lastDroppedStackId = cell.Stack.Id;
                    GetAction(cell.Stack).Make(Manager.Player, GetActionArgs(cell.Stack));
                }
            }
            AwardStackDrop();
            DrawItems(true);
            _lastDroppedStackId = string.Empty;
            _changedEnergyAmount = 0d;
        }

        // PORTED_RVA: 0x515c304
        private IActionDescription GetAction(IInventoryStack stack)
        {
            BioreactorCategoryViewDescription category = _view.GetCategory(stack.GetDescription().Tags);
            if (category == null)
            {
                return null;
            }
            return Manager.References.Actions[category.DropStackActionId];
        }

        // PORTED_RVA: 0x515c410
        private Arguments GetActionArgs(IInventoryStack stack)
        {
            Arguments args = new Arguments();
            args.AddObject("stack", stack);
            return args;
        }

        // PORTED_RVA: 0x5159d70
        private void DrawItems(bool isAnimated)
        {
            _dialogContainer.UpdateItemsPanelView(
                Manager.SoundManager,
                _bioreactorEnergy,
                (int)_bioreactorLevel.GetAmount(),
                (int)_changedEnergyAmount,
                isAnimated);
        }

        // PORTED_RVA: 0x515cb50
        private void AwardStackDrop()
        {
            if (CheckDoubleEqual(_changedEnergyAmount, 0d))
            {
                return;
            }
            Arguments args = new Arguments();
            args.AddString("sublabel", _lastDroppedStackId);
            args.AddLong("value", (long)_changedEnergyAmount);
            _view.StackDroppedReward.Award(Manager.Player, args);
        }

        // PORTED_RVA: 0x515d104
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x515d10c
        protected override void OnHide()
        {
            _dialogContainer.Root.SetActive(false);
            InventoryDialogOnHide(InventoryUiController);
            Dispose();
        }

        // PORTED_RVA: 0x5159e00
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.InventoryViewModel.CurrentDoubleClick.Selected += OnInventoryCellDoubleClick;
            _bioreactorEnergy.AmountChanged += OnBioreactorEnergyAmountChanged;
            _dialogContainer.OpenUpgradeButton.onClick.AddListener(OnShowUpgradePanelButtonClick);
            _dialogContainer.CloseUpgradeButton.onClick.AddListener(OnCloseUpgradePanelButtonClick);
            _dialogContainer.ListButton.Down += OnListButtonDown;
            _dialogContainer.ListButton.Up += OnListButtonUp;
            AttachStackDrop();
        }

        // PORTED_RVA: 0x515d254
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            InventoryUiController.InventoryViewModel.CurrentDoubleClick.Selected -= OnInventoryCellDoubleClick;
            if (_bioreactorEnergy != null)
            {
                _bioreactorEnergy.AmountChanged -= OnBioreactorEnergyAmountChanged;
            }
            if (_dialogContainer != null)
            {
                _dialogContainer.CloseUpgradeButton.onClick.RemoveListener(OnCloseUpgradePanelButtonClick);
                _dialogContainer.OpenUpgradeButton.onClick.RemoveListener(OnShowUpgradePanelButtonClick);
                DetachStackDrop();
                _dialogContainer.ListButton.Down -= OnListButtonDown;
                _dialogContainer.ListButton.Up -= OnListButtonUp;
            }
            if (_bioreactorUpgradeCollection != null && _bioreactorUpgradeCollection.Collection != null)
            {
                _bioreactorUpgradeCollection.Collection.Completed -= OnUpgradeCollectionComplete;
            }
        }

        // PORTED_RVA: 0x515d6c8
        protected override void OnDispose()
        {
            Detach();
            _bioreactorUpgradeCollection?.Dispose();
            OnCloseUpgradePanelButtonClick();
            if (_dialogContainer != null)
            {
                _dialogContainer.StopAnimation();
                _dialogContainer.HideUpgradeText();
                _bioreactorInfoListController.Hide();
                _dialogContainer.StackDropController.Dispose();
            }
            _changedEnergyAmount = 0d;
            _lastDroppedStackId = string.Empty;
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
        }

        // PORTED_RVA: 0x515d7d8
        public BioreactorDialog()
        {
        }
    }
}

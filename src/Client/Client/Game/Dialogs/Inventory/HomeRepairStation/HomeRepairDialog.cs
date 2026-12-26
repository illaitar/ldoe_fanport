// PORTED_CLASS: Client.Game.Dialogs.Inventory.HomeRepairStation.HomeRepairDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using TMPro;
using UnityEngine;
using Utils;

namespace Client.Game.Dialogs.Inventory.HomeRepairStation
{
    public class HomeRepairDialog : DialogController
    {
        [SerializeField]
        private InventoryUiController _inventoryUiController;
        private HomeRepairDialogContainer _container;
        private RepairWorkbench _workbench;
        private IInventory _inputInventory;
        private IInventoryCell _resultCell;
        private InventoryViewModel _inventoryViewModel;
        private InventoryButtonsHandler _buttonsHandler;
        private SkipButtonsHandler _skipButtonsHandler;
        private string _uid;
        private string _location;
        private bool _repairInProgressAnimationIsRunning;
        private HashSet<string> _forbiddenModules;
        private string _firstStartNotifyViewId;
        private string _firstStartWithWeaponsModsNotifyViewId;
        private string _forbiddenModuleNotifyViewId;
        private bool _attached;
        private static string _firstNotifyId = "repair_first_start_notify";
        private static string _weaponModsNotifyId = "repair_first_use_mod_weapon_notify";

        // PORTED_RVA: 0x5247228
        public override string DialogId => "home_workbench_repair";

        // PORTED_RVA: 0x5247268
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5247280
        protected override void OnInit()
        {
            _inventoryViewModel = _inventoryUiController.InventoryViewModel;
            _forbiddenModules = DialogDescription.Params.GetHashSetString("forbidden_modules");
            _firstStartNotifyViewId = DialogDescription.Params.GetString("first_start_notify_view_id", "");
            _firstStartWithWeaponsModsNotifyViewId = DialogDescription.Params.GetString("first_start_with_weapons_mods_notify_view_id", "");
            _forbiddenModuleNotifyViewId = DialogDescription.Params.GetString("forbidden_module_notify_view_id", "");
        }

        // PORTED_RVA: 0x52473e4
        protected override void OnShow()
        {
            _container = _inventoryUiController.Container.Get<HomeRepairDialogContainer>("home_workbench_repair");
            _container.Root.SetSafeActive(true);
            _inventoryUiController.Show();
            _inventoryUiController.Container.InventoryUiGo.SetSafeActive(true);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetSafeActive(true);

            _workbench = GetParam<RepairWorkbench>("workbench");
            _inventoryViewModel.TargetObject.Item = _workbench;
            _inputInventory = _workbench.InputInventories.InventoryParts[0];

            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                IInventoryCell cell = _inputInventory.Cells[i];
                InventoryCellController cellController = _container.InputCells[i];
                cellController.Init(Manager, _inventoryViewModel, _workbench.InputInventories, cell, 0, i);
                cellController.SetActive(true);
                _inventoryViewModel.AddSlot(cell, cellController);
            }

            _resultCell = _workbench.OutputInventories.InventoryParts[0].Cells[0];
            _container.ResultCell.Init(Manager, _inventoryViewModel, _workbench.OutputInventories, _resultCell, 0, 0);
            _container.ResultCell.SetActive(true);
            _inventoryViewModel.AddSlot(_resultCell, _container.ResultCell);

            _uid = GetParam<string>("uid");
            _location = GetParam<string>("location");
            _buttonsHandler = new RepairDialogButtonsHandler(Manager, DialogsController.SceneController, _inventoryUiController, _workbench);
            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                Manager.Player.ServerCommandModel,
                _workbench,
                _uid,
                _location,
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer,
                () => OnShopHide(Manager, _workbench, _uid, _location));

            _repairInProgressAnimationIsRunning = false;
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x5247bb0
        private void Attach()
        {
            if (_attached)
            {
                return;
            }

            _attached = true;
            _inventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.StartButton.onClick.AddListener(OnStartClick);
            Manager.ModelView.SecondsRate.OnTick += OnSecondsRateOnTick;
            _workbench.InventoriesChanged += OnWorkbenchInventoriesChanged;
            _workbench.UpdateRecipe += OnUpdateRecipe;
            _workbench.Started += OnStarted;
            _workbench.Stopped += OnStopped;
        }

        // PORTED_RVA: 0x5247eac
        private void Detach()
        {
            if (!_attached)
            {
                return;
            }

            _attached = false;
            _inventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _container.StartButton.onClick.RemoveListener(OnStartClick);
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsRateOnTick;
            if (_workbench == null)
            {
                return;
            }

            _workbench.InventoriesChanged -= OnWorkbenchInventoriesChanged;
            _workbench.UpdateRecipe -= OnUpdateRecipe;
            _workbench.Started -= OnStarted;
            _workbench.Stopped -= OnStopped;
        }

        // PORTED_RVA: 0x5247b70
        private void UpdateView()
        {
            UpdateRepairingItemProgress();
            UpdateRepairTime();
            UpdateCellsInteractable();
            UpdateButtonsState();
            UpdatePartsDurabilityTexts();
            UpdateRepairInProgressAnimation();
            UpdateSkipAmountText();
        }

        // PORTED_RVA: 0x52481a4
        private void UpdateRepairingItemProgress()
        {
            RepairWorkbench.RepairData repairData = _workbench.GetRepairData();
            int durabilityPercents = _workbench.Working
                ? (int)((repairData.FinalDurabilityPercents - repairData.StartDurabilityPercents) * Mathf.Clamp01(_workbench.GetRepairingProgress()) + repairData.StartDurabilityPercents)
                : repairData.StartDurabilityPercents;

            _container.CurrentDurability.text = durabilityPercents < 1
                ? (_resultCell.IsEmpty() ? string.Empty : "1%")
                : string.Format("{0}%", durabilityPercents);
            _container.SetProgressBarValues(durabilityPercents, repairData.FinalDurabilityPercents);
        }

        // PORTED_RVA: 0x52483a4
        private void UpdateRepairTime()
        {
            RepairWorkbench.RepairData repairData = _workbench.GetRepairData();
            double timeLeft = _workbench.Working
                ? repairData.RepairEndTs - Manager.TsNow.Now
                : repairData.RepairingTime;
            _container.RepairTime.text = timeLeft <= 0d
                ? string.Empty
                : TextHelper.ParsTime(Math.Max(1d, timeLeft));
        }

        // PORTED_RVA: 0x5248540
        private void UpdateCellsInteractable()
        {
            bool working = _workbench.Working;
            if (working != _container.ResultCell.IsActive)
            {
                return;
            }

            _container.ResultCell.SetActive(!working);
            _container.ResultCell.Container.Background.SetPreparedColor(_container.ResultCell.Container.InactiveSpriteColor);
            foreach (InventoryCellController inputCell in _container.InputCells)
            {
                inputCell.SetActive(!working);
                inputCell.Container.Background.SetPreparedColor(inputCell.Container.InactiveSpriteColor);
            }
        }

        // PORTED_RVA: 0x5248734
        private void UpdateButtonsState()
        {
            bool working = _workbench.Working;
            _container.SetButtonsState(working ? ButtonsState.Skip : ButtonsState.Start);
            if (!working)
            {
                _container.StartButton.interactable = _workbench.CheckStartRepair();
            }
        }

        // PORTED_RVA: 0x52487d8
        private void UpdatePartsDurabilityTexts()
        {
            if (_workbench.RepairRecipe == null)
            {
                foreach (CustomText repairPercent in _container.RepairPercents)
                {
                    repairPercent.text = string.Empty;
                }

                return;
            }

            for (int i = 0; i < _container.InputCells.Count && i < _container.RepairPercents.Count; i++)
            {
                InventoryCellController inputCell = _container.InputCells[i];
                int repairPercents = !inputCell.CellModel.IsEmpty()
                    ? inputCell.CellModel.Stack.GetAmount() * _workbench.GetRepairPercentsByStack(inputCell.CellModel.Stack)
                    : 0;
                _container.RepairPercents[i].text = repairPercents > 0
                    ? string.Format("<color=#00FF00>+{0}%</color>", repairPercents)
                    : string.Empty;
            }
        }

        // PORTED_RVA: 0x5248c8c
        private void UpdateRepairInProgressAnimation()
        {
            if (_workbench.Working)
            {
                if (!_repairInProgressAnimationIsRunning)
                {
                    _container.RunRepairInProgressAnimation();
                    _repairInProgressAnimationIsRunning = true;
                }
            }
            else if (_repairInProgressAnimationIsRunning)
            {
                _container.StopRepairInProgressAnimation();
                _repairInProgressAnimationIsRunning = false;
            }
        }

        // PORTED_RVA: 0x5248d20
        private async void UpdateSkipAmountText()
        {
            WorkbenchSkipAvailabilityData skipData = await _skipButtonsHandler.UpdateAsync();
            if (_container.PriceEnabledState != null)
            {
                _container.PriceEnabledState.State = !skipData.FreeSkipAvailable ? 1 : 0;
            }

            if (!skipData.FreeSkipAvailable)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x5248e74
        private void OnWorkbenchInventoriesChanged(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5248e78
        private void OnUpdateRecipe()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5248e7c
        private void OnSecondsRateOnTick()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5248e80
        private void OnStopped(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5248e84
        private void OnStarted(IWorkbench workbench)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5248e88
        private void OnStartClick()
        {
            if (_workbench.RepairRecipe == null)
            {
                return;
            }

            TryToStartRepair();
        }

        // PORTED_RVA: 0x5248ea8
        private async void TryToStartRepair()
        {
            if (TryGetForbiddenModule(out string moduleId))
            {
                ShowForbiddenModuleDialog(_forbiddenModuleNotifyViewId, moduleId);
                return;
            }

            if (!LdoePlayerPrefs.HasKey(_firstNotifyId))
            {
                LdoePlayerPrefs.SetInt(_firstNotifyId, 1);
                ShowNotifyDialog(_firstStartNotifyViewId, TryToStartRepair);
                return;
            }

            if (!LdoePlayerPrefs.HasKey(_weaponModsNotifyId))
            {
                if (_workbench.InputInventories.InventoryParts[0].Cells[0].Stack is WeaponInventoryStack weaponStack && weaponStack.ModifiedSlotsCount > 0)
                {
                    LdoePlayerPrefs.SetInt(_weaponModsNotifyId, 1);
                    await WaitForCloseNotifyDialog();
                    ShowNotifyDialog(_firstStartWithWeaponsModsNotifyViewId, TryToStartRepair);
                    return;
                }
            }

            await _workbench.StartRepair();
        }

        // PORTED_RVA: 0x5248f50
        private void ShowForbiddenModuleDialog(string contentViewId, string moduleId)
        {
            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            string title = LocalizationManager.GetTermTranslation(contentView.Name);
            WeaponModuleView moduleView = Manager.References.WeaponModuleView[moduleId];
            string moduleName = LocalizationManager.GetTermTranslation(moduleView.Caption);
            string text = string.Format(LocalizationManager.GetTermTranslation(contentView.Description), moduleName);
            dialog.SetupByText(title, text, string.Empty);
            dialog.Show();
        }

        // PORTED_RVA: 0x524916c
        private void ShowNotifyDialog(string contentViewId, Action onOkClick)
        {
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
            Dictionary<string, object> @params = new Dictionary<string, object>();
            @params.Add("name", contentView.Name);
            @params.Add("description", contentView.Description);
            @params.Add("buttons_state", 0);
            dialog.SetupParams(@params);
            dialog.AddOnConfirm(result =>
            {
                if (result)
                {
                    onOkClick?.Invoke();
                }
            });
            dialog.Show();
        }

        // PORTED_RVA: 0x52493f8
        private IAwaiter<Unit> WaitForCloseNotifyDialog()
        {
            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
            return AsyncExtensions.WaitForConditionAsync(() => !dialog.IsShow && !dialog.IsAnimate);
        }

        // PORTED_RVA: 0x52494c0
        private bool TryGetForbiddenModule(out string moduleId)
        {
            moduleId = string.Empty;
            if (_workbench.OutputInventories.InventoryParts[0].Cells[0].Stack is WeaponInventoryStack weaponStack)
            {
                foreach (KeyValuePair<string, WeaponSlot> slot in weaponStack.Slots)
                {
                    if (_forbiddenModules.Contains(slot.Value.CurrentModule.Id))
                    {
                        moduleId = slot.Value.CurrentModule.Id;
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5249a3c
        private void OnShopHide(GameManager manager, IWorkbench workbench, string uid, string location)
        {
            Dictionary<string, object> @params = new Dictionary<string, object>();
            @params.Add("workbench", workbench);
            @params.Add("uid", uid);
            @params.Add("location", location);
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("home_workbench_repair", @params));
        }

        // PORTED_RVA: 0x5249bf4
        protected override void OnHide()
        {
            InnerDispose();
            _inventoryUiController.Hide();
            _inventoryUiController.HideTooltip();
            _inventoryUiController.Container.InventoryUiGo.SetSafeActive(false);
            _inventoryUiController.Container.BackpackSlotsController.Container.Root.SetSafeActive(false);
            _container.StopRepairInProgressAnimation();
            _container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5249ef0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5249ef8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5249ca8
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            if (_skipButtonsHandler != null)
            {
                _skipButtonsHandler.Dispose();
            }

            if (_inputInventory == null)
            {
                return;
            }

            for (int i = 0; i < _inputInventory.Cells.Count; i++)
            {
                _inventoryViewModel.RemoveSlot(_inputInventory.Cells[i]);
                _container.InputCells[i].Dispose();
            }

            _inventoryViewModel.RemoveSlot(_resultCell);
            _container.ResultCell.Dispose();
        }

        // PORTED_RVA: 0x5249efc
        public HomeRepairDialog()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronDialog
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
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronDialog : DialogController, ICancelHandler, IEventSystemHandler, IWorkbenchDialog
    {
        public InventoryUiController InventoryUiController;
        private InventoryViewModel _inventoryViewModel;
        private StPatrickCauldronDialogViewDescription _description;
        private StPatrickCauldronContainer _container;
        private IWorkbench _workbench;
        private StPatrickCauldronWorkbench _cauldronWorkbench;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventoryCell _inputCell;
        private IInventoryCell _outputCell;
        private SkipButtonsHandler _skipButtonsHandler;
        private long _lastTs;
        private float _barValue = -1f;

        // PORTED_RVA: 0x486135c
        public override string DialogId => "st_patrick_cauldron_dialog";

        // PORTED_RVA: 0x486139c
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x48613a4
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
            _description = new StPatrickCauldronDialogViewDescription(Manager.References.Dialogs[DialogId].Params);
        }

        // PORTED_RVA: 0x48617d8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x48617f0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<StPatrickCauldronContainer>(DialogId);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);

            string playerWorkbenchId = GetParam<string>("player_workbench", string.Empty);
            if (!string.IsNullOrEmpty(playerWorkbenchId) && Manager.Player.References.PlayerWorkbenches.ContainsKey(playerWorkbenchId))
            {
                _workbench = Manager.Player.PlayerWorkbenches.GetOrCreate(playerWorkbenchId);
            }
            else
            {
                _workbench = GetParam<IWorkbench>("workbench", null);
            }

            _cauldronWorkbench = (StPatrickCauldronWorkbench)_workbench;
            string uid = GetParam<string>("uid", null);
            string location = GetParam<string>("location", null);

            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                Manager.Player.ServerCommandModel,
                _cauldronWorkbench,
                uid,
                GetParam<string>("location", null),
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer,
                () => OnShopHide(Manager, _workbench, uid, location));

            _inputCell = _cauldronWorkbench.InputInventories.InventoryParts[0].Cells[0];
            _container.InputCell.Init(Manager, _inventoryViewModel, _cauldronWorkbench.InputInventories, _inputCell, 0, 0);
            _container.InputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_inputCell, _container.InputCell);

            _outputCell = _cauldronWorkbench.OutputInventories.InventoryParts[0].Cells[0];
            _container.OutputCell.Init(Manager, _inventoryViewModel, _cauldronWorkbench.OutputInventories, _outputCell, 0, 0);
            _container.OutputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_outputCell, _container.OutputCell);

            InventoryButtonsHandlerLootInventoriesParams lootParams = new InventoryButtonsHandlerLootInventoriesParams(_cauldronWorkbench.InputInventories, false, false, false, true);
            _buttonsHandler = new StPatrickCauldronButtonsHandler(Manager, SceneController, InventoryUiController, _cauldronWorkbench, lootParams);

            UpdateState(false);
            Attach();
            Manager.AnalyticsManager.CustomTrack(true, true, "patrick_26", "window_open", DialogId, 1, string.Empty);
        }

        // PORTED_RVA: 0x4862250
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.StartButton.onClick.AddListener(OnStartClick);
            _container.ItemsInfoButton.onClick.AddListener(ShowItemsInfoDialog);
            _container.RewardsInfoButton.onClick.AddListener(ShowRewardsInfoDialog);
            _container.LevelUpButton.onClick.AddListener(TryLevelUpRewardLevel);
            _inputCell.StackAdded += OnDropStack;
            _buttonsHandler.ItemDropFailed += OnDropStackFailed;
            _cauldronWorkbench.Changed += OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x48625e4
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _cauldronWorkbench.Changed -= OnWorkbenchChanged;
            _inputCell.StackAdded -= OnDropStack;
            _buttonsHandler.ItemDropFailed -= OnDropStackFailed;
            if (_container != null)
            {
                _container.StartButton.onClick.RemoveListener(OnStartClick);
                _container.ItemsInfoButton.onClick.RemoveListener(ShowItemsInfoDialog);
                _container.RewardsInfoButton.onClick.RemoveListener(ShowRewardsInfoDialog);
                _container.LevelUpButton.onClick.RemoveListener(TryLevelUpRewardLevel);
            }

            Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
        }

        // PORTED_RVA: 0x4862a28
        protected override void OnHide()
        {
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            _container = null;
        }

        // PORTED_RVA: 0x4862c3c
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            CloseDialog();
        }

        // PORTED_RVA: 0x4862c44
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x4862ae0
        private void InnerDispose()
        {
            Detach();
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            _skipButtonsHandler?.Dispose();
            _skipButtonsHandler = null;

            if (_container != null)
            {
                _container.InputCell.Dispose();
                _container.OutputCell.Dispose();
                _inventoryViewModel.RemoveSlot(_inputCell);
                _inventoryViewModel.RemoveSlot(_outputCell);
                _container.NotificationAnimation.Stop();
                _container.NotificationGo.SetSafeActive(false);
            }

            _barValue = -1f;
        }

        // PORTED_RVA: 0x4862c54
        public void OnCancel(BaseEventData eventData)
        {
        }

        // PORTED_RVA: 0x4862c58
        private void OnStartClick()
        {
            TryToStart();
        }

        // PORTED_RVA: 0x4862c5c
        private async void TryToStart()
        {
            await _cauldronWorkbench.StartWork();
        }

        // PORTED_RVA: 0x4862d04
        private void TryLevelUpRewardLevel()
        {
            if (_cauldronWorkbench.IsCanGradeLevel() && _cauldronWorkbench.CanUpgradeRewardByRequiredItems())
            {
                YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                dialog.Setup(_description.UpgradeRewardCaptionTerm, _description.UpgradeRewardDescriptionTerm, _description.UpgradeRewardConfirmTerm, true);
                dialog.AddOnConfirm(isConfirmed =>
                {
                    if (isConfirmed && _cauldronWorkbench.TryUpgradeRewardLevelLocal())
                    {
                        UpdateView(false);
                    }
                });
                dialog.Show();
                return;
            }

            if (!_cauldronWorkbench.CanUpgradeRewardByRequiredItems())
            {
                Dictionary<string, object> param = new Dictionary<string, object>();
                param["pack_id"] = "caps_pack_small";
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            }
        }

        // PORTED_RVA: 0x4862f24
        private void ShowItemsInfoDialog()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_description.ItemsInfoDialogView));
            Manager.AnalyticsManager.CustomTrack(true, true, "patrick_26", "window_open_info", "tutorial_dialog", 1, "1");
        }

        // PORTED_RVA: 0x4863064
        private void ShowRewardsInfoDialog()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_description.RewardsInfoDialogView));
            Manager.AnalyticsManager.CustomTrack(true, true, "patrick_26", "window_open", _description.RewardsInfoDialogView, 1, string.Empty);
        }

        // PORTED_RVA: 0x4863198
        private void OnDropStack(IInventoryCell cell, IInventoryStack stack)
        {
            DropStack(cell);
        }

        // PORTED_RVA: 0x486319c
        private void DropStack(IInventoryCell cell)
        {
            IInventoryStack stack = cell.Stack;
            int amount = stack.GetAmount();
            cell.Clear();
            _cauldronWorkbench.AddStack(stack.Id, amount);
            UpdateView(true);
        }

        // PORTED_RVA: 0x4863578
        private void OnDropStackFailed(IInventories fromInventories, IInventories toInventories, IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            OnFailDropStack();
        }

        // PORTED_RVA: 0x486357c
        private void OnFailDropStack()
        {
            UpdateView(false);
            if (_cauldronWorkbench.Working || !_cauldronWorkbench.OutputInventories.IsEmpty())
            {
                _container.NotificationGo.SetSafeActive(true);
                _container.NotificationAnimation.Play();
            }
        }

        // PORTED_RVA: 0x48636a0
        private void OnShopHide(GameManager manager, IWorkbench workbench, string uid, string location)
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "workbench", workbench },
                { "uid", uid },
                { "location", location },
            };
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, param));
        }

        // PORTED_RVA: 0x4863858
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateState(true);
        }

        // PORTED_RVA: 0x48620e8
        private void UpdateState(bool isBarAnimated)
        {
            if (_cauldronWorkbench.Working)
            {
                SecondsRateOnTick();
                Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
                Manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
            }
            else
            {
                Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
            }

            UpdateView(isBarAnimated);
        }

        // PORTED_RVA: 0x486394c
        private void UpdateViewStates()
        {
            if (_container.BottomPanelState == null)
            {
                return;
            }

            _container.RewardRareState.State = _cauldronWorkbench.RewardLevel;

            if (!_cauldronWorkbench.OutputInventories.IsEmpty())
            {
                _container.BottomPanelState.State = 2;
                _container.RewardPanelState.State = 2;
                _container.StateDescriptionLabel.text = LocalizationManager.GetTermTranslation(_description.EndWorkDescriptionTerm, true);
                return;
            }

            if (_cauldronWorkbench.Points < _cauldronWorkbench.Description.RequiredPoints)
            {
                _container.StateDescriptionLabel.text = LocalizationManager.GetTermTranslation(_description.PrepareDescriptionTerm, true);
                _container.BottomPanelState.State = 0;
                _container.RewardPanelState.State = 0;
                return;
            }

            bool isWorking = _cauldronWorkbench.Working;
            bool canGradeLevel = _cauldronWorkbench.IsCanGradeLevel();
            _container.BottomPanelState.State = !isWorking && canGradeLevel ? 1 : 2;
            _container.RewardPanelState.State = 1;

            if (isWorking)
            {
                _container.StateDescriptionLabel.text = LocalizationManager.GetTermTranslation(_description.WorkDescriptionTerm, true);
                return;
            }

            string term = canGradeLevel ? _description.UpgradeRewardGradeDescriptionTerm : _description.UpgradeMaxedRewardGradeDescriptionTerm;
            _container.StateDescriptionLabel.text = LocalizationManager.GetTermTranslation(term, true);
        }

        // PORTED_RVA: 0x4863860
        private void SecondsRateOnTick()
        {
            long now = (long)Manager.TsNow.Now;
            if (_lastTs != now)
            {
                _lastTs = now;
                UpdateProgress();
            }
        }

        // PORTED_RVA: 0x48633b0
        private void UpdateView(bool isBarAnimated)
        {
            bool inputAccessible = _cauldronWorkbench.Points < _cauldronWorkbench.Description.RequiredPoints
                && !_cauldronWorkbench.Working
                && _cauldronWorkbench.OutputInventories.IsEmpty()
                && !_cauldronWorkbench.IsMaxPoints();
            _inputCell.SetAccessible(inputAccessible);

            UpdatePointsBar(isBarAnimated);
            UpdateLabels();
            UpdateViewStates();
            UpdateButtons();
        }

        // PORTED_RVA: 0x4863f94
        private void UpdateLabels()
        {
            if (_container.MaxPointsLabel != null)
            {
                _container.MaxPointsLabel.SetText(_cauldronWorkbench.Description.RequiredPoints.ToString());
            }

            if (_container.RemainingPointsLabel != null)
            {
                int remaining = Math.Max(0, _cauldronWorkbench.Description.RequiredPoints - _cauldronWorkbench.Points);
                string format = LocalizationManager.GetTermTranslation(_description.PointsDescription, true);
                _container.RemainingPointsLabel.SetText(string.Format(format, remaining));
            }

            if (_container.ProgressBarState != null)
            {
                _container.ProgressBarState.State = _cauldronWorkbench.Working ? 1 : 0;
            }

            string levelFormat = LocalizationManager.GetTermTranslation(_description.RewardLvlTerm, true);
            if (_container.RewardLevelLabel != null)
            {
                _container.RewardLevelLabel.SetText(string.Format(levelFormat, _cauldronWorkbench.RewardLevel + 1));
            }

            if (_cauldronWorkbench.IsCanGradeLevel())
            {
                int cost = _cauldronWorkbench.NextUpgradeCost();
                _container.NextLevelCostLabel.SetText(cost.ToString());
                _container.CurrentLevelLabel.SetText(string.Format(levelFormat, _cauldronWorkbench.RewardLevel + 1));
                _container.NextLevelLabel.SetText(string.Format(levelFormat, _cauldronWorkbench.RewardLevel + 2));
                _container.CurrentLevelElement.State = _cauldronWorkbench.RewardLevel;
                _container.NextLevelElement.State = _cauldronWorkbench.RewardLevel;
            }
        }

        // PORTED_RVA: 0x4863dcc
        private void UpdatePointsBar(bool isBarAnimated)
        {
            if (_container.PointsBar == null)
            {
                return;
            }

            int requiredPoints = _cauldronWorkbench.Description.RequiredPoints;
            if (requiredPoints < 2)
            {
                requiredPoints = 1;
            }

            float target = Mathf.Clamp01((float)_cauldronWorkbench.Points / requiredPoints);
            if (Mathf.Approximately(_barValue, target))
            {
                return;
            }

            if (_container.PointsBarAnimation != null)
            {
                _container.PointsBarAnimation.SetValue(target, isBarAnimated && _container.PointsBar.fillAmount < target);
            }
            else
            {
                _container.PointsBar.fillAmount = target;
            }

            _barValue = target;
        }

        // PORTED_RVA: 0x48643d8
        private void UpdateButtons()
        {
            if (_container.ButtonsState != null)
            {
                _container.ButtonsState.State = _cauldronWorkbench.Working ? 1 : 0;
            }

            bool canStart = !_cauldronWorkbench.Working
                && _cauldronWorkbench.Points >= _cauldronWorkbench.Description.RequiredPoints
                && _cauldronWorkbench.OutputInventories.IsEmpty();
            _container.StartButton.interactable = canStart;
        }

        // PORTED_RVA: 0x4863d24
        private async void UpdateProgress()
        {
            if (_container.ProgressBar != null)
            {
                _container.ProgressBar.fillAmount = (float)_workbench.GetClampProgress();
            }

            if (_container.ProgressBarAmountLabel != null)
            {
                double seconds = Math.Min(MathHelper.Clamp(_workbench.GetInverseProgress() + 1.0, 0.0, double.MaxValue), _workbench.GetRecipeTime());
                _container.ProgressBarAmountLabel.text = TextHelper.ParsTime(seconds, false);
            }

            WorkbenchSkipAvailabilityData skipData = await _skipButtonsHandler.UpdateAsync();
            if (_container.PriceEnabledState != null)
            {
                _container.PriceEnabledState.State = !skipData.FreeSkipAvailable ? 1 : 0;
            }

            if (!skipData.FreeSkipAvailable && _container.SkipAmountLabel != null)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }

            UpdateViewStates();
        }

        // PORTED_RVA: 0x4864558
        public StPatrickCauldronDialog()
        {
        }
    }
}

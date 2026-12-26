// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatFeedingPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatFeedingPanel : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly InventoryViewModel _inventoryViewModel;
        private readonly CatFeedingContainer _container;
        private readonly CatsModel _catsModel;
        private readonly MultiCatHouseWorkbench _workbench;
        private readonly MultiCatHouseDialogDescription _description;
        private readonly string _uid;
        private readonly string _location;
        private readonly Action _reopenDialog;
        private readonly InventoryCombiner _inventoryCombiner;
        private InventoryButtonsHandler _buttonsHandler;
        private SkipButtonsHandler _skipButtonsHandler;
        private IInventoryCell _fishCell;
        private bool _isCatInit;
        private float _barValue;
        private (int, float)[] _segments;
        private long _lastTs;

        // PORTED_RVA: 0x5168a54
        public CatFeedingPanel(GameManager manager, InventoryViewModel inventoryViewModel, CatFeedingContainer container, IMainSceneController sceneController, InventoryUiController inventoryUiController, MultiCatHouseWorkbench workbench, MultiCatHouseDialogDescription description, string targetUidParam, string locationParam, Action reOpenDialog)
        {
            _barValue = -1f;
            _manager = manager;
            _inventoryViewModel = inventoryViewModel;
            _container = container;
            _catsModel = _manager.Player.CatsModel;
            _description = description;
            _uid = targetUidParam;
            _location = locationParam;
            _reopenDialog = reOpenDialog;
            _workbench = workbench;
            _inventoryCombiner = new InventoryCombiner(_manager, new EmptyInventoryAnalyticsSender());
            CalculateSegments();
            _buttonsHandler = new CatHouseButtonsHandler(_manager, sceneController, inventoryUiController, workbench, new InventoryButtonsHandlerLootInventoriesParams(workbench.InputInventories, false, false, false, true));
        }

        // PORTED_RVA: 0x5168c8c
        private void CalculateSegments()
        {
            int[] values = _workbench.Description.SegmentsValues;
            _segments = new (int, float)[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                _segments[i] = (values[i], _container.SegmentsPoints[i]);
            }
        }

        // PORTED_RVA: 0x5168dd4
        protected override void OnActivate()
        {
            if (_workbench.CatIndex >= 0)
            {
                InitCat();
            }

            DrawSegmentsValues();
            UpdateState();
            Attach();
        }

        // PORTED_RVA: 0x5168e14
        private void InitCat()
        {
            IInventories inputInventories = _workbench.InputInventories;
            _fishCell = inputInventories.InventoryParts[0].Cells[0];
            _container.FishCell.Init(_manager, _inventoryViewModel, inputInventories, _fishCell, 0, 0, _workbench);
            _container.FishCell.SetActive(true);
            _inventoryViewModel.AddSlot(_fishCell, _container.FishCell);
            _fishCell.StackAdded += OnDropStack;

            CatInventoryStackBase cat = _catsModel.GetCat(_workbench.CatIndex);
            _container.SegmentsMarksState.State = Math.Clamp(cat.Rewards.Count - 1, 0, _container.SegmentsMarksState.MaxState);
            CatsHelper.InitCatRewards(_manager, cat.Data, _container.RewardsList, false);
            CatsHelper.InitCatPendingRewards(_manager, _workbench, _container.RewardCellsList);
            _container.SetActiveDropChances(true);

            _skipButtonsHandler = new SkipButtonsHandler(_manager, _manager.Player.ServerCommandModel, _workbench, _uid, _location, _container.SkipButtonGo, _container.SkipButton, _container.AdsButtonContainer, () => _reopenDialog());
            _isCatInit = true;
        }

        // PORTED_RVA: 0x51695fc
        private void Attach()
        {
            _workbench.Changed += OnWorkbenchChanged;
            _workbench.OutputInventories.InventoryChanged += OnOutputInventoriesChanged;
            _workbench.PendingRewardsChanged += OnPendingRewardsChanged;
            _inventoryViewModel.CurrentDrag.Selected += OnDragStateChanged;
            _buttonsHandler.ItemDropFailed += OnDropStackFailed;
            _container.StartButton.onClick.AddListener(OnStartClick);
            _container.TakeAllRewardsButton.onClick.AddListener(OnTakeAllRewardsClick);
        }

        // PORTED_RVA: 0x516934c
        private void DrawSegmentsValues()
        {
            int[] values = _workbench.Description.SegmentsValues;
            for (int i = 0; i + 1 < values.Length && i + 1 <= _container.SegmentsLabels.Length; i++)
            {
                _container.SegmentsLabels[i].text = values[i + 1].ToString();
            }
        }

        // PORTED_RVA: 0x5169968
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x516996c
        private void OnOutputInventoriesChanged(IInventories inventories)
        {
            RedrawRewards();
        }

        // PORTED_RVA: 0x51699cc
        private void OnPendingRewardsChanged()
        {
            RedrawRewards();
        }

        // PORTED_RVA: 0x5169970
        private void RedrawRewards()
        {
            if (!_isCatInit)
            {
                return;
            }

            CatsHelper.DisposeCatPendingRewards(_container.RewardCellsList);
            CatsHelper.InitCatPendingRewards(_manager, _workbench, _container.RewardCellsList);
            UpdateView(false);
        }

        // PORTED_RVA: 0x5169d74
        private void OnDragStateChanged(Selection<PointerEventData> self, PointerEventData oldItem, PointerEventData newItem)
        {
            if (newItem == null)
            {
                UpdateState();
            }
        }

        // PORTED_RVA: 0x516942c
        private void UpdateState()
        {
            if (_inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }

            if (_workbench.Working)
            {
                SecondsRateOnTick();
                _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
                _manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
            }
            else
            {
                _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
                if (_workbench.CatIndex < 0)
                {
                    if (_isCatInit)
                    {
                        DisposeCat();
                    }
                }
                else if (!_isCatInit)
                {
                    InitCat();
                }
            }

            UpdateView(false);
        }

        // PORTED_RVA: 0x5169d80
        private void SecondsRateOnTick()
        {
            long now = (long)_manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }

            _lastTs = now;
            UpdateProgress();
        }

        // PORTED_RVA: 0x516a0a0
        private void OnDropStack(IInventoryCell cell, IInventoryStack stack)
        {
            DropStack(cell);
        }

        // PORTED_RVA: 0x516a0a4
        private void DropStack(IInventoryCell cell)
        {
            IInventoryStack stack = cell.Stack;
            int amount = stack.GetAmount();
            cell.Clear();
            _workbench.AddStack(stack.Id, amount);
            UpdateView(true);
        }

        // PORTED_RVA: 0x516a2bc
        private void OnDropStackFailed(IInventories fromInventories, IInventories toInventories, IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            OnFailDropStack();
        }

        // PORTED_RVA: 0x516a2c0
        private void OnFailDropStack()
        {
            if (_workbench.Working || _workbench.HasPendingReward)
            {
                _container.NotificationContainer.ShowNotification(LocalizationManager.GetTermTranslation(_description.NotificationTakeReward, true, 0, true, false, null, null, true));
            }
        }

        // PORTED_RVA: 0x516a344
        private async void OnStartClick()
        {
            if (LdoePlayerPrefs.GetInt("show_warning_before_cat_house_work") == 0 && !_workbench.IsMaxPoints())
            {
                CancellationToken token = _container.destroyCancellationToken;
                WarningWithCheckboxDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<WarningWithCheckboxDialog>("multi_cat_house_workbench_notify");
                await AsyncExtensions.WaitForConditionAsync(() => !dialog.IsShow && !dialog.IsAnimate);
                if (token.IsCancellationRequested)
                {
                    return;
                }

                dialog.Show();
                (bool confirmed, bool dontShowAgain) = await dialog.WaitAnswerWithAdditionalResult();
                if (token.IsCancellationRequested || !confirmed)
                {
                    return;
                }

                if (dontShowAgain)
                {
                    LdoePlayerPrefs.SetInt("show_warning_before_cat_house_work", 1);
                }
            }

            _workbench.StartWork();
        }

        // PORTED_RVA: 0x516a3ec
        private void OnTakeAllRewardsClick()
        {
            if (!_workbench.HasPendingReward)
            {
                return;
            }

            IInventories playerInventories = _manager.Player.Character.Inventories;
            if (!CanTakeAllRewards(playerInventories))
            {
                _container.NotificationContainer.ShowNotification(LocalizationManager.GetTermTranslation(_description.NotificationInventoryFull, true, 0, true, false, null, null, true));
                return;
            }

            if (!_workbench.OutputInventories.IsEmpty())
            {
                _inventoryCombiner.Move(_workbench.OutputInventories, playerInventories, _ => true, _ => (false, 0), "take_all");
            }

            if (_workbench.PendingResources.Count > 0)
            {
                IResourceCollection resources = _manager.Player.Get<IResourceCollection>("resources");
                foreach (KeyValuePair<string, double> pair in _workbench.PendingResources)
                {
                    resources[pair.Key].AddAmount(pair.Value);
                }

                _workbench.ClearPendingResources();
            }

            _workbench.ClearFoundRewards();
        }

        // PORTED_RVA: 0x516ab4c
        private bool CanTakeAllRewards(IInventories playerInventories)
        {
            int needed = 0;
            foreach (IInventoryStack stack in _workbench.OutputInventories.Stacks)
            {
                needed += InventoriesHelper.GetCountNecessaryFreeCellsForStack(_manager.Player, playerInventories, stack.Id, stack.GetAmount());
            }

            return needed <= playerInventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x516b034
        private void OnShopHide()
        {
            _reopenDialog?.Invoke();
        }

        // PORTED_RVA: 0x51699d0
        public void UpdateView(bool isBarAnimated)
        {
            int currentSegment = _workbench.Description.GetSegmentIndex(_workbench.Points);
            bool hasRewards = _workbench.HasPendingReward;
            _container.StartButton.interactable = currentSegment > 1;
            _container.ProgressBarState.State = (hasRewards || _workbench.Working) ? 1 : 0;
            _container.TakeAllButtonState.State = hasRewards ? 1 : 0;
            _container.CatPawAnimation.SetSafeActive(_workbench.Working);

            if (!_isCatInit)
            {
                return;
            }

            _container.RewardOrCellState.State = hasRewards ? 1 : 0;
            bool isCellAccessible = !_workbench.Working && !_workbench.IsMaxPoints() && !hasRewards;
            _fishCell.SetAccessible(isCellAccessible);
            _container.FishCell.SetHighlightEnabled(isCellAccessible);
            _container.FishIconState.State = !isCellAccessible ? 1 : 0;

            UpdateDescriptionText(_workbench.Working, hasRewards, currentSegment);
            UpdateRewardsDropChances();
            UpdateRewardsDescriptionText(currentSegment);
            UpdateFeedingBar(currentSegment, isBarAnimated);
            UpdateLabelsState(currentSegment);

            string term = LocalizationManager.GetTermTranslation("furniture_cats_house_find_reward", true, 0, true, false, null, null, true);
            _container.CellsText.SetText(string.Format(term, _workbench.FoundRewardsCount, _catsModel.GetCat(_workbench.CatIndex).Rewards.Count));
        }

        // PORTED_RVA: 0x516b054
        private void UpdateDescriptionText(bool isWorking, bool hasRewards, int currentSegment)
        {
            string termKey;
            if (isWorking)
            {
                termKey = "furniture_cats_house_cat_found_reward";
            }
            else if (hasRewards)
            {
                termKey = "furniture_cats_house_cat_reward_done";
            }
            else if (_workbench.IsMaxPoints())
            {
                termKey = "furniture_cats_house_cat_feed_done";
            }
            else if (currentSegment >= 2)
            {
                termKey = "furniture_cats_house_cat_feed_start";
            }
            else
            {
                termKey = "furniture_cats_house_cat_feed";
            }

            _container.DescriptionText.text = LocalizationManager.GetTermTranslation(termKey, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x516b22c
        private void UpdateRewardsDropChances()
        {
            List<(string, IWeightReward, int, int)> rewards = _catsModel.GetFeedingRewards(_workbench);
            for (int i = 0; i < _container.DropChances.Count && i < rewards.Count; i++)
            {
                _container.DropChances[i].text = string.Format("{0}%", rewards[i].Item3);
            }
        }

        // PORTED_RVA: 0x516b760
        private void UpdateFeedingBar(int currentSegment, bool isBarAnimated)
        {
            int rewardsCount = _catsModel.GetCat(_workbench.CatIndex).Rewards.Count;
            int maxSeg = Math.Clamp(rewardsCount, 1, _segments.Length - 1);
            int clampedPoints = Math.Min(_workbench.Points, _segments[maxSeg].Item1);
            int segIndex = Math.Clamp(currentSegment, 0, maxSeg);

            (int, float) prev = _segments[segIndex - 1];
            (int, float) next = _segments[segIndex];
            float t = (float)(clampedPoints - prev.Item1) / (next.Item1 - prev.Item1);
            float barValue = Mathf.Lerp(prev.Item2, next.Item2, t);

            if (Mathf.Approximately(_barValue, barValue))
            {
                return;
            }

            _container.BarAnimation.SetValue(barValue, isBarAnimated && _container.Bar.fillAmount < barValue);
            _barValue = barValue;
        }

        // PORTED_RVA: 0x516b38c
        private void UpdateRewardsDescriptionText(int currentSegment)
        {
            if (_workbench.IsMaxPoints())
            {
                _container.RewardsDescriptionText.SetText(LocalizationManager.GetTermTranslation("furniture_cat_house_full_fish_description", true, 0, true, false, null, null, true));
                _container.RewardsLvlGo.SetSafeActive(false);
                return;
            }

            _container.RewardsLvlGo.SetSafeActive(true);
            int clampedSeg = Math.Clamp(currentSegment, 0, _segments.Length - 1);
            int remainingPoints = _segments[clampedSeg].Item1 - _workbench.Points;

            string rewardTerm = LocalizationManager.GetTermTranslation("furniture_cats_house_point_reward", true, 0, true, false, null, null, true);
            _container.RewardsDescriptionText.SetText(string.Format(rewardTerm, remainingPoints));

            string rankTerm = LocalizationManager.GetTermTranslation("furniture_cats_house_point_count_rank", true, 0, true, false, null, null, true);
            _container.RewardsLvlText.SetText(string.Format(rankTerm, TextHelper.ArabicToRoman(currentSegment)));

            _container.LvlTextColorState.State = Math.Clamp(currentSegment - 1, 0, _container.LvlTextColorState.MaxState);
        }

        // PORTED_RVA: 0x5169ff8
        private async void UpdateProgress()
        {
            _container.ProgressBar.fillAmount = (float)_workbench.GetClampProgress();
            double remaining = Math.Min((_workbench.GetInverseProgress() + 1.0).Clamp(0.0, double.MaxValue), _workbench.GetRecipeTime());
            _container.ProgressBarAmountLabel.text = TextHelper.ParsTime(remaining, false);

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

        // PORTED_RVA: 0x516ba5c
        private void UpdateLabelsState(int currentSegment)
        {
            int state = Math.Clamp(currentSegment + (_workbench.IsMaxPoints() ? 1 : 0) - 1, 0, _container.SegmentsLabelsStates.MaxState);
            _container.SegmentsLabelsStates.State = state;
        }

        // PORTED_RVA: 0x5169e6c
        private void DisposeCat()
        {
            if (!_isCatInit)
            {
                return;
            }

            _isCatInit = false;
            _fishCell.StackAdded -= OnDropStack;
            _container.FishCell.Dispose();
            _inventoryViewModel.RemoveSlot(_fishCell);
            _fishCell = null;
            CatsHelper.DisposeCatRewards(_container.RewardsList);
            CatsHelper.DisposeCatPendingRewards(_container.RewardCellsList);
            _skipButtonsHandler.Dispose();
        }

        // PORTED_RVA: 0x516bb88
        private void Detach()
        {
            if (_workbench != null)
            {
                _workbench.Changed -= OnWorkbenchChanged;
                _workbench.OutputInventories.InventoryChanged -= OnOutputInventoriesChanged;
                _workbench.PendingRewardsChanged -= OnPendingRewardsChanged;
            }

            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
            if (_inventoryViewModel != null)
            {
                _inventoryViewModel.CurrentDrag.Selected -= OnDragStateChanged;
            }

            if (_buttonsHandler != null)
            {
                _buttonsHandler.ItemDropFailed -= OnDropStackFailed;
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }

            _container.StartButton.onClick.RemoveListener(OnStartClick);
            _container.TakeAllRewardsButton.onClick.RemoveListener(OnTakeAllRewardsClick);
        }

        // PORTED_RVA: 0x516bf78
        protected override void OnDeactivate()
        {
            Detach();
            DisposeCat();
            _barValue = -1f;
        }
    }
}

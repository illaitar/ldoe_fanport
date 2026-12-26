// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmDialogBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public abstract class AnimalFarmDialogBase : DialogController, ICancelHandler, IEventSystemHandler, IWorkbenchDialog
    {
        private const string PanelId = "animal_farm_dialog";
        public InventoryUiController InventoryUiController;
        private InventoryViewModel _inventoryViewModel;
        private AnimalFarmDialogViewDescription _description;
        private AnimalFarmDialogContainer _container;
        private IWorkbench _workbench;
        private AnimalFarmWorkbench _animalFarmWorkbench;
        private InventoryButtonsHandler _buttonsHandler;
        private IInventoryCell _inputCell;
        private IInventoryCell _outputCell;
        private IInventories _inputInventories;
        private SkipButtonsHandler _skipButtonsHandler;
        private long _lastTs;
        private float _barValue = -1f;
        private bool _isFeedInProgress;

        // PORTED_RVA: 0x48713ec
        public IWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x48713f4
        protected AnimalFarmWorkbench AnimalFarmWorkbench => _animalFarmWorkbench;

        // PORTED_RVA: 0x48713fc
        protected AnimalFarmDialogViewDescription Description => _description;

        // PORTED_RVA: 0x4871404
        protected AnimalFarmDialogContainer Container => _container;

        // PORTED_RVA: 0x487140c
        protected IInventoryCell InputCell => _inputCell;

        // PORTED_RVA: 0x4871414
        protected virtual bool AnimateOnWorkbenchChanged => false;

        // PORTED_RVA: 0x487141c
        protected virtual bool AnimateOnFeedOrReset => false;

        protected abstract InventoryButtonsHandler BuildButtonsHandler(InventoryButtonsHandlerLootInventoriesParams inventoriesParams);

        // PORTED_RVA: 0x4871424
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
            _description = new AnimalFarmDialogViewDescription(Manager.References.Dialogs[DialogId].Params);
        }

        // PORTED_RVA: 0x48714fc
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x4871514
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<AnimalFarmDialogContainer>(PanelId);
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

            _animalFarmWorkbench = _workbench as AnimalFarmWorkbench;
            if (_animalFarmWorkbench == null)
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
                CloseDialog();
                return;
            }

            string uid = GetParam<string>("uid", null);
            string location = GetParam<string>("location", null);
            _skipButtonsHandler = new SkipButtonsHandler(
                Manager,
                Manager.Player.ServerCommandModel,
                _animalFarmWorkbench,
                uid,
                GetParam<string>("location", null),
                _container.SkipButtonGo,
                _container.SkipButton,
                _container.AdsButtonContainer,
                () => OnShopHide(Manager, _workbench, uid, location));

            _inputInventories = _animalFarmWorkbench.InputInventories;
            _inputCell = _inputInventories.InventoryParts[0].Cells[0];
            _container.InputCell.Init(Manager, _inventoryViewModel, _inputInventories, _inputCell, 0, 0, 25);
            _container.InputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_inputCell, _container.InputCell);

            IInventories outputInventories = _animalFarmWorkbench.OutputInventories;
            _outputCell = outputInventories.InventoryParts[0].Cells[0];
            _container.OutputCell.Init(Manager, _inventoryViewModel, outputInventories, _outputCell, 0, 0, 25);
            _container.OutputCell.SetActive(true);
            _inventoryViewModel.AddSlot(_outputCell, _container.OutputCell);

            InventoryButtonsHandlerLootInventoriesParams inventoriesParams =
                new InventoryButtonsHandlerLootInventoriesParams(_animalFarmWorkbench.InputInventories, false, false, false, true);
            _buttonsHandler = BuildButtonsHandler(inventoriesParams);

            InitStaticLabels();
            OnAfterShow();
            UpdateState(false);
            Attach();
        }

        // PORTED_RVA: 0x4871de8
        private void InitStaticLabels()
        {
            string GetTitleTerm()
            {
                string furnitureId = _animalFarmWorkbench.Description.Id;
                if (Manager.References.WorkbenchesView.TryGetValue(furnitureId, out IWorkbenchView workbenchView))
                {
                    furnitureId = workbenchView.FurnitureId;
                }

                return Manager.References.InventoryStackViews[furnitureId].Name;
            }

            string GetAnimalNameTerm()
            {
                return Manager.References.InventoryStackViews[_animalFarmWorkbench.SpawnRewardStackId].Name;
            }

            _container.TitleLabel.text = LocalizationManager.GetTranslation(GetTitleTerm());
            _container.AnimalNameLabel.SetText(LocalizationManager.GetTranslation(GetAnimalNameTerm()));
        }

        // PORTED_RVA: 0x48726d0
        protected virtual void OnAfterShow()
        {
        }

        // PORTED_RVA: 0x4871fa8
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            if (_container.ItemsInfoButton != null)
            {
                _container.ItemsInfoButton.onClick.AddListener(ShowItemsInfoDialog);
            }

            _inputInventories.StackAdded += OnInputInventoryChanged;
            _inputInventories.StackRemoved += OnInputInventoryChanged;
            _buttonsHandler.ItemDropFailed += OnDropStackFailed;
            _animalFarmWorkbench.Changed += OnWorkbenchChanged;
            _animalFarmWorkbench.OnSpawnComplete += AnimalFarmWorkbenchOnSpawnComplete;
            _inventoryViewModel.CurrentDragBegin.Selected += OnCurrentDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected += OnCurrentDragEnd;
            _container.RecipesButton.onClick.AddListener(OnRecipesButtonClick);
            Manager.ModelView.SecondsRate.OnTick += SecondsRateOnTick;
            OnAttached();
        }

        // PORTED_RVA: 0x48726d4
        protected virtual void OnAttached()
        {
        }

        // PORTED_RVA: 0x48726d8
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_inputInventories != null)
            {
                _inputInventories.StackAdded -= OnInputInventoryChanged;
                _inputInventories.StackRemoved -= OnInputInventoryChanged;
            }

            if (_buttonsHandler != null)
            {
                _buttonsHandler.ItemDropFailed -= OnDropStackFailed;
            }

            if (_animalFarmWorkbench != null)
            {
                _animalFarmWorkbench.Changed -= OnWorkbenchChanged;
                _animalFarmWorkbench.OnSpawnComplete -= AnimalFarmWorkbenchOnSpawnComplete;
            }

            if (_inventoryViewModel != null)
            {
                _inventoryViewModel.CurrentDragBegin.Selected -= OnCurrentDragBegin;
                _inventoryViewModel.CurrentDragEnd.Selected -= OnCurrentDragEnd;
            }

            if (_container != null)
            {
                if (_container.ItemsInfoButton != null)
                {
                    _container.ItemsInfoButton.onClick.RemoveListener(ShowItemsInfoDialog);
                }

                _container.RecipesButton.onClick.RemoveListener(OnRecipesButtonClick);
            }

            Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnTick;
            ResetInputDropPreview();
            OnDetached();
        }

        // PORTED_RVA: 0x4872d24
        protected virtual void OnDetached()
        {
        }

        // PORTED_RVA: 0x4872d28
        protected override void OnHide()
        {
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            if (_container != null)
            {
                _container.Root.SetActive(false);
            }

            _container = null;
        }

        // PORTED_RVA: 0x4872f58
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            CloseDialog();
        }

        // PORTED_RVA: 0x4872f60
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x4872de0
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
                if (_inputCell != null)
                {
                    _inventoryViewModel.RemoveSlot(_inputCell);
                }

                _container.OutputCell.Dispose();
                if (_outputCell != null)
                {
                    _inventoryViewModel.RemoveSlot(_outputCell);
                }

                _container.NotificationAnimation.Stop();
                _container.NotificationGo.SetSafeActive(false);
            }

            _barValue = -1f;
            _isFeedInProgress = false;
            OnDisposed();
        }

        // PORTED_RVA: 0x4872f70
        protected virtual void OnDisposed()
        {
        }

        // PORTED_RVA: 0x4872f74
        public void OnCancel(BaseEventData eventData)
        {
        }

        // PORTED_RVA: 0x4872f78
        private void AnimalFarmWorkbenchOnSpawnComplete(object sender, EventArgs e)
        {
            ShowNotification(_description.SpawnSuccessTerm);
        }

        // PORTED_RVA: 0x4872f90
        private void ShowItemsInfoDialog()
        {
            if (!string.IsNullOrEmpty(_description.ItemsInfoDialogView))
            {
                Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams(_description.ItemsInfoDialogView));
            }
        }

        // PORTED_RVA: 0x4873064
        private void OnRecipesButtonClick()
        {
            IInventoriesGetter inventoriesGetter =
                Manager.References.InventoriesGetters[_workbench.Description.RecipeInventoriesGetterId].InventoriesGetter;
            ConversionRecipesDialog recipesDialog =
                Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConversionRecipesDialog>("conversion_recipes");
            recipesDialog.Setup(new List<string> { _animalFarmWorkbench.SpawnRecipeId }, _workbench, inventoriesGetter, false, null);
            recipesDialog.Show();
        }

        // PORTED_RVA: 0x4873384
        private void OnInputInventoryChanged(IInventoryCell cell, IInventoryStack stack)
        {
            ValidateInputStateAsync(false);
        }

        // PORTED_RVA: 0x487338c
        protected virtual void OnInputCellUpdatedFromButtons(IInventoryCell cell)
        {
            ValidateInputStateAsync(false);
        }

        // PORTED_RVA: 0x486cbbc
        protected void RevalidateInputState(bool showWrongSeedNotification)
        {
            ValidateInputStateAsync(showWrongSeedNotification);
        }

        // PORTED_RVA: 0x4873394
        protected async Task ValidateInputStateAsync(bool showWrongSeedNotification)
        {
            if (_isFeedInProgress || _animalFarmWorkbench == null)
            {
                return;
            }

            IInventoryStack stack = null;
            bool hasEnough = false;
            bool hasCorrectStack = false;
            bool isEmpty = true;

            if (_inputCell != null && !_inputCell.IsEmpty())
            {
                stack = _inputCell.Stack;
                if (stack != null)
                {
                    isEmpty = false;
                    if (_animalFarmWorkbench.IsCorrectFeedStack(stack.Id))
                    {
                        hasCorrectStack = true;
                        hasEnough = _animalFarmWorkbench.HasEnoughReservedResource(stack.Id, stack.GetAmount());
                    }
                }
            }

            if (_animalFarmWorkbench.Working)
            {
                if (hasEnough)
                {
                    UpdateState(false);
                    return;
                }
            }
            else if (!_animalFarmWorkbench.Ready || hasEnough)
            {
                if (!_animalFarmWorkbench.Ready)
                {
                    if (isEmpty)
                    {
                        UpdateState(false);
                        return;
                    }

                    if (!hasCorrectStack)
                    {
                        if (showWrongSeedNotification)
                        {
                            ShowNotification(_description.WrongSeedTerm);
                        }

                        UpdateState(false);
                        return;
                    }

                    if (!hasEnough)
                    {
                        UpdateState(false);
                        return;
                    }

                    _isFeedInProgress = true;
                    bool fed = await _animalFarmWorkbench.Feed(stack.Id, stack.GetAmount());
                    _isFeedInProgress = false;

                    if (fed)
                    {
                        OnFeedSucceeded();
                        UpdateState(AnimateOnFeedOrReset);
                        return;
                    }

                    if (showWrongSeedNotification)
                    {
                        ShowNotification(_description.WrongSeedTerm);
                    }

                    UpdateState(false);
                    return;
                }

                UpdateState(false);
                return;
            }

            _isFeedInProgress = true;
            await _animalFarmWorkbench.ResetGrowth();
            _isFeedInProgress = false;
            UpdateState(AnimateOnFeedOrReset);
        }

        // PORTED_RVA: 0x4873484
        protected virtual void OnFeedSucceeded()
        {
        }

        // PORTED_RVA: 0x4873488
        private void OnDropStackFailed(IInventories fromInventories, IInventories toInventories, IInventoryCell cellFrom, IInventoryCell cellTo)
        {
            UpdateState(false);
        }

        // PORTED_RVA: 0x4873490
        private void OnShopHide(GameManager manager, IWorkbench workbench, string uid, string location)
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "workbench", workbench },
                { "uid", uid },
                { "location", location }
            };
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(DialogId, param));
        }

        // PORTED_RVA: 0x4873648
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            if (!_animalFarmWorkbench.Ready)
            {
                OnReadyConsumed();
            }

            UpdateState(AnimateOnWorkbenchChanged);
        }

        // PORTED_RVA: 0x48736a0
        protected virtual void OnReadyConsumed()
        {
        }

        // PORTED_RVA: 0x4871ee4
        private void UpdateState(bool isAnimated)
        {
            if (_animalFarmWorkbench.Working || _animalFarmWorkbench.Ready)
            {
                SecondsRateOnTick();
            }

            UpdateView(isAnimated);
            if (_animalFarmWorkbench.Ready)
            {
                TryAutoSpawnIfReady(true);
            }

            _container.FooterState.State = _animalFarmWorkbench.Working ? 1 : 0;
        }

        // PORTED_RVA: 0x48737dc
        protected virtual void TryAutoSpawnIfReady(bool showNotification)
        {
            ShowNotification(_description.SpawnSuccessTerm);
        }

        // PORTED_RVA: 0x48736a4
        private void SecondsRateOnTick()
        {
            long now = (long)Manager.TsNow.Now;
            if (_lastTs == now)
            {
                return;
            }

            _lastTs = now;
            if (_animalFarmWorkbench.Working)
            {
                UpdateProgress();
            }

            if (_animalFarmWorkbench.Ready)
            {
                TryAutoSpawnIfReady(true);
            }

            UpdateSpawnCountLabel();
        }

        // PORTED_RVA: 0x4873a28
        protected virtual void UpdateView(bool isAnimated)
        {
            bool isWorking = _animalFarmWorkbench.Working;
            bool isReady = _animalFarmWorkbench.Ready;
            _container.InputCell.CellModel.SetAccessible(_animalFarmWorkbench.CanFeed() || !_inputCell.IsEmpty());
            UpdateViewStates(isWorking, isReady);
            UpdateSpawnCountLabel();

            if (isWorking)
            {
                UpdateProgress();
                return;
            }

            if (!_inputCell.IsEmpty())
            {
                _container.ProgressBarState.State = 1;
                return;
            }

            ResetProgressVisual();
        }

        // PORTED_RVA: 0x4873c88
        private void UpdateViewStates(bool isWorking, bool isReady)
        {
            if (_container.MainState != null)
            {
                int state;
                if (isReady)
                {
                    state = 2;
                }
                else if (isWorking)
                {
                    state = 1;
                }
                else
                {
                    state = _inputCell.IsEmpty() ? 0 : 1;
                }

                _container.MainState.State = state;
            }

            if (_container.StateDescriptionLabel != null)
            {
                string term;
                if (_animalFarmWorkbench.GetSpawnedCount() >= _animalFarmWorkbench.SpawnLimit)
                {
                    term = _description.LimitReachedTerm;
                }
                else if (isReady)
                {
                    term = _description.ReadyDescriptionTerm;
                }
                else if (isWorking)
                {
                    term = _description.WorkingDescriptionTerm;
                }
                else
                {
                    term = _description.WaitingDescriptionTerm;
                }

                _container.StateDescriptionLabel.SetText(LocalizationManager.GetTranslation(term));
            }
        }

        // PORTED_RVA: 0x487389c
        private void UpdateSpawnCountLabel()
        {
            if (_container.SpawnCountLabel == null)
            {
                return;
            }

            int count = _animalFarmWorkbench.GetSpawnedCount();
            int limit = _animalFarmWorkbench.SpawnLimit;
            string translated = LocalizationManager.GetTranslation(_description.SpawnCountTerm);
            string format = string.IsNullOrEmpty(translated) ? "{0}/{1}" : translated;
            _container.SpawnCountLabel.SetText(string.Format(format, count, limit));
        }

        // PORTED_RVA: 0x48737f4
        private async void UpdateProgress()
        {
            if (_container.ProgressBar != null)
            {
                _container.ProgressBarState.State = 2;
                float value = (float)_workbench.GetClampProgress();
                if (!Mathf.Approximately(_barValue, value))
                {
                    _container.ProgressBar.fillAmount = value;
                    _barValue = value;
                }
            }

            if (_container.ProgressBarAmountLabel != null)
            {
                double elapsed = MathHelper.Clamp(_workbench.GetInverseProgress() + 1d, 0d, double.MaxValue);
                double time = Math.Min(elapsed, _workbench.GetRecipeTime());
                _container.ProgressBarAmountLabel.text = TextHelper.ParsTime(time, false);
            }

            WorkbenchSkipAvailabilityData skipData = await _skipButtonsHandler.UpdateAsync();
            if (_container.PriceEnabledState != null)
            {
                _container.PriceEnabledState.State = skipData.FreeSkipAvailable ? 0 : 1;
            }

            if (!skipData.FreeSkipAvailable && _container.SkipAmountLabel != null)
            {
                _container.SkipAmountLabel.text = _workbench.SkipPriceAmount().ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x4873f28
        private void ResetProgressVisual()
        {
            if (_container.ProgressBar != null)
            {
                _container.ProgressBar.fillAmount = 0f;
            }

            if (_container.ProgressBarAmountLabel != null)
            {
                _container.ProgressBarAmountLabel.SetText(string.Empty);
            }
        }

        // PORTED_RVA: 0x487401c
        private void OnCurrentDragBegin(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            UpdateInputDropPreview(newItem);
        }

        // PORTED_RVA: 0x48741f4
        private void OnCurrentDragEnd(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            ResetInputDropPreview();
        }

        // PORTED_RVA: 0x4874024
        private void UpdateInputDropPreview(IInventoryCell draggedCell)
        {
            ResetInputDropPreview();
            if (_container == null || _container.InputCell == null || draggedCell == null || draggedCell.IsEmpty())
            {
                return;
            }

            if (CanAcceptDraggedStack(draggedCell.Stack))
            {
                _container.InputCell.SetHighlight();
            }
            else
            {
                SetInputCrossState(true);
            }
        }

        // PORTED_RVA: 0x48741f8
        private bool CanAcceptDraggedStack(IInventoryStack stack)
        {
            if (stack == null || _animalFarmWorkbench == null)
            {
                return false;
            }

            return _animalFarmWorkbench.GetMaxAmountToAdd(stack, stack.GetAmount()) > 0;
        }

        // PORTED_RVA: 0x4872c5c
        private void ResetInputDropPreview()
        {
            if (_container == null || _container.InputCell == null)
            {
                return;
            }

            _container.InputCell.ResetHighlight();
            SetInputCrossState(false);
        }

        // PORTED_RVA: 0x48742c4
        private void SetInputCrossState(bool state)
        {
            StateGameObject crossState = _container != null && _container.InputCell != null && _container.InputCell.Container != null
                ? _container.InputCell.Container.CrossIconState
                : null;
            if (crossState != null)
            {
                crossState.State = state ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x486ce34
        protected void ConsumeInputCellAmount(int consumeAmount)
        {
            ConsumeInputCellAmount(_inputCell, consumeAmount);
        }

        // PORTED_RVA: 0x487438c
        private static void ConsumeInputCellAmount(IInventoryCell cell, int consumeAmount)
        {
            if (cell == null || consumeAmount <= 0 || cell.IsEmpty())
            {
                return;
            }

            IInventoryStack stack = cell.Stack;
            if (stack == null)
            {
                return;
            }

            if (stack.GetAmount() - consumeAmount < 1)
            {
                cell.Clear();
            }
            else
            {
                stack.ChangeAmount(-consumeAmount);
            }
        }

        // PORTED_RVA: 0x486ce3c
        protected void ShowNotification(string term)
        {
            if (_container == null || string.IsNullOrEmpty(term))
            {
                return;
            }

            if (_container.NotificationLabel != null)
            {
                _container.NotificationLabel.SetText(LocalizationManager.GetTranslation(term));
            }

            _container.NotificationGo.SetSafeActive(true);
            _container.NotificationAnimation.Play();
        }

        // PORTED_RVA: 0x486cfc4
        protected AnimalFarmDialogBase()
        {
        }
    }
}

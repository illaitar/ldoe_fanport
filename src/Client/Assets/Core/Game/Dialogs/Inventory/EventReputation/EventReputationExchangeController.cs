// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventReputation.EventReputationExchangeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.EventNpcReputation;
using Assets.Core.Game.Dialogs.Inventory.Exchange;
using Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Models.Model.GlobalTimers;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.EventReputation
{
    public class EventReputationExchangeController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly InventoryUiController _inventoryUiController;
        private readonly EventReputationDialogViewDescription _viewDescription;
        private readonly EventReputationExchangeContainer _container;
        private readonly IGlobalTimer _globalTimer;
        private List<StackForExchange> _firstRowStacks;
        private List<StackForExchange> _secondRowStacks;
        private readonly IResource _lastLocationResetTsResourceId;
        private readonly List<IInventories> _attachedInventories = new List<IInventories>();

        // PORTED_RVA: 0x50d6660
        public EventReputationExchangeController(
            GameManager manager,
            InventoryUiController inventoryUiController,
            EventReputationDialogViewDescription viewDescription,
            EventReputationExchangeContainer container)
        {
            _manager = manager;
            _inventoryUiController = inventoryUiController;
            _viewDescription = viewDescription;
            _container = container;
            _globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[_viewDescription.GlobalTimerId];
            _lastLocationResetTsResourceId = _manager.LocationsManager.Current.LocationModel.Resources.Get<IResource>(_viewDescription.LastLocationResetTsResourceId);
        }

        // PORTED_RVA: 0x50d6eac
        protected override void OnActivate()
        {
            CreateStacksForExchange();
            _container.ExchangePanelController.Init(
                _manager,
                _inventoryUiController,
                _viewDescription.ExchangeGroupId,
                _firstRowStacks,
                _secondRowStacks);
            TryToResetLimits();
            UpdateTimer();
            AddInventories();
            UpdateAutofillButton();
            Attach();
        }

        // PORTED_RVA: 0x50d83ac
        protected override void OnDeactivate()
        {
            Detach();
            _container.ExchangePanelController.Dispose();
        }

        // PORTED_RVA: 0x50d7fa0
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnTick;
            _container.ExchangePanelController.CellExchanged += OnCellExchanged;
            _manager.EntityContext.GlobalTimersModelView.AddCompletionCallback(_globalTimer.Id, OnGlobalTimerComplete);
            _container.AutofillButton.onClick.AddListener(OnAutofillClick);
            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged += OnInventoryChanged;
            }
        }

        // PORTED_RVA: 0x50d83dc
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
            _container.ExchangePanelController.CellExchanged -= OnCellExchanged;
            _manager.EntityContext.GlobalTimersModelView.RemoveCompletionCallback(_globalTimer.Id, OnGlobalTimerComplete);
            _container.AutofillButton.onClick.RemoveListener(OnAutofillClick);
            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }
            _attachedInventories.Clear();
        }

        // PORTED_RVA: 0x50d7704
        private void AddInventories()
        {
            foreach (CommonInventoriesContext context in _viewDescription.InventoriesGetter.GetInventories(_manager.Player))
            {
                if (context.Inventories != null)
                {
                    _attachedInventories.Add(context.Inventories);
                }
            }
        }

        // PORTED_RVA: 0x50d6f14
        private void CreateStacksForExchange()
        {
            _firstRowStacks = new List<StackForExchange>(_viewDescription.FirstRowStacks.Count);
            foreach (StackForExchangeDescription description in _viewDescription.FirstRowStacks)
            {
                _firstRowStacks.Add(new StackForExchange(_manager.LocationsManager.Current.LocationModel.Resources, description));
            }
            if (_viewDescription.SecondRowStacks != null)
            {
                _secondRowStacks = new List<StackForExchange>(_viewDescription.SecondRowStacks.Count);
                foreach (StackForExchangeDescription description in _viewDescription.SecondRowStacks)
                {
                    _secondRowStacks.Add(new StackForExchange(_manager.LocationsManager.Current.LocationModel.Resources, description));
                }
            }
        }

        // PORTED_RVA: 0x50d739c
        private void TryToResetLimits()
        {
            TimeSpan lastReset = TimeSpan.FromSeconds(_lastLocationResetTsResourceId.GetAmount());
            if (_globalTimer.GetEndOfPeriodByRelativeTs(lastReset).TotalSeconds < _manager.TsNow.Now)
            {
                ResetLimits();
            }
        }

        // PORTED_RVA: 0x50d8b84
        private void OnGlobalTimerComplete()
        {
            ResetLimits();
        }

        // PORTED_RVA: 0x50d8820
        private void ResetLimits()
        {
            _lastLocationResetTsResourceId.SetAmount(_manager.TsNow.Now);
            foreach (StackForExchange stack in _firstRowStacks)
            {
                if (!stack.IsUnlimited && stack.MaxAmountResource != null)
                {
                    stack.MaxAmountResource.SetAmount(0);
                }
            }
            foreach (StackForExchange stack in _secondRowStacks)
            {
                if (!stack.IsUnlimited && stack.MaxAmountResource != null)
                {
                    stack.MaxAmountResource.SetAmount(0);
                }
            }
            _container.ExchangePanelController.ReInitLimits();
        }

        // PORTED_RVA: 0x50d8b88
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateAutofillButton();
        }

        // PORTED_RVA: 0x50d7ab4
        private void UpdateAutofillButton()
        {
            bool interactable = false;
            foreach (IInventories inventories in _attachedInventories)
            {
                foreach (StackForExchange stack in _firstRowStacks)
                {
                    if ((stack.MaxAmountResource == null || stack.MaxAmountResource.GetAmount() < stack.MaxAmountResource.Maximum)
                        && inventories.Contains(stack.StackId))
                    {
                        interactable = true;
                    }
                }
                if (_secondRowStacks != null)
                {
                    foreach (StackForExchange stack in _secondRowStacks)
                    {
                        if ((stack.MaxAmountResource == null || stack.MaxAmountResource.GetAmount() < stack.MaxAmountResource.Maximum)
                            && inventories.Contains(stack.StackId))
                        {
                            interactable = true;
                        }
                    }
                }
            }
            _container.AutofillButton.interactable = interactable;
        }

        // PORTED_RVA: 0x50d8b8c
        private async void OnAutofillClick()
        {
            if (LdoePlayerPrefs.GetInt("autofilling_reputation_notify", 0) == 0)
            {
                CancellationToken cancellationToken = _container.destroyCancellationToken;
                WarningWithCheckboxDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<WarningWithCheckboxDialog>("event_reputation_autofill_notify");
                await AsyncExtensions.WaitForConditionAsync(() => !dialog.IsShow && !dialog.IsShowComplete);
                if (cancellationToken.IsCancellationRequested)
                {
                    return;
                }
                dialog.SetupParams(new Dictionary<string, object>
                {
                    { "description", _viewDescription.WarningDescriptionId }
                });
                dialog.Show();
                (bool confirm, bool dontShowAgain) = await dialog.WaitAnswerWithAdditionalResult();
                if (cancellationToken.IsCancellationRequested || !confirm)
                {
                    return;
                }
                if (dontShowAgain)
                {
                    LdoePlayerPrefs.SetInt("autofilling_reputation_notify", 1);
                }
                ExchangeInventoryStacks();
            }
            else
            {
                ExchangeInventoryStacks();
            }
            UpdateAutofillButton();
        }

        // PORTED_RVA: 0x50d8c34
        private void ExchangeInventoryStacks()
        {
            foreach (CommonInventoriesContext context in _viewDescription.InventoriesGetter.GetInventories(_manager.Player))
            {
                IInventories inventories = context.Inventories;
                foreach (StackForExchange stack in _firstRowStacks)
                {
                    if (inventories != null)
                    {
                        foreach (IInventoryCell cell in inventories.Cells)
                        {
                            if (!cell.IsEmpty() && cell.Stack.Id.Equals(stack.StackId))
                            {
                                if (stack.IsUnlimited)
                                {
                                    _container.ExchangePanelController.PlayEmptyFillAnimation(cell);
                                }
                                ExchangeStack(cell, stack.MaxAmountResource);
                            }
                        }
                    }
                }
                if (_secondRowStacks == null)
                {
                    break;
                }
                foreach (StackForExchange stack in _secondRowStacks)
                {
                    if (inventories != null)
                    {
                        foreach (IInventoryCell cell in inventories.Cells)
                        {
                            if (!cell.IsEmpty() && cell.Stack.Id.Equals(stack.StackId))
                            {
                                if (stack.IsUnlimited)
                                {
                                    _container.ExchangePanelController.PlayEmptyFillAnimation(cell);
                                }
                                ExchangeStack(cell, stack.MaxAmountResource);
                            }
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x50da0ac
        private void OnTick()
        {
            UpdateTimer();
        }

        // PORTED_RVA: 0x50d75bc
        private void UpdateTimer()
        {
            (_, TimeSpan remaining) = _globalTimer.GetActivityInfo();
            _container.Timer.text = TextHelper.ParsTime(remaining.TotalSeconds);
        }

        // PORTED_RVA: 0x50da0b0
        private void OnCellExchanged(IInventoryCell cell, LimitedResource maxResource)
        {
            ExchangeStack(cell, maxResource);
        }

        // PORTED_RVA: 0x50d9a90
        private void ExchangeStack(IInventoryCell cell, LimitedResource maxResource)
        {
            string stackId = cell.Stack.GetDescription().Id;
            int oldAmount = cell.Stack.GetAmount();
            int maxItems = maxResource == null ? oldAmount : (int)(maxResource.Maximum - maxResource.GetAmount());
            if (maxItems < 1)
            {
                return;
            }
            double gained = _manager.References.StackToResourceExchanges[_viewDescription.ExchangeGroupId][stackId].Make(_manager.Player, cell, maxItems);
            int newAmount = cell.IsEmpty() ? 0 : cell.Stack.GetAmount();
            Dictionary<string, object> additional = new Dictionary<string, object>
            {
                { "sublabel_3", BattlePassHelper.GetCurrentSeasonNumber(_manager.Player) }
            };
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _viewDescription.AnalyticsCategory,
                "exchange",
                stackId,
                oldAmount - newAmount,
                gained.ToString(CultureInfo.InvariantCulture),
                additional);
            if (maxResource != null)
            {
                maxResource.AddAmount(oldAmount - newAmount);
            }
        }
    }
}

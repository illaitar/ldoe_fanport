// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeController
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicExchangeController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicExchangeContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription _viewDescription;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.Resources.IExperienceResource _experience;
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _pointsAmount;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> _selection;
        private global::Assets.Core.Models.Resources.IResource _lastLocationResetTsResourceId;
        private global::Models.Model.GlobalTimers.IGlobalTimer _globalTimer;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange> _firstRowStacks;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange> _secondRowStacks;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange> _thirdRowStacks;

        // PORTED_RVA: 0x50b38f8
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription viewDescription, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> selection)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _selection = selection;
            _viewDescription = viewDescription;
            _transportModel = _manager.Player.Transport.Get<global::Assets.Core.Models.Transport.TransportModel>(_viewDescription.TransportId);
            _pointsAmount = _manager.References.Amounts[_transportModel.Perks.Descriptions.PointsAmountId].Amount;
            _experience = _transportModel.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>(_viewDescription.ResourceId);
            var resetResources = _viewDescription.LimitsSource == "transport"
                ? _transportModel.Resources
                : _manager.LocationsManager.Current.Resources;
            _lastLocationResetTsResourceId = resetResources.Get<global::Assets.Core.Models.Resources.IResource>(_viewDescription.LastLocationResetTsResourceId);
            _globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[_viewDescription.GlobalTimerId];

            _firstRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange>(_viewDescription.FirstRowStacks.Count);
            foreach (var stackDescr in _viewDescription.FirstRowStacks)
            {
                _firstRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange(resetResources, stackDescr));
            }

            if (_viewDescription.SecondRowStacks != null)
            {
                _secondRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange>(_viewDescription.SecondRowStacks.Count);
                foreach (var stackDescr in _viewDescription.SecondRowStacks)
                {
                    _secondRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange(resetResources, stackDescr));
                }
            }

            if (_viewDescription.ThirdRowStacks != null)
            {
                _thirdRowStacks = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange>(_viewDescription.ThirdRowStacks.Count);
                foreach (var stackDescr in _viewDescription.ThirdRowStacks)
                {
                    _thirdRowStacks.Add(new global::Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange(resetResources, stackDescr));
                }
            }

            Container.ExchangePanelController.Init(_manager, inventoryUiController, _viewDescription.ExchangeId, _firstRowStacks, _secondRowStacks, _thirdRowStacks);
            UpdateTimer();
            UpdateView();
            Attach();
            CallInited();
        }

        // PORTED_RVA: 0x50b48d4
        private void OnUpgrade()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _selection.Item = global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicPerks;
        }

        // PORTED_RVA: 0x50b4958
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> self, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState oldItem, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState newItem)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.Root, newItem == global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicExchange);
            if (newItem == global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicExchange)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x50b49a8
        private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldValue, int newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50b49ac
        private void OnLastLocationResetTsResourceIdChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            Container.ExchangePanelController.ReInitLimits();
        }

        // PORTED_RVA: 0x50b449c
        private void UpdateView()
        {
            Container.Upgrade.interactable = _pointsAmount.Generate(_manager.Player) > 0d;
        }

        // PORTED_RVA: 0x50b49d0
        private void OnTick()
        {
            UpdateTimer();
        }

        // PORTED_RVA: 0x50b4354
        private void UpdateTimer()
        {
            Container.Timer.text = global::Utils.TextHelper.ParsTime(_globalTimer.GetActivityInfo().Item2.TotalSeconds, false);
        }

        // PORTED_RVA: 0x50b49d4
        private void OnCellExchanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.Resources.LimitedResource maxResource)
        {
            string stackId = cell.Stack.GetDescription().Id;
            int stackAmount = cell.Stack.GetAmount();
            int maxItems = stackAmount;
            if (maxResource != null)
            {
                maxItems = (int)((double)(float)maxResource.Maximum - maxResource.GetAmount());
            }
            if (maxItems <= 0)
            {
                return;
            }
            double madeAmount = _manager.References.StackToResourceExchanges[_viewDescription.ExchangeId][stackId].Make(_transportModel, cell, maxItems);
            if (_manager.References.InventoryStacks[stackId].Tags.Contains("transport_fuel"))
            {
                _manager.AnalyticsManager.SendGasolineUseOnMechanic(global::System.Math.Min(maxItems, stackAmount));
            }
            int afterAmount = cell.IsEmpty() ? 0 : cell.Stack.GetAmount();
            var additionalFields = new global::System.Collections.Generic.Dictionary<string, object>();
            additionalFields.Add("value_2", (_transportModel.TransportLevelIndex + 1).ToString());
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _viewDescription.AnalyticsCategory,
                "exchange_level_up",
                stackId,
                stackAmount - afterAmount,
                madeAmount.ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                additionalFields);
            if (maxResource != null)
            {
                maxResource.AddAmount(stackAmount - afterAmount);
            }
        }

        // PORTED_RVA: 0x50b457c
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnTick;
            _selection.Selected += OnSelected;
            _experience.LevelChanged += OnLevelChanged;
            Container.ExchangePanelController.CellExchanged += OnCellExchanged;
            Container.Upgrade.onClick.AddListener(OnUpgrade);
            _lastLocationResetTsResourceId.AmountChanged += OnLastLocationResetTsResourceIdChanged;
        }

        // PORTED_RVA: 0x50b509c
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
            _selection.Selected -= OnSelected;
            _experience.LevelChanged -= OnLevelChanged;
            Container.ExchangePanelController.CellExchanged -= OnCellExchanged;
            Container.Upgrade.onClick.RemoveListener(OnUpgrade);
            _lastLocationResetTsResourceId.AmountChanged -= OnLastLocationResetTsResourceIdChanged;
        }

        // PORTED_RVA: 0x50b53fc
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            Container.ExchangePanelController.Dispose();
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50b5468
        public MechanicExchangeController()
        {
        }
    }
}

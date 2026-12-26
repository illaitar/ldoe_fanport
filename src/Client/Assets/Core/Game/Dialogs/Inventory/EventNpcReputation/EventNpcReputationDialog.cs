// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcReputationDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private const string TimerTerm = "season_05_summon_boss_panel_refresh_label";
        private EventNpcReputationContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private EventNpcReputationViewDescription _viewDescription;
        private IAmount _timeAmount;
        private double _remainingTime;
        private string _timePrefix;
        private string _returnLaterText;

        // PORTED_RVA: 0x50dde08
        public override string DialogId => "event_npc_reputation";

        // PORTED_RVA: 0x50dde48
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50dde60
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50dde64
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<EventNpcReputationContainer>("event_npc_reputation");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _viewDescription = new EventNpcReputationViewDescription(Manager.References.ContentViews[GetParam<string>("content_view")].ParamsNode);
            _timePrefix = LocalizationManager.GetTermTranslation(TimerTerm) + " ";
            if (!string.IsNullOrEmpty(_viewDescription.ReturnLaterTerm))
            {
                _returnLaterText = LocalizationManager.GetTermTranslation(_viewDescription.ReturnLaterTerm);
            }
            _timeAmount = Manager.References.Amounts[_viewDescription.TimeAmountId].Amount;
            _container.Message.text = LocalizationManager.GetTermTranslation(_viewDescription.Message);
            _container.Image.sprite = Manager.LoadManager.GetSprite(_viewDescription.Image);
            _remainingTime = _timeAmount.Generate(Player);
            UpdateTimer();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50def10
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            SceneController.SetEnableFog(true);
            InnerDispose();
        }

        // PORTED_RVA: 0x50deba8
        private void UpdateTimer()
        {
            _remainingTime -= 1.0;
            if (_remainingTime <= 0.0)
            {
                if (!_viewDescription.UpdateTimerOnComplete)
                {
                    _container.Timer.text = _returnLaterText;
                    return;
                }
                _remainingTime = _timeAmount.Generate(Player);
                UpdateView();
            }
            _container.Timer.text = _timePrefix + TextHelper.ParsTime(Math.Max(_remainingTime, 0.0));
        }

        // PORTED_RVA: 0x50ded64
        private void UpdateView()
        {
            _container.EventNpcExchange.Dispose();
            _container.EventNpcExchange.Init(Manager, InventoryUiController, _viewDescription);
        }

        // PORTED_RVA: 0x50df130
        private void OnCloseDialog()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50df138
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50dedb0
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.EventNpcExchange.CloseDialog += OnCloseDialog;
            Manager.ModelView.SecondsRate.OnTick += UpdateTimer;
        }

        // PORTED_RVA: 0x50df140
        private void Detach()
        {
            Manager.ModelView.SecondsRate.OnTick -= UpdateTimer;
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_container != null)
            {
                _container.EventNpcExchange.CloseDialog -= OnCloseDialog;
            }
        }

        // PORTED_RVA: 0x50df05c
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            _buttonsHandler = null;
            if (_container != null)
            {
                _container.EventNpcExchange.Dispose();
                _container = null;
            }
        }

        // PORTED_RVA: 0x50df2ec
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50df2f0
        public EventNpcReputationDialog()
        {
        }
    }
}

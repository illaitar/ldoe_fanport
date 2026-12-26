// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventReputation.EventReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Game.Dialogs.Inventory.EventNpcReputation;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EventReputation
{
    public class EventReputationDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private EventReputationDialogContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private EventReputationDialogViewDescription _viewDescription;
        private EventReputationExchangeController _exchangeController;
        private IEventCalendarItemModel _model;

        // PORTED_RVA: 0x50d52fc
        public override string DialogId => "event_reputation_dialog";

        // PORTED_RVA: 0x50d533c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50d5340
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50d5344
        private void InnerDispose()
        {
            Detach();
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }
            if (_exchangeController != null)
            {
                _exchangeController.Deactivate();
            }
            _buttonsHandler = null;
            if (_container != null)
            {
                _container.AnimatedExperienceBar.Dispose();
                _container = null;
            }
        }

        // PORTED_RVA: 0x50d55a0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<EventReputationDialogContainer>("event_reputation_dialog");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            string descriptionId = GetParam<string>("description_id");
            IDictionary<string, object> descrNode = DialogDescription.ParamsNode.GetNode("description").GetNode(descriptionId);
            _viewDescription = new EventReputationDialogViewDescription(descrNode);
            IExperienceResource experience = Manager.Player.Resources.Get<IExperienceResource>(_viewDescription.ResourceId);
            _container.AnimatedExperienceBar.Init(experience, _viewDescription.LevelsDescription, _viewDescription.DefaultLevelDescription);
            _exchangeController = new EventReputationExchangeController(Manager, InventoryUiController, _viewDescription, _container.EventReputationExchangeContainer);
            _exchangeController.Activate();
            Manager.Player.EventCalendarModel.TryGetModel(_viewDescription.CalendarModelId, out _model);
            Manager.AnalyticsManager.CustomTrack(true, true, _viewDescription.AnalyticsCategory, "window_open", DialogId);
            UpdateMessage();
            Attach();
        }

        // PORTED_RVA: 0x50d6b4c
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

        // PORTED_RVA: 0x50d69d8
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            if (_model != null)
            {
                _model.Changed += OnCalendarModelChanged;
            }
        }

        // PORTED_RVA: 0x50d5428
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_model != null)
            {
                _model.Changed -= OnCalendarModelChanged;
            }
        }

        // PORTED_RVA: 0x50d6c98
        private void OnCalendarModelChanged(IEventCalendarItemModel _)
        {
            if (!_model.IsActive())
            {
                CloseDialog();
                ShowEndEventNotify();
            }
        }

        // PORTED_RVA: 0x50d6d60
        private void ShowEndEventNotify()
        {
            CustomNotifyDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("event_notify_dialog");
            dialog.Setup(_viewDescription.ExpiredNotifyContentId);
            dialog.Show();
        }

        // PORTED_RVA: 0x50d68d0
        private void UpdateMessage()
        {
            string message = LocalizationManager.GetTermTranslation(_viewDescription.Message);
            string npcName = LocalizationManager.GetTermTranslation(_viewDescription.NpcName);
            Sprite sprite = Manager.LoadManager.GetSprite(_viewDescription.Image);
            _container.ExchangeBubble.Draw(sprite, npcName, message);
        }

        // PORTED_RVA: 0x50d6e14
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50d6e2c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50d6e34
        public EventReputationDialog()
        {
        }
    }
}

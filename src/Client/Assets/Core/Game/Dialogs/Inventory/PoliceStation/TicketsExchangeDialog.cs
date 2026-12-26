// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsExchangeDialog
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class TicketsExchangeDialog : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsExchangeDialogContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription> _selection;
        private global::Assets.Core.Models.Content.ContentView _contentView;

        // PORTED_RVA: 0x50b1a44
        public override string DialogId => "items_exchange";

        // PORTED_RVA: 0x50b1a84
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50b1a9c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50b1aa0
        protected override void OnShow()
        {
            _contentView = Manager.References.ContentViews[GetParam<string>("content_view", null)];
            var ticketsView = new global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsViewDescription(_contentView.ParamsNode);
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketsExchangeDialogContainer>(ticketsView.PanelId);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.Root, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.InventoryUiGo, true);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(InventoryUiController.Container.BackpackSlotsController.Container.Root, true);
            DialogsController.SceneController.SetEnableFog(false);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.ExchangeButton.onClick.AddListener(OnExchangeButtonClick);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _container.TitleLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(_contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(_contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
            string npcIcon = global::Extensions.RawNodeExtension.GetString(_contentView.ParamsNode, "npc_icon", string.Empty);
            _container.NpcIcon.sprite = Manager.LoadManager.GetSprite(npcIcon);
            _container.NpcIcon.SetNativeSize();
            _container.DescriptionLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(_contentView.Description);
            _selection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription>();
            _selection.Selected += SelectionOnSelected;
            int i = 0;
            while (i < ticketsView.Tickets.Count)
            {
                _container.Tickets[i].Init(Manager, _selection, ticketsView.Tickets[i]);
                i++;
            }
            while (i < _container.Tickets.Count)
            {
                _container.Tickets[i].Dispose();
                i++;
            }
            _container.Tickets[0].SetSelected();
        }

        // PORTED_RVA: 0x50b21cc
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50b2680
        private void OnExchangeButtonClick()
        {
            var action = _selection.Item;
            if (action != null && action.Check(Player))
            {
                _selection.Item.Make(Player);
                UpdateExchangeButton(_selection.Item);
                Manager.SoundManager.PlaySound(_contentView.Sound);
            }
        }

        // PORTED_RVA: 0x50b28e0
        private void SelectionOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription> self, global::Assets.Core.Models.Actions.IActionDescription oldItem, global::Assets.Core.Models.Actions.IActionDescription newItem)
        {
            UpdateExchangeButton(newItem);
        }

        // PORTED_RVA: 0x50b2810
        private void UpdateExchangeButton(global::Assets.Core.Models.Actions.IActionDescription action)
        {
            _container.ExchangeButton.interactable = action.Check(Player);
        }

        // PORTED_RVA: 0x50b28e8
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50b2370
        private void InnerDispose()
        {
            StopAllCoroutines();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_selection != null)
            {
                _selection.Selected -= SelectionOnSelected;
            }
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
            if (_container != null)
            {
                _container.ExchangeButton.onClick.RemoveListener(OnExchangeButtonClick);
                foreach (var ticket in _container.Tickets)
                {
                    ticket.Dispose();
                }
                _container = null;
            }
        }

        // PORTED_RVA: 0x50b28f0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50b28f4
        public TicketsExchangeDialog()
        {
        }
    }
}

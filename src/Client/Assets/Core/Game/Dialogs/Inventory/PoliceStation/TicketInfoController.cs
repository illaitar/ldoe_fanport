// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketInfoController
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class TicketInfoController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image ItemIcon;
        public global::UnityEngine.UI.Image PriceIcon;
        public global::UnityEngine.UI.Image SelectionIcon;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText PriceAmount;
        public global::TMPro.CustomText RewardAmount;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Button Button;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Actions.IActionDescription _action;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription> _selection;
        private global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.IPriceObserver _priceObserver;

        // PORTED_RVA: 0x50b0cac
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription> selection, global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.TicketViewDescription view)
        {
            _manager = manager;
            _selection = selection;
            _selection.Selected += OnSelected;
            Button.onClick.AddListener(OnSelect);
            _action = _manager.References.Actions[view.ActionId];
            ItemIcon.sprite = _manager.LoadManager.GetSprite(view.Icon);
            ItemIcon.SetNativeSize();
            PriceIcon.sprite = _manager.LoadManager.GetSprite(view.PriceIcon);
            PriceAmount.text = view.PriceAmount;
            if (RewardAmount != null)
            {
                RewardAmount.text = view.RewardAmount;
            }
            _priceObserver = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.IPriceObserver>(
                _action.Price.Type,
                new object[] { _manager.Player, _action.Price });
            _priceObserver.Completed += PriceObserverOnCompleted;
            _priceObserver.Incompleted += PriceObserverOnIncompleted;
            _priceObserver.Attach();
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, true);
            UpdatePrice();
            CallInited();
        }

        // PORTED_RVA: 0x50b14f8
        private void PriceObserverOnIncompleted(global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.IPriceObserver observer)
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x50b14fc
        private void PriceObserverOnCompleted(global::Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.IPriceObserver observer)
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x50b1388
        private void UpdatePrice()
        {
            float c = _action.Price.Check(_manager.Player, null, 1) ? 1f : 0.5f;
            PriceAmount.color = new global::UnityEngine.Color(1f, c, c, 1f);
        }

        // PORTED_RVA: 0x50b1500
        public void SetSelected()
        {
            _selection.Item = _action;
        }

        // PORTED_RVA: 0x50b1504
        private void OnSelect()
        {
            _selection.Item = _action;
        }

        // PORTED_RVA: 0x50b1558
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.Actions.IActionDescription> self, global::Assets.Core.Models.Actions.IActionDescription olditem, global::Assets.Core.Models.Actions.IActionDescription newitem)
        {
            SelectionIcon.enabled = _action == newitem;
        }

        // PORTED_RVA: 0x50b1580
        public override void Dispose()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, false);
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
            Button.onClick.RemoveListener(OnSelect);
            if (_priceObserver != null)
            {
                _priceObserver.Completed -= PriceObserverOnCompleted;
                _priceObserver.Incompleted -= PriceObserverOnIncompleted;
                _priceObserver.Detach();
                _priceObserver = null;
            }
        }

        // PORTED_RVA: 0x50b1898
        public TicketInfoController()
        {
        }
    }
}

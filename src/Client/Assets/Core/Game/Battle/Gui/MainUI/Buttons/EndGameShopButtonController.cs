// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.EndGameShopButtonController
using Extensions;
using Assets.Core.Game.Dialogs.Store.EndGame;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Users;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class EndGameShopButtonController : UiPushButtonController
    {
        private const string ShopId = "end_game_shop";

        [SerializeField]
        private EndGameShopButtonContainer _container;
        private EndGameShop _shop;
        private EndGameShopDescription _shopDescription;
        private EndGameShopNewItemsTracker _newItems;

        // PORTED_RVA: 0x4d065bc
        public override string InputActionId => "General/EndGameShop";

        // PORTED_RVA: 0x4d0674c
        public override string KeyId => "end_game_shop_button";

        // PORTED_RVA: 0x4d065fc
        protected override void OnDown(PointerEventData eventData)
        {
            base.OnDown(eventData);
            if (eventData == null)
            {
                OnClick();
            }
        }

        // PORTED_RVA: 0x4d0678c
        protected override void OnInit()
        {
            _shop = (EndGameShop)Manager.Player.PlayerShops.GetShop(ShopId);
            _shopDescription = (EndGameShopDescription)Manager.References.PlayerShops[ShopId];
            _container = (EndGameShopButtonContainer)Container;
            _newItems = new EndGameShopNewItemsTracker(ShopId, _shopDescription.Version);
            UpdateNotify();
            Attach();
        }

        // PORTED_RVA: 0x4d06b30
        private void OnSnapshotSaved(string prefsKey)
        {
            if (this == null || _container == null || _container.NotifyGo == null)
            {
                EndGameShopNewItemsTracker.SnapshotSaved -= OnSnapshotSaved;
                return;
            }

            if (prefsKey == _newItems.PrefsKey)
            {
                UpdateNotify();
            }
        }

        // PORTED_RVA: 0x4d06c88
        private void OnDestroy()
        {
            EndGameShopNewItemsTracker.SnapshotSaved -= OnSnapshotSaved;
        }

        // PORTED_RVA: 0x4d06654
        private void OnClick()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("end_game_shop_dialog"));
        }

        // PORTED_RVA: 0x4d069fc
        private void UpdateNotify()
        {
            _container.NotifyGo.SetSafeActive(_newItems.HasUnseenItems(_shopDescription, _shop));
        }

        // PORTED_RVA: 0x4d06a40
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            EndGameShopNewItemsTracker.SnapshotSaved += OnSnapshotSaved;
        }

        // PORTED_RVA: 0x4d06d08
        private void Detach()
        {
            _container.Button.onClick.RemoveListener(OnClick);
            EndGameShopNewItemsTracker.SnapshotSaved -= OnSnapshotSaved;
        }

        // PORTED_RVA: 0x4d06df8
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4d06dfc
        public EndGameShopButtonController()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxExpiringCouponItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Controllers.Gacha;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Content;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxExpiringCouponItemLogic : InboxItemLogic<ShopInboxExpiringCouponItem>
    {
        public enum ServerResourceStatus
        {
            Empty = 0,
            Await = 1,
            Received = 2,
        }

        private IServerCommandModel _commandModel;
        private IResource _gettingServerResourceStatus;
        private ShopGachaViewDescription _itemViewDescription;
        private ShopInboxItemDescription _itemDescription;
        private ShopMultipleBuyDialogFlowController _multipleBuyDialogFlowController;

        // PORTED_RVA: 0x4962dfc
        public InboxExpiringCouponItemLogic(GameManager gameManager, ShopInboxExpiringCouponItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
            _itemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
        }

        // PORTED_RVA: 0x4962ed4
        protected override void OnDraw()
        {
            InventoryStackView stackView = _gameManager.References.InventoryStackViews[_itemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(stackView.Sprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.Term = stackView.Name;
            _itemContainer.ButtonLocalize.Term = stackView.UseBehaviourButtonTextLabel.GetLabel(_gameManager.Player);
        }

        // PORTED_RVA: 0x496308c
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4963114
        protected override void OnOpenDialog()
        {
            ContentView contentView = _gameManager.References.ContentViews["inbox_expiring_coupon_item_logic"];
            string packId = contentView.ParamsNode.GetNode("pack_ids").GetString(_itemDescription.Id, string.Empty);
            ShopPackViewDescription packViewDescription = (ShopPackViewDescription)_gameManager.References.ShopPacks[packId];
            CompositePayment compositePayment = (CompositePayment)FactoryManager.Factory.Build<IPayment>(packViewDescription.PaymentDescription.Type, _gameManager, packViewDescription.PaymentDescription);
            compositePayment.Init();
            if (_multipleBuyDialogFlowController == null)
            {
                _multipleBuyDialogFlowController = new ShopMultipleBuyDialogFlowController(_gameManager);
            }
            _multipleBuyDialogFlowController.Show(packViewDescription, compositePayment.Payments);
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxFullHeightGachaItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopGacha;
using Assets.Core.Models.Shop.ShopInboxItem;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxFullHeightGachaItemLogic : InboxItemLogic<ShopInboxFullHeightGachaItem>
    {
        // PORTED_RVA: 0x4963a24
        public InboxFullHeightGachaItemLogic(GameManager manager, ShopInboxFullHeightGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x4963a94
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ShopDotaGachaViewDescription gachaViewDescription = _gameManager.References.ShopDotaGachasViewDescriptions[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(gachaViewDescription.InboxSprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(gachaViewDescription.Name);
        }

        // PORTED_RVA: 0x4963bf4
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4963c7c
        protected override void OnOpenDialog()
        {
            IShopDotaGachaControllerProvider dataProvider = CreateDataProvider(_inboxItem.Description.StackId);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("gacha_id", _inboxItem.Description.StackId);
            dialogParams.Add("category", "inbox");
            dialogParams.Add("data_provider", dataProvider);
            dialogParams.Add("stay_on_prev_scroll_pos", true);
            _gameManager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop_full_height_gacha", dialogParams);
        }

        // PORTED_RVA: 0x4963e60
        private IShopDotaGachaControllerProvider CreateDataProvider(string itemId)
        {
            _gameManager.References.ShopDotaGachasDescriptions.TryGetValue(itemId, out IShopDotaGachaDescription description);
            return FactoryManager.Factory.Build<IShopDotaGachaControllerProvider>(description.Type, _gameManager, itemId);
        }

        // PORTED_RVA: 0x4964064
        public override void UpdateStatus()
        {
            if (_inboxItem.CheckIsExpirable(_gameManager.Player))
            {
                double timeLeft = Math.Max(_inboxItem.GetExpiringTs(_gameManager) - _gameManager.TsNow.Now, 0d);
                _itemContainer.TimeLabel.text = TextHelper.ParsTime(timeLeft);
            }
        }
    }
}

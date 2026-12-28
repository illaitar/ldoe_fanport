// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxPoolGachaItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxPoolGachaItemLogic : InboxItemLogic<ShopInboxItem>
    {
        // PORTED_RVA: 0x49653c0
        public InboxPoolGachaItemLogic(GameManager manager, ShopInboxItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x4965430
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ShopPoolGachaViewDescription gachaViewDescription = _gameManager.References.ShopPoolGachasViewDescriptions[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(gachaViewDescription.InboxSprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(gachaViewDescription.Name);
        }

        // PORTED_RVA: 0x4965590
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x4965618
        protected override void OnOpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("gacha_id", _inboxItem.Description.StackId);
            dialogParams.Add("category", "inbox");
            dialogParams.Add("stay_on_prev_scroll_pos", true);
            dialogParams.Add("close_action", (Action)(() => _gameManager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("inbox_dialog"))));
            _gameManager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop_pool_gacha", dialogParams);
        }
    }
}

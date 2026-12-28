// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxStandardGachaItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxStandardGachaItemLogic : InboxItemLogic<ShopInboxGachaItem>
    {
        // PORTED_RVA: 0x4966380
        public InboxStandardGachaItemLogic(GameManager manager, ShopInboxGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x49663f0
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            ShopGachaViewDescription gachaViewDescription = _gameManager.References.ShopGachasViewDescriptions[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(gachaViewDescription.InboxSprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(gachaViewDescription.Name);
        }

        // PORTED_RVA: 0x4966550
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x49665d8
        protected override void OnOpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("gacha_id", _inboxItem.Description.StackId);
            dialogParams.Add("inbox_item", _inboxItem);
            dialogParams.Add("stay_on_prev_scroll_pos", true);
            _gameManager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("gacha", dialogParams);
        }
    }
}

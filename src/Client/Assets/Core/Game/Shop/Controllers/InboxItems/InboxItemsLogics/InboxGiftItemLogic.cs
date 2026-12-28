// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxGiftItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxGiftItemLogic : InboxSpecialBoxItemLogic
    {
        // PORTED_RVA: 0x4964204
        public InboxGiftItemLogic(GameManager manager, ShopInboxGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x4964278
        protected override SpecialBoxDialog GetSpecialBoxDialog()
        {
            return _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("open_gift_box");
        }

        // PORTED_RVA: 0x49642f8
        public override void UpdateStatus()
        {
            if (_inboxItem.IsExpirable(_gameManager.Player))
            {
                double timeLeft = Math.Max(_inboxItem.GetExpiringTs(_gameManager.Player) - _gameManager.TsNow.Now, 0d);
                _itemContainer.TimeLabel.text = TextHelper.ParsTime(timeLeft);
            }
        }
    }
}

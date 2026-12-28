// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxSimpleBoxItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.SpecialBox;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxSimpleBoxItemLogic : InboxSpecialBoxItemLogic
    {
        // PORTED_RVA: 0x49658f0
        public InboxSimpleBoxItemLogic(GameManager manager, ShopInboxGachaItem inboxItem, InboxItemContainer container)
            : base(manager, inboxItem, container)
        {
        }

        // PORTED_RVA: 0x49658f4
        protected override SpecialBoxDialog GetSpecialBoxDialog()
        {
            return _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<SpecialBoxDialog>("simple_box");
        }
    }
}

// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxContentNoteLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxContentNoteLogic : InboxItemLogic<ShopInboxDotaGachaItem>
    {
        // PORTED_RVA: 0x495ece0
        public InboxContentNoteLogic(GameManager gameManager, ShopInboxDotaGachaItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
        }

        // PORTED_RVA: 0x495ed50
        protected override void OnDraw()
        {
            ContentView contentView = _gameManager.References.ContentViews[_inboxItem.Description.StackId];
            string spriteId = contentView.ParamsNode.GetString("inbox_sprite", string.Empty);
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(spriteId);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(_gameManager.References.ContentViews[_inboxItem.Description.StackId].Name);
        }

        // PORTED_RVA: 0x495eed8
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x495ef60
        protected override void OnOpenDialog()
        {
            CustomNotifyWarningDialog dialog = _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyWarningDialog>("custom_notify_warning");
            if (dialog.IsShow)
            {
                return;
            }
            dialog.Setup(_inboxItem.Description.StackId);
            dialog.Show();
        }

        // PORTED_RVA: 0x495f030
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

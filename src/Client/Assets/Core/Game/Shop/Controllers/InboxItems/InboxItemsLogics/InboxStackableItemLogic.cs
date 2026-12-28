// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxStackableItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxStackableItemLogic : InboxItemLogic<ShopInboxStackItem>
    {
        // PORTED_RVA: 0x49650cc
        public InboxStackableItemLogic(GameManager gameManager, ShopInboxStackItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
        }

        // PORTED_RVA: 0x4965260
        protected override void OnDraw()
        {
            ShopInboxItemDescription inboxItemDescription = _gameManager.References.ShopInboxItemsDescription.Items[_inboxItem.Description.Id];
            InventoryStackView stackView = _gameManager.References.InventoryStackViews[inboxItemDescription.StackId];
            _itemContainer.Icon.sprite = _gameManager.LoadManager.GetSprite(stackView.Sprite);
            if (ShopUtility.GetActiveShopViewDescription(_gameManager).NativeSizeInboxItems)
            {
                _itemContainer.Icon.SetNativeSize();
            }
            _itemContainer.NameLocalize.SetTerm(stackView.Name);
        }

        // PORTED_RVA: 0x4966010
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            return WeaponStackSlotsHelper.GetElementalAttackViewDescription(_gameManager.References, _inboxItem.Description.StackId);
        }

        // PORTED_RVA: 0x496604c
        protected override void OnOpenDialog()
        {
            if (!_inboxItem.Check(_gameManager.Player))
            {
                return;
            }

            _gameManager.SoundManager.PlaySound("sounds_other_take_loot");
            int oldCount = _inboxItem.Count;
            _inboxItem.Take(_gameManager.Player);
            if (_inboxItem.Count == oldCount)
            {
                _itemContainer.LabelNotifyController.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
            }
        }

        // PORTED_RVA: 0x49661d0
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

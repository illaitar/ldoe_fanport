// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxWeaponStackItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxWeaponStackItemLogic : InboxStackableItemLogic
    {
        private readonly ShopInboxWeaponStackItem _weaponInboxItem;

        // PORTED_RVA: 0x49672ac
        public InboxWeaponStackItemLogic(GameManager gameManager, ShopInboxWeaponStackItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
            _weaponInboxItem = inboxItem;
        }

        // PORTED_RVA: 0x49672d8
        protected override void OnDraw()
        {
            base.OnDraw();
            _itemContainer.AmountLabel.enabled = true;
            UpdateSlots();
        }

        // PORTED_RVA: 0x4967310
        private void UpdateSlots()
        {
            _itemContainer.SlotsLabel.text = WeaponStackSlotsHelper.GetSlotsInfo(_gameManager.References, GetWeaponInventoryStack(_weaponInboxItem));
        }

        // PORTED_RVA: 0x4967378
        private WeaponInventoryStack GetWeaponInventoryStack(ShopInboxWeaponStackItem weaponInboxItem)
        {
            Dictionary<string, object> raw = new Dictionary<string, object>();
            raw.Add("slots", weaponInboxItem.Slots);
            InventoryStackDescription stackDescription = _gameManager.References.InventoryStacks[_inboxItem.Description.StackId];
            return (WeaponInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, _inboxItem.Description.StackId, stackDescription, raw);
        }

        // PORTED_RVA: 0x4967618
        protected override IElementalAttackViewDescription GetElementalTypeViewDescription()
        {
            if (_inboxItem is ShopInboxWeaponStackItem weaponInboxItem)
            {
                return WeaponStackSlotsHelper.GetElementalAttackViewDescription(_gameManager.References, GetWeaponInventoryStack(weaponInboxItem));
            }
            return BaseElementalAttackViewDescription.Instance;
        }
    }
}

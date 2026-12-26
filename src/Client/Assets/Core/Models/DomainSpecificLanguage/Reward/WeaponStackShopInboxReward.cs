// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WeaponStackShopInboxReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.WeaponSlots;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class WeaponStackShopInboxReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.ShopInboxReward
    {
        private readonly IDictionary<string, string> _slots;

        // PORTED_RVA: 0x4737bb8
        public WeaponStackShopInboxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _slots = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("slots"))
            {
                _slots.Add(pair.Key, pair.Value.ToString());
            }
        }

        // PORTED_RVA: 0x4737fa8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ShopInboxItemsDescription shopInboxDescriptions = entity.Context.References.ShopInboxItemsDescription;
            ShopInboxItemDescription itemDescription = shopInboxDescriptions.Items[StackId];
            ShopInboxItemGroupDescription groupDescription = shopInboxDescriptions.Groups[itemDescription.GroupId];
            Dictionary<string, object> initNode = GetWeaponInitNode(entity, arguments);
            ShopInboxWeaponStackItem item = new ShopInboxWeaponStackItem(initNode, groupDescription, itemDescription);
            entity.Get<IShopInbox>("shop_inbox").Add(item, entity);
            int amount = GetAmount(entity, arguments);
            WeaponStackShopInboxRewardResult result = new WeaponStackShopInboxRewardResult(Type, StackId, amount, RewardInfoData, _slots);
            result.SetViewId(ViewId);
            return result;
        }

        // PORTED_RVA: 0x47382c0
        public Dictionary<string, object> GetWeaponInitNode(IEntity entity, IArguments arguments = null)
        {
            ShopInboxItemDescription itemDescription = entity.Context.References.ShopInboxItemsDescription.Items[StackId];
            WeaponInventoryStackDescription weaponDescription = entity.Context.References.InventoryStacks.Get<WeaponInventoryStackDescription>(itemDescription.StackId);
            string slotsCode = string.Empty;
            for (int i = 0; i < weaponDescription.Slots.Count; i++)
            {
                string slotId = weaponDescription.Slots[i];
                WeaponSlotDescription slotDescription = entity.Context.References.WeaponSlots[slotId];
                string moduleId = _slots.ContainsKey(slotId) ? _slots[slotId] : slotDescription.DefaultModule;
                int index = slotDescription.Modules.IndexOf(moduleId);
                slotsCode += "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[index].ToString();
            }

            return new Dictionary<string, object>
            {
                { "count", GetAmount(entity, arguments) },
                { "slots", slotsCode },
                { "is_new", true }
            };
        }
    }
}

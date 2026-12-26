// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.WeaponStackShopInboxRewardResult
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class WeaponStackShopInboxRewardResult : ShopInboxRewardResult
    {
        private readonly IDictionary<string, string> _slots;

        // PORTED_RVA: 0x473bc9c
        public RewardInfoData RewardInfoData { get; }

        // PORTED_RVA: 0x473878c
        public WeaponStackShopInboxRewardResult(string type, string stackId, int amount, RewardInfoData rewardInfoData, IDictionary<string, string> slots)
            : base(type, stackId, amount)
        {
            RewardInfoData = rewardInfoData;
            _slots = slots;
        }

        // PORTED_RVA: 0x473bca4
        public Dictionary<string, object> GetWeaponInitNode()
        {
            ShopInboxItemDescription itemDescription = References.Instance.ShopInboxItemsDescription.Items[ItemId];
            WeaponInventoryStackDescription stackDescription = References.Instance.InventoryStacks.Get<WeaponInventoryStackDescription>(itemDescription.StackId);
            string slots = "";
            for (int i = 0; i < stackDescription.Slots.Count; i++)
            {
                string slotId = stackDescription.Slots[i];
                WeaponSlotDescription slotDescription = References.Instance.WeaponSlots[slotId];
                string module = _slots.ContainsKey(slotId) ? _slots[slotId] : slotDescription.DefaultModule;
                int index = slotDescription.Modules.IndexOf(module);
                slots += "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[index].ToString();
            }
            return new Dictionary<string, object>
            {
                { "count", Amount },
                { "slots", slots }
            };
        }
    }
}

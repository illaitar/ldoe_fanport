// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxGuaranteedRewardsGachaItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxGuaranteedRewardsGachaItem : ShopInboxGachaItem
    {
        // PORTED_RVA: 0x5bcf0fc
        public ShopInboxGuaranteedRewardsGachaItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bcf100
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }
    }
}

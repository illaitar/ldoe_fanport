// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDotaGachaItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxDotaGachaItem : ShopInboxGachaItem
    {
        // PORTED_RVA: 0x5bce5d8
        public ShopInboxDotaGachaItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bce5dc
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }
    }
}

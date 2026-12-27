// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxExpiringCouponItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxExpiringCouponItem : ShopInboxItem
    {
        // PORTED_RVA: 0x5bce6e0
        public ShopInboxExpiringCouponItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bce6e4
        public override void Take(IEntity player)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs.InboxItemExpiringTsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Shop.ShopInboxItem.ExpiringTs
{
    public abstract class InboxItemExpiringTsDescription : TypedDescription
    {
        // PORTED_RVA: 0x5bd33b4
        protected InboxItemExpiringTsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        public abstract int GetExpiringTs(IEntity entity, int itemStartTs);
    }
}

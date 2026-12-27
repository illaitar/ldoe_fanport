// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxSyncObserverDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxSyncObserverDescription : Description.Description
    {
        public string SyncResourceId { get; }
        public string InboxItemId { get; }

        // PORTED_RVA: 0x5bd0a44
        public ShopInboxSyncObserverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SyncResourceId = descrNode.GetString("sync_resource", string.Empty);
            InboxItemId = descrNode.GetString("inbox_item", string.Empty);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxItemsDescription : TypedDescription
    {
        public Dictionary<string, ShopInboxItemGroupDescription> Groups { get; }
        public Dictionary<string, ShopInboxItemDescription> Items { get; }
        public IDictionary<string, InboxFilterCategoryDescription> FilteringCategories { get; }
        public List<ShopInboxSyncObserverDescription> SyncObserversDescriptions { get; }

        // PORTED_RVA: 0x5bd06a4
        public ShopInboxItemsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Groups = new Dictionary<string, ShopInboxItemGroupDescription>();
            IDictionary<string, object> groupsNode = descrNode.GetNode("groups");
            if (groupsNode != null)
            {
                foreach (KeyValuePair<string, object> kv in groupsNode)
                {
                    Groups.Add(kv.Key, new ShopInboxItemGroupDescription(kv.Key, (IDictionary<string, object>)kv.Value));
                }
            }

            Items = new Dictionary<string, ShopInboxItemDescription>();
            IDictionary<string, object> itemsNode = descrNode.GetNode("items");
            if (itemsNode != null)
            {
                foreach (KeyValuePair<string, object> kv in itemsNode)
                {
                    Items.Add(kv.Key, new ShopInboxItemDescription(kv.Key, (IDictionary<string, object>)kv.Value));
                }
            }

            IDictionary<string, object> categoriesNode = descrNode.GetNode("categories");
            FilteringCategories = categoriesNode != null
                ? BuildTypedDictionaryDescription<InboxFilterCategoryDescription>(categoriesNode)
                : new Dictionary<string, InboxFilterCategoryDescription>();

            SyncObserversDescriptions = new List<ShopInboxSyncObserverDescription>();
            IList<IDictionary<string, object>> observers = descrNode.GetNodeList("sync_observers");
            if (observers != null)
            {
                foreach (IDictionary<string, object> node in observers)
                {
                    SyncObserversDescriptions.Add(new ShopInboxSyncObserverDescription(string.Empty, node));
                }
            }
        }
    }
}

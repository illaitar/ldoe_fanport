// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.BaseInboxFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers
{
    public abstract class BaseInboxFilter : IInboxFilter
    {
        protected readonly GameManager _manager;
        private readonly ICollection<string> _syncItems;

        // PORTED_RVA: 0x4923f84
        protected BaseInboxFilter(string id, GameManager manager)
        {
            _manager = manager;
            _syncItems = manager.References.ShopInboxItemsDescription.FilteringCategories[id].SyncItemsIds;
        }

        // PORTED_RVA: 0x4924084
        public void Filter(ICollection<IInboxItemControllerDataProvider> collection, string tabTag)
        {
            FilterInvisibleItems(_manager, collection);
            if (tabTag == "sync")
            {
                FilterSyncCollection(collection);
            }
            else if (tabTag == "single")
            {
                FilterSingleCollection(collection);
            }
        }

        protected abstract void FilterSingleCollection(ICollection<IInboxItemControllerDataProvider> collection);

        // PORTED_RVA: 0x4924528
        private void FilterSyncCollection(ICollection<IInboxItemControllerDataProvider> collection)
        {
            List<IInboxItemControllerDataProvider> toRemove = new List<IInboxItemControllerDataProvider>();
            foreach (IInboxItemControllerDataProvider item in collection)
            {
                if (!_syncItems.Contains(item.ItemId) && _syncItems.Count != 0)
                {
                    toRemove.Add(item);
                }
            }

            foreach (IInboxItemControllerDataProvider item in toRemove)
            {
                collection.Remove(item);
            }
        }

        // PORTED_RVA: 0x4924154
        public static void FilterInvisibleItems(GameManager manager, ICollection<IInboxItemControllerDataProvider> collection)
        {
            HashSet<IInboxItemControllerDataProvider> toRemove = new HashSet<IInboxItemControllerDataProvider>();
            InboxFilterCategoryDescription allItemsDesc = manager.References.ShopInboxItemsDescription.FilteringCategories["all"];
            toRemove.UnionWith(collection.Where(item => item.GetItemTags(manager).Contains("invisible")));
            toRemove.UnionWith(collection.Where(item => allItemsDesc.InvisibleItemsIds.Contains(item.ItemId)));
            foreach (IInboxItemControllerDataProvider item in toRemove)
            {
                collection.Remove(item);
            }
        }
    }
}

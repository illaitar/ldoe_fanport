// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.SyncInboxFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;

namespace Assets.Core.Game.Shop.Controllers
{
    public sealed class SyncInboxFilter : IInboxFilter
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x493fb0c
        public SyncInboxFilter(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x493fb3c
        public void Filter(ICollection<IInboxItemControllerDataProvider> collection, string tabTag)
        {
            if (tabTag == "single")
            {
                return;
            }

            BaseInboxFilter.FilterInvisibleItems(_manager, collection);
            List<IInboxItemControllerDataProvider> toRemove = collection
                .Where(item => !item.GetItemTags(_manager).Contains("sync"))
                .ToList();
            foreach (IInboxItemControllerDataProvider item in toRemove)
            {
                collection.Remove(item);
            }
        }
    }
}

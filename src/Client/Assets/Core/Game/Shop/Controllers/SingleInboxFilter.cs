// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.SingleInboxFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;

namespace Assets.Core.Game.Shop.Controllers
{
    public sealed class SingleInboxFilter : IInboxFilter
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x493810c
        public SingleInboxFilter(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x493813c
        public void Filter(ICollection<IInboxItemControllerDataProvider> collection, string tabTag)
        {
            if (tabTag == "sync")
            {
                return;
            }

            BaseInboxFilter.FilterInvisibleItems(_manager, collection);
            List<IInboxItemControllerDataProvider> toRemove = collection
                .Where(item => item.GetItemTags(_manager).Contains("sync") && !item.GetItemTags(_manager).Contains("single"))
                .ToList();
            foreach (IInboxItemControllerDataProvider item in toRemove)
            {
                collection.Remove(item);
            }
        }
    }
}

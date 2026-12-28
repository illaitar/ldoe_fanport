// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InventoryStackFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers
{
    public sealed class InventoryStackFilter : BaseInboxFilter
    {
        private readonly ICollection<string> _tags;

        // PORTED_RVA: 0x492b4e4
        public InventoryStackFilter(string id, GameManager manager)
            : base(id, manager)
        {
            _tags = ((StackInboxFilterCategoryDescription)manager.References.ShopInboxItemsDescription.FilteringCategories[id]).Tags;
        }

        // PORTED_RVA: 0x492b600
        protected override void FilterSingleCollection(ICollection<IInboxItemControllerDataProvider> collection)
        {
            List<IInboxItemControllerDataProvider> toRemove = new List<IInboxItemControllerDataProvider>(collection.Count);
            foreach (IInboxItemControllerDataProvider item in collection)
            {
                if (!_tags.Any(tag => item.GetItemTags(_manager).Contains(tag)) && _tags.Count != 0)
                {
                    toRemove.Add(item);
                }
            }

            foreach (IInboxItemControllerDataProvider item in toRemove)
            {
                collection.Remove(item);
            }
        }
    }
}

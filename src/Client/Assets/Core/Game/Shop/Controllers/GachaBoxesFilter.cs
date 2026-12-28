// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.GachaBoxesFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers
{
    public sealed class GachaBoxesFilter : BaseInboxFilter
    {
        private readonly ICollection<string> _groupTypes;

        // PORTED_RVA: 0x4926108
        public GachaBoxesFilter(string id, GameManager manager)
            : base(id, manager)
        {
            _groupTypes = ((GachasInboxFilterCategoryDescription)manager.References.ShopInboxItemsDescription.FilteringCategories[id]).GroupIds;
        }

        // PORTED_RVA: 0x4926224
        protected override void FilterSingleCollection(ICollection<IInboxItemControllerDataProvider> collection)
        {
            List<IInboxItemControllerDataProvider> toRemove = new List<IInboxItemControllerDataProvider>(collection.Count);
            foreach (IInboxItemControllerDataProvider item in collection)
            {
                if (!_manager.References.ShopInboxItemsDescription.Items.TryGetValue(item.ItemId, out ShopInboxItemDescription itemDesc)
                    || !_groupTypes.Contains(itemDesc.GroupId))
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

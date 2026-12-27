// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.InboxFilterCategoryDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public abstract class InboxFilterCategoryDescription : TypedDescription
    {
        public string NameTerm { get; }
        public ICollection<string> SyncItemsIds { get; }
        public ICollection<string> InvisibleItemsIds { get; }

        // PORTED_RVA: 0x5bc9dcc
        protected InboxFilterCategoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            NameTerm = descrNode.GetString("name_term", string.Empty);
            SyncItemsIds = new HashSet<string>(descrNode.GetStringList("sync_items_ids"));
            InvisibleItemsIds = new HashSet<string>(descrNode.GetStringList("invisible_items_ids"));
        }
    }
}

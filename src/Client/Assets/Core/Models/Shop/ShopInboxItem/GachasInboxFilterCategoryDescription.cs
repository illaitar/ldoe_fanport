// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.GachasInboxFilterCategoryDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public sealed class GachasInboxFilterCategoryDescription : InboxFilterCategoryDescription
    {
        public ICollection<string> GroupIds { get; set; }

        // PORTED_RVA: 0x5bc9d00
        public GachasInboxFilterCategoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GroupIds = new HashSet<string>(descrNode.GetStringList("group_ids"));
        }
    }
}

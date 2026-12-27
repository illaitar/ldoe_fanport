// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.StackInboxFilterCategoryDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public sealed class StackInboxFilterCategoryDescription : InboxFilterCategoryDescription
    {
        public ICollection<string> Tags { get; }

        // PORTED_RVA: 0x5bd31c0
        public StackInboxFilterCategoryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Tags = new HashSet<string>(descrNode.GetStringList("tags"));
        }
    }
}

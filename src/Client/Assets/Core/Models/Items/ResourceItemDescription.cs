// PORTED_CLASS: Assets.Core.Models.Items.ResourceItemDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Items
{
    public class ResourceItemDescription : ItemDescription
    {
        // PORTED_RVA: 0x5d54698
        public ResourceItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Items.FurnitureItemDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Items
{
    public class FurnitureItemDescription : ItemDescription
    {
        // PORTED_RVA: 0x5d540ec
        public FurnitureItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

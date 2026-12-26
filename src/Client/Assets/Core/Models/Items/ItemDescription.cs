// PORTED_CLASS: Assets.Core.Models.Items.ItemDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Items
{
    public class ItemDescription : TypedDescription
    {
        // PORTED_RVA: 0x5d540dc
        protected ItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

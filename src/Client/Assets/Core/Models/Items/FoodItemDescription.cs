// PORTED_CLASS: Assets.Core.Models.Items.FoodItemDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Items
{
    public class FoodItemDescription : ItemDescription
    {
        // PORTED_RVA: 0x5d540e4
        public FoodItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

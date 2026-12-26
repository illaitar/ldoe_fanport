// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.NetToCatchDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class NetToCatchDescription
    {
        // PORTED_RVA: 0x5d7f368
        public int Chance { get; }

        // PORTED_RVA: 0x5d7e09c
        public NetToCatchDescription(IDictionary<string, object> descrNode)
        {
            Chance = descrNode.GetInt("chance", 0);
        }
    }
}

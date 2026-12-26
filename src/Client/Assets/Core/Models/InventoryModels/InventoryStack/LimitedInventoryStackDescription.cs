// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class LimitedInventoryStackDescription : InventoryStackDescription
    {
        public readonly IntPrivate MaxAmount;

        // PORTED_RVA: 0x5d7d220
        public LimitedInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxAmount = new IntPrivate(descrNode.GetInt("max_amount", 0));
        }
    }
}

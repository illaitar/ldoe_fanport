// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class KittenBoxInventoryStackDescription : InventoryStackDescription
    {
        // PORTED_RVA: 0x5d7e840, 0x5d7e848
        public string GenerationDataKey { get; private set; }

        // PORTED_RVA: 0x5d7e850
        public KittenBoxInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GenerationDataKey = descrNode.GetString("generation_data", "");
        }
    }
}

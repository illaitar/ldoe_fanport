// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.View.NetToCatchViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.View
{
    public class NetToCatchViewDescription
    {
        // PORTED_RVA: 0x5da97f8
        public string Material { get; }

        // PORTED_RVA: 0x5da9800
        public string Addressable { get; }

        // PORTED_RVA: 0x5da92dc
        public NetToCatchViewDescription(IDictionary<string, object> descrNode)
        {
            Material = descrNode.GetString("material", "");
            Addressable = descrNode.GetString("addressable", "");
        }

        // PORTED_RVA: 0x5da9808
        private void DebugAddressables()
        {
        }
    }
}

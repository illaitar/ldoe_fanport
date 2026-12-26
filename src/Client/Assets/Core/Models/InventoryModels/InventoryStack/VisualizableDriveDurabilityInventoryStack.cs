// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.VisualizableDriveDurabilityInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    internal class VisualizableDriveDurabilityInventoryStack : BaseDriveDurabilityInventoryStack<VisualizableDriveDurabilityInventoryStackDescription>
    {
        // PORTED_RVA: 0x5da2f38
        public VisualizableDriveDurabilityInventoryStack(string id, VisualizableDriveDurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }
    }
}

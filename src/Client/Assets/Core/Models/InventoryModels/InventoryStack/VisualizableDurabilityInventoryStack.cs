// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.VisualizableDurabilityInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    internal class VisualizableDurabilityInventoryStack : BaseDurabilityInventoryStack<VisualizableDurabilityInventoryStackDescription>
    {
        // PORTED_RVA: 0x5da30dc
        public VisualizableDurabilityInventoryStack(string id, VisualizableDurabilityInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }
    }
}

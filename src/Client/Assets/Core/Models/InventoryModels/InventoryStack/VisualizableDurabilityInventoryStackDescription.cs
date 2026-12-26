// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.VisualizableDurabilityInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class VisualizableDurabilityInventoryStackDescription : DurabilityInventoryStackDescription, IVisualizablePlaceholderAssignableInventoryStackDescription, IPlaceholderAssignableInventoryStackDescription
    {
        // PORTED_RVA: 0x5da314c
        public string PrefabName { get; }

        // PORTED_RVA: 0x5da3154
        public string AlternativePrefabName { get; }

        // PORTED_RVA: 0x5da315c
        public string PlaceholderName { get; }

        // PORTED_RVA: 0x5da3164
        public VisualizableDurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabName = descrNode.GetString("prefab_name", "");
            AlternativePrefabName = descrNode.GetString("alt_prefab_name", PrefabName);
            PlaceholderName = descrNode.GetString("placeholder_name", "");
        }
    }
}

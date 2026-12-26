// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.VisualizableDriveDurabilityInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class VisualizableDriveDurabilityInventoryStackDescription : DriveDurabilityInventoryStackDescription, IVisualizablePlaceholderAssignableInventoryStackDescription, IPlaceholderAssignableInventoryStackDescription
    {
        // PORTED_RVA: 0x5da2fa8
        public string PrefabName { get; }

        // PORTED_RVA: 0x5da2fb0
        public string AlternativePrefabName { get; }

        // PORTED_RVA: 0x5da2fb8
        public string PlaceholderName { get; }

        // PORTED_RVA: 0x5da2fc0
        public VisualizableDriveDurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PrefabName = descrNode.GetString("prefab_name", "");
            AlternativePrefabName = descrNode.GetString("alt_prefab_name", PrefabName);
            PlaceholderName = descrNode.GetString("placeholder_name", "");
        }
    }
}

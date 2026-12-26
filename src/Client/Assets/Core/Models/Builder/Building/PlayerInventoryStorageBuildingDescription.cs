// PORTED_CLASS: Assets.Core.Models.Builder.Building.PlayerInventoryStorageBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class PlayerInventoryStorageBuildingDescription : DecorationFurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef3c60
        public string InventoryId { get; }

        // PORTED_RVA: 0x5ef3c68
        public PlayerInventoryStorageBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoryId = descrNode.GetString("inventory", string.Empty);
        }
    }
}

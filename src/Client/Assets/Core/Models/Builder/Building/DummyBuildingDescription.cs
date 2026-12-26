// PORTED_CLASS: Assets.Core.Models.Builder.Building.DummyBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class DummyBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5eeca58
        public string InventoryId { get; }

        // PORTED_RVA: 0x5eeca60
        public DummyBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InventoryId = descrNode.GetString("inventory", string.Empty);
        }
    }
}

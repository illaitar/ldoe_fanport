// PORTED_CLASS: Assets.Core.Models.Builder.Building.BushBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class BushBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ee7f3c
        public string BushComponentId { get; }

        // PORTED_RVA: 0x5ee7f44
        public BushBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BushComponentId = descrNode.GetString("bush_component_id", string.Empty);
        }
    }
}

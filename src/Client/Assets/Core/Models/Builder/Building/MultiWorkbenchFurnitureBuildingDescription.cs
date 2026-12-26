// PORTED_CLASS: Assets.Core.Models.Builder.Building.MultiWorkbenchFurnitureBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class MultiWorkbenchFurnitureBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef20ec
        public List<string> WorkbenchIds { get; }

        // PORTED_RVA: 0x5ef20f4
        public MultiWorkbenchFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WorkbenchIds = descrNode.GetStringList("workbenches");
        }
    }
}

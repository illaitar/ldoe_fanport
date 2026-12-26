// PORTED_CLASS: Assets.Core.Models.Builder.Building.SafeContainerFurnitureBuildingDescription
using System.Collections.Generic;
using Assets.Core.Models.ToolFinder;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class SafeContainerFurnitureBuildingDescription : ContainerFurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef40f4
        // PORTED_RVA: 0x5ef40fc
        public IToolFinder OpenToolFinder { get; private set; }

        // PORTED_RVA: 0x5ef410c
        public SafeContainerFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            OpenToolFinder = BuildTypedDescription<IToolFinder>(descrNode.GetNode("open_tool_finder"));
        }
    }
}

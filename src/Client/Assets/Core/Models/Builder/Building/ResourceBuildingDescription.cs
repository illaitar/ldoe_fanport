// PORTED_CLASS: Assets.Core.Models.Builder.Building.ResourceBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class ResourceBuildingDescription : FurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef3d04
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x5ef3d1c
        public ResourceBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", string.Empty);
        }
    }
}

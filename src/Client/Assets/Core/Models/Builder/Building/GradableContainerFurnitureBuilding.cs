// PORTED_CLASS: Assets.Core.Models.Builder.Building.GradableContainerFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class GradableContainerFurnitureBuilding : ContainerFurnitureBuildingBase<IContainerFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5eed9dc
        public GradableContainerFurnitureBuilding(string id, EntityContext context, GradableContainerFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
        }
    }
}

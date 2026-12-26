// PORTED_CLASS: Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class ContainerFurnitureBuilding : ContainerFurnitureBuildingBase<ContainerFurnitureBuildingDescription>
    {
        // PORTED_RVA: 0x5ee8fc4
        public ContainerFurnitureBuilding(string id, EntityContext context, ContainerFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
        }
    }
}

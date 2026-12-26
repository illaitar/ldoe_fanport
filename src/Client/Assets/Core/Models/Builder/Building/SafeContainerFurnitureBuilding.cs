// PORTED_CLASS: Assets.Core.Models.Builder.Building.SafeContainerFurnitureBuilding
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class SafeContainerFurnitureBuilding : ContainerFurnitureBuilding
    {
        // PORTED_RVA: 0x5ef3fe0
        // PORTED_RVA: 0x5ef3fe8
        public SafeContainerFurnitureBuildingDescription SafeDescription { get; private set; }

        // PORTED_RVA: 0x5ef3ff8
        public SafeContainerFurnitureBuilding(string id, EntityContext context, ContainerFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
            SafeDescription = (SafeContainerFurnitureBuildingDescription)description;
        }

        // PORTED_RVA: 0x5ef40bc
        public override void BuyColor(IEntity entity, string colorId)
        {
            throw new InvalidOperationException();
        }
    }
}

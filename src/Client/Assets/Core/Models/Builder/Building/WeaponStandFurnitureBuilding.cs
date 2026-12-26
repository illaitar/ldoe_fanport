// PORTED_CLASS: Assets.Core.Models.Builder.Building.WeaponStandFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.Builder.Building
{
    public class WeaponStandFurnitureBuilding : WorkbenchFurnitureBuilding
    {
        // PORTED_RVA: 0x5ef60ec
        public WeaponStandFurnitureBuilding(string id, EntityContext context, WeaponStandFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
        }
    }
}

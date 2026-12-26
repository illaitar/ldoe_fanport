// PORTED_CLASS: Assets.Core.Models.Builder.Building.WeaponStandFurnitureBuildingDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Builder.Building
{
    public class WeaponStandFurnitureBuildingDescription : WorkbenchFurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5ef60f0
        public WeaponStandFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            int _ = LockDescriptions.Count;
        }
    }
}

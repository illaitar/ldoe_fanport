// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.WeaponStandFurnitureInitializaer
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class WeaponStandFurnitureInitializaer : WorkbenchFurnitureInitializer
    {
        // PORTED_RVA: 0x5d1e628
        public WeaponStandFurnitureInitializaer(IEntity location, WeaponStandFurnitureBuilding furnitureModel, WeaponStandBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }
    }
}

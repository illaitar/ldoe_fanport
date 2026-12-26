// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.TrapFurnitureInitializer
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class TrapFurnitureInitializer : FurnitureInitializer<TrapFurnitureBuilding, DecorationBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1e5b4
        public TrapFurnitureInitializer(IEntity location, TrapFurnitureBuilding furnitureModel, DecorationBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1e624
        public override void Init()
        {
        }
    }
}

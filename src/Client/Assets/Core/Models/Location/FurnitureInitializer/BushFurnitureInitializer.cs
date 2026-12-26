// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.BushFurnitureInitializer
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class BushFurnitureInitializer : FurnitureInitializer<BushFurnitureBuilding, DecorationBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1cd0c
        public BushFurnitureInitializer(IEntity location, BushFurnitureBuilding furnitureModel, DecorationBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1cd7c
        public override void Init()
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.DecorationFurnitureInitializer
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class DecorationFurnitureInitializer : FurnitureInitializer<DecorationFurnitureBuilding, DecorationBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1dedc
        public DecorationFurnitureInitializer(IEntity location, DecorationFurnitureBuilding furnitureModel, DecorationBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1df4c
        public override void Init()
        {
        }
    }
}

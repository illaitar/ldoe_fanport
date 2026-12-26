// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.SpawnPointFurnitureInitializer
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class SpawnPointFurnitureInitializer : FurnitureInitializer<SpawnPointFurnitureBuilding, SpawnPointBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1e540
        public SpawnPointFurnitureInitializer(IEntity location, SpawnPointFurnitureBuilding furnitureModel, SpawnPointBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1e5b0
        public override void Init()
        {
        }
    }
}

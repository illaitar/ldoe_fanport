// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.CollectionFurnitureInitializer
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class CollectionFurnitureInitializer : FurnitureInitializer<CollectionFurnitureBuilding, CollectionBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1cd80
        public CollectionFurnitureInitializer(IEntity location, CollectionFurnitureBuilding furnitureModel, CollectionBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1cdf0
        public override void Init()
        {
            foreach (KeyValuePair<string, int> kvp in _furnitureLocationDescription.Collection)
            {
                _furnitureModel.Collection.Set(kvp.Key, kvp.Value);
            }
        }
    }
}

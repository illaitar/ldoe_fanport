// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidFurnitureBuildingsInitializer
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidFurnitureBuildingsInitializer : FurnitureBuildingsInitializer
    {
        // PORTED_RVA: 0x5f32028
        public VoidFurnitureBuildingsInitializer(FurnitureBuildingsInitializerDescription description, IBuildingsInitializerContext initializerContext)
            : base(description, initializerContext)
        {
        }

        // PORTED_RVA: 0x5f3202c
        protected override IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> IterateBuildings()
        {
            foreach (string key in _rawBuildings.Keys)
            {
                IDictionary<string, object> rawItem = _rawBuildings.GetNode(key);
                string descriptionId = rawItem.GetString("description_id", string.Empty);
                IDictionary<string, object> buildingNode = rawItem.GetNode("building");
                IFurnitureBuilding building = Build(_descriptions[descriptionId], buildingNode);
                building.SetUId(key);
                yield return (building, BuildingsInitializerAddRule.ExistItem);
            }
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidGradableBuildingsInitializer
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidGradableBuildingsInitializer : GradableBuildingsInitializer, IGradableBuildingsInitializer, IBuilderBuildingsInitializer
    {
        // PORTED_RVA: 0x5f32814
        public VoidGradableBuildingsInitializer(IBuilderBuildingsInitializerDescription description, IBuildingsInitializerContext initializerContext)
            : base(description, initializerContext)
        {
        }

        // PORTED_RVA: 0x5f32818
        public override IEnumerable<(IGradableBuilding, BuildingsInitializerAddRule, int)> GetBuildings()
        {
            foreach (string key in _rawBuildings.Keys)
            {
                IDictionary<string, object> rawItem = _rawBuildings.GetNode(key);
                string descriptionId = rawItem.GetString("description_id", string.Empty);
                IDictionary<string, object> buildingNode = rawItem.GetNode("building");
                string guid = buildingNode.GetString("guid", string.Empty);
                GradableBuilding building = new GradableBuilding(guid, _context, _buildingDescriptions[descriptionId], buildingNode);
                building.SetUId(key);
                yield return (building, BuildingsInitializerAddRule.ExistItem, building.GradeIndex);
            }
        }
    }
}

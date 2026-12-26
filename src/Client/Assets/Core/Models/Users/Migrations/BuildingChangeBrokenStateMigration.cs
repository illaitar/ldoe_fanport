// PORTED_CLASS: Assets.Core.Models.Users.Migrations.BuildingChangeBrokenStateMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public sealed class BuildingChangeBrokenStateMigration : Migration
    {
        private readonly string _buildingId;
        private readonly bool _onlyHomeLocation;
        private readonly bool _isBroken;

        // PORTED_RVA: 0x5fc19d0
        public BuildingChangeBrokenStateMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _buildingId = node.GetString("building_id", "");
            _onlyHomeLocation = node.GetBool("only_home_location", true);
            _isBroken = node.GetBool("is_broken", false);
        }

        // PORTED_RVA: 0x5fc1adc
        public override void Migrate(IDictionary<string, object> node)
        {
            if (string.IsNullOrEmpty(_buildingId))
            {
                return;
            }
            IDictionary<string, object> locationsNode = node.TryGetNode("locations");
            foreach (KeyValuePair<string, object> kvp in locationsNode)
            {
                if (_onlyHomeLocation && kvp.Key != "home")
                {
                    continue;
                }
                IDictionary<string, object> locationNode = locationsNode.GetNode(kvp.Key);
                foreach (IDictionary<string, object> buildingNode in IterateBuildings(locationNode, _buildingId))
                {
                    buildingNode["broken"] = _isBroken;
                }
            }
        }

        // PORTED_RVA: 0x5fc214c
        private IEnumerable<IDictionary<string, object>> IterateBuildings(IDictionary<string, object> locationNode, string buildingDescriptionId)
        {
            IDictionary<string, object> builderNode = locationNode.TryGetNode("builder");
            IDictionary<string, object> foundaments = builderNode.TryGetNode("foundaments").TryGetNode("items");
            IDictionary<string, object> walls = builderNode.TryGetNode("walls").TryGetNode("items");
            IDictionary<string, object> furnitures = builderNode.TryGetNode("furnitures").TryGetNode("items");
            IDictionary<string, object> wallDecors = builderNode.TryGetNode("wall_decors").TryGetNode("items");

            foreach (KeyValuePair<string, object> kvp in foundaments)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)kvp.Value;
                if (itemNode.TryGetValue("description_id", out object descObj) && descObj.ToString() == buildingDescriptionId)
                {
                    yield return itemNode.TryGetNode("building");
                }
            }
            foreach (KeyValuePair<string, object> kvp in walls)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)kvp.Value;
                if (itemNode.TryGetValue("description_id", out object descObj) && descObj.ToString() == buildingDescriptionId)
                {
                    yield return itemNode.TryGetNode("building");
                }
            }
            foreach (KeyValuePair<string, object> kvp in furnitures)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)kvp.Value;
                if (itemNode.TryGetValue("description_id", out object descObj) && descObj.ToString() == buildingDescriptionId)
                {
                    yield return itemNode.TryGetNode("building");
                }
            }
            foreach (KeyValuePair<string, object> kvp in wallDecors)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)kvp.Value;
                if (itemNode.TryGetValue("description_id", out object descObj) && descObj.ToString() == buildingDescriptionId)
                {
                    yield return itemNode.TryGetNode("building");
                }
            }
        }
    }
}

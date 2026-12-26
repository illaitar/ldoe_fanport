// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ChangeWorkbenchesInventoryMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ChangeWorkbenchesInventoryMigration : Migration
    {
        private readonly string _locationId;
        private readonly Dictionary<string, ChangeWorkbenchesInventoryMigrationItem> _workbenches;

        // PORTED_RVA: 0x5fcb5d0
        public ChangeWorkbenchesInventoryMigration(IDictionary<string, object> descrNode, MigrationContext context) : base(descrNode, context)
        {
            _locationId = descrNode.GetString("location", "");
            _workbenches = new Dictionary<string, ChangeWorkbenchesInventoryMigrationItem>();
            var workbenches = descrNode.GetNode("workbenches");
            foreach (var key in workbenches.Keys)
            {
                _workbenches[key] = new ChangeWorkbenchesInventoryMigrationItem(key, workbenches.GetNode(key));
            }
        }

        // PORTED_RVA: 0x5fcbe74
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            var location = locations.TryGetNode(_locationId);
            if (location.Count == 0)
            {
                return;
            }
            var builder = location.GetOrCreateNode("builder");
            var furnitures = builder.GetOrCreateNode("furnitures");
            var items = furnitures.GetOrCreateNode("items");
            foreach (var key in items.Keys)
            {
                var furniture = items.GetNode(key);
                string descriptionId = furniture.GetString("description_id", "");
                if (_workbenches.TryGetValue(descriptionId, out var workbenchMigrationItem))
                {
                    var building = furniture.GetNode("building");
                    var workbench = building.GetNode("workbench");
                    workbenchMigrationItem.Migrate(workbench);
                    building["workbench"] = workbench;
                }
            }
            furnitures["items"] = items;
            builder["furnitures"] = furnitures;
            location["builder"] = builder;
            locations[_locationId] = location;
            node["locations"] = locations;
        }
    }
}

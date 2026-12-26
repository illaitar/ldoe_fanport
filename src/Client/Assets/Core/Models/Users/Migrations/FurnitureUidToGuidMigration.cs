// PORTED_CLASS: Assets.Core.Models.Users.Migrations.FurnitureUidToGuidMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class FurnitureUidToGuidMigration : Migration
    {
        private readonly string[] _containers = new[]
        {
            "furnitures",
            "foundaments",
            "walls",
            "wall_decors"
        };

        // PORTED_RVA: 0x5fe9a64
        public FurnitureUidToGuidMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fe9bb8
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.TryGetNode("locations");
            foreach (var locKvp in locations)
            {
                var builder = ((IDictionary<string, object>)locKvp.Value).TryGetNode("builder");
                foreach (var container in _containers)
                {
                    var items = builder.TryGetNode(container).TryGetNode("items");
                    var keys = items.Keys.ToArray();
                    foreach (var key in keys)
                    {
                        var item = (IDictionary<string, object>)items[key];
                        var building = item.TryGetNode("building");
                        if (!building.TryGetValue("guid", out var guidObj) || string.IsNullOrEmpty(guidObj.ToString()))
                        {
                            building["guid"] = key;
                        }
                        else
                        {
                            string guid = guidObj.ToString();
                            if (key != guid)
                            {
                                items.Remove(key);
                                items[guid] = item;
                            }
                        }
                    }
                }
            }
        }
    }
}

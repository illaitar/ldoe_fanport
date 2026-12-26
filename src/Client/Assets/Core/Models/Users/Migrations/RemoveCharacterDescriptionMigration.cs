// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveCharacterDescriptionMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveCharacterDescriptionMigration : Migration
    {
        // PORTED_RVA: 0x60149c8
        public RemoveCharacterDescriptionMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x60149f8
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.TryGetNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                var itemsNode = locationNode.TryGetNode("characters").TryGetNode("items");
                foreach (var itemKey in itemsNode.Keys)
                {
                    var itemEntry = itemsNode.GetNode(itemKey);
                    var avatarId = itemEntry.TryGetNode("item").GetString("avatar_id", "");
                    if (!string.IsNullOrEmpty(avatarId))
                    {
                        itemEntry["description_id"] = avatarId;
                    }
                }
            }
        }
    }
}

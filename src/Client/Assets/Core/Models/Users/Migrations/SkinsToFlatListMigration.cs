// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SkinsToFlatListMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class SkinsToFlatListMigration : Migration
    {
        // PORTED_RVA: 0x6033664
        public SkinsToFlatListMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
        }

        // PORTED_RVA: 0x603366c
        public override void Migrate(IDictionary<string, object> node)
        {
            var skinsRoot = node.TryGetNode("player").TryGetNode("character").TryGetNode("skins");
            var skinsMap = skinsRoot.TryGetNode("skins");
            var flatSkins = new HashSet<string>();
            foreach (var key in skinsMap.Keys)
            {
                flatSkins.UnionWith(skinsMap.GetStringList(key));
            }

            skinsRoot["current_skins"] = new List<string>(flatSkins);
            skinsRoot.Remove("skins");
        }
    }
}

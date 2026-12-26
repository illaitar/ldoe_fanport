// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CompositeMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CompositeMigration : Migration
    {
        private readonly IList<IDictionary<string, object>> _items;

        // PORTED_RVA: 0x5fd77c8
        public CompositeMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _items = node.GetNodeList("items");
        }

        // PORTED_RVA: 0x5fd7848
        public override void Migrate(IDictionary<string, object> node)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                string type = item.GetString("type", "");
                Context.Factory.Build<IMigration>(type, item, Context).Migrate(node);
            }
        }
    }
}

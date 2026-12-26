// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveCompensationBoxMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveCompensationBoxMigration : Migration
    {
        private readonly string _compensationBoxId;

        // PORTED_RVA: 0x6017404
        public RemoveCompensationBoxMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _compensationBoxId = node.GetString("compensation_box", "");
        }

        // PORTED_RVA: 0x60174ac
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            if (!playerNode.ContainsKey("shop_inbox"))
            {
                return;
            }

            var shopInboxNode = playerNode.GetNode("shop_inbox");
            if (!shopInboxNode.TryGetValue("items", out var itemsObj))
            {
                return;
            }

            var items = (IList<object>)itemsObj;
            var toRemove = new List<IDictionary<string, object>>();
            for (int i = 0; i < items.Count; i++)
            {
                var itemNode = (IDictionary<string, object>)items[i];
                var id = itemNode.GetString("id", "");
                if (_compensationBoxId == id)
                {
                    toRemove.Add(itemNode);
                }
            }

            for (int i = 0; i < toRemove.Count; i++)
            {
                items.Remove(toRemove[i]);
            }
        }
    }
}

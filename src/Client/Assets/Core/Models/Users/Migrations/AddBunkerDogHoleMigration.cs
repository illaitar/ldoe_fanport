// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AddBunkerDogHoleMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using fastJSON;

namespace Assets.Core.Models.Users.Migrations
{
    public class AddBunkerDogHoleMigration : Migration
    {
        // PORTED_RVA: 0x5fb8cd0
        public AddBunkerDogHoleMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
        }

        // PORTED_RVA: 0x5fb8cd8
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> lootObjectsNode = node.GetOrCreateNode("locations")
                .GetOrCreateNode("shelter_alpha")
                .GetOrCreateNode("loot_objects");
            if (lootObjectsNode.GetInt("index", 0) != 7)
            {
                return;
            }
            lootObjectsNode["index"] = 8;
            IDictionary<string, object> itemsNode = lootObjectsNode.GetNode("items");
            itemsNode["7"] = (IDictionary<string, object>)JSON.Parse("{\"description_id\":\"chest_minigun_bunker_a\",\"item\":{\"inventories\":{\"0\":{\"id\":\"loot_16\",\"inventory\":{\"cells\":{\"0\":{\"stack_id\":\"minigun\",\"stack\":{\"durability\":160,\"last_rotation_ts\":0,\"last_shooting_ts\":0,\"rotation\":0,\"temperature\":0,\"overheat\":false}},\"1\":{},\"2\":{},\"3\":{},\"4\":{},\"5\":{},\"6\":{},\"7\":{},\"8\":{},\"9\":{},\"10\":{},\"11\":{},\"12\":{},\"13\":{},\"14\":{},\"15\":{},\"16\":{},\"17\":{},\"18\":{},\"19\":{}}}}}},\"unlocked\":false}", true);
        }
    }
}

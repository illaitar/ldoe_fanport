// PORTED_CLASS: Assets.Core.Models.Users.Migrations.WarmModifierMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class WarmModifierMigration : Migration
    {
        private readonly Dictionary<string, double> _modifiers;

        // PORTED_RVA: 0x60393dc
        public WarmModifierMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _modifiers = new Dictionary<string, double>();
            IDictionary<string, object> modifiersNode = node.GetNode("modifiers");
            foreach (string key in modifiersNode.Keys)
            {
                _modifiers[key] = modifiersNode.GetDouble(key, 0.0);
            }
        }

        // PORTED_RVA: 0x60397d0
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> player = node.GetNode("player");
            IDictionary<string, object> character = player.GetOrCreateNode("character");
            IDictionary<string, object> equip = character.GetOrCreateNode("equip");
            double sum = 0.0;
            foreach (string equipKey in equip.Keys)
            {
                IDictionary<string, object> cells = equip.GetNode(equipKey).GetOrCreateNode("inventory").GetOrCreateNode("cells");
                foreach (KeyValuePair<string, object> kvp in cells)
                {
                    string stackId = cells.GetNode(kvp.Key).GetString("stack_id", "");
                    if (!string.IsNullOrEmpty(stackId) && _modifiers.ContainsKey(stackId))
                    {
                        sum += _modifiers[stackId];
                    }
                }
            }

            IDictionary<string, object> stats = character.GetOrCreateNode("stats");
            IDictionary<string, object> warmModifier = stats.GetOrCreateNode("warm_modifier");
            warmModifier["amount"] = sum;
            stats["warm_modifier"] = warmModifier;
            character["stats"] = stats;
            player["character"] = character;
        }
    }
}

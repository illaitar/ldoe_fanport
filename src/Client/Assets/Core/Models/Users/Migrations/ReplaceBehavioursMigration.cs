// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReplaceBehavioursMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class ReplaceBehavioursMigration : Migration
    {
        private readonly IDictionary<string, object> _behaviourReplacers;

        // PORTED_RVA: 0x6025a84
        public ReplaceBehavioursMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _behaviourReplacers = node.GetNode("replacers");
        }

        // PORTED_RVA: 0x6025b04
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetOrCreateNode(locationKey);
                var itemsNode = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");
                foreach (var itemKey in itemsNode.Keys)
                {
                    var itemNode = itemsNode.GetOrCreateNode(itemKey).GetOrCreateNode("item");
                    ReplaceBehaviour(itemNode);
                }
            }
        }

        // PORTED_RVA: 0x60261a4
        private void ReplaceBehaviour(IDictionary<string, object> item)
        {
            var behaviour = item.GetString("behaviour", "");
            if (_behaviourReplacers.TryGetValue(behaviour, out var replacement))
            {
                item["behaviour"] = replacement;
            }
        }
    }
}

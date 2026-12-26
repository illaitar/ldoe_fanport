// PORTED_CLASS: Assets.Core.Models.Users.Migrations.SetPlayerCharacterStateMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class SetPlayerCharacterStateMigration : Migration
    {
        private readonly Dictionary<string, bool> _states = new Dictionary<string, bool>();

        // PORTED_RVA: 0x6031d10
        public SetPlayerCharacterStateMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            var statesNode = node.GetNode("states");
            foreach (var stateKey in statesNode.Keys)
            {
                _states[stateKey] = statesNode.GetBool(stateKey, false);
            }
        }

        // PORTED_RVA: 0x60320a0
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetNode("player");
            var characterNode = playerNode.GetOrCreateNode("character");
            var statesNode = characterNode.GetOrCreateNode("states");

            foreach (var (stateId, activated) in _states)
            {
                var stateNode = statesNode.GetOrCreateNode(stateId);
                stateNode["activated"] = activated;
                statesNode[stateId] = stateNode;
            }

            characterNode["states"] = statesNode;
            playerNode["character"] = characterNode;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PlayerRemoveEffectsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class PlayerRemoveEffectsMigration : Migration
    {
        private readonly HashSet<string> _effects;

        // PORTED_RVA: 0x60044e4
        public PlayerRemoveEffectsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _effects = node.GetHashSetString("effects");
        }

        // PORTED_RVA: 0x600456c
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.TryGetNode("player");
            RemoveEffects(playerNode);
            node["player"] = playerNode;
        }

        // PORTED_RVA: 0x6004658
        private void RemoveEffects(IDictionary<string, object> playerNode)
        {
            var characterNode = playerNode.GetOrCreateNode("character");
            var effectsNode = characterNode.GetOrCreateNode("effects");
            var effectsList = effectsNode.GetObjectList("effects");
            var toRemove = new List<object>();

            for (int i = 0; i < effectsList.Count; i++)
            {
                var effectNode = (IDictionary<string, object>)effectsList[i];
                var id = effectNode.GetString("id", "");
                if (_effects.Contains(id))
                {
                    toRemove.Add(effectNode);
                }
            }

            foreach (var effectNode in toRemove)
            {
                effectsList.Remove(effectNode);
            }
        }
    }
}

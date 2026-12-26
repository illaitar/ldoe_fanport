// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AllCharactersRemoveEffectsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class AllCharactersRemoveEffectsMigration : Migration
    {
        private readonly HashSet<string> _effects;

        // PORTED_RVA: 0x5fb9db0
        public AllCharactersRemoveEffectsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _effects = node.GetHashSetString("effects");
        }

        // PORTED_RVA: 0x5fb9e30
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> locationsNode = node.GetOrCreateNode("locations");
            foreach (string locationKey in locationsNode.Keys)
            {
                MigrateCharacters(locationsNode.GetNode(locationKey));
            }
        }

        // PORTED_RVA: 0x5fba190
        private void MigrateCharacters(IDictionary<string, object> locationNode)
        {
            IDictionary<string, object> itemsNode = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");
            foreach (string charKey in itemsNode.Keys)
            {
                IDictionary<string, object> characterNode = itemsNode.GetNode(charKey).GetOrCreateNode("item");
                RemoveEffects(characterNode);
            }
        }

        // PORTED_RVA: 0x5fba53c
        private void RemoveEffects(IDictionary<string, object> characterNode)
        {
            IList<object> effectsList = characterNode.GetOrCreateNode("effects").GetObjectList("effects");
            List<object> toRemove = new List<object>();
            for (int i = 0; i < effectsList.Count; i++)
            {
                IDictionary<string, object> effectNode = (IDictionary<string, object>)effectsList[i];
                if (_effects.Contains(effectNode.GetString("id", "")))
                {
                    toRemove.Add(effectNode);
                }
            }
            foreach (object obj in toRemove)
            {
                effectsList.Remove(obj);
            }
        }
    }
}

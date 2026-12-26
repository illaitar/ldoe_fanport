// PORTED_CLASS: Assets.Core.Models.Users.Migrations.StashLocationCorpsesMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class StashLocationCorpsesMigration : Migration
    {
        private const string _playerAvatarId = "player";
        private readonly string _avatarId;
        private readonly HashSet<string> _locations;

        // PORTED_RVA: 0x60344e0
        public StashLocationCorpsesMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _avatarId = node.GetString("avatar_id", _playerAvatarId);
            _locations = node.GetHashSetString("locations");
        }

        // PORTED_RVA: 0x6034604
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> locationsNode = node.TryGetNode("locations");
            if (locationsNode.Count == 0)
            {
                return;
            }

            IDictionary<string, object> stashNode = node.GetNode("player").GetOrCreateNode("stash", true);
            IEnumerable<string> targetLocations = _locations.Count < 1
                ? (IEnumerable<string>)new List<string>(locationsNode.Keys)
                : _locations;

            foreach (string locKey in targetLocations)
            {
                IDictionary<string, object> items = locationsNode.TryGetNode(locKey).TryGetNode("characters").TryGetNode("items");
                if (items.Count == 0)
                {
                    continue;
                }

                List<string> toRemove = new List<string>();
                foreach (string key in items.Keys)
                {
                    IDictionary<string, object> entry = items.GetNode(key);
                    if (entry.GetString("description_id", "") == _avatarId)
                    {
                        IDictionary<string, object> item = entry.TryGetNode("item");
                        if (item.GetBool("is_player_created", false) && item.TryGetNode("stats").TryGetNode("health").GetDouble("amount", 0.0) <= 0.0)
                        {
                            stashNode.GetOrCreateNode(locKey, true).GetOrCreateNode("items", true)[key] = entry;
                            toRemove.Add(key);
                        }
                    }
                }

                for (int i = 0; i < toRemove.Count; i++)
                {
                    items.Remove(toRemove[i]);
                }
            }
        }
    }
}

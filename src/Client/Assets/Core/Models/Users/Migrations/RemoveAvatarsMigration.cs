// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveAvatarsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveAvatarsMigration : Migration
    {
        private readonly List<string> _locations;
        private readonly IList<IDictionary<string, object>> _avatars;

        // PORTED_RVA: 0x6013a64
        public RemoveAvatarsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _locations = node.GetStringList("locations");
            _avatars = node.GetNodeList("avatars");
        }

        // PORTED_RVA: 0x6013b28
        public override void Migrate(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationId in _locations)
            {
                if (locationsNode.ContainsKey(locationId))
                {
                    RemoveAvatars(locationsNode.GetNode(locationId));
                }
            }
        }

        // PORTED_RVA: 0x6013d30
        private void RemoveAvatars(IDictionary<string, object> locationNode)
        {
            var keysToRemove = new List<string>();
            var itemsNode = locationNode.GetOrCreateNode("characters").GetOrCreateNode("items");

            foreach (var avatarEntry in _avatars)
            {
                var avatarId = avatarEntry.GetString("avatar", "");
                var luid = avatarEntry.GetString("luid", "");
                var amount = avatarEntry.GetInt("amount", 0);

                int kept = 0;
                foreach (var key in itemsNode.Keys)
                {
                    var itemNode = itemsNode.GetNode(key).GetOrCreateNode("item");
                    var charAvatarId = itemNode.GetString("avatar_id", "");
                    var charLuid = itemNode.GetString("luid", "");
                    if (avatarId == charAvatarId && luid == charLuid)
                    {
                        if (kept < amount)
                        {
                            kept++;
                        }
                        else
                        {
                            keysToRemove.Add(key);
                        }
                    }
                }
            }

            foreach (var key in keysToRemove)
            {
                itemsNode.Remove(key);
            }
        }
    }
}

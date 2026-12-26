// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveAllAvatarsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveAllAvatarsMigration : Migration
    {
        private readonly HashSet<string> _avatars;
        private readonly HashSet<string> _characters;
        private readonly HashSet<string> _compensateItems;

        // PORTED_RVA: 0x6012620
        public RemoveAllAvatarsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _avatars = node.GetHashSetString("avatars");
            _characters = node.GetHashSetString("characters");
            _compensateItems = node.GetHashSetString("compensate_items");
        }

        // PORTED_RVA: 0x6012718
        public override void Migrate(IDictionary<string, object> node)
        {
            var inboxItems = new List<MigrationsInboxItemInfo>();
            var locationsNode = node.GetOrCreateNode("locations");
            foreach (var locationKey in locationsNode.Keys)
            {
                var locationNode = locationsNode.GetNode(locationKey);
                RemoveAvatars(locationNode, inboxItems);
            }

            if (inboxItems.Count > 0)
            {
                MigrationHelper.AddToShopInboxItems(Context, node, inboxItems);
            }
        }

        // PORTED_RVA: 0x6012af0
        private void RemoveAvatars(IDictionary<string, object> locationNode, List<MigrationsInboxItemInfo> inboxItems)
        {
            var keysToRemove = new List<string>();
            var charactersNode = locationNode.GetOrCreateNode("characters");
            var itemsNode = charactersNode.GetOrCreateNode("items");

            foreach (var key in itemsNode.Keys)
            {
                var characterNode = itemsNode.GetNode(key);
                var descriptionId = characterNode.GetString("description_id", "");
                var itemNode = characterNode.TryGetNode("item");
                var avatarId = itemNode.GetString("avatar_id", "");

                if (_characters.Contains(descriptionId) || _avatars.Contains(avatarId) || _avatars.Contains(descriptionId))
                {
                    keysToRemove.Add(key);
                    CollectCompensation(characterNode, inboxItems);
                }
            }

            foreach (var key in keysToRemove)
            {
                itemsNode.Remove(key);
            }
        }

        // PORTED_RVA: 0x60131bc
        private void CollectCompensation(IDictionary<string, object> characterNode, List<MigrationsInboxItemInfo> inboxItems)
        {
            if (_compensateItems.Count == 0)
            {
                return;
            }

            var itemNode = characterNode.TryGetNode("item");
            var inventoriesNode = itemNode.TryGetNode("inventories");
            foreach (var invKey in inventoriesNode.Keys)
            {
                var invEntry = inventoriesNode.GetNode(invKey);
                var cellsNode = invEntry.TryGetNode("inventory").TryGetNode("cells");
                foreach (var cellKey in cellsNode.Keys)
                {
                    var cellNode = cellsNode.GetNode(cellKey);
                    var stackId = cellNode.GetString("stack_id", "");
                    if (_compensateItems.Contains(stackId))
                    {
                        var stackNode = cellNode.TryGetNode("stack");
                        inboxItems.Add(new MigrationsInboxItemInfo(
                            stackId,
                            stackNode.GetInt("amount", 1),
                            stackNode.GetString("slots", ""),
                            stackNode.GetString("generation_data", "")));
                    }
                }
            }
        }
    }
}

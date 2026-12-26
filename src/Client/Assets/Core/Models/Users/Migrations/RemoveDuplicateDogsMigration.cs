// PORTED_CLASS: Assets.Core.Models.Users.Migrations.RemoveDuplicateDogsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class RemoveDuplicateDogsMigration : Migration
    {
        private const int EMPTY_UID = -1;
        private readonly string _furnitureDescriptionId = "workbench_dog_enclosure";
        private readonly HashSet<string> _dogsToCheck;
        private readonly IDictionary<string, string> _dogAvatars;
        private readonly IDictionary<string, string> _dogLocationResource;
        private readonly HashSet<int> _alreadyExistDogUids;
        private IDictionary<string, object> _homeLocationCharactersNode;
        private IDictionary<string, object> _playerResourcesNode;

        // PORTED_RVA: 0x6017980
        public RemoveDuplicateDogsMigration(IDictionary<string, object> node, MigrationContext context)
            : base(node, context)
        {
            _dogAvatars = node.TryGetDictionary("dog_avatars");
            _dogLocationResource = node.TryGetDictionary("dog_location_resource");
            _dogsToCheck = node.GetHashSetString("stacks_to_check");
            _alreadyExistDogUids = new HashSet<int>();
        }

        // PORTED_RVA: 0x6017af8
        public override void Migrate(IDictionary<string, object> node)
        {
            var playerNode = node.GetOrCreateNode("player");
            var locationsNode = node.GetOrCreateNode("locations");
            var homeNode = locationsNode.GetOrCreateNode("home");
            var playerInventoriesNode = playerNode.TryGetNode("player_inventories");
            _homeLocationCharactersNode = homeNode.GetOrCreateNode("characters");
            _playerResourcesNode = playerNode.GetOrCreateNode("resources");

            RemoveDuplicateDogs(playerInventoriesNode.TryGetNode("pets_with_you"));
            RemoveDuplicateDogs(playerInventoriesNode.TryGetNode("pets_walk_around"));
            MigrateWorkbench(node);
        }

        // PORTED_RVA: 0x60188e8
        private void MigrateWorkbench(IDictionary<string, object> node)
        {
            var locationsNode = node.GetOrCreateNode("locations");
            var homeNode = locationsNode.GetOrCreateNode("home");
            var builderNode = homeNode.GetOrCreateNode("builder");
            var furnituresNode = builderNode.GetOrCreateNode("furnitures");
            var itemsNode = furnituresNode.GetOrCreateNode("items");

            foreach (var itemKey in itemsNode.Keys)
            {
                var itemNode = itemsNode.GetNode(itemKey);
                if (itemNode.GetString("description_id", "") == _furnitureDescriptionId)
                {
                    var buildingNode = itemNode.GetOrCreateNode("building");
                    var workbenchNode = buildingNode.GetOrCreateNode("workbench");
                    var inventoriesNode = workbenchNode.GetOrCreateNode("inventories");
                    RemoveDuplicateDogs(inventoriesNode, false);
                    workbenchNode["inventories"] = inventoriesNode;
                    buildingNode["workbench"] = workbenchNode;
                    itemNode["building"] = buildingNode;
                    itemsNode[itemKey] = itemNode;
                    furnituresNode["items"] = itemsNode;
                    builderNode["furnitures"] = furnituresNode;
                    homeNode["builder"] = builderNode;
                    locationsNode["home"] = homeNode;
                    node["locations"] = locationsNode;
                    break;
                }
            }
        }

        // PORTED_RVA: 0x6017ccc
        private void RemoveDuplicateDogs(IDictionary<string, object> inventoriesNode, bool needRemoveFromLocation = true)
        {
            foreach (var invKey in inventoriesNode.Keys)
            {
                var invEntry = inventoriesNode.GetNode(invKey);
                var inventoryNode = invEntry.GetOrCreateNode("inventory");
                var cellsNode = inventoryNode.GetOrCreateNode("cells");
                var cellsToRemove = new List<string>();

                foreach (var cellKey in cellsNode.Keys)
                {
                    var cellNode = cellsNode.GetNode(cellKey);
                    var stackId = cellNode.GetString("stack_id", "");
                    if (_dogsToCheck.Contains(stackId))
                    {
                        var stackNode = cellNode.GetOrCreateNode("stack");
                        var uid = stackNode.GetInt("uid", EMPTY_UID);
                        if (uid != EMPTY_UID)
                        {
                            if (_alreadyExistDogUids.Contains(uid))
                            {
                                cellsToRemove.Add(cellKey);
                            }
                            else
                            {
                                _alreadyExistDogUids.Add(uid);
                            }
                        }
                    }
                }

                foreach (var cellKey in cellsToRemove)
                {
                    if (needRemoveFromLocation)
                    {
                        RemoveDogFromLocation(_dogAvatars[cellKey]);
                        RemoveDogLocationResource(_dogLocationResource[cellKey]);
                    }

                    cellsNode.Remove(cellKey);
                }

                inventoryNode["cells"] = cellsNode;
                invEntry["inventory"] = inventoryNode;
            }
        }

        // PORTED_RVA: 0x6019894
        private void RemoveDogLocationResource(string resourceId)
        {
            var resourceNode = _playerResourcesNode.GetOrCreateNode(resourceId);
            resourceNode["amount"] = 0;
        }

        // PORTED_RVA: 0x601926c
        private void RemoveDogFromLocation(string dogAvatar)
        {
            var itemsNode = _homeLocationCharactersNode.GetOrCreateNode("items");
            var keysToRemove = new List<string>();
            foreach (var key in itemsNode.Keys)
            {
                var itemNode = itemsNode.GetNode(key);
                if (itemNode.GetString("description_id", "") == dogAvatar)
                {
                    keysToRemove.Add(key);
                }
            }

            foreach (var key in keysToRemove)
            {
                itemsNode.Remove(key);
            }

            _homeLocationCharactersNode["items"] = itemsNode;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.ReduceHomeChestsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class ReduceHomeChestsMigration : Migration
    {
        private readonly HashSet<string> _chestsToMigrate;
        private readonly int _maxChestsCount;
        private Dictionary<string, string> _stackToInboxItemMap;
        private IDictionary<string, string> _substitution;
        private readonly string _compensationFurnitureId;
        private readonly string _compensationResourceId;

        // PORTED_RVA: 0x6041cfc
        public ReduceHomeChestsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _chestsToMigrate = node.GetHashSetString("chests_to_migrate");
            _maxChestsCount = node.GetInt("max_chests_count", 0);
            _substitution = new Dictionary<string, string>();
            IDictionary<string, object> subNode = node.GetOrCreateNode("stack_id_to_inbox_item_id_substitution");
            foreach (KeyValuePair<string, object> kvp in subNode)
            {
                _substitution[kvp.Key] = kvp.Value.ToString();
            }
            _compensationFurnitureId = node.GetString("compensation_furniture_id", "");
            _compensationResourceId = node.GetString("compensation_resource_id", "");
        }

        // PORTED_RVA: 0x60421ec
        public override void Migrate(IDictionary<string, object> node)
        {
            _stackToInboxItemMap = GetStackToInboxItemMap();
            IDictionary<string, object> playerNode = node.GetNode("player");
            IDictionary<string, object> furnituresNode = node.GetOrCreateNode("locations")
                .GetOrCreateNode("home")
                .GetOrCreateNode("builder")
                .GetOrCreateNode("furnitures");
            IDictionary<string, IDictionary<string, object>> chestNodes = GetChestNodes(furnituresNode);
            List<ChestToMigrate> chests = BuildChests(chestNodes);
            ShopInboxRelocator shopRelocator = new ShopInboxRelocator(Context.References, playerNode.GetOrCreateNode("shop_inbox"), _stackToInboxItemMap, _substitution);
            Compensation(playerNode, chests, shopRelocator);
            if (chestNodes.Count > _maxChestsCount)
            {
                MigrateChests(chestNodes, furnituresNode, playerNode, chests, shopRelocator);
            }
        }

        // PORTED_RVA: 0x6042fac
        private void Compensation(IDictionary<string, object> playerNode, List<ChestToMigrate> chests, ShopInboxRelocator shopRelocator)
        {
            int furnitureCount = GetCompensationFurnitureCount(chests);
            int inboxCount = shopRelocator.GetInboxItemsCount(_compensationFurnitureId);
            IDictionary<string, object> playerInventoriesNode = playerNode.GetOrCreateNode("character").GetOrCreateNode("inventories");
            RawInventories playerInventories = new RawInventories(playerInventoriesNode, Context.References);
            int playerStackCount = playerInventories.GetStackAmount(_compensationFurnitureId);
            int total = furnitureCount + inboxCount + playerStackCount;
            if (total > 0)
            {
                SetCompensationToPlayer(playerNode, total);
            }
        }

        // PORTED_RVA: 0x6043758
        private void SetCompensationToPlayer(IDictionary<string, object> playerNode, int compensationCount)
        {
            IDictionary<string, object> resourcesNode = playerNode.GetOrCreateNode("resources");
            IDictionary<string, object> resourceNode = resourcesNode.GetOrCreateNode(_compensationResourceId);
            resourceNode["amount"] = compensationCount;
            resourcesNode[_compensationResourceId] = resourceNode;
            playerNode["resources"] = resourcesNode;
        }

        // PORTED_RVA: 0x60430e0
        private void MigrateChests(IDictionary<string, IDictionary<string, object>> chestNodes, IDictionary<string, object> furnituresNode, IDictionary<string, object> playerNode, List<ChestToMigrate> chests, ShopInboxRelocator shopRelocator)
        {
            chests.Sort(ChestsSort);
            List<ChestToMigrate> chestsToDelete = GetChestsToDelete(chests);
            IDictionary<string, List<IInventoryStack>> relocatingStacks = GetRelocatingStacks(chests);
            ClearChests(chests);
            chests.RemoveRange(_maxChestsCount, chestsToDelete.Count);
            FillChests(chests, relocatingStacks);
            FillChestsWithGradeUp(chests, relocatingStacks);
            PlaceItemsToShopBox(relocatingStacks, playerNode, shopRelocator);
            RemoveChests(chestsToDelete, furnituresNode);
            DisposeChests(chests);
            DisposeChests(chestsToDelete);
        }

        // PORTED_RVA: 0x60446c4
        private void FillChestsWithGradeUp(List<ChestToMigrate> chests, IDictionary<string, List<IInventoryStack>> stacksToRelocate)
        {
            while (stacksToRelocate.Count > 0)
            {
                FillChests(chests, stacksToRelocate);
                if (!GradeUpMinChest(chests))
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x6044288
        private void FillChests(List<ChestToMigrate> chests, IDictionary<string, List<IInventoryStack>> stacksToRelocate)
        {
            foreach (ChestToMigrate chest in chests)
            {
                foreach (RawInventoryCell cell in chest.GetAllCells())
                {
                    if (cell.IsEmpty)
                    {
                        IInventoryStack stack = GetStack(stacksToRelocate);
                        if (stack == null)
                        {
                            return;
                        }
                        cell.AddStack(stack);
                    }
                }
            }
        }

        // PORTED_RVA: 0x6045254
        private IInventoryStack GetStack(IDictionary<string, List<IInventoryStack>> stacksToRelocate)
        {
            List<string> emptyKeys = new List<string>();
            IInventoryStack result = null;
            foreach (KeyValuePair<string, List<IInventoryStack>> kvp in stacksToRelocate)
            {
                List<IInventoryStack> list = kvp.Value;
                if (list.Count > 0)
                {
                    result = list[0];
                    list.RemoveAt(0);
                    if (list.Count == 0)
                    {
                        emptyKeys.Add(kvp.Key);
                    }
                    break;
                }
                emptyKeys.Add(kvp.Key);
            }
            foreach (string key in emptyKeys)
            {
                stacksToRelocate.Remove(key);
            }
            return result;
        }

        // PORTED_RVA: 0x6044154
        private static void ClearChests(List<ChestToMigrate> chests)
        {
            foreach (ChestToMigrate chest in chests)
            {
                chest.ClearChest();
            }
        }

        // PORTED_RVA: 0x6043ab0
        private IDictionary<string, List<IInventoryStack>> GetRelocatingStacks(List<ChestToMigrate> chests)
        {
            Dictionary<string, List<IInventoryStack>> result = new Dictionary<string, List<IInventoryStack>>();
            foreach (ChestToMigrate chest in chests)
            {
                foreach (RawInventoryCell cell in chest.GetFilledCells())
                {
                    if (!result.TryGetValue(cell.Stack.Id, out List<IInventoryStack> list))
                    {
                        list = new List<IInventoryStack> { cell.Stack };
                        result[cell.Stack.Id] = list;
                    }
                    else
                    {
                        Merge(list[list.Count - 1], cell.Stack, list);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6045828
        private void Merge(IInventoryStack stack, IInventoryStack cellStack, List<IInventoryStack> stackList)
        {
            int freeSpace = stack.DefaultMaxAmount() - stack.GetAmount();
            int cellAmount = cellStack.GetAmount();
            if (freeSpace != 0)
            {
                if (cellAmount <= freeSpace)
                {
                    stack.ChangeAmount(cellAmount);
                    return;
                }
                stack.ChangeAmount(freeSpace);
                cellStack.ChangeAmount(-freeSpace);
            }
            stackList.Add(cellStack);
        }

        // PORTED_RVA: 0x604323c
        private int GetCompensationFurnitureCount(List<ChestToMigrate> chests)
        {
            int count = 0;
            foreach (ChestToMigrate chest in chests)
            {
                if (chest.DescriptionId == _compensationFurnitureId)
                {
                    count++;
                }
                count += chest.GetStackAmount(_compensationFurnitureId);
            }
            return count;
        }

        // PORTED_RVA: 0x60451c8
        private bool GradeUpMinChest(List<ChestToMigrate> chests)
        {
            for (int i = chests.Count - 1; i >= 0; i--)
            {
                if (chests[i].TryUpgrade())
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x604246c
        private Dictionary<string, string> GetStackToInboxItemMap()
        {
            Dictionary<string, ShopInboxItemDescription> items = Context.References.ShopInboxItemsDescription.Items;
            Dictionary<string, string> map = new Dictionary<string, string>(items.Count);
            foreach (KeyValuePair<string, ShopInboxItemDescription> kvp in items)
            {
                map[kvp.Value.StackId] = kvp.Key;
            }
            return map;
        }

        // PORTED_RVA: 0x6044ba0
        private void RemoveChests(List<ChestToMigrate> chestsToDelete, IDictionary<string, object> furnituresNode)
        {
            IDictionary<string, object> itemsNode = furnituresNode.GetOrCreateNode("items");
            foreach (ChestToMigrate chest in chestsToDelete)
            {
                itemsNode.Remove(chest.ItemPlace);
            }
            List<object> values = new List<object>(itemsNode.Values);
            itemsNode.Clear();
            for (int i = 0; i < values.Count; i++)
            {
                itemsNode[i.ToString()] = values[i];
            }
            furnituresNode["index"] = itemsNode.Count;
        }

        // PORTED_RVA: 0x6044798
        private void PlaceItemsToShopBox(IDictionary<string, List<IInventoryStack>> stacksToRelocate, IDictionary<string, object> playerNode, ShopInboxRelocator relocator)
        {
            List<IInventoryStack> allStacks = new List<IInventoryStack>();
            foreach (List<IInventoryStack> list in stacksToRelocate.Values)
            {
                allStacks.AddRange(list);
            }
            relocator.AddItems(allStacks);
            stacksToRelocate.Clear();
        }

        // PORTED_RVA: 0x6045f2c
        private int FillEmptyCells(List<ChestToMigrate> chests, List<RawInventoryCell> emptyCells, List<RawInventoryCell> cellsToRelocate, int lastRelocatedIndex = 0)
        {
            emptyCells.AddRange(GetFreeEmptyCells(chests));
            while (lastRelocatedIndex < emptyCells.Count && lastRelocatedIndex < cellsToRelocate.Count)
            {
                emptyCells[lastRelocatedIndex].Place(cellsToRelocate[lastRelocatedIndex]);
                lastRelocatedIndex++;
            }
            return lastRelocatedIndex;
        }

        // PORTED_RVA: 0x6046024
        private List<RawInventoryCell> GetFreeEmptyCells(List<ChestToMigrate> chests)
        {
            List<RawInventoryCell> result = new List<RawInventoryCell>();
            foreach (ChestToMigrate chest in chests)
            {
                result.AddRange(chest.GetEmptyCells());
            }
            return result;
        }

        // PORTED_RVA: 0x60461c8
        private List<RawInventoryCell> GetRelocatingCells(List<ChestToMigrate> chestsToDelete)
        {
            List<RawInventoryCell> result = new List<RawInventoryCell>();
            foreach (ChestToMigrate chest in chestsToDelete)
            {
                result.AddRange(chest.GetFilledCells());
            }
            return result;
        }

        // PORTED_RVA: 0x6043970
        private List<ChestToMigrate> GetChestsToDelete(List<ChestToMigrate> chests)
        {
            List<ChestToMigrate> result = new List<ChestToMigrate>();
            for (int i = _maxChestsCount; i < chests.Count; i++)
            {
                result.Add(chests[i]);
            }
            return result;
        }

        // PORTED_RVA: 0x604636c
        private int CellsSort(RawInventoryCell x, RawInventoryCell y)
        {
            bool xContains = _stackToInboxItemMap.ContainsKey(x.Stack.Id);
            bool yContains = _stackToInboxItemMap.ContainsKey(y.Stack.Id);
            if (xContains && yContains)
            {
                if (x.Cost > y.Cost)
                {
                    return -1;
                }
                if (x.Cost < y.Cost)
                {
                    return 1;
                }
                return 0;
            }
            if (xContains)
            {
                return 1;
            }
            if (yContains)
            {
                return -1;
            }
            return 0;
        }

        // PORTED_RVA: 0x6046524
        private int ChestsSort(ChestToMigrate x, ChestToMigrate y)
        {
            int xSize = x.GetInventorySize();
            int ySize = y.GetInventorySize();
            if (xSize > ySize)
            {
                return -1;
            }
            if (xSize < ySize)
            {
                return 1;
            }
            int xFilled = x.GetFilledSize();
            int yFilled = y.GetFilledSize();
            return xFilled > yFilled ? -1 : 0;
        }

        // PORTED_RVA: 0x6042ac0
        private List<ChestToMigrate> BuildChests(IDictionary<string, IDictionary<string, object>> chestNodes)
        {
            List<ChestToMigrate> result = new List<ChestToMigrate>();
            foreach (KeyValuePair<string, IDictionary<string, object>> kvp in chestNodes)
            {
                result.Add(new ChestToMigrate(kvp.Key, kvp.Value, Context.References));
            }
            return result;
        }

        // PORTED_RVA: 0x604268c
        private IDictionary<string, IDictionary<string, object>> GetChestNodes(IDictionary<string, object> furnituresNode)
        {
            Dictionary<string, IDictionary<string, object>> result = new Dictionary<string, IDictionary<string, object>>();
            IDictionary<string, object> itemsNode = furnituresNode.GetOrCreateNode("items");
            foreach (KeyValuePair<string, object> kvp in itemsNode)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)kvp.Value;
                string descId = itemNode.GetString("description_id", "");
                if (_chestsToMigrate.Contains(descId))
                {
                    result[kvp.Key] = itemNode;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x6045094
        private void DisposeChests(List<ChestToMigrate> chests)
        {
            foreach (ChestToMigrate chest in chests)
            {
                chest.Dispose();
            }
        }
    }
}

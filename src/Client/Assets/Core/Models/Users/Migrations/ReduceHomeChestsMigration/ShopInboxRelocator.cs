// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.ShopInboxRelocator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class ShopInboxRelocator
    {
        private readonly IDictionary<string, object> _shopNode;
        private readonly Dictionary<string, string> _stackToInboxItemMap;
        private readonly IDictionary<string, string> _substitution;
        private readonly References _references;
        private readonly IList<object> _items;
        private readonly IDictionary<string, List<IDictionary<string, object>>> _sortedItems;
        private IDictionary<string, object> _item;
        private string _inboxId;

        // PORTED_RVA: 0x6042e90
        public ShopInboxRelocator(References references, IDictionary<string, object> shopNode, Dictionary<string, string> stackToInboxItemMap, IDictionary<string, string> substitution)
        {
            _references = references;
            _shopNode = shopNode;
            _stackToInboxItemMap = stackToInboxItemMap;
            _substitution = substitution;
            _items = shopNode.GetObjectList("items");
            _sortedItems = new Dictionary<string, List<IDictionary<string, object>>>();
        }

        // PORTED_RVA: 0x6045b68
        public void AddItems(IEnumerable<IInventoryStack> stacks)
        {
            List<RawInventoryCell> cells = new List<RawInventoryCell>();
            foreach (IInventoryStack stack in stacks)
            {
                cells.Add(new RawInventoryCell("", stack, _references));
            }
            AddItems(cells);
        }

        // PORTED_RVA: 0x60465ac
        public void AddItems(IEnumerable<RawInventoryCell> cells)
        {
            foreach (object obj in _items)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)obj;
                string id = itemNode.GetString("id", "");
                AddSortItem(id, itemNode);
            }
            _items.Clear();
            foreach (RawInventoryCell cell in cells)
            {
                AddItem(cell);
            }
            foreach (List<IDictionary<string, object>> list in _sortedItems.Values)
            {
                foreach (IDictionary<string, object> itemNode in list)
                {
                    _items.Add(itemNode);
                }
            }
            _shopNode["items"] = _items;
        }

        // PORTED_RVA: 0x604754c
        private void AddItem(RawInventoryCell cell)
        {
            _inboxId = GetInboxItemId(cell);
            if (string.IsNullOrEmpty(_inboxId))
            {
                return;
            }
            _item = GetItemNode(_inboxId, cell);
            AddSortItem(_inboxId, _item);
        }

        // PORTED_RVA: 0x60433b4
        public int GetInboxItemsCount(string stackId)
        {
            string inboxId = GetInboxItemIdByStackId(stackId);
            if (string.IsNullOrEmpty(inboxId))
            {
                return 0;
            }
            int count = 0;
            foreach (object obj in _items)
            {
                IDictionary<string, object> itemNode = (IDictionary<string, object>)obj;
                if (itemNode.GetString("id", "") == stackId)
                {
                    count += itemNode.GetInt("count", 0);
                }
            }
            return count;
        }

        // PORTED_RVA: 0x6047080
        private void AddSortItem(string inboxId, IDictionary<string, object> newItem)
        {
            if (!_sortedItems.TryGetValue(inboxId, out List<IDictionary<string, object>> list))
            {
                list = new List<IDictionary<string, object>>();
                _sortedItems[inboxId] = list;
            }
            else
            {
                IDictionary<string, object> lastItem = list[list.Count - 1];
                ShopInboxItemDescription itemDesc = _references.ShopInboxItemsDescription.Items[inboxId];
                ShopInboxItemGroupDescription groupDesc = _references.ShopInboxItemsDescription.Groups[itemDesc.GroupId];
                int lastCount = lastItem.GetInt("count", 0);
                int maxAmount = groupDesc.MaxAmount;
                int freeSpace = maxAmount - lastCount;
                int newCount = newItem.GetInt("count", 0);
                if (freeSpace > 0)
                {
                    if (newCount - freeSpace == 0 || newCount < freeSpace)
                    {
                        lastItem["count"] = newCount + lastCount;
                        return;
                    }
                    lastItem["count"] = maxAmount;
                    newItem["count"] = newCount - freeSpace;
                }
            }
            list.Add(newItem);
        }

        // PORTED_RVA: 0x604767c
        private IDictionary<string, object> GetItemNode(string inboxId, RawInventoryCell cell)
        {
            IDictionary<string, object> cellNode = cell.CellNode;
            int slots = cellNode.GetOrCreateNode("stack").GetInt("slots", -1);
            cellNode.Clear();
            cellNode["id"] = inboxId;
            cellNode["count"] = cell.Stack.GetAmount();
            if (slots != -1)
            {
                cellNode["slots"] = slots;
            }
            return cellNode;
        }

        // PORTED_RVA: 0x60475c8
        private string GetInboxItemId(RawInventoryCell cell)
        {
            return GetInboxItemIdByStackId(cell.Stack.Id);
        }

        // PORTED_RVA: 0x60479c0
        private string GetInboxItemIdByStackId(string stackId)
        {
            if (_substitution.TryGetValue(stackId, out string inboxId))
            {
                return inboxId;
            }
            if (_stackToInboxItemMap.TryGetValue(stackId, out inboxId))
            {
                return inboxId;
            }
            return "";
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Equip.InventoryExpansionBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class InventoryExpansionBehaviour : EquipBehaviour
    {
        private readonly string _inventoryId;
        private readonly string _expansionId;
        private readonly int _count;

        // PORTED_RVA: 0x5dd74f0
        public string InventoryId => _inventoryId;

        // PORTED_RVA: 0x5dd74f8
        public InventoryExpansionBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventoryId = descrNode.GetString("inventory_id");
            _expansionId = descrNode.GetString("inventory");
            _count = descrNode.GetInt("count", 1);
        }

        // PORTED_RVA: 0x5dd75f4
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            IInventories inventories = entity.Get<IInventories>(_inventoryId);
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            int currentCount = CountParts(inventories);
            for (int i = currentCount; i < _count; i++)
            {
                inventories.AddInventory(new Inventory(
                    entity,
                    _expansionId,
                    inventories.InventoryParts.Count,
                    description,
                    inventories.Owned,
                    new Dictionary<string, object>()));
            }
        }

        // PORTED_RVA: 0x5dd7b3c
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            if (stack is IDurabilityInventoryStack durabilityStack && durabilityStack.Durability <= 0)
            {
                return;
            }

            IInventories inventories = entity.Get<IInventories>(_inventoryId);
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            for (int i = inventories.InventoryParts.Count - 1; i >= 0; i--)
            {
                if (inventories.InventoryParts[i].Description == description)
                {
                    inventories.RemoveInventory(i);
                }
            }
        }

        // PORTED_RVA: 0x5dd7f04
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }

        // PORTED_RVA: 0x5dd7f08
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            IInventories inventories = entity.Get<IInventories>(_inventoryId);
            if (other != null && other.Entity == entity && IsExpansionCell(inventories, other))
            {
                return false;
            }

            int lastOccupiedPosition = FindLastOccupiedExpansionPosition(inventories);
            if (lastOccupiedPosition < 0)
            {
                return true;
            }

            return lastOccupiedPosition < GetNewExpansionCapacity(entity, other);
        }

        // PORTED_RVA: 0x5dd80a8
        private bool IsExpansionCell(IInventories inventories, IInventoryCell cell)
        {
            foreach (IInventory part in inventories.InventoryParts)
            {
                if (part.Description.Id == _expansionId && part.Cells.Contains(cell))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5dd8b9c
        public List<KeyValuePair<int, IInventoryStack>> CaptureCarriedStacks(IEntity entity)
        {
            IInventories inventories = entity.Get<IInventories>(_inventoryId);
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            List<KeyValuePair<int, IInventoryStack>> carried = new List<KeyValuePair<int, IInventoryStack>>();
            int position = 0;
            foreach (IInventory part in inventories.InventoryParts)
            {
                if (part.Description != description)
                {
                    continue;
                }

                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        carried.Add(new KeyValuePair<int, IInventoryStack>(position, cell.Stack));
                    }

                    position++;
                }
            }

            return carried;
        }

        // PORTED_RVA: 0x5dd921c
        public void RestoreCarriedStacks(IEntity entity, List<KeyValuePair<int, IInventoryStack>> carried)
        {
            IInventories inventories = entity.Get<IInventories>(_inventoryId);
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            List<KeyValuePair<int, int>> expansionCells = new List<KeyValuePair<int, int>>();
            for (int partIdx = 0; partIdx < inventories.InventoryParts.Count; partIdx++)
            {
                if (inventories.InventoryParts[partIdx].Description == description)
                {
                    for (int cellIdx = 0; cellIdx < inventories.InventoryParts[partIdx].Cells.Count; cellIdx++)
                    {
                        expansionCells.Add(new KeyValuePair<int, int>(partIdx, cellIdx));
                    }
                }
            }

            foreach (KeyValuePair<int, IInventoryStack> pair in carried)
            {
                if (pair.Key < expansionCells.Count)
                {
                    KeyValuePair<int, int> target = expansionCells[pair.Key];
                    inventories.Add(pair.Value, target.Key, target.Value);
                }
                else
                {
                    inventories.Add(pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x5dd83a4
        private int FindLastOccupiedExpansionPosition(IInventories inventories)
        {
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            int position = 0;
            int lastOccupied = -1;
            foreach (IInventory part in inventories.InventoryParts)
            {
                if (part.Description != description)
                {
                    continue;
                }

                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        lastOccupied = position;
                    }

                    position++;
                }
            }

            return lastOccupied;
        }

        // PORTED_RVA: 0x5dd8854
        private int GetNewExpansionCapacity(IEntity entity, IInventoryCell other)
        {
            if (other == null || other.IsEmpty())
            {
                return 0;
            }

            References references = entity.Context.References;
            if (!references.Items.TryGetValue(other.Stack.Id, out ItemDescription itemDescription) ||
                !(itemDescription is EquipItemDescription equipItemDescription) ||
                !(equipItemDescription.EquipBehaviour is InventoryExpansionBehaviour otherExpansion) ||
                otherExpansion._inventoryId != _inventoryId)
            {
                return 0;
            }

            return references.Inventories[otherExpansion._expansionId].Cells.Count * otherExpansion._count;
        }

        // PORTED_RVA: 0x5dd7938
        private int CountParts(IInventories inventories)
        {
            InventoryDescription description = References.Instance.Inventories[_expansionId];
            List<IInventory> parts = inventories.InventoryParts;
            int count = 0;
            for (int i = 0; i < parts.Count; i++)
            {
                if (parts[i].Description == description)
                {
                    count++;
                }
            }

            return count;
        }
    }
}

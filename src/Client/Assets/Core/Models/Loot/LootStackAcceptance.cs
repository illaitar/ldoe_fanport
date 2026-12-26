// PORTED_CLASS: Assets.Core.Models.Loot.LootStackAcceptance
using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Loot
{
    public static class LootStackAcceptance
    {
        // PORTED_RVA: 0x5cd3530
        public static ValueTuple<bool, int> CollectAcceptedTags(IInventories inventories, HashSet<string> acceptedTags, Dictionary<string, int> occupiedUnits = default)
        {
            acceptedTags.Clear();
            occupiedUnits?.Clear();
            if (inventories == null)
            {
                return new ValueTuple<bool, int>(false, 0);
            }

            int usableCells = 0;
            bool acceptsAnyTag = false;
            foreach (IInventoryCell cell in inventories.Cells)
            {
                InventoryCellDescription description = cell.Description;
                if (description != null && cell.IsAccessible && CanReceiveLoot(description))
                {
                    if (cell.IsEmpty())
                    {
                        usableCells++;
                    }
                    else
                    {
                        AddOccupiedUnits(occupiedUnits, cell.Stack);
                    }

                    if (description is TagInventoryCellDescription tagCell)
                    {
                        acceptedTags.Add(tagCell.Tag);
                    }
                    else
                    {
                        acceptsAnyTag = true;
                    }
                }
            }

            return new ValueTuple<bool, int>(acceptsAnyTag, usableCells);
        }

        // PORTED_RVA: 0x5cd9c48
        private static void AddOccupiedUnits(Dictionary<string, int> occupiedUnits, IInventoryStack stack)
        {
            if (occupiedUnits == null || stack == null)
            {
                return;
            }

            occupiedUnits.TryGetValue(stack.Id, out int current);
            occupiedUnits[stack.Id] = current + stack.GetAmount();
        }

        // PORTED_RVA: 0x5cd3c18
        public static ValueTuple<bool, int> CollectAcceptedTags(Dictionary<string, InventoryCellDescription> cells, HashSet<string> acceptedTags)
        {
            acceptedTags.Clear();
            if (cells == null)
            {
                return new ValueTuple<bool, int>(false, 0);
            }

            int usableCells = 0;
            bool acceptsAnyTag = false;
            foreach (InventoryCellDescription description in cells.Values)
            {
                if (CanReceiveLoot(description))
                {
                    usableCells++;
                    if (description is TagInventoryCellDescription tagCell)
                    {
                        acceptedTags.Add(tagCell.Tag);
                    }
                    else
                    {
                        acceptsAnyTag = true;
                    }
                }
            }

            return new ValueTuple<bool, int>(acceptsAnyTag, usableCells);
        }

        // PORTED_RVA: 0x5cd9bc4
        public static bool CanReceiveLoot(InventoryCellDescription description)
        {
            if (!description.Writable)
            {
                return !(description is TagInventoryCellDescription);
            }

            return true;
        }

        // PORTED_RVA: 0x5cd4540
        public static bool IsAccepted(HashSet<string> stackTags, HashSet<string> acceptedTags, bool acceptsAnyTag)
        {
            if (acceptsAnyTag)
            {
                return true;
            }

            if (stackTags == null || stackTags.Count == 0 || acceptedTags.Count == 0)
            {
                return false;
            }

            foreach (string tag in acceptedTags)
            {
                if (stackTags.Contains(tag))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

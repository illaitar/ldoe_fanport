using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public abstract class InventoriesSorter<TKey> : TypedDescription, IInventoryStacksInDepthSorter, IInventoriesSorter, IDescription, IIdentified
    {
        public bool Descending { get; }

        public IInventoryStacksInDepthSorter InDepthSorter { get; }

        protected abstract Func<IInventoryStack, TKey> KeySelector { get; }

        protected virtual IComparer<TKey> KeyComparer => null;

        protected InventoriesSorter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Descending = descrNode.GetBool("descending");
            IDictionary<string, object> node = descrNode.TryGetNode("then_by");
            InDepthSorter = (IInventoryStacksInDepthSorter)FactoryManager.Factory.Build<IInventoriesSorter>(
                node.GetString("type", ""),
                new object[] { node });
        }

        void IInventoriesSorter.Sort(IInventories inventories, bool inversed)
        {
            IOrderedEnumerable<IInventoryStack> ordered = IsActualDescending(Descending, inversed)
                ? inventories.Stacks.OrderByDescending(KeySelector, KeyComparer)
                : inventories.Stacks.OrderBy(KeySelector, KeyComparer);
            List<IInventoryStack> stacks = InDepthSorter.ThenBy(ordered, false).ToList();
            RefillInventories(inventories, stacks);
        }

        public IOrderedEnumerable<IInventoryStack> ThenBy(IOrderedEnumerable<IInventoryStack> stacks, bool inversed)
        {
            return IsActualDescending(Descending, inversed)
                ? stacks.ThenByDescending(KeySelector, KeyComparer)
                : stacks.ThenBy(KeySelector, KeyComparer);
        }

        private static bool IsActualDescending(bool descending, bool inversed)
        {
            return descending ^ inversed;
        }

        private static void RefillInventories(IInventories inventories, List<IInventoryStack> stacks)
        {
            int num = 0;
            foreach (IInventoryCell cell in inventories.InventoryParts.SelectMany((IInventory inventory) => inventory.Cells))
            {
                if (!cell.IsEmpty())
                {
                    if (num < stacks.Count && cell.Stack == stacks[num])
                    {
                        num++;
                        continue;
                    }
                    cell.Clear();
                }
                if (num < stacks.Count)
                {
                    cell.Add(stacks[num]);
                    num++;
                }
            }
        }
    }
}

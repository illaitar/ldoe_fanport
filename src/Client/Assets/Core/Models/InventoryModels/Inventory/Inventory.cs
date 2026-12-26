using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.InventoryModels.Inventory
{
    public class Inventory : IInventory, IIdentified, ISerializableObject
    {
        public event InventoryHandler Changed;

        public event Action<IInventoryCell, IInventoryStack> StackAdded;

        public event Action<IInventoryCell, IInventoryStack> StackRemoved;

        public event InventoryCellStackAmountChangedHandler StackAmountChanged;

        public bool IsSerializable => true;

        public IEntity Entity { get; }

        public string Id { get; }

        public List<IInventoryCell> Cells { get; }

        public int Index { get; }

        public InventoryDescription Description { get; }

        public Inventory(IEntity entity, string id, int index, InventoryDescription description, bool owned, IDictionary<string, object> initNode)
        {
            Entity = entity;
            Id = id;
            Description = description;
            Index = index;
            IDictionary<string, object> node = initNode.TryGetNode("cells");
            Cells = new List<IInventoryCell>(Description.Cells.Count);
            foreach (KeyValuePair<string, InventoryCellDescription> cellPair in Description.Cells)
            {
                InventoryCellDescription value = cellPair.Value;
                IInventoryCell cell = FactoryManager.Factory.Build<IInventoryCell>(
                    value.Type,
                    new object[] { entity, value.Id, Index, value, owned, node.TryGetNode(value.Id) });
                cell.SetIndex(Cells.Count);
                cell.Changed += OnCellChanged;
                cell.StackAdded += OnCellStackAdded;
                cell.StackRemoved += OnCellStackRemoved;
                cell.StackAmountChanged += OnCellStackAmountChanged;
                Cells.Add(cell);
            }
        }

        private void OnCellStackAmountChanged(string stackId, int prevAmount, int newAmount)
        {
            StackAmountChanged?.Invoke(stackId, prevAmount, newAmount);
        }

        private void OnCellStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            StackRemoved?.Invoke(cell, stack);
        }

        private void OnCellStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            StackAdded?.Invoke(cell, stack);
        }

        private void OnCellChanged(IInventoryCell cell)
        {
            CallChanged();
        }

        public bool Contains(string stackId)
        {
            for (int i = 0; i < Cells.Count; i++)
            {
                IInventoryCell cell = Cells[i];
                if (!cell.IsEmpty() && cell.Stack.Id == stackId)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsEmpty()
        {
            for (int i = 0; i < Cells.Count; i++)
            {
                if (!Cells[i].IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }

        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("id", Id);
            writer.NextValue();
            writer.WriteKey("inventory");
            writer.WriteDictionaryStart();
            writer.WriteKey("cells");
            writer.WriteDictionaryStart();
            bool flag = false;
            foreach (IInventoryCell cell in Cells)
            {
                if (!cell.IsEmpty())
                {
                    if (flag)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(cell.Id, cell);
                    flag = true;
                }
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}

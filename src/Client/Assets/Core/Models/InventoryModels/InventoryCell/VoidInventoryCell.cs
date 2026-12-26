using System;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class VoidInventoryCell : IInventoryCell, ITyped, IIdentified, IModel, ISerializableObject
    {
        public static IInventoryCell Instance { get; } = new VoidInventoryCell();

        public string Type => string.Empty;

        public string Id => string.Empty;

        public bool IsSerializable => false;

        public int InventoryIndex { get; }

        public int CellIndex { get; }

        public IInventoryStack Stack { get; }

        public InventoryCellDescription Description { get; }

        public IEntity Entity { get; }

        public bool IsAccessible => false;

        public event InventoryCellHandler Changed
        {
            add { }
            remove { }
        }

        public event InventoryCellAddStackHandler StackAdded
        {
            add { }
            remove { }
        }

        public event InventoryCellRemoveStackHandler StackRemoved
        {
            add { }
            remove { }
        }

        public event InventoryCellStackAmountChangedHandler StackAmountChanged
        {
            add { }
            remove { }
        }

        private VoidInventoryCell()
        {
            Description = new InventoryCellDescription(string.Empty, EmptyRaw.Default);
        }

        public bool Check(IInventoryStack stack)
        {
            return false;
        }

        public void Add(IInventoryStack stack)
        {
        }

        public bool CheckRemove(IInventoryCell other)
        {
            return false;
        }

        public void Clear()
        {
        }

        public void Exchange(IInventoryStack stack)
        {
        }

        public void Exchange(IInventoryCell other)
        {
        }

        public int GetPriority(string stackId)
        {
            return -1000;
        }

        public bool IsRemovable()
        {
            return true;
        }

        public bool IsEmpty()
        {
            return true;
        }

        public void SetRemovable(bool isRemovable)
        {
        }

        public bool CheckActive(IArguments arguments)
        {
            return false;
        }

        public bool CheckPlaceStack(IArguments args = null)
        {
            return false;
        }

        public bool CheckToStack(string stackId)
        {
            return false;
        }

        public void SetIndex(int cellIndex)
        {
        }

        public void SetAccessible(bool accessible)
        {
        }

        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}

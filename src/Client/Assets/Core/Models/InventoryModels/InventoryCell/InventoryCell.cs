using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public abstract class InventoryCell : IInventoryCell, ITyped, IIdentified, IModel, ISerializableObject
    {
        private bool _isAccessible;
        private bool _isRemovable;

        public event InventoryCellHandler Changed;

        public event InventoryCellAddStackHandler StackAdded;

        public event InventoryCellRemoveStackHandler StackRemoved;

        public event InventoryCellStackAmountChangedHandler StackAmountChanged;

        public bool IsSerializable => true;

        public IInventoryStack Stack { get; private set; }

        public int CellIndex { get; private set; }

        public string Id { get; }

        public int InventoryIndex { get; }

        public InventoryCellDescription Description { get; }

        public string Type => Description.Type;

        public IEntity Entity { get; }

        public bool IsAccessible => _isAccessible;

        protected InventoryCell(IEntity entity, string id, int inventoryIndex, InventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
        {
            Id = id;
            Description = description;
            InventoryIndex = inventoryIndex;
            _isAccessible = true;
            Entity = entity;
            _isRemovable = Description.Removable;
            string stackId = initNode.GetString("stack_id", "");
            if (stackId == string.Empty)
            {
                return;
            }
            if (!References.Instance.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription value))
            {
                AnalyticsManager.TrackClientError("error_id_26_reason_stack_" + stackId, "");
                return;
            }
            Stack = FactoryManager.Factory.Build<IInventoryStack>(
                value.Type,
                new object[] { stackId, value, initNode.TryGetNode("stack") });
            if (owned)
            {
                GameManager.Instance.Player?.InventoryDB?.Add(Stack);
            }
            StackAttach();
            ClearEmptyStack();
        }

        public abstract bool Check(IInventoryStack stack);

        public abstract bool CheckRemove(IInventoryCell other);

        public virtual void Exchange(IInventoryStack stack)
        {
            Clear();
            Add(stack);
        }

        public void Exchange(IInventoryCell other)
        {
            InventoryCell inventoryCell = (InventoryCell)other;
            IInventoryStack otherStack = inventoryCell.Stack;
            IInventoryStack thisStack = Stack;
            InventoryCellHandler otherChanged = inventoryCell.Changed;
            InventoryCellHandler thisChanged = Changed;
            Changed = null;
            inventoryCell.Changed = null;
            Exchange(otherStack);
            inventoryCell.Exchange(thisStack);
            Changed = thisChanged;
            inventoryCell.Changed = otherChanged;
            CallChanged();
            inventoryCell.CallChanged();
        }

        public virtual int GetPriority(string stackId)
        {
            return 0;
        }

        public void SetAccessible(bool accessible)
        {
            _isAccessible = accessible;
        }

        protected bool CanRemoveFromCell()
        {
            return _isRemovable;
        }

        public bool IsRemovable()
        {
            return _isRemovable;
        }

        public void SetRemovable(bool removable)
        {
            _isRemovable = removable;
        }

        public bool CheckToStack(string stackId)
        {
            if (Stack == null)
            {
                return false;
            }
            if (Stack.GetDescription().Id != stackId)
            {
                return false;
            }
            return Stack.GetAmount() < Stack.DefaultMaxAmount();
        }

        public virtual void Add(IInventoryStack stack)
        {
            var (stackId, stackAmount) = AddWithoutHandlers(stack);
            Handle(stackId, stackAmount);
        }

        protected ValueTuple<string, int> AddWithoutHandlers(IInventoryStack stack)
        {
            Stack = stack.Clone();
            string id = Stack.Id;
            int amount = Stack.GetAmount();
            StackAttach();
            return new ValueTuple<string, int>(id, amount);
        }

        protected void Handle(string stackId, int stackAmount)
        {
            CallStackAdded(Stack);
            CallStackAmountChanged(stackId, 0, stackAmount);
            ClearEmptyStack();
        }

        private void ClearEmptyStack()
        {
            if (Stack != null && Stack.IsEmpty())
            {
                Clear();
            }
        }

        public virtual void Clear()
        {
            if (Stack == null)
            {
                return;
            }
            StackDetach();
            IInventoryStack stack = Stack;
            stack.MarkAsMoved();
            Stack = null;
            if (stack.GetAmount() > 0)
            {
                CallStackAmountChanged(stack.Id, stack.GetAmount(), 0);
            }
            CallStackRemoved(stack);
        }

        public bool IsEmpty()
        {
            return Stack == null;
        }

        private void StackAttach()
        {
            Stack.Changed += OnStackChanged;
            Stack.AmountChanged += OnStackAmountChanged;
        }

        private void StackDetach()
        {
            Stack.Changed -= OnStackChanged;
            Stack.AmountChanged -= OnStackAmountChanged;
        }

        private void OnStackAmountChanged(IInventoryStack stack, int oldamount, int newamount)
        {
            if (oldamount != newamount)
            {
                CallStackAmountChanged(stack.Id, oldamount, newamount);
                ClearEmptyStack();
                CallChanged();
            }
        }

        private void CallStackAmountChanged(string stackId, int oldamount, int newamount)
        {
            StackAmountChanged?.Invoke(stackId, oldamount, newamount);
        }

        protected virtual void OnStackChanged(IInventoryStack stack)
        {
            CallChanged();
        }

        public bool CheckActive(IArguments args)
        {
            return Description.ActiveRequirement.Check(Entity, args);
        }

        public bool CheckPlaceStack(IArguments args = null)
        {
            Arguments.Arguments arguments = Entity != null
                ? Arguments.Arguments.GetFromPoolAndPrepare(Entity.Context.Arguments)
                : Arguments.Arguments.GetFromPool();
            if (args?.GetObject("inventory_stack") is IInventoryStack stack)
            {
                arguments.Set("inventory_stack", stack);
            }
            bool result = _isAccessible && CheckActive(args) && Description.StackPlaceRequirement.Check(Entity, arguments);
            arguments.Release();
            return result;
        }

        public void SetIndex(int cellIndex)
        {
            CellIndex = cellIndex;
        }

        private void CallStackAdded(IInventoryStack stack)
        {
            StackAdded?.Invoke(this, stack);
            CallChanged();
        }

        protected void CallStackRemoved(IInventoryStack stack)
        {
            StackRemoved?.Invoke(this, stack);
            CallChanged();
        }

        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (Stack != null)
            {
                writer.WriteKeyValue("stack_id", Stack.Id);
                writer.NextValue();
                writer.WriteKeyValue("stack", Stack);
            }
            writer.WriteDictionaryEnd();
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.RawInventoryCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;
using fastJSON;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class RawInventoryCell : IDisposable
    {
        private References _references;
        private float _cost = -1f;

        // PORTED_RVA: 0x604118c
        // PORTED_RVA: 0x60413f8
        public event Action<RawInventoryCell> Changed;

        // PORTED_RVA: 0x60412f4
        public bool IsEmpty
        {
            get
            {
                if (CellNode.Count == 0)
                {
                    return true;
                }
                if (string.IsNullOrEmpty(CellNode.GetString("stack_id", "")))
                {
                    return true;
                }
                return Stack == null;
            }
        }

        // PORTED_RVA: 0x60414f0
        public string Id { get; }

        // PORTED_RVA: 0x60414f8
        public float Cost
        {
            get
            {
                if (Math.Abs(_cost - -1f) < 0.001f)
                {
                    _cost = IsEmpty ? 0f : Stack.GetCost();
                }
                return _cost;
            }
        }

        // PORTED_RVA: 0x6041618
        // PORTED_RVA: 0x6041620
        public IDictionary<string, object> CellNode { get; private set; }

        // PORTED_RVA: 0x6041628
        // PORTED_RVA: 0x6041630
        public IInventoryStack Stack { get; private set; }

        // PORTED_RVA: 0x604111c
        public RawInventoryCell(string id, IDictionary<string, object> cellNode, References references)
        {
            Id = id;
            CellNode = cellNode;
            _references = references;
            AddInventoryStack();
        }

        // PORTED_RVA: 0x604187c
        public RawInventoryCell(string id, IInventoryStack stack, References references)
        {
            Id = id;
            _references = references;
            CellNode = new Dictionary<string, object>(2);
            AddStack(stack);
        }

        // PORTED_RVA: 0x6041638
        private void AddInventoryStack()
        {
            if (IsEmpty)
            {
                return;
            }
            string stackId = CellNode.GetString("stack_id", "");
            IDictionary<string, object> stackNode = CellNode.GetNode("stack");
            if (_references.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription stackDesc))
            {
                Stack = FactoryManager.Factory.Build<IInventoryStack>(stackDesc.Type, stackId, stackDesc, stackNode);
            }
        }

        // PORTED_RVA: 0x6041950
        public void AddStack(IInventoryStack stack)
        {
            CustomStringBuilder sb = new CustomStringBuilder(new char[300]);
            JsonWriter writer = new JsonWriter(sb);
            Stack = stack;
            Stack.Serialize(writer);
            CellNode["stack_id"] = Stack.Id;
            CellNode["stack"] = JSON.Parse(writer.GetString());
        }

        // PORTED_RVA: 0x6041c84
        public void Place(RawInventoryCell rawInventoryCell)
        {
            CellNode = rawInventoryCell.CellNode;
            CallChanged();
        }

        // PORTED_RVA: 0x6041cdc
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x6040b98
        public void Clear()
        {
            CellNode.Clear();
            Stack = null;
        }

        // PORTED_RVA: 0x60414a8
        public void Dispose()
        {
            _references = null;
            CellNode = null;
            Stack = null;
            Changed = null;
        }
    }
}

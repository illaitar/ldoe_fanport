// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class LimitedInventoryStack : InventoryStack<LimitedInventoryStackDescription>
    {
        private readonly IntPrivate _amountValue;

        // PORTED_RVA: 0x5d7cce4
        public LimitedInventoryStack(string id, LimitedInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _amountValue = new IntPrivate(initNode.GetInt("amount", 0));
        }

        // PORTED_RVA: 0x5d7edd8
        public override int SetAmount(int amount)
        {
            int oldAmount = _amountValue.GetValue();
            _amountValue.SetValue(amount);
            if (_amountValue.GetValue() != amount)
            {
                LoadSpecialInfo.LoadMemoryComplete();
            }
            int newAmount = _amountValue.GetValue();
            if (oldAmount != newAmount)
            {
                CallAmountChanged(oldAmount, newAmount);
            }
            return newAmount;
        }

        // PORTED_RVA: 0x5d7eea0
        public override int ChangeAmount(int diff)
        {
            int oldAmount = _amountValue.GetValue();
            int newAmount = SetAmount(oldAmount + diff);
            return newAmount - oldAmount;
        }

        // PORTED_RVA: 0x5d7eef0
        public override bool IsEmpty()
        {
            return _amountValue.GetValue() < 1;
        }

        // PORTED_RVA: 0x5d7ef18
        public override bool CheckMerge(IInventoryStack stack)
        {
            if (GetType() != stack.GetType())
            {
                return false;
            }
            LimitedInventoryStack limitedStack = (LimitedInventoryStack)stack;
            return Id == limitedStack.Id;
        }

        // PORTED_RVA: 0x5d7f01c
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            if (BehavioursData.Count < 1)
            {
                return EmptyRaw.Default;
            }
            return new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x5d7f114
        protected override IInventoryStack CreateStack(IDictionary<string, object> rawData)
        {
            LimitedInventoryStack stack = new LimitedInventoryStack(Description.Id, Description, rawData);
            stack.ChangeAmount(_amountValue.GetValue());
            return stack;
        }

        // PORTED_RVA: 0x5d7f1c8
        public override int GetAmount()
        {
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5d7f1e0
        public override int DefaultMaxAmount()
        {
            return Description.MaxAmount.GetValue();
        }

        // PORTED_RVA: 0x5d7f230
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("amount", _amountValue);
        }
    }
}

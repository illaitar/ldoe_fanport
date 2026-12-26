// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.SingleInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class SingleInventoryStack : InventoryStack<InventoryStackDescription>
    {
        // PORTED_RVA: 0x5d7d848
        public SingleInventoryStack(string id, InventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
        }

        // PORTED_RVA: 0x5d80dcc
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x5d80dd4
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x5d80ddc
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            if (BehavioursData.Count < 1)
            {
                return EmptyRaw.Default;
            }
            return new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x5d80ed4
        protected override IInventoryStack CreateStack(IDictionary<string, object> rawData)
        {
            return new SingleInventoryStack(Description.Id, Description, rawData);
        }

        // PORTED_RVA: 0x5d80f5c
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d80f64
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d80f6c
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x5d80f74
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x5d80f7c
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
        }
    }
}

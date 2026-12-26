// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class KittenBoxInventoryStack : InventoryStack<KittenBoxInventoryStackDescription>
    {
        private readonly IStackAwareSortOrder _sortOrder;
        private string _generationData;

        // PORTED_RVA: 0x5d7e418
        public string GenerationDataKey => _generationData;

        // PORTED_RVA: 0x5d7e420
        public KittenBoxInventoryStack(string id, KittenBoxInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _generationData = initNode.GetString("generation_data", description.GenerationDataKey);
            _sortOrder = new KittenBoxSortOrder(this, _references);
        }

        // PORTED_RVA: 0x5d7e578
        public void SetGenerationDataKey(string generationData)
        {
            _generationData = generationData;
        }

        // PORTED_RVA: 0x5d7e580
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x5d7e588
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x5d7e590
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            return new Dictionary<string, object>
            {
                ["generation_data"] = _generationData
            };
        }

        // PORTED_RVA: 0x5d7e648
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d7e650
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x5d7e658
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x5d7e660
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x5d7e668
        public override int GetStackAwareSortOrder()
        {
            return _sortOrder.GetSortOrder();
        }

        // PORTED_RVA: 0x5d7e708
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("generation_data", _generationData);
        }
    }
}

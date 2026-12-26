// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.KittenInventoryStack
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class KittenInventoryStack : CatInventoryStackBase
    {
        private double _endTs;
        private string _generationDataKey;

        // PORTED_RVA: 0x5d7e9a8
        public double EndTs => _endTs;

        // PORTED_RVA: 0x5d7e9b0
        public string GenerationDataKey => _generationDataKey;

        // PORTED_RVA: 0x5d7e9b8
        public KittenInventoryStack(string id, InventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            _endTs = initNode.GetDouble("end_ts", 0.0);
            _generationDataKey = initNode.GetString("generation_data", "");
        }

        // PORTED_RVA: 0x5d7ea90
        public void SetEndTs(double endTs)
        {
            _endTs = endTs;
            CallChanged();
        }

        // PORTED_RVA: 0x5d7eae8
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            SerializeCatData(writer, nextValue);
            writer.NextValue();
            writer.WriteKeyValue("end_ts", _endTs);
            writer.NextValue();
            writer.WriteKeyValue("generation_data", _generationDataKey);
        }

        // PORTED_RVA: 0x5d7ed0c
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            Dictionary<string, object> node = CloneCatDataToRawNode();
            node["end_ts"] = _endTs;
            node["generation_data"] = _generationDataKey;
            return node;
        }
    }
}

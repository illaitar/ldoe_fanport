// PORTED_CLASS: Assets.Core.Models.Analytics.Event.Model.AnalyticsValueDataModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Analytics.Event.Model
{
    public class AnalyticsValueDataModel : IModel, ISerializableObject
    {
        private const string ValueKey = "value";

        // PORTED_RVA: 0x5f60014
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f6001c
        // PORTED_RVA: 0x5f60024
        public float Value { get; private set; }

        // PORTED_RVA: 0x5f6002c
        public AnalyticsValueDataModel(IDictionary<string, object> initNode)
        {
            Value = initNode.GetFloat(ValueKey);
        }

        // PORTED_RVA: 0x5f6009c
        public void AddValue(float value)
        {
            Value += value;
        }

        // PORTED_RVA: 0x5f600ac
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(ValueKey, Value);
            writer.WriteDictionaryEnd();
        }
    }
}

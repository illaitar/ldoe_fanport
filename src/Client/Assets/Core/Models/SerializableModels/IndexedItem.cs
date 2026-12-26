// PORTED_CLASS: Assets.Core.Models.SerializableModels.IndexedItem
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.SerializableModels
{
    public class IndexedItem : ISerializableObject
    {
        // PORTED_RVA: 0x5c07f94
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c07f9c
        // PORTED_RVA: 0x5c07fa4
        public string Id { get; private set; }

        // PORTED_RVA: 0x5c07fac
        // PORTED_RVA: 0x5c07fb4
        public string Index { get; private set; }

        // PORTED_RVA: 0x5c07fbc
        public IndexedItem(IDictionary<string, object> initNode)
        {
            Id = initNode.GetString("id", "");
            Index = initNode.GetString("index", "");
        }

        // PORTED_RVA: 0x5c08088
        public IndexedItem(string id, string index)
        {
            Id = id;
            Index = index;
        }

        // PORTED_RVA: 0x5c080cc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("id", Id);
            writer.NextValue();
            writer.WriteKeyValue("index", Index);
            writer.WriteDictionaryEnd();
        }
    }
}

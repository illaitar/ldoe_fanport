// PORTED_CLASS: Assets.Core.Models.CodeLocations.CodeLocationsCollection
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.CodeLocations
{
    public class CodeLocationsCollection : ICodeLocationsCollection, ISerializableObject, IModel
    {
        // PORTED_RVA: 0x5e37ab0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5e37ab8
        public Dictionary<string, CodeLocation> Dictionary { get; private set; }

        // PORTED_RVA: 0x5e37ac8
        public CodeLocationsCollection(Dictionary<string, CodeLocationDescription> descriptions, IDictionary<string, object> initNode)
        {
            Dictionary = new Dictionary<string, CodeLocation>();
            IDictionary<string, object> node = initNode.TryGetNode("code_locations");
            foreach (KeyValuePair<string, CodeLocationDescription> pair in descriptions)
            {
                Dictionary.Add(pair.Key, new CodeLocation(pair.Value, node.TryGetNode(pair.Key)));
            }
        }

        // PORTED_RVA: 0x5e37d24
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("code_locations");
            writer.WriteDictionaryStart();
            bool notFirst = false;
            foreach (KeyValuePair<string, CodeLocation> pair in Dictionary)
            {
                if (notFirst)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                notFirst = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}

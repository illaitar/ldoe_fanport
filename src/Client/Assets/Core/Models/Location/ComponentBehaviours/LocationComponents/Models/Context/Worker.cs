// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context.Worker
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context
{
    public class Worker : ISerializableObject
    {
        private Dictionary<string, string> _components;

        // PORTED_RVA: 0x5d3cff0
        public string Uid { get; }
        // PORTED_RVA: 0x5d3cff8
        public string SettlerUid { get; }
        // PORTED_RVA: 0x5d3d000
        public string Building { get; }
        // PORTED_RVA: 0x5d3d008
        public string Job { get; }

        // PORTED_RVA: 0x5d3d010
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5d3d018
        public IEnumerable<string> Components => _components.Values;

        // PORTED_RVA: 0x5d3a8f4
        public Worker(string uid, IDictionary<string, object> initNode)
        {
            Uid = uid;
            SettlerUid = initNode.GetString("settler", string.Empty);
            Building = initNode.GetString("building", string.Empty);
            Job = initNode.GetString("job", string.Empty);
            _components = initNode.TryGetDictionary("components");
        }

        // PORTED_RVA: 0x5d3ab98
        public Worker(string uid, string settlerUid, string building, string job)
        {
            Uid = uid;
            SettlerUid = settlerUid;
            Building = building;
            Job = job;
            _components = new Dictionary<string, string>();
        }

        // PORTED_RVA: 0x5d3d068
        public void SetAttachedComponent(string componentType, string componentKey)
        {
            _components.Add(componentType, componentKey);
        }

        // PORTED_RVA: 0x5d3d0d0
        public string GetComponentKey(string componentType)
        {
            return _components[componentType];
        }

        // PORTED_RVA: 0x5d3d128
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("settler", SettlerUid);
            writer.NextValue();
            writer.WriteKeyValue("building", Building);
            writer.NextValue();
            writer.WriteKeyValue("job", Job);
            writer.NextValue();
            writer.WriteKeyValue("components", _components);
            writer.WriteDictionaryEnd();
        }
    }
}

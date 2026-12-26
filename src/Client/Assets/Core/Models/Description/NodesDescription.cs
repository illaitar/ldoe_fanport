// PORTED_CLASS: Assets.Core.Models.Description.NodesDescription
using System.Collections.Generic;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.Description
{
    public class NodesDescription : IDescriptionWithProperties, IDescription, IIdentified
    {
        private readonly IDictionary<string, object> _nodes;

        // PORTED_RVA: 0x5e1fa8c
        // PORTED_RVA: 0x5e1fa94
        public string Id { get; private set; }

        // PORTED_RVA: 0x5e1fae0
        public IDictionary<string, object> Nodes => _nodes;

        // PORTED_RVA: 0x5e1fa9c
        public NodesDescription(string id, IDictionary<string, object> nodes)
        {
            Id = id;
            _nodes = nodes;
        }

        // PORTED_RVA: 0x6752048
        public T Get<T>(string key)
        {
            return (T)_nodes[key];
        }
    }
}

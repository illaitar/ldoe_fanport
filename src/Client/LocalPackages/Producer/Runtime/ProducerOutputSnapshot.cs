// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutputSnapshot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerOutputSnapshot
    {
        private readonly IReadOnlyDictionary<(string, string), object> _values;

        // PORTED_RVA: 0x5f0886c
        public IReadOnlyDictionary<(string, string), object> Values => _values;

        // PORTED_RVA: 0x5f0883c
        internal ProducerOutputSnapshot(IReadOnlyDictionary<(string, string), object> values)
        {
            _values = values;
        }

        // PORTED_RVA: 0x5f08874
        public bool TryGet(string taskId, string portName, out object value)
        {
            value = null;
            if (string.IsNullOrEmpty(taskId))
                return false;

            string key = string.IsNullOrEmpty(portName) ? "result" : portName;
            return _values.TryGetValue((taskId, key), out value);
        }

        // PORTED_RVA: 0x5f089d0
        public bool TryGet(string taskId, FlowPort port, out object value)
        {
            return TryGet(taskId, port.ToString(), out value);
        }

        // PORTED_RVA: 0x5f08a60
        internal static ProducerOutputSnapshot Empty()
        {
            return new ProducerOutputSnapshot(new ReadOnlyDictionary<(string, string), object>(new Dictionary<(string, string), object>()));
        }
    }
}

// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutcomeLog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerOutcomeLog
    {
        private const int Capacity = 100;
        private readonly Queue<ProducerOutcomeEvent> _events = new Queue<ProducerOutcomeEvent>();

        // PORTED_RVA: 0x5f084d8
        public ProducerOutcomeLog()
        {
        }

        // PORTED_RVA: 0x5f08138
        public void Add(ProducerOutcomeEvent evt)
        {
            if (_events.Count == Capacity)
                _events.Dequeue();

            _events.Enqueue(evt);
        }

        // PORTED_RVA: 0x5f08214
        public bool TryFindLast(ProducerHandle handle, out ProducerOutcomeEvent found)
        {
            found = default;
            if (!handle.IsValid)
                return false;

            bool match = false;
            foreach (ProducerOutcomeEvent evt in _events)
            {
                if (evt.Handle == handle)
                {
                    found = evt;
                    match = true;
                }
            }

            return match;
        }

        // PORTED_RVA: 0x5f0840c
        public IReadOnlyList<ProducerOutcomeEvent> Snapshot()
        {
            return new List<ProducerOutcomeEvent>(_events);
        }

        // PORTED_RVA: 0x5f08488
        public void Clear()
        {
            _events.Clear();
        }
    }
}

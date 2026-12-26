// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerOutcomeQueue
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    internal sealed class ProducerOutcomeQueue
    {
        public readonly struct Handling : IDisposable
        {
            private readonly ProducerOutcomeQueue _queue;

            // PORTED_RVA: 0x5f08820
            internal Handling(ProducerOutcomeQueue queue)
            {
                _queue = queue;
            }

            // PORTED_RVA: 0x5f08828
            public void Dispose()
            {
                _queue.EndHandling();
            }
        }

        private readonly Queue<ProducerOutcomeEvent> _pending = new Queue<ProducerOutcomeEvent>();
        private readonly Action<ProducerOutcomeEvent> _deliver;
        private int _depth;
        private bool _delivering;

        // PORTED_RVA: 0x5f08560
        public ProducerOutcomeQueue(Action<ProducerOutcomeEvent> deliver)
        {
            _deliver = deliver;
        }

        // PORTED_RVA: 0x5f085fc
        public Handling BeginHandling()
        {
            _depth++;
            return new Handling(this);
        }

        // PORTED_RVA: 0x5f08624
        public void Enqueue(ProducerOutcomeEvent evt)
        {
            _pending.Enqueue(evt);
        }

        // PORTED_RVA: 0x5f0869c
        public void Clear()
        {
            _pending.Clear();
        }

        // PORTED_RVA: 0x5f086ec
        private void EndHandling()
        {
            _depth--;
            if (_depth != 0 || _delivering)
                return;

            _delivering = true;
            while (_pending.Count > 0)
                _deliver(_pending.Dequeue());

            _delivering = false;
        }
    }
}

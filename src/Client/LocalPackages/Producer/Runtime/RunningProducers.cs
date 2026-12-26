// PORTED_CLASS: LocalPackages.Producer.Runtime.RunningProducers
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct RunningProducers
    {
        public struct Enumerator
        {
            private readonly List<ProducerRun> _runs;
            private int _position;

            // PORTED_RVA: 0x5f1a380
            public Producer Current => _runs[_position].Producer;

            // PORTED_RVA: 0x5f1a360
            internal Enumerator(List<ProducerRun> runs)
            {
                _runs = runs;
                _position = -1;
            }

            // PORTED_RVA: 0x5f1a3e0
            public bool MoveNext()
            {
                if (_runs == null)
                    return false;

                _position++;
                return _position < _runs.Count;
            }
        }

        private readonly List<ProducerRun> _runs;

        // PORTED_RVA: 0x5f1a2e4
        public int Count => _runs != null ? _runs.Count : 0;

        // PORTED_RVA: 0x5f1a2dc
        internal RunningProducers(List<ProducerRun> runs)
        {
            _runs = runs;
        }

        // PORTED_RVA: 0x5f1a330
        public Enumerator GetEnumerator()
        {
            return new Enumerator(_runs);
        }
    }
}

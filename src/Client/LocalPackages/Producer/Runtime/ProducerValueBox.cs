// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerValueBox
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public struct ProducerValueBox
    {
        private object _boxed;

        // PORTED_RVA: 0x67a34cc
        public object Box<T>(T value)
        {
            if (_boxed is T existing && EqualityComparer<T>.Default.Equals(existing, value))
                return _boxed;

            _boxed = value;
            return _boxed;
        }
    }
}

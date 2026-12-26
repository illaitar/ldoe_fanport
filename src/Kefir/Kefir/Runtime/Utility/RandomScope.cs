// PORTED_CLASS: Kefir.Runtime.Utility.RandomScope
using System;
using UnityEngine;

namespace Kefir.Runtime.Utility
{
    public sealed class RandomScope : IDisposable
    {
        private readonly UnityEngine.Random.State _state;

        // PORTED_RVA: 0x88abb08
        public RandomScope(int seed)
        {
            _state = UnityEngine.Random.state;
            UnityEngine.Random.InitState(seed);
        }

        // PORTED_RVA: 0x88abb44
        public RandomScope(UnityEngine.Random.State state)
        {
            _state = UnityEngine.Random.state;
            UnityEngine.Random.state = state;
        }

        // PORTED_RVA: 0x88abb88
        public void Dispose()
        {
            UnityEngine.Random.state = _state;
        }
    }
}

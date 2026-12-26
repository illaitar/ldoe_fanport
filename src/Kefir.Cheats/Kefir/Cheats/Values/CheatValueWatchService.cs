// PORTED_CLASS: Kefir.Cheats.Values.CheatValueWatchService
using System.Collections.Generic;
using Kefir.Cheats.Options;
using UnityEngine.Scripting;

namespace Kefir.Cheats.Values
{
    public sealed class CheatValueWatchService
    {
        private abstract class Watcher
        {
            public readonly CheatOption Option;

            // PORTED_RVA: 0x88a94c0
            protected Watcher(CheatOption option)
            {
                Option = option;
            }
        }

        private sealed class TypedWatcher<T> : Watcher
        {
            // PORTED_RVA: 0x7cb4448
            private static readonly EqualityComparer<T> _comparer = EqualityComparer<T>.Default;

            private T _lastValue;

            // PORTED_RVA: 0x7cb435c
            [Preserve]
            public TypedWatcher(CheatOption option) : base(option)
            {
                _lastValue = option.GetValue<T>();
            }
        }
    }
}

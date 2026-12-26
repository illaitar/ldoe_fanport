// PORTED_CLASS: Kefir.Cheats.Values.CheatValueKindRegistry
using System;
using System.Collections.Generic;

namespace Kefir.Cheats.Values
{
    public sealed class CheatValueKindRegistry
    {
        private readonly List<Func<Type, CheatValueKind>> _resolvers = new List<Func<Type, CheatValueKind>>();

        // PORTED_RVA: 0x88a9438
        public CheatValueKindRegistry()
        {
        }
    }
}

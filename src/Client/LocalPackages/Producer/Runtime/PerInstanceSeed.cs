// PORTED_CLASS: LocalPackages.Producer.Runtime.PerInstanceSeed
using System;

namespace LocalPackages.Producer.Runtime
{
    public static class PerInstanceSeed
    {
        // PORTED_RVA: 0x5c2fb44
        public static readonly int LaunchEntropy = Environment.TickCount;

        // PORTED_RVA: 0x5c2fb30
        public static int Compute(int idHash, int instanceCounter, bool deterministic, int entropy)
        {
            return idHash ^ instanceCounter ^ (deterministic ? 0 : entropy);
        }
    }
}

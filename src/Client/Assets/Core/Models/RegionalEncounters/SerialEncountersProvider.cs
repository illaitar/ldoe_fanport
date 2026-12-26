// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.SerialEncountersProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Client.Models.Randoms;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class SerialEncountersProvider : IEncountersProvider
    {
        // PORTED_RVA: 0x684ba74
        public bool TryGet<T>(IEnumerable<T> inputElements, out IEnumerable<T> outputElements) where T : class, IWeighted
        {
            outputElements = null;
            if (!inputElements.Any())
            {
                return false;
            }

            outputElements = inputElements;
            return true;
        }

        // PORTED_RVA: 0x5e128a0
        public SerialEncountersProvider()
        {
        }
    }
}

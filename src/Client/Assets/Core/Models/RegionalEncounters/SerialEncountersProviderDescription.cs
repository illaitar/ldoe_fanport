// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.SerialEncountersProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class SerialEncountersProviderDescription : EncountersProviderDescription
    {
        // PORTED_RVA: 0x5e03db8
        public SerialEncountersProviderDescription(IDictionary<string, object> descrNode, RegionDescription region, EncountersStageDescription encountersStage)
            : base(descrNode, region)
        {
        }

        // PORTED_RVA: 0x5e03dbc
        public override IEncountersProvider CreateProvider(EntityContext context)
        {
            return new SerialEncountersProvider();
        }
    }
}

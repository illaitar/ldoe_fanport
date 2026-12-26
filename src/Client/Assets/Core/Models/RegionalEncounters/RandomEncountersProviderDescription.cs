// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RandomEncountersProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RandomEncountersProviderDescription : EncountersProviderDescription
    {
        // PORTED_RVA: 0x5e02178
        public string RandomModelId { get; }

        // PORTED_RVA: 0x5e02180
        public RandomEncountersProviderDescription(IDictionary<string, object> descrNode, RegionDescription region, EncountersStageDescription encountersStage)
            : base(descrNode, region)
        {
            RandomModelId = descrNode.GetString("random_model_id", string.Empty);
        }

        // PORTED_RVA: 0x5e0221c
        public override IEncountersProvider CreateProvider(EntityContext context)
        {
            return new RandomEncountersProvider(context, context.Player.RandomModels[RandomModelId]);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Location.FurniturePoolEntryDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class FurniturePoolEntryDescription
    {
        public const int UnlimitedSampling = 0;

        // PORTED_RVA: 0x5cf170c
        public IBuildingFurnitureLocationDescription Building { get; }

        // PORTED_RVA: 0x5cf1714
        public string Id { get; }

        // PORTED_RVA: 0x5cf171c
        public float Weight { get; }

        // PORTED_RVA: 0x5cf1724
        public int SamplingMin { get; }

        // PORTED_RVA: 0x5cf172c
        public int SamplingMax { get; }

        // PORTED_RVA: 0x5cf1734
        public string AvailableRequirementId { get; }

        // PORTED_RVA: 0x5cf14a0
        public FurniturePoolEntryDescription(IDictionary<string, object> descrNode)
        {
            Building = FactoryManager.Factory.Build<IBuildingFurnitureLocationDescription>(descrNode.GetString("type", string.Empty), descrNode);
            Id = descrNode.GetString("id", string.Empty);
            Weight = descrNode.GetFloat("weight", 1f);
            SamplingMin = descrNode.GetInt("sampling_min", 0);
            SamplingMax = descrNode.GetInt("sampling_max", 0);
            AvailableRequirementId = descrNode.GetString("available_requirement_id", string.Empty);
        }

        // PORTED_RVA: 0x5cf173c
        public int ResolveCopiesCount(int slotsCount)
        {
            return SamplingMax != 0 ? SamplingMax : slotsCount;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.Location.LocationPointsOfInterestsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationPointsOfInterestsDescription
    {
        // PORTED_RVA: 0x5cfc084
        public string GeneratorPrefab { get; }
        // PORTED_RVA: 0x5cfc08c
        public HashSet<string> GeneratorDecorPrefabs { get; }

        // PORTED_RVA: 0x5cfa5b4
        public LocationPointsOfInterestsDescription(IDictionary<string, object> descrNode)
        {
            GeneratorPrefab = descrNode.GetString("generator_prefab", string.Empty);
            GeneratorDecorPrefabs = descrNode.GetHashSetString("generator_decor_prefabs");
        }
    }
}

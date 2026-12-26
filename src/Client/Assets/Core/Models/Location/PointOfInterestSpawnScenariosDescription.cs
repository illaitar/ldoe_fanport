// PORTED_CLASS: Assets.Core.Models.Location.PointOfInterestSpawnScenariosDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class PointOfInterestSpawnScenariosDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d13154
        public Descriptions<MajorMinorPointOfInterestDescription> MajorMinorPointsOfInterests { get; }
        // PORTED_RVA: 0x5d1315c
        public Descriptions<UltraMinorPointOfInterestDescription> UltraMinorPointsOfInterests { get; }

        // PORTED_RVA: 0x5d13164
        // PORTED_RVA: 0x5d13438
        // PORTED_RVA: 0x5d134a0
        public PointOfInterestSpawnScenariosDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            MajorMinorPointsOfInterests = CreateDescriptions(descrNode.GetNode("major_minor_points_of_interests"), (key, node) => new MajorMinorPointOfInterestDescription(key, node));
            UltraMinorPointsOfInterests = CreateDescriptions(descrNode.GetNode("ultra_minor_points_of_interests"), (key, node) => new UltraMinorPointOfInterestDescription(key, node));
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.SiegeRaidBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class SiegeRaidBuildingPointOfInterest : RaidBuildingPointOfInterest
    {
        // PORTED_RVA: 0x46b6fc8
        public SiegeRaidBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b6fcc
        protected override TargetType GetActionType()
        {
            return TargetType.Siege;
        }
    }
}

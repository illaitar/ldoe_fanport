// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.SiegeLootRaidBuildingPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class SiegeLootRaidBuildingPointOfInterest : LootRaidBuildingPointOfInterest
    {
        // PORTED_RVA: 0x46b6fbc
        public SiegeLootRaidBuildingPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46b6fc0
        protected override TargetType GetActionType()
        {
            return TargetType.SiegeLootTarget;
        }
    }
}

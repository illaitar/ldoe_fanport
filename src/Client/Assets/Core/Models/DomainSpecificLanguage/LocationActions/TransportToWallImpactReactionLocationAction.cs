// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToWallImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportToWallImpactReactionLocationAction : TransportToBuildingImpactReactionLocationActionBase<WallImpactReactionActionDescription>
    {
        private GradableBuilding _building;

        // PORTED_RVA: 0x45bd634
        public TransportToWallImpactReactionLocationAction(WallImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _building = (GradableBuilding)_target;
        }

        // PORTED_RVA: 0x45bd734
        protected override void HitBuilding(int damage)
        {
            if (_building.GradeIndex <= Description.MaxVulnerableGrade)
            {
                base.HitBuilding(damage);
            }
        }
    }
}

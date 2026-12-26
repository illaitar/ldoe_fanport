// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToBuildingImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportToBuildingImpactReactionLocationAction : TransportToBuildingImpactReactionLocationActionBase<BuildingImpactReactionActionDescription>
    {
        // PORTED_RVA: 0x45bb42c
        public TransportToBuildingImpactReactionLocationAction(BuildingImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FollowTargetLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FollowTargetLocationAction : FollowAbstractLocationAction
    {
        // PORTED_RVA: 0x455e220
        public FollowTargetLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }
    }
}

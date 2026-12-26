// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FollowBouncedTargetLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FollowBouncedTargetLocationAction : FollowAbstractLocationAction
    {
        // PORTED_RVA: 0x455dd60
        public FollowBouncedTargetLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }
    }
}

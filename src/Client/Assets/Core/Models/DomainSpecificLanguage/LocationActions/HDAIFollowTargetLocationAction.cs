// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HDAIFollowTargetLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class HDAIFollowTargetLocationAction : HDFollowAbstractLocationAction
    {
        private readonly float _speedModifier;

        // PORTED_RVA: 0x456476c
        public HDAIFollowTargetLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, float speedModifier)
            : base(description, context, owner, target)
        {
            _speedModifier = speedModifier;
        }

        // PORTED_RVA: 0x4564a48
        protected override float GetSpeedModifierAmount()
        {
            return _speedModifier;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DroneFollowPlayerLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DroneFollowPlayerLocationAction : FollowAbstractLocationAction
    {
        // PORTED_RVA: 0x45546e4
        public DroneFollowPlayerLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner)
            : base(description, context, owner, context.Player.Character)
        {
        }

        // PORTED_RVA: 0x4554a04
        public DroneFollowPlayerLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4554a08
        public override void Update(double deltaTime)
        {
            Character.Move(TargetObject.Position, Character.Rotation);
            CallOnUpdate(deltaTime);
        }
    }
}

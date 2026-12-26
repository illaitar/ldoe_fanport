// PORTED_CLASS: Assets.Core.Ecs.System.LocationActionsSystem
using Assets.Core.Models.Users;

namespace Assets.Core.Ecs.System
{
    public class LocationActionsSystem : System<LocationModel>
    {
        // PORTED_RVA: 0x5b64d28
        public LocationActionsSystem()
            : base("location_actions")
        {
        }

        // PORTED_RVA: 0x5b64d94
        protected override void Update(LocationModel item, double deltaTime)
        {
            item.Actions.Update(deltaTime);
            item.ControlActions.Update(deltaTime);
        }
    }
}

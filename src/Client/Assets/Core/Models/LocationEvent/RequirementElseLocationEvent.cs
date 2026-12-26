// PORTED_CLASS: Assets.Core.Models.LocationEvent.RequirementElseLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class RequirementElseLocationEvent : LocationEvent<RequirementElseLocationEventDescription>
    {
        // PORTED_RVA: 0x5cea2b8
        public RequirementElseLocationEvent(Player player, LocationModel location, RequirementElseLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5cea328
        public override void Update(double deltaTime)
        {
            if (_description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location))
            {
                _description.Action.Make(_player, _location, _arguments);
            }
            else
            {
                _description.ElseAction.Make(_player, _location, _arguments);
            }
        }
    }
}

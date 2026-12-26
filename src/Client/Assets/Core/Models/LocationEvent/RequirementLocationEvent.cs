// PORTED_CLASS: Assets.Core.Models.LocationEvent.RequirementLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class RequirementLocationEvent : LocationEvent<RequirementLocationEventDescription>
    {
        // PORTED_RVA: 0x5cea718
        public RequirementLocationEvent(Player player, LocationModel location, RequirementLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5cea788
        public override void Update(double deltaTime)
        {
            if (_description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location))
            {
                _description.Action.Make(_player, _location, _arguments);
            }
        }
    }
}

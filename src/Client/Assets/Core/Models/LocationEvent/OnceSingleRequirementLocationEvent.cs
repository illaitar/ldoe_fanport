// PORTED_CLASS: Assets.Core.Models.LocationEvent.OnceSingleRequirementLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class OnceSingleRequirementLocationEvent : BaseOnceSingleLocationEvent<SingleRequirementLocationEventDescription>
    {
        // PORTED_RVA: 0x5ce8f80
        public OnceSingleRequirementLocationEvent(Player player, LocationModel location, SingleRequirementLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce8ff0
        protected override bool Check()
        {
            return _description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location);
        }
    }
}

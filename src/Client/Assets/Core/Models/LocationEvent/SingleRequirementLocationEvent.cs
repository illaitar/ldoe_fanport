// PORTED_CLASS: Assets.Core.Models.LocationEvent.SingleRequirementLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class SingleRequirementLocationEvent : BaseSingleLocationEvent<SingleRequirementLocationEventDescription>
    {
        // PORTED_RVA: 0x5ceae30
        public SingleRequirementLocationEvent(Player player, LocationModel location, SingleRequirementLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ceaea0
        protected override bool Check()
        {
            return _description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location);
        }
    }
}

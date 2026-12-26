// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodRequirementLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodRequirementLocationEvent : BasePeriodLocationEvent<PeriodRequirementLocationEventDescription>
    {
        // PORTED_RVA: 0x5ce9818
        public PeriodRequirementLocationEvent(Player player, LocationModel location, PeriodRequirementLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce9888
        protected override bool Check()
        {
            return _description.PlayerRequirement.Check(_player) && _description.LocationRequirement.Check(_location);
        }
    }
}

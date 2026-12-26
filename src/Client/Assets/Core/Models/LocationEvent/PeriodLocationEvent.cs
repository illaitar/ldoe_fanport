// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodLocationEvent : BasePeriodLocationEvent<PeriodLocationEventDescription>
    {
        // PORTED_RVA: 0x5ce9600
        public PeriodLocationEvent(Player player, LocationModel location, PeriodLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce9670
        protected override bool Check()
        {
            return true;
        }
    }
}

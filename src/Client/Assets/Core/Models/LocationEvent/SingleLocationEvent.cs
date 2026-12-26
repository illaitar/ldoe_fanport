// PORTED_CLASS: Assets.Core.Models.LocationEvent.SingleLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class SingleLocationEvent : BaseSingleLocationEvent<SingleLocationEventDescription>
    {
        // PORTED_RVA: 0x5ceada8
        public SingleLocationEvent(Player player, LocationModel location, SingleLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ceae18
        protected override bool Check()
        {
            return true;
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodCountRequirementLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodCountRequirementLocationEvent : BasePeriodLocationEvent<PeriodCountRequirementLocationEventDescription>
    {
        private int _count;

        // PORTED_RVA: 0x5ce9138
        public PeriodCountRequirementLocationEvent(Player player, LocationModel location, PeriodCountRequirementLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce91a8
        protected override void OnActivate()
        {
            _count = 0;
        }

        // PORTED_RVA: 0x5ce91b0
        protected override bool Check()
        {
            return (double)_count < _description.Count.Generate(_player)
                && _description.PlayerRequirement.Check(_player)
                && _description.LocationRequirement.Check(_location);
        }

        // PORTED_RVA: 0x5ce9390
        protected override void MakeAction()
        {
            base.MakeAction();
            _count++;
        }
    }
}

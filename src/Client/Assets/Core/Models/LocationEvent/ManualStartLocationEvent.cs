// PORTED_CLASS: Assets.Core.Models.LocationEvent.ManualStartLocationEvent
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class ManualStartLocationEvent : LocationEvent<ManualStartLocationEventDescription>
    {
        // PORTED_RVA: 0x5ce8da0
        public ManualStartLocationEvent(Player player, LocationModel location, ManualStartLocationEventDescription description)
            : base(player, location, description)
        {
        }

        // PORTED_RVA: 0x5ce8e10
        public void Start()
        {
            _description.Action.Make(_player, _location, _arguments);
        }

        // PORTED_RVA: 0x5ce8ed4
        public override void Update(double deltaTime)
        {
        }
    }
}

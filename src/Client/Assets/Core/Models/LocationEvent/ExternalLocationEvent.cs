// PORTED_CLASS: Assets.Core.Models.LocationEvent.ExternalLocationEvent
using Assets.Core.Factory;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.LocationEvent
{
    public class ExternalLocationEvent : LocationEvent<ExternalLocationEventDescription>
    {
        public ILocationEvent LocationEvent { get; }

        // PORTED_RVA: 0x5ce820c
        public ExternalLocationEvent(Player player, LocationModel location, ExternalLocationEventDescription description)
            : base(player, location, description)
        {
            ILocationEventDescription eventDescription = description.LocationEventDescription;
            LocationEvent = FactoryManager.Factory.Build<ILocationEvent>(eventDescription.Type, new object[] { player, location, eventDescription });
        }

        // PORTED_RVA: 0x5ce843c
        protected override void OnActivate()
        {
            LocationEvent.Activate();
        }

        // PORTED_RVA: 0x5ce84e0
        public override void Update(double deltaTime)
        {
            LocationEvent.Update(deltaTime);
        }

        // PORTED_RVA: 0x5ce8590
        protected override void OnDeactivate()
        {
            LocationEvent.Deactivate();
        }
    }
}

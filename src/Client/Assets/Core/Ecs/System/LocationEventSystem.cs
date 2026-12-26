// PORTED_CLASS: Assets.Core.Ecs.System.LocationEventSystem
using Assets.Core.Models.LocationEvent;

namespace Assets.Core.Ecs.System
{
    public class LocationEventSystem : System<ILocationEvent>
    {
        // PORTED_RVA: 0x5b64dd8
        public bool Started { get; private set; }

        // PORTED_RVA: 0x5b64de8
        public LocationEventSystem()
            : base("location_event")
        {
        }

        // PORTED_RVA: 0x5b64e54
        public void Start()
        {
            Started = true;
        }

        // PORTED_RVA: 0x5b64e60
        protected override void Update(ILocationEvent item, double deltaTime)
        {
            item.Update(deltaTime);
        }
    }
}

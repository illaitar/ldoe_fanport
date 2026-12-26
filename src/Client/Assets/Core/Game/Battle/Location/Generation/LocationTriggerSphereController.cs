// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTriggerSphereController
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationTriggerSphereController : global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerController
    {
        // PORTED_RVA: 0x4ad617c
        protected override void SetupCollider()
        {
            ((global::UnityEngine.SphereCollider)Container.Collider).radius = View.TriggerSize.x;
        }

        // PORTED_RVA: 0x4ad6210
        public LocationTriggerSphereController()
        {
        }
    }
}

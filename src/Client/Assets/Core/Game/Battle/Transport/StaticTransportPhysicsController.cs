// PORTED_CLASS: Assets.Core.Game.Battle.Transport.StaticTransportPhysicsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public sealed class StaticTransportPhysicsController : global::Assets.Core.Game.Battle.Transport.TransportPhysicsController
    {
        [global::UnityEngine.HeaderAttribute("Required Refs")]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Transport.StaticTransportContainer _transportContainer;

        // PORTED_RVA: 0x4a53c0c
        protected override void OnInit()
        {
            AttachPhysicsControllers(_transportContainer.PhysicalCollisionControllers);
        }

        // PORTED_RVA: 0x4a53eb4
        protected override void UpdatePhysics()
        {
        }

        // PORTED_RVA: 0x4a53eb8
        public override void UpdateController()
        {
        }

        // PORTED_RVA: 0x4a53ebc
        protected override void OnDispose()
        {
            DetachPhysicsControllers(_transportContainer.PhysicalCollisionControllers);
        }

        // PORTED_RVA: 0x4a54164
        public StaticTransportPhysicsController()
        {
        }
    }
}

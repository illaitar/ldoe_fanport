// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleDynamicController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class MotorcycleDynamicController : global::Assets.Core.Game.Battle.Transport.DynamicTransportController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Ride Settings")]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.BikeSetup> _rideSettings;
        private global::Assets.Core.Game.Battle.Transport.BikeSetupDebuggerController _bikeSetupDebuggerController;

        // PORTED_RVA: 0x4a5d508
        protected override void OnInit()
        {
            _bikeSetupDebuggerController = new global::Assets.Core.Game.Battle.Transport.BikeSetupDebuggerController(_model, _rideSettings);
        }

        // PORTED_RVA: 0x4a5d57c
        protected override void FixedUpdateTransport()
        {
            _physicsController.FixedUpdatePhysics();
            _animationController.UpdateAnimations();
        }

        // PORTED_RVA: 0x4a5d5b4
        private void Update()
        {
        }

        // PORTED_RVA: 0x4a5d5b8
        public override void Dispose()
        {
            base.Dispose();
        }

        // PORTED_RVA: 0x4a5d5bc
        public MotorcycleDynamicController()
        {
        }
    }
}

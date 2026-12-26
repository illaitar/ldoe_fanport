// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public abstract class DynamicTransportPhysicsController : global::Assets.Core.Game.Battle.Transport.TransportPhysicsController
    {
        public global::System.Action<global::UnityEngine.Vector3> OnCollision;
        [global::UnityEngine.HeaderAttribute("Rigidbody Settings")]
        [global::UnityEngine.SerializeField]
        private bool _overrideCenterOfMass;
        [global::UnityEngine.SerializeField]
        protected global::UnityEngine.Vector3 _customCenterOfMass;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Required Refs")]
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer _transportContainer;
        private global::UnityEngine.Quaternion _oldRotation;
        private global::UnityEngine.Vector3 _oldPosition;
        public abstract global::UnityEngine.Rigidbody Rigidbody { get; }

        // PORTED_RVA: 0x4a575a4
        public float CurrentSpeed => (float)global::System.Math.Round(global::UnityEngine.Vector3.Dot(Rigidbody.linearVelocity, transform.forward), 2);

        // PORTED_RVA: 0x4a576b8
        public float AngularSpeedY => (float)global::System.Math.Round(global::UnityEngine.Vector3.Dot(Rigidbody.angularVelocity, transform.up), 2);

        // PORTED_RVA: 0x4a63f68
        protected override void OnInit()
        {
            _oldRotation = _model.Rotation;
            _model.DynamicParameters.OnParametersChanged += OnDynamicParametersChanged;
            _model.OnPositionReset += OnPositionReset;
            AttachPhysicsControllers(_transportContainer.PhysicalCollisionControllers);
            if (_overrideCenterOfMass)
            {
                _transportContainer.Rigidbody.centerOfMass = _customCenterOfMass;
            }
        }

        // PORTED_RVA: 0x4a64f48
        public void ApplyImpactSlowdown(float multiplier)
        {
            global::UnityEngine.Vector3 velocity = Rigidbody.linearVelocity * multiplier;
            Rigidbody.linearVelocity = velocity;
            _model.SetVelocity(velocity, global::UnityEngine.Vector3.Dot(velocity, transform.forward));
        }

        // PORTED_RVA: 0x4a646e8
        protected void OnPhysicsChanged(global::UnityEngine.Vector3 velocity, global::UnityEngine.Quaternion rotation, float delta)
        {
            _model.SetVelocity(velocity, global::UnityEngine.Vector3.Dot(velocity, transform.forward));
            _model.SetRotation(rotation);
            float angle = global::UnityEngine.Quaternion.Angle(_oldRotation, rotation);
            _model.SetAngularVelocity(global::UnityEngine.Mathf.Abs(angle / delta));
            _oldRotation = rotation;
            _model.SetPosition(_transportContainer.Transform.position);
            _model.SetRotation(_transportContainer.Transform.rotation);
            global::UnityEngine.Bounds bounds = _transportContainer.Collider.bounds;
            global::UnityEngine.Vector3 position = _transportContainer.Transform.position;
            bounds.center = new global::UnityEngine.Vector3(position.x, 0f, position.z);
            _model.SetBounds(bounds);
            _battleController.BattleContext.LocationModel.HysteresisZone.ProcessTransport(_battleController.BattleContext, _model, bounds, _oldPosition);
            _oldPosition = position;
        }

        // PORTED_RVA: 0x4a65018
        private void OnDynamicParametersChanged(global::Client.Game.Battle.Transport.DynamicParams.ITransportDynamicParameters parameters)
        {
            UpdatePhysics();
        }

        // PORTED_RVA: 0x4a65024
        protected void OnPositionReset(global::UnityEngine.Vector3 position, float rotation)
        {
            Rigidbody.linearVelocity = global::UnityEngine.Vector3.zero;
            Rigidbody.angularVelocity = global::UnityEngine.Vector3.zero;
            CachedTransform.position = position;
            CachedTransform.rotation = global::UnityEngine.Quaternion.Euler(0f, rotation, 0f);
        }

        // PORTED_RVA: 0x4a65154
        private void OnCollisionEnter(global::UnityEngine.Collision collision)
        {
            OnCollision?.Invoke(collision.impulse);
        }

        // PORTED_RVA: 0x4a65190
        protected override void OnDispose()
        {
            _model.OnPositionReset -= OnPositionReset;
            _model.DynamicParameters.OnParametersChanged -= OnDynamicParametersChanged;
            foreach (global::Assets.Core.Game.Battle.Location.PhysicalCollisionController physicalCollisionController in _transportContainer.PhysicalCollisionControllers)
            {
                physicalCollisionController.Dispose();
                physicalCollisionController.OnPreEnter -= OnPreEnter;
                physicalCollisionController.OnPreExit -= OnPreExit;
                physicalCollisionController.OnEnter -= OnEnter;
                physicalCollisionController.OnExit -= OnExit;
            }
        }

        // PORTED_RVA: 0x4a64ee0
        protected DynamicTransportPhysicsController()
        {
        }
    }
}

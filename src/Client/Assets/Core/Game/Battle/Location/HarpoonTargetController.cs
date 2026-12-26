// PORTED_CLASS: Assets.Core.Game.Battle.Location.HarpoonTargetController
using System;
using Assets.Core.Game.Battle.Target;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Core.Game.Battle.Location
{
    internal class HarpoonTargetController : ControllerBase, IHarpoonTargetController, ISimpleTargetController<IHarpoonTargetController>, ISimpleTargetController
    {
        public UnityEvent<Vector3, Vector3> DirectPulledOut;
        [SerializeField]
        private Collider _collider;
        [SerializeField]
        private Transform _transform;
        [SerializeField]
        protected bool _ignorePullOut;
        private bool _pulledOut;

        // PORTED_RVA: 0x4abb628
        public event Action<IHarpoonTargetController> Destroyed;

        // PORTED_RVA: 0x4abb788
        public event Action<Vector3, Vector3> PulledOut;

        // PORTED_RVA: 0x4abb8e8
        public float Radius => 1f;

        // PORTED_RVA: 0x4abb8f0
        public Transform Transform => _transform;

        // PORTED_RVA: 0x4abb8f8
        public Collider Collider => _collider;

        // PORTED_RVA: 0x4abb900
        public bool CanCatch => !_pulledOut;

        // PORTED_RVA: 0x4abb910
        private void OnDisable()
        {
            Destroyed?.Invoke(this);
        }

        // PORTED_RVA: 0x4abb930
        private void Reset()
        {
            _collider = GetComponent<Collider>();
            _transform = GetComponent<Transform>();
        }

        // PORTED_RVA: 0x4abb1e8
        public virtual void PullOut(Vector3 direction, Vector3 position)
        {
            if (!_ignorePullOut)
            {
                _pulledOut = true;
                PulledOut?.Invoke(direction, position);
                DirectPulledOut?.Invoke(direction, position);
            }
        }

        // PORTED_RVA: 0x4abb9c0
        public override void Dispose()
        {
            Destroyed = null;
            PulledOut = null;
            DirectPulledOut = null;
        }

        // PORTED_RVA: 0x4abb2dc
        public HarpoonTargetController()
        {
        }
    }
}

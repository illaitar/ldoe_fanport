// PORTED_CLASS: Assets.Core.Any.LiteFollowObject
using UnityEngine;

namespace Assets.Core.Any
{
    public class LiteFollowObject : MonoBehaviour
    {
        [SerializeField]
        private Transform _target;
        private Transform _cachedTransform;
        private bool _hasTarget;

        // PORTED_RVA: 0x53230dc
        private void Awake()
        {
            _cachedTransform = transform;
            _hasTarget = _target != null;
        }

        // PORTED_RVA: 0x5323168
        private void LateUpdate()
        {
            if (!_hasTarget)
            {
                return;
            }

            _cachedTransform.rotation = _target.rotation;
            _cachedTransform.position = _target.position;
        }

        // PORTED_RVA: 0x53231dc
        public LiteFollowObject()
        {
        }
    }
}

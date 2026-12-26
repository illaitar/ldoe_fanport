// PORTED_CLASS: Assets.Core.Any.FollowObject
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowObject : MonoBehaviour
    {
        public Transform Target;
        public Vector3 Offset;
        private bool _isRotationOffset;
        private Quaternion _lastTargetRotation;
        private Transform _cachedTransform;

        // PORTED_RVA: 0x53192d4
        private void Awake()
        {
            _cachedTransform = transform;
        }

        // PORTED_RVA: 0x5316d88
        public void ResetFollow(bool resetOffset = true)
        {
            Target = null;
            _isRotationOffset = false;
            if (resetOffset)
            {
                Offset = Vector3.zero;
            }

            _lastTargetRotation = Quaternion.identity;
        }

        // PORTED_RVA: 0x531704c
        public void SetRotationOffset(Quaternion origRotation)
        {
            _lastTargetRotation = origRotation;
            _isRotationOffset = true;
        }

        // PORTED_RVA: 0x53192f8
        private void LateUpdate()
        {
            if (Target == null)
            {
                return;
            }

            if (_isRotationOffset)
            {
                Vector3 deltaEuler = Target.rotation.eulerAngles - _lastTargetRotation.eulerAngles;
                _cachedTransform.rotation = Quaternion.Euler(deltaEuler + _cachedTransform.rotation.eulerAngles);
                _lastTargetRotation = Target.rotation;
                _cachedTransform.position = Target.position + _cachedTransform.rotation * Offset;
            }
            else
            {
                _cachedTransform.rotation = Target.rotation;
                _cachedTransform.position = Target.position + Target.rotation * Offset;
            }
        }

        // PORTED_RVA: 0x5319588
        public FollowObject()
        {
        }
    }
}

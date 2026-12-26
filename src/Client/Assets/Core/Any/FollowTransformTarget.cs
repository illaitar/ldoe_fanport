// PORTED_CLASS: Assets.Core.Any.FollowTransformTarget
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowTransformTarget : FollowTarget
    {
        private Transform _target;
        private bool _isAvailable;

        public override bool IsAvailable
        {
            // PORTED_RVA: 0x531b248
            get
            {
                if (_isAvailable && _target != null)
                {
                    return true;
                }

                _isAvailable = false;
                return false;
            }
        }

        // PORTED_RVA: 0x531b204
        public FollowTransformTarget(Transform target, bool autoDispose = false) : base(autoDispose)
        {
            _target = target;
            _isAvailable = true;
        }

        // PORTED_RVA: 0x531b2c8
        public override Vector3 GetPosition()
        {
            if (!IsAvailable)
            {
                return Vector3.zero;
            }

            return _target.position;
        }

        // PORTED_RVA: 0x531b338
        public override void Dispose()
        {
            _target = null;
            _isAvailable = false;
        }
    }
}

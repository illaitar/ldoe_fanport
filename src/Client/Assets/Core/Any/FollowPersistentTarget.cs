// PORTED_CLASS: Assets.Core.Any.FollowPersistentTarget
using System;
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowPersistentTarget : FollowTarget
    {
        private Func<Vector3> _getPositionFunctor;

        public override bool IsAvailable
        {
            // PORTED_RVA: 0x53195c8
            get => _getPositionFunctor != null;
        }

        // PORTED_RVA: 0x5319590
        public FollowPersistentTarget(Func<Vector3> getPositionFunctor, bool autoDispose = false) : base(autoDispose)
        {
            _getPositionFunctor = getPositionFunctor;
        }

        // PORTED_RVA: 0x53195d8
        public override Vector3 GetPosition()
        {
            if (!IsAvailable)
            {
                return Vector3.zero;
            }

            return _getPositionFunctor();
        }

        // PORTED_RVA: 0x5319650
        public override void Dispose()
        {
            _getPositionFunctor = null;
        }
    }
}

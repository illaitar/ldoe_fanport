// PORTED_CLASS: Assets.Core.Any.FollowTarget
using UnityEngine;

namespace Assets.Core.Any
{
    public abstract class FollowTarget : IFollowTarget
    {
        private readonly bool _autoDispose;

        public abstract bool IsAvailable { get; }

        // PORTED_RVA: 0x53192ac
        protected FollowTarget(bool autoDispose = false)
        {
            _autoDispose = autoDispose;
        }

        public abstract Vector3 GetPosition();

        public abstract void Dispose();

        // PORTED_RVA: 0x531a3c4
        public void DisposeIfNeeded()
        {
            if (_autoDispose)
            {
                Dispose();
            }
        }
    }
}

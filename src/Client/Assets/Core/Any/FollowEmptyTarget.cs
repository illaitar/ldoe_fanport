// PORTED_CLASS: Assets.Core.Any.FollowEmptyTarget
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowEmptyTarget : FollowTarget
    {
        public override bool IsAvailable
        {
            // PORTED_RVA: 0x5319240
            get => false;
        }

        // PORTED_RVA: 0x5319248
        public override Vector3 GetPosition()
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x531928c
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x5319290
        public FollowEmptyTarget() : base(false)
        {
        }
    }
}

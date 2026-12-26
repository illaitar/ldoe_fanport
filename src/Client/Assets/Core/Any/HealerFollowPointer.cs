// PORTED_CLASS: Assets.Core.Any.HealerFollowPointer
using UnityEngine;

namespace Assets.Core.Any
{
    public class HealerFollowPointer : FollowPointer
    {
        // PORTED_RVA: 0x531dc24
        protected override Vector3 GetTargetPosition()
        {
            Vector3 targetPosition = base.GetTargetPosition();
            targetPosition.y = 0f;
            return targetPosition;
        }

        // PORTED_RVA: 0x531dc38
        public HealerFollowPointer()
        {
        }
    }
}

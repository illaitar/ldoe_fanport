// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FollowBouncedTargetChecker
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class FollowBouncedTargetChecker : FollowTargetPathChecker
    {
        // PORTED_RVA: 0x605989c
        public FollowBouncedTargetChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}

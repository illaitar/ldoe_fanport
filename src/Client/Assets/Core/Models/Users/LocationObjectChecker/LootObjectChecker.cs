// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LootObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class LootObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605d4ec
        public LootObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605d4f0
        protected bool CheckForUnlocked(ILocationObject target)
        {
            return target.GetProperty<UnlockModel>("unlock").LockedCount == 0;
        }
    }
}

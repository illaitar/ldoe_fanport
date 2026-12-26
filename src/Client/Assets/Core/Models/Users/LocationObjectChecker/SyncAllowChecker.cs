// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SyncAllowChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SyncAllowChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6067d5c
        public SyncAllowChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6067d60
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.SyncContext.SyncCheckerModel.IsSyncAllow;
        }
    }
}

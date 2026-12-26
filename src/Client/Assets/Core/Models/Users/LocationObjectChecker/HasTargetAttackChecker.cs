// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HasTargetAttackChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HasTargetAttackChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605bb1c
        public HasTargetAttackChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605bb20
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target != null;
        }
    }
}

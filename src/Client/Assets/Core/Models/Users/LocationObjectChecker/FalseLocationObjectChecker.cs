// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.FalseLocationObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class FalseLocationObjectChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6059480
        public FalseLocationObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6059484
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return false;
        }
    }
}

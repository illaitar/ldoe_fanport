// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TargetStateActiveChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TargetStateActiveChecker : StateActiveChecker
    {
        // PORTED_RVA: 0x6068598
        public TargetStateActiveChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606859c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return GetState(target).Activated;
        }
    }
}

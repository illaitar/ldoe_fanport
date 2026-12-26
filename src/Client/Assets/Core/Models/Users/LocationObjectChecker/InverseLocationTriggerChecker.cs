// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.InverseLocationTriggerChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class InverseLocationTriggerChecker : LocationTriggerChecker
    {
        // PORTED_RVA: 0x605bff8
        public InverseLocationTriggerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605c098
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !context.LocationModel.CheckTrigger(_triggerId);
        }
    }
}

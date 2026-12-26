// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationTriggerChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LocationTriggerChecker : LocationObjectCheckerBase
    {
        protected readonly string _triggerId;

        // PORTED_RVA: 0x605bffc
        public LocationTriggerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _triggerId = descrNode.GetString("trigger_id", "");
        }

        // PORTED_RVA: 0x605d4c4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.LocationModel.CheckTrigger(_triggerId);
        }
    }
}

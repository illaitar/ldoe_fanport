// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerSimpleChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerSimpleChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6053dbc
        public BunkerSimpleChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6053dc0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            return !context.LocationModel.CheckTrigger(triggerId);
        }
    }
}

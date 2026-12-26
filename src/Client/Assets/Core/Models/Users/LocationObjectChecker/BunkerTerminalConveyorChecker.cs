// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerTerminalConveyorChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerTerminalConveyorChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x60542f8
        public BunkerTerminalConveyorChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60542fc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            return !context.LocationModel.CheckTrigger(triggerId);
        }
    }
}

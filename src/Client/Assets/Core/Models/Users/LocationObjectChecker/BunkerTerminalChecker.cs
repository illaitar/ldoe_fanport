// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BunkerTerminalChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BunkerTerminalChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6053f38
        public BunkerTerminalChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6053f3c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string requirementId = target.GetProperty<IPrimitiveProperty<string>>("requirement_id").Value;
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            if (context.LocationModel.CheckTrigger(triggerId))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(requirementId))
            {
                return context.References.Requirements[requirementId].Requirement.Check(context.LocationModel);
            }
            return true;
        }
    }
}

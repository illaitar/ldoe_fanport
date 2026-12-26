// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenLocationDoorChecker
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenLocationDoorChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6061590
        public OpenLocationDoorChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6061594
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            string requirementId = target.GetProperty<IPrimitiveProperty<string>>("requirement_id").Value;
            IRequirement requirement = context.References.Requirements[requirementId].Requirement;
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", context.LocationModel);
            if (context.LocationModel.CheckTrigger(triggerId))
            {
                return false;
            }
            if (requirement.Check(context.Player, arguments))
            {
                return true;
            }
            string closedNotify = target.GetProperty<IPrimitiveProperty<string>>("closed_notify").Value;
            if (!string.IsNullOrEmpty(closedNotify))
            {
                reasoner.AddReason(100, closedNotify);
            }
            return false;
        }
    }
}

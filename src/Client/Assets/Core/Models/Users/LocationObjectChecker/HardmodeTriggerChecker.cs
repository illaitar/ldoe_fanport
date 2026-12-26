// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HardmodeTriggerChecker
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HardmodeTriggerChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605acc8
        public HardmodeTriggerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605accc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            string requirementId = target.GetProperty<IPrimitiveProperty<string>>("requirement_id").Value;
            IRequirement requirement = string.IsNullOrEmpty(requirementId) ? null : context.References.Requirements[requirementId].Requirement;
            string triggerId = target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
            if (context.LocationModel.CheckTrigger(triggerId))
            {
                return false;
            }
            return requirement == null || requirement.Check(context.LocationModel);
        }
    }
}

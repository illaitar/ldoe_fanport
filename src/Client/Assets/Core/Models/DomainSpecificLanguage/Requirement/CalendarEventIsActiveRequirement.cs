// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CalendarEventIsActiveRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CalendarEventIsActiveRequirement : Requirement
    {
        private readonly string _event;

        // PORTED_RVA: 0x47528e8
        public string EventId => _event;

        // PORTED_RVA: 0x47528f0
        public CalendarEventIsActiveRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _event = descrNode.GetString("event", "");
        }

        // PORTED_RVA: 0x47529a4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.References.CalendarDescription == null) return false;
            return entity.Context.References.CalendarDescription.Events[_event].ActiveRequirement.Check(entity, arguments);
        }
    }
}

// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CalendarEventStartTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CalendarEventStartTsAmount : Amount
    {
        private readonly string _event;

        // PORTED_RVA: 0x47cab64
        public CalendarEventStartTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _event = descrNode.GetString("event", string.Empty);
        }

        // PORTED_RVA: 0x47cabf0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            if (entity.Context.References.CalendarDescription == null) return 0.0;
            return entity.Context.References.CalendarDescription.Events[_event].StartTsAmount.Generate(entity, arguments);
        }
    }
}

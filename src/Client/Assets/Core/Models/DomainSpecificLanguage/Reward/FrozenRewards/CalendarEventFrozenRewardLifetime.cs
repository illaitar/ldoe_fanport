// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards.CalendarEventFrozenRewardLifetime
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Descriptions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards
{
    public sealed class CalendarEventFrozenRewardLifetime : IFrozenRewardLifetime
    {
        // PORTED_RVA: 0x473c15c
        public string Event { get; }

        // PORTED_RVA: 0x473c164
        public CalendarEventFrozenRewardLifetime(IDictionary<string, object> descrNode)
        {
            Event = descrNode.GetString("event", "");
        }

        // PORTED_RVA: 0x473c1f0
        public bool TryGetMark(IEntity entity, out long mark)
        {
            ICalendarEventDescription calendarEvent = entity.Context.References.CalendarDescription.Events[Event];
            IArguments arguments = entity.Context.Arguments;
            mark = (long)calendarEvent.StartTsAmount.Generate(entity, arguments);
            return calendarEvent.ActiveRequirement.Check(entity, arguments);
        }
    }
}

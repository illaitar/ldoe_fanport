// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CalendarEventIsActiveRequirementObserver
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CalendarEventIsActiveRequirementObserver : RequirementObserver<CalendarEventIsActiveRequirement>
    {
        private readonly EventCalendarModel _eventCalendar;

        // PORTED_RVA: 0x47883f4
        public CalendarEventIsActiveRequirementObserver(IEntity entity, CalendarEventIsActiveRequirement requirement) : base(entity, requirement)
        {
            _eventCalendar = entity.Context.Player.EventCalendar;
        }

        // PORTED_RVA: 0x47884e8
        protected override void OnAttach()
        {
            if (_eventCalendar != null) _eventCalendar.EventChanged += OnEventChanged;
        }

        // PORTED_RVA: 0x4788578
        protected override void OnDetach()
        {
            if (_eventCalendar != null) _eventCalendar.EventChanged -= OnEventChanged;
        }

        // PORTED_RVA: 0x4788608
        private void OnEventChanged(IEventCalendarItemModel item)
        {
            if (item.Id == _requirement.EventId)
            {
                UpdateCompletedState();
            }
        }
    }
}

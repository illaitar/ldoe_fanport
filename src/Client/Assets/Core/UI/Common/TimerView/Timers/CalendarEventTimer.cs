using Assets.Core.Game.Dialogs.EventCalendar.Core.Models;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Models.Users;

namespace Assets.Core.UI.Common.TimerView.Timers
{
    public sealed class CalendarEventTimer : ITimer
    {
        private readonly Player _player;
        private readonly IEventCalendarItemModel _eventModel;

        // PORTED_RVA: 0x53e4264
        public CalendarEventTimer(Player player, IEventCalendarItemModel eventModel)
        {
            _player = player;
            _eventModel = eventModel;
        }

        // PORTED_RVA: 0x53e42a8
        public double GetTime()
        {
            CalendarSeriesState seriesState = _eventModel.SeriesState;
            double endTs = seriesState != null && seriesState.Next != null
                ? seriesState.Next.StartTs
                : _eventModel.Description.EndTsAmount.Generate(_player, _player.Context.Arguments);
            return endTs - _player.Context.TsNow.Now;
        }
    }
}
